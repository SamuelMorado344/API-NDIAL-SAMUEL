using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Api.Services
{
    public static class WebSocketHandler
    {
        public static async Task Map(HttpContext context)
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            var configuration = context.RequestServices.GetRequiredService<IConfiguration>();
            var socket = await context.WebSockets.AcceptWebSocketAsync();

            // Token en query string
            var token = context.Request.Query["access_token"].ToString();
            var user = ValidateJwtToken(token, configuration);

            var messageService = context.RequestServices.GetRequiredService<IWebSocketMessageService>();
            await messageService.HandleClientAsync(socket, user ?? new ClaimsPrincipal());
        }

        private static ClaimsPrincipal? ValidateJwtToken(string token, IConfiguration config)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]!);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = config["Jwt:Issuer"],
                    ValidAudience = config["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken _);

                return principal;
            }
            catch (SecurityTokenException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
