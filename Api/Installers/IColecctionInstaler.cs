namespace Api.Installers
{
    public interface IColecctionInstaler
    {
        void InstallServices(IServiceCollection services, IConfiguration configuration);
    }
}
