using Api.Services;
using Application.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Api.Middlewares;

public class WebSocketHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly WebSocketMessageService _wsService;
    private readonly IConfiguration _config;
    private readonly TokenValidationParameters _tokenValidationParameters;

    public WebSocketHandlerMiddleware(RequestDelegate next, WebSocketMessageService wsService, IConfiguration config)
    {
        _next = next;
        _wsService = wsService;
        _config = config;

        // Construimos TokenValidationParameters una sola vez aquí para validar tokens
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing"));
        _tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = _config["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest || !context.Request.Path.Equals("/ws/notify", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Extract token: first try querystring "access_token", then Authorization header
        string? token = context.Request.Query["access_token"].FirstOrDefault();
        if (string.IsNullOrEmpty(token))
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                token = authHeader.Substring("Bearer ".Length).Trim();
        }

        if (string.IsNullOrEmpty(token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Missing access_token");
            return;
        }

        // Validate token and set HttpContext.User so services can read claims
        ClaimsPrincipal? principal;
        try
        {
            var handler = new JwtSecurityTokenHandler();
            // Usar ValidateTokenAsync para evitar el bloqueo sincrónico (CA1849)
            var result = await handler.ValidateTokenAsync(token, _tokenValidationParameters);
            var validatedToken = result.SecurityToken;

            // Optionally check token algorithm
            if (!(validatedToken is JwtSecurityToken jwtToken) ||
                !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid token");
                return;
            }

            principal =  new ClaimsPrincipal(result.ClaimsIdentity);
        }
        catch (SecurityTokenException ex)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid token: " + ex.Message);
            return;
        }
        catch (ArgumentException ex)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid token: " + ex.Message);
            return;
        }

        // Assign principal to HttpContext so downstream code (e.g. WebSocketMessageService) can read ClaimTypes.Name etc.
        context.User = principal;

        // Accept WebSocket
        var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        // Delegamos la comunicación al servicio que maneja mensajes (este servicio puede usar context.User)
        await _wsService.HandleClientAsync(webSocket, context.User);
    }
}
