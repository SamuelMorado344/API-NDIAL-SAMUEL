using Application.Interfaces.Repositories;
using Application.Models.Auth;
using Application.Services;
using Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infraestructure;

namespace Api.Installers
{
    public class ServiceInstaller : IColecctionInstaler
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            // Servicios de aplicación
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ISshService, SshService>();
            services.AddScoped<IExcelCsvService, ExcelCsvService>();


            // Repositorios
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();

            services.AddValidatorsFromAssemblyContaining<Application.Models.Auth.AuthRequestValidator>(includeInternalTypes: true);
            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();

            services.AddScoped<IConnectionFactory, SqlConnectionFactory>();

        }
    }
}
