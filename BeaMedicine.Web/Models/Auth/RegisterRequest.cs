using System.ComponentModel.DataAnnotations;

namespace BeaMedicine.Web.Models.Auth;

public class RegisterRequest
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public DateTime BirthDate { get; set; }

    [Required]
    [StringLength(10)]
    public string CEP { get; set; } = string.Empty;

    public string? Speciality { get; set; }

    [Required]
    [RegularExpression("Patient|Doctor|Recepcionist")]
    public string Role { get; set; } = "Patient";
}