using BeaMedicine.Application.Interfaces;
using BeaMedicine.Domain.Entities;
using BeaMedicine.Infrastructure.Data;
using BeaMedicine.API.Models.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BeaMedicine.Domain.Enums;

namespace BeaMedicine.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthController> _logger;

    private const string InvalidResetLinkMessage = "Link inválido ou expirado. Solicite um novo.";

    public AuthController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IConfiguration configuration,
        AppDbContext context,
        IEmailService emailService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var usernameInUse = await _userManager.FindByNameAsync(request.Username);
        if (usernameInUse is not null)
            return Conflict(new { message = "Username ja cadastrado." });

        var emailInUse = await _userManager.FindByEmailAsync(request.Email);
        if (emailInUse is not null)
            return Conflict(new { message = "Email ja cadastrado." });

        var identityUser = new IdentityUser
        {
            UserName = request.Username,
            Email = request.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(identityUser, request.Password);
        if (!result.Succeeded)
            return BadRequest(new
            {
                message = "Nao foi possivel cadastrar o usuario.",
                errors = result.Errors.Select(e => e.Description)
            });

        await _userManager.AddToRoleAsync(identityUser, request.Role);

        switch (request.Role)
        {
            case "Doctor":
                if (!Enum.TryParse<FemaleSpeciality>(request.Speciality, out var speciality))
                    return BadRequest(new { message = "Especialidade invalida." });

                var doctor = new Doctor(
                    request.Name,
                    request.Email,
                    request.PhoneNumber,
                    request.BirthDate,
                    request.CEP,
                    speciality,
                    identityUser.Id);
                _context.Doctors.Add(doctor);
                _context.DoctorSchedules.AddRange(DoctorSchedule.CreateDefaults(doctor.Id));
                break;

            case "Recepcionist":
                var recepcionist = new Recepcionist(
                    request.Name,
                    request.Email,
                    request.PhoneNumber,
                    request.BirthDate,
                    request.CEP,
                    identityUser.Id);
                _context.Recepcionists.Add(recepcionist);
                break;

            default:
                var patient = new Patient(
                    request.Name,
                    request.Email,
                    request.PhoneNumber,
                    request.BirthDate,
                    request.CEP,
                    identityUser.Id);
                _context.Patients.Add(patient);
                break;
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Cadastro realizado com sucesso." });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var baseUrl = (_configuration["Web:BaseUrl"] ?? "https://localhost:7200").TrimEnd('/');
            var link = $"{baseUrl}/Login/ResetPassword?email={Uri.EscapeDataString(user.Email!)}&token={encodedToken}";

            try
            {
                await _emailService.SendAsync(user.Email!, "Redefinição de senha - BeaMedicine", BuildResetEmail(link));
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Falha ao enviar e-mail de redefinicao de senha.");
            }
        }

        return Ok(new { message = "Se o e-mail estiver cadastrado, você receberá um link para redefinir a senha." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return BadRequest(new { message = InvalidResetLinkMessage });

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));
        }
        catch (FormatException)
        {
            return BadRequest(new { message = InvalidResetLinkMessage });
        }

        var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);
        if (result.Succeeded)
            return Ok(new { message = "Senha redefinida com sucesso." });

        if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken)))
            return BadRequest(new { message = InvalidResetLinkMessage });

        return BadRequest(new
        {
            message = "Não foi possível redefinir a senha.",
            errors = result.Errors.Select(e => e.Description)
        });
    }

    private static string BuildResetEmail(string link)
    {
        var safeLink = System.Net.WebUtility.HtmlEncode(link);

        return $"""
            <div style="font-family:Arial,sans-serif;max-width:480px;margin:0 auto;color:#1d293d;">
                <h2 style="color:#b5667e;">BeaMedicine</h2>
                <p>Recebemos um pedido para redefinir a senha da sua conta.</p>
                <p>
                    <a href="{safeLink}" style="display:inline-block;background:#b5667e;color:#ffffff;padding:12px 20px;border-radius:8px;text-decoration:none;">Redefinir senha</a>
                </p>
                <p style="font-size:13px;color:#62748e;">O link expira em 1 hora. Se você não fez esse pedido, ignore este e-mail.</p>
            </div>
            """;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = await _userManager.FindByNameAsync(request.Username)
            ?? await _userManager.FindByEmailAsync(request.Username);

        if (user is null)
        {
            return Unauthorized(new { message = "Credenciais invalidas." });
        }

        var passwordCheck = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);
        if (!passwordCheck.Succeeded)
        {
            return Unauthorized(new { message = "Credenciais invalidas." });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault();

        var displayName = role switch
        {
            "Doctor" => (await _context.Doctors.FirstOrDefaultAsync(d => d.IdentityUserId == user.Id))?.Name,
            "Recepcionist" => (await _context.Recepcionists.FirstOrDefaultAsync(r => r.IdentityUserId == user.Id))?.Name,
            _ => (await _context.Patients.FirstOrDefaultAsync(p => p.IdentityUserId == user.Id))?.Name
        };

        var (accessToken, expiresAtUtc) = GenerateJwtToken(user, request.RememberMe, roles);

        return Ok(new
        {
            accessToken,
            expiresAt = expiresAtUtc,
            user = new
            {
                id = user.Id,
                username = user.UserName,
                email = user.Email,
                name = displayName,
                role = role
            }
        });
    }

    private (string Token, DateTime ExpiresAtUtc) GenerateJwtToken(IdentityUser user, bool rememberMe, IList<string> roles)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key nao configurada.");
        var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer nao configurada.");
        var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Jwt:Audience nao configurada.");

        var expiresInMinutes = rememberMe ? 10080 : 120;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(expiresInMinutes);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        return (token, expiresAtUtc);
    }
}