
using System.Text;
using System.Text.Json;
using BancadaDigitalAPI.Data;
using BancadaDigitalAPI.Models;
using MQTTnet;
using MQTTnet.Client;

namespace BancadaDigitalAPI.Services;

public class MqttWorker : BackgroundService
{
    private readonly IMqttClient _mqttClient;
    private readonly BancadaState _estadoGlobal;
    private readonly IServiceScopeFactory _scopeFactory;

    public MqttWorker(BancadaState estadoGlobal, IServiceScopeFactory scopeFactory)
    {
        _estadoGlobal = estadoGlobal;
        _scopeFactory = scopeFactory;
        _mqttClient = new MqttFactory().CreateMqttClient();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = new MqttClientOptionsBuilder()
            .WithClientId($"BancadaAPI_{Guid.NewGuid()}")
            .WithTcpServer("broker.hivemq.com")
            .Build();

        _mqttClient.ApplicationMessageReceivedAsync += async e =>
        {
            var json = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);
            try
            {
                var estado = JsonSerializer.Deserialize<EstadoBancada>(json, new
                JsonSerializerOptions
                { PropertyNameCaseInsensitive = true });

                if (estado != null)
                {
                    _estadoGlobal.Atual = estado;

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                        db.Historico.Add(new RegistroBancada { Nivel = estado.Nivel, ValvulaAberta = estado.ValvulaAberta });

                        await db.SaveChangesAsync();
                    }
                }
            }
            catch { }
        };
        while (!stoppingToken.IsCancellationRequested)
        {
            if (!_mqttClient.IsConnected)
            {
                await _mqttClient.ConnectAsync(options, stoppingToken);
                await _mqttClient.SubscribeAsync("gabriel/nodered/dados");
            }
            await Task.Delay(5000, stoppingToken);
        }
    }
}
