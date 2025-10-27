using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;

namespace Api.Services
{
    public interface IWebSocketMessageService
    {
        Task HandleClientAsync(WebSocket socket, ClaimsPrincipal user);
        Task BroadcastMessageAsync(string message);
        Task SendMessageToUserAsync(string username, string message);
    }

    public class WebSocketMessageService : IWebSocketMessageService
    {
        private readonly ILogger<WebSocketMessageService> _logger;

        // ConcurrentDictionary para almacenar conexiones activas
        private static readonly ConcurrentDictionary<string, WebSocket> _connectedUsers = new();

        public WebSocketMessageService(ILogger<WebSocketMessageService> logger)
        {
            _logger = logger;
        }

        public async Task HandleClientAsync(WebSocket socket, ClaimsPrincipal user)
        {
            var username = user?.Identity?.Name ?? Guid.NewGuid().ToString("N");
            _connectedUsers.TryAdd(username, socket);

            _logger.LogInformation("Usuario conectado: {Username}", username);

            var buffer = new byte[1024 * 4];
            var receiveResult = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

            while (!receiveResult.CloseStatus.HasValue)
            {
                var message = Encoding.UTF8.GetString(buffer, 0, receiveResult.Count);
                _logger.LogInformation("Mensaje recibido de {User}: {Msg}", username, message);

                // Eco al cliente
                await SendMessageToUserAsync(username, $"Eco: {message}");

                receiveResult = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            }

            _connectedUsers.TryRemove(username, out _);
            await socket.CloseAsync(receiveResult.CloseStatus.Value, receiveResult.CloseStatusDescription, CancellationToken.None);

            _logger.LogInformation("Usuario desconectado: {Username}", username);
        }

        public async Task BroadcastMessageAsync(string message)
        {
            var bytes = Encoding.UTF8.GetBytes(message);
            foreach (var (user, socket) in _connectedUsers)
            {
                if (socket.State == WebSocketState.Open)
                {
                    await socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
                    _logger.LogInformation("Mensaje broadcast enviado a {User}", user);
                }
            }
        }

        public async Task SendMessageToUserAsync(string username, string message)
        {
            if (_connectedUsers.TryGetValue(username, out var socket) && socket.State == WebSocketState.Open)
            {
                var bytes = Encoding.UTF8.GetBytes(message);
                await socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
            }
        }
    }
}
