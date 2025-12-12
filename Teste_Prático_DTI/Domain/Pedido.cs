using System;
using DroneDelivery.Domain;
using DroneDelivery.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneDelivery.Domain
{
    public class Pedido
    {
        public int Id { get; set; }
        public double PesoKg { get; set; }
        public Prioridade Prioridade { get; set; }
        public Coordenada CoordenadaDestino { get; set; }
        public DateTime Prazo { get; set; }
        public bool Entregue { get; set; } = false;

        public Pedido(int id, double pesoKg, Prioridade prioridade, Coordenada destino, DateTime prazo)
        {
            Id = id;
            PesoKg = pesoKg;
            Prioridade = prioridade;
            CoordenadaDestino = destino;
            Prazo = prazo;
        }

        public double DistanciaKm => CoordenadaDestino.DistanciaAteBase();

        public override string ToString()
        {
            return $"Pedido {Id} | Peso: {PesoKg}kg | Prioridade: {Prioridade} | Destino: {CoordenadaDestino}";
        }
    }
}
