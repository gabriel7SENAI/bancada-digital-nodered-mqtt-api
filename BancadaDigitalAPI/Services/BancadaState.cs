using BancadaDigitalAPI.Models;

namespace BancadaDigitalAPI.Services;

public class BancadaState
{
    public EstadoBancada Atual { get; set; } = new EstadoBancada();
}
