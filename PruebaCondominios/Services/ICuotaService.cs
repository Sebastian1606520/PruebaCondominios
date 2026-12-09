namespace PruebaCondominios.Services
{
    public interface ICuotaService
    {
        Task<int> GenerarCuotasMensualesAsync(int anio, int mes);
    }
}