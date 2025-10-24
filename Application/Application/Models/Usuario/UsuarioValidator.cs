using FluentValidation;

namespace Application.Models.Usuario
{
    public class UsuarioValidator : AbstractValidator<UsuarioRequest>
    {
        public UsuarioValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("El username es obligatorio.")
                .MaximumLength(50);

            RuleFor(x => x.Nombres)
                .NotEmpty().WithMessage("El nombre es obligatorio.");

            RuleFor(x => x.Email)
                .NotEmpty().EmailAddress().WithMessage("El email no es válido.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");
        }
    }
}
