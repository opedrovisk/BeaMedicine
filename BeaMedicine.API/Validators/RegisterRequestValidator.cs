using BeaMedicine.API.Models.Auth;
using FluentValidation;

namespace BeaMedicine.API.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username é obrigatório.")
                .Length(3, 80).WithMessage("Username deve ter entre 3 e 80 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email é obrigatório.")
                .EmailAddress().WithMessage("Email inválido.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Senha é obrigatória.")
                .MinimumLength(6).WithMessage("Senha deve ter no mínimo 6 caracteres.");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage("As senhas não coincidem.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nome é obrigatório.")
                .MaximumLength(150);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Telefone é obrigatório.");

            RuleFor(x => x.BirthDate)
                .NotEmpty().WithMessage("Data de nascimento é obrigatória.")
                .LessThan(DateTime.Today).WithMessage("Data de nascimento inválida.");

            RuleFor(x => x.CEP)
                .NotEmpty().WithMessage("CEP é obrigatório.")
                .MaximumLength(10);

            RuleFor(x => x.Role)
                .NotEmpty()
                .Matches("Patient|Doctor|Recepcionist").WithMessage("Role inválida.");

            RuleFor(x => x.Speciality)
                .NotEmpty().WithMessage("Especialidade é obrigatória para médicos.")
                .When(x => x.Role == "Doctor");
        }
    }
}