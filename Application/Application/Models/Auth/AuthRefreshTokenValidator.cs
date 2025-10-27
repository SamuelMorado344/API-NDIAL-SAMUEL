using FluentValidation;

namespace Application.Models.Auth
{
    public class AuthRefreshTokenValidator : AbstractValidator<AuthRefreshTokenRequest>
    {
        public AuthRefreshTokenValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("El nombre de refresh token es obligatorio.");

        }
    }
}