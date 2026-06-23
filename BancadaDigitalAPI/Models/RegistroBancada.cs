namespace BancadaDigitalAPI.Models;

public class RegistroBancada
{
    public int id { get; set; }

    public double Nivel { get; set; }
    public bool ValvulaAberta { get; set; }

    public DateTime DataHora { get; set; } = DateTime.UtcNow;
}
