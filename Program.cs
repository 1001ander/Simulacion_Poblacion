using Simulacion_Poblacion.Modelos;
using Simulacion_Poblacion.Servicios;

namespace Simulacion_Poblacion;

internal class Program
{
    private static void Main(string[] args)
    {
        ConfiguracionSimulacion configuracion = new();
        SimuladorPoblacion simulador = new();

        ResultadoSimulacion resultado = simulador.Ejecutar(configuracion);
        simulador.MostrarResultado(configuracion, resultado);
    }
}
