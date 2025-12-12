using System;
using DroneDelivery.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace DroneDelivery.Domain
{
    public class Drone
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public double CapacidadeKg { get; set; }
        public double AutonomiaKm { get; set; }
        public double BateriaAtual { get; set; }
        public DroneStatus Status { get; set; } = DroneStatus.Idle;
        public bool Disponivel => Status == DroneStatus.Idle;
        public DateTime? HorarioDisponivel { get; set; } = DateTime.Now;
        public double ConsumoPorKm { get; set; }

        public Drone(string nome, double capacidadeKg, double autonomiaKm)
        {
            Nome = nome;
            CapacidadeKg = capacidadeKg;
            AutonomiaKm = autonomiaKm;
            BateriaAtual = autonomiaKm;
            ConsumoPorKm = 1.0;
        }

        public void AlterarStatus(DroneStatus novoStatus, int minutos = 0)
        {
            Status = novoStatus;

            if (minutos > 0)
                HorarioDisponivel = DateTime.Now.AddMinutes(minutos);
        }

        public void RecarregarBateria()
        {
            Status = DroneStatus.Carregando;
            BateriaAtual = AutonomiaKm; // recarrega para 100%
        }

        public double CalcularRaioDinamico()
        {
            return BateriaAtual / ConsumoPorKm;
        }

        public override string ToString()
        {
            return $"{Nome} | Capacidade: {CapacidadeKg}kg | Bateria: {BateriaAtual}/{AutonomiaKm}";
        }
    }
}
