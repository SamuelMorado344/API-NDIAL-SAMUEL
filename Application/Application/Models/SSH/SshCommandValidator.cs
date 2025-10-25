using FluentValidation;

namespace Application.Models.SSH;

/// <summary>
/// Valida el comando SSH antes de ejecutarlo.
/// Evita comandos peligrosos y asegura que no se envíen vacíos.
/// </summary>
public class SshCommandValidator : AbstractValidator<SshCommandRequest>
{
    private static readonly string[] ForbiddenCommands =
    {
        "rm", "reboot", "shutdown", "poweroff", "halt", "init 0", "init 6",
        "mkfs", "dd", ":(){ :|:& };:", "del", "format"
    };

    public SshCommandValidator()
    {
        RuleFor(x => x.Command)
            .NotEmpty().WithMessage("El comando no puede estar vacío.")
            .Must(cmd => !ContainsForbiddenCommand(cmd))
            .WithMessage("El comando contiene operaciones peligrosas no permitidas.")
            .MaximumLength(200)
            .WithMessage("El comando no puede superar los 200 caracteres.");
    }

    /// <summary>
    /// Verifica si el comando contiene alguna palabra prohibida.
    /// </summary>
    private bool ContainsForbiddenCommand(string command)
    {
        return ForbiddenCommands.Any(forbidden =>
            command.Contains(forbidden, StringComparison.OrdinalIgnoreCase));
    }
}
