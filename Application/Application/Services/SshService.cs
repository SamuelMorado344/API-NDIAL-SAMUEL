using Application.Interfaces;
using Application.Models.SSH;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;

namespace Application.Services
{
    public interface ISshService
    {
        Task<SshCommandResponse> ExecuteCommandAsync(SshCommandRequest request);
    }

    public class SshService : ISshService
    {
        private readonly IConfiguration _configuration;

        public SshService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<SshCommandResponse> ExecuteCommandAsync(SshCommandRequest request)
        {
            var host = _configuration["Ssh:Host"] ?? throw new InvalidOperationException("Ssh:Host no está configurado.");
            var portString = _configuration["Ssh:Port"];
            var port = int.TryParse(portString, out var parsedPort) ? parsedPort : 22;
            var username = _configuration["Ssh:Username"] ?? throw new InvalidOperationException("Ssh:Username no está configurado.");
            var password = _configuration["Ssh:Password"] ?? throw new InvalidOperationException("Ssh:Password no está configurado.");

            using var client = new SshClient(host, port, username, password);

            try
            {
                client.Connect();

                var cmd = client.CreateCommand(request.Command);
                var asyncResult = await Task.Run(() => cmd.Execute());

                var response = new SshCommandResponse
                {
                    Output = cmd.Result,
                    Error = cmd.Error,
                    ExitStatus = cmd.ExitStatus.GetValueOrDefault()
                };

                client.Disconnect();
                return response;
            }
            catch (Renci.SshNet.Common.SshException ex)
            {
                return new SshCommandResponse
                {
                    Output = string.Empty,
                    Error = $"SSH execution error: {ex.Message}",
                    ExitStatus = -1
                };
            }
            catch (InvalidOperationException ex)
            {
                return new SshCommandResponse
                {
                    Output = string.Empty,
                    Error = $"SSH configuration error: {ex.Message}",
                    ExitStatus = -1
                };
            }
            catch (System.IO.IOException ex)
            {
                return new SshCommandResponse
                {
                    Output = string.Empty,
                    Error = $"SSH IO error: {ex.Message}",
                    ExitStatus = -1
                };
            }
        }
    }
}
