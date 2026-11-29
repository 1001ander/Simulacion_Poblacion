namespace Simulacion_Poblacion.Modelos;

public class ConfiguracionSimulacion
{
    public int AnioInicial { get; set; } = 2026;
    public double PoblacionInicial { get; set; } = 11_609_500;
    public double TasaNatalidadPorMil { get; set; } = 17.9;
    public double TasaMortalidadPorMil { get; set; } = 6.3;
    public double MigracionNetaAnual { get; set; } = 0;
    public double MetaPoblacion { get; set; } = 40_000_000;
    public int MaximoAnios { get; set; } = 500;
}

