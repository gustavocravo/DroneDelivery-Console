using DroneDelivery.Domain;
using DroneDelivery.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DroneDelivery.Services
{
    public class AlocacaoService
    {
        private const double ConsumoPorKm = 1.0;
        private const int MinutosParaCarregar100 = 10;
        private static readonly Random _random = new Random();

        public async Task<List<Viagem>> GerarViagens(List<Pedido> pedidos, List<Drone> drones)
        {
            List<Viagem> viagens = new List<Viagem>();

            foreach (var drone in drones)
            {
                while (true)
                {
                    var viagem = await GerarViagemParaDrone(drone, pedidos);
                    if (viagem == null)
                        break;

                    viagens.Add(viagem);

                    foreach (var p in viagem.Pedidos)
                        p.Entregue = true;
                }
            }

            return viagens;
        }

        public Viagem CriarViagemRaioDinamico(Drone drone, List<Pedido> pedidos)
        {
            if (drone == null)
                throw new ArgumentNullException(nameof(drone));

            if (pedidos == null || pedidos.Count == 0)
                throw new ArgumentException("A lista de pedidos está vazia", nameof(pedidos));

            double raioMaximoKm = drone.CalcularRaioDinamico();

            var pedidosDentroDoRaio = pedidos
                .Where(p => p.DistanciaKm <= raioMaximoKm)
                .OrderBy(p => p.DistanciaKm)
                .ToList();

            if (pedidosDentroDoRaio.Count == 0)
                return null;

            return new Viagem
            {
                Drone = drone,
                Pedidos = pedidosDentroDoRaio,
                DistanciaTotalKm = pedidosDentroDoRaio.Sum(p => p.DistanciaKm)
            };
        }

        public async Task<Viagem> GerarViagemParaDrone(Drone drone, List<Pedido> pedidos)
        {
            if (drone.Status == DroneStatus.Carregando &&
                DateTime.Now < drone.HorarioDisponivel)
                return null;

            if (drone.BateriaAtual < 5)
                return null;

            double raio = 5;
            List<Pedido> selecionados = new List<Pedido>();

            while (raio <= drone.AutonomiaKm / 2)
            {
                var candidatos = pedidos
                    .Where(p => !p.Entregue)
                    .Where(p => p.CoordenadaDestino.DistanciaAteBase() <= raio)
                    .OrderByDescending(p => p.Prioridade)
                    .ThenBy(p => p.PesoKg)
                    .ToList();

                foreach (var p in candidatos)
                {
                    if (selecionados.Contains(p))
                        continue;

                    double pesoAtual = selecionados.Sum(x => x.PesoKg);

                    if (pesoAtual + p.PesoKg <= drone.CapacidadeKg)
                        selecionados.Add(p);
                }

                if (selecionados.Count > 0)
                    break;

                raio += 5;
            }

            if (selecionados.Count == 0)
                return null;

            double distanciaTotal = CalcularDistanciaViagem(selecionados);
            double consumo = distanciaTotal * ConsumoPorKm;

            if (consumo > drone.BateriaAtual * 0.95)
                return null;

            Viagem viagem = new Viagem
            {
                Drone = drone,
                Pedidos = new List<Pedido>(selecionados),
                DistanciaTotalKm = distanciaTotal,
                ConsumoTotalPercentual = consumo,
                BateriaAntes = drone.BateriaAtual,
                HorarioPartida = DateTime.Now
            };

            // ======== ESTADOS DO DRONE ========
            // EmVoo
            drone.AlterarStatus(DroneStatus.EmVoo);
            viagem.HistoricoStatus.Add((DroneStatus.EmVoo, DateTime.Now));
            Console.WriteLine($"{drone.Nome} mudou para {drone.Status} em {DateTime.Now:HH:mm:ss}");
            await Task.Delay(_random.Next(3000, 10000));

            // Entregando
            drone.AlterarStatus(DroneStatus.Entregando);
            viagem.HistoricoStatus.Add((DroneStatus.Entregando, DateTime.Now));
            Console.WriteLine($"{drone.Nome} mudou para {drone.Status} em {DateTime.Now:HH:mm:ss}");
            await Task.Delay(_random.Next(3000, 10000));

            // Retornando
            drone.AlterarStatus(DroneStatus.Retornando);
            viagem.HistoricoStatus.Add((DroneStatus.Retornando, DateTime.Now));
            Console.WriteLine($"{drone.Nome} mudou para {drone.Status} em {DateTime.Now:HH:mm:ss}");
            await Task.Delay(_random.Next(3000, 10000));

            // Atualiza bateria
            drone.BateriaAtual -= consumo;
            drone.BateriaAtual = Math.Round(drone.BateriaAtual, 2);

            // Carregando
            int tempoRecarga = CalcularTempoRecarga(drone.BateriaAtual);
            drone.AlterarStatus(DroneStatus.Carregando, tempoRecarga);
            viagem.HistoricoStatus.Add((DroneStatus.Carregando, drone.HorarioDisponivel.Value));
            Console.WriteLine($"{drone.Nome} mudou para {drone.Status} em {DateTime.Now:HH:mm:ss}");

            drone.HorarioDisponivel = DateTime.Now.AddMinutes(tempoRecarga);
            viagem.HorarioRetorno = drone.HorarioDisponivel.Value;
            viagem.BateriaDepois = drone.BateriaAtual;

            _ = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromMinutes(tempoRecarga));
                drone.BateriaAtual = drone.AutonomiaKm;
                drone.Status = DroneStatus.Idle;
            });

            return viagem;
        }

        private double CalcularDistanciaViagem(List<Pedido> pedidos)
        {
            if (pedidos.Count == 0) return 0;

            double maior = pedidos.Max(p => p.CoordenadaDestino.DistanciaAteBase());
            return maior * 2;
        }

        private int CalcularTempoRecarga(double bateriaAtual)
        {
            double percFaltando = 100 - bateriaAtual;
            return (int)Math.Ceiling((percFaltando / 100) * MinutosParaCarregar100);
        }
    }
}
