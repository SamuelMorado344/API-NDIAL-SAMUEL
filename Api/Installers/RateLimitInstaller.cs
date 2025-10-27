using System.Threading.RateLimiting;

namespace Api.Installers
{
    public class RateLimitInstaller : IColecctionInstaler
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            var rateCfg = configuration.GetSection("RateLimiting");
            var globalWindow = TimeSpan.FromSeconds(rateCfg.GetValue<int>("GlobalWindowSeconds", 60));
            var globalPermit = rateCfg.GetValue<int>("GlobalPermitLimit", 200);

            var strictWindow = TimeSpan.FromSeconds(rateCfg.GetValue<int>("StrictWindowSeconds", 60));
            var strictPermit = rateCfg.GetValue<int>("StrictPermitLimit", 5);

            services.AddRateLimiter(options =>
            {
                // Policy "Global" particionada por IP
                options.AddPolicy("Global", context =>
                {
                    // obtener la IP del requester (puede ser null en tests)
                    var remoteIp = context.Connection?.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(remoteIp, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = globalPermit,
                        Window = globalWindow,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    });
                });

                // Policy "Strict" particionada por IP (para endpoints sensibles)
                options.AddPolicy("Strict", context =>
                {
                    var remoteIp = context.Connection?.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(remoteIp, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = strictPermit,
                        Window = strictWindow,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    });
                });

                // Código de rechazo por defecto (429 Too Many Requests)
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });
        }
    }
}
