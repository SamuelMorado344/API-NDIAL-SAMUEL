using Application.Interfaces.Repositories;
using Application.Models.Auth;
using Application.Services;
using Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace Api.Installers
{
    public class ServiceInstaller : IColecctionInstaler
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            // Servicios de aplicación
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUsuarioService, UsuarioService>();

            // Repositorios
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();

            // FluentValidation
            services.AddValidatorsFromAssemblyContaining<AuthRequestValidator>();
            services.AddFluentValidationAutoValidation();
            
        }
    }
}
