namespace Simulacion_Poblacion.Modelos;

public class ResultadoSimulacion
{
    public int AniosTranscurridos { get; set; }
    public int AnioFinal { get; set; }
    public double PoblacionFinal { get; set; }
    public bool MetaAlcanzada { get; set; }
    public string MotivoDetencion { get; set; } = string.Empty;
    public double? CalculoTeoricoAnios { get; set; }
}

