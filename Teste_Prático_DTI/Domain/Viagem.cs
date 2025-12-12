using DroneDelivery.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneDelivery.Domain
{
    public class Viagem
    {
        public Drone Drone { get; set; }
        public List<Pedido> Pedidos { get; set; } = new List<Pedido>();
        public double DistanciaTotalKm { get; set; }
        public double ConsumoTotalPercentual { get; set; }
        public double BateriaAntes { get; set; }
        public double BateriaDepois { get; set; }

        public DateTime HorarioPartida { get; set; }
        public DateTime HorarioRetorno { get; set; }

        public List<(DroneStatus Status, DateTime Horario)> HistoricoStatus { get; set; } = new List<(DroneStatus Status, DateTime Horario)>();

        public override string ToString()
        {
            var listaPedidos = string.Join(", ", Pedidos.Select(p => p.Id));
            var historico = string.Join(" -> ", HistoricoStatus.Select(h => $"{h.Status} ({h.Horario:HH:mm})"));
            return $"Drone: {Drone.Nome} | Pedidos: [{listaPedidos}] | Distância: {DistanciaTotalKm} km | Consumo: {ConsumoTotalPercentual}% | Status: {historico}";
        }
    }
}
