namespace Application.Models.SSH
{
    public class SshCommandResponse
    {
        public string Output { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
        public int ExitStatus { get; set; }
    }
}
