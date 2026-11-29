using Simulacion_Poblacion.Modelos;

namespace Simulacion_Poblacion.Servicios;

public class SimuladorPoblacion
{
    public ResultadoSimulacion Ejecutar(ConfiguracionSimulacion configuracion)
    {
        double poblacion = configuracion.PoblacionInicial;
        int aniosTranscurridos = 0;
        string motivoDetencion = string.Empty;

        while (poblacion < configuracion.MetaPoblacion && aniosTranscurridos < configuracion.MaximoAnios)
        {
            double nacimientos = poblacion * configuracion.TasaNatalidadPorMil / 1000.0;
            double muertes = poblacion * configuracion.TasaMortalidadPorMil / 1000.0;
            double poblacionSiguiente = poblacion + nacimientos - muertes + configuracion.MigracionNetaAnual;
            double aumentoAnual = poblacionSiguiente - poblacion;

            if (aumentoAnual <= 0)
            {
                motivoDetencion = "La población dejó de crecer (aumento anual menor o igual a 0); nunca llegará a la meta.";
                break;
            }

            poblacion = poblacionSiguiente;
            aniosTranscurridos++;
        }

        bool metaAlcanzada = poblacion >= configuracion.MetaPoblacion;
        if (!metaAlcanzada && string.IsNullOrEmpty(motivoDetencion))
        {
            motivoDetencion = $"Se alcanzó el tope de {configuracion.MaximoAnios} años sin llegar a la meta.";
        }

        return new ResultadoSimulacion
        {
            AniosTranscurridos = aniosTranscurridos,
            AnioFinal = configuracion.AnioInicial + aniosTranscurridos,
            PoblacionFinal = poblacion,
            MetaAlcanzada = metaAlcanzada,
            MotivoDetencion = motivoDetencion,
            CalculoTeoricoAnios = CalcularAniosTeoricos(configuracion)
        };
    }

    public void MostrarResultado(ConfiguracionSimulacion configuracion, ResultadoSimulacion resultado)
    {
        if (!resultado.MetaAlcanzada)
        {
            Console.WriteLine(resultado.MotivoDetencion);
        }

        Console.WriteLine($"Años transcurridos: {resultado.AniosTranscurridos}");
        Console.WriteLine($"Año alcanzado: {resultado.AnioFinal}");
        Console.WriteLine($"Población final: {resultado.PoblacionFinal:N0} habitantes");

        if (resultado.CalculoTeoricoAnios.HasValue)
        {
            double teorico = resultado.CalculoTeoricoAnios.Value;
            double diferencia = resultado.AniosTranscurridos - teorico;
            Console.WriteLine($"Cálculo teórico: {teorico:F1} años");
            Console.WriteLine($"Comparación: la simulación ({resultado.AniosTranscurridos} años) supera al cálculo teórico ({teorico:F1} años) por {diferencia:F1} años debido al avance en pasos enteros anuales.");
        }
        else
        {
            Console.WriteLine("Cálculo teórico: no aplica (la tasa de crecimiento natural r debe ser mayor que 0).");
        }
    }

    private static double? CalcularAniosTeoricos(ConfiguracionSimulacion configuracion)
    {
        double r = (configuracion.TasaNatalidadPorMil - configuracion.TasaMortalidadPorMil) / 1000.0;
        if (r <= 0 || configuracion.PoblacionInicial <= 0 || configuracion.MetaPoblacion <= 0)
        {
            return null;
        }

        return Math.Log(configuracion.MetaPoblacion / configuracion.PoblacionInicial) / Math.Log(1.0 + r);
    }
}

