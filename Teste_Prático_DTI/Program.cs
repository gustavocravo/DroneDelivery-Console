using DroneDelivery.Domain;
using DroneDelivery.Enums;
using DroneDelivery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using DroneDelivery.Domain;
using DroneDelivery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneDeliveryAPI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== SIMULADOR DE ENTREGA POR DRONES ===\n");

            // ------------ DRONES ------------
            var drones = new List<Drone>()
            {
                new Drone("Drone A", capacidadeKg: 10, autonomiaKm: 100),
                new Drone("Drone B", capacidadeKg: 5, autonomiaKm: 80)
            };

            // ------------ PEDIDOS ------------
            var pedidos = new List<Pedido>()
            {
                new Pedido(1, 3, Prioridade.Alta, new Coordenada(10, 0), DateTime.Now.AddHours(5)),
                new Pedido(2, 2, Prioridade.Media, new Coordenada(12, 3), DateTime.Now.AddHours(3)),
                new Pedido(3, 4, Prioridade.Alta, new Coordenada(8, 1), DateTime.Now.AddHours(2)),
                new Pedido(4, 1, Prioridade.Baixa, new Coordenada(5, 3), DateTime.Now.AddHours(6)),
                new Pedido(5, 5, Prioridade.Media, new Coordenada(15, 0), DateTime.Now.AddHours(4))
            };

            // ----------- SERVIÇO DE ALOCAÇÃO -----------
            var alocacao = new AlocacaoService();
            var viagens = await alocacao.GerarViagens(pedidos, drones);

            // ----------- RELATÓRIO FINAL -----------
            Console.WriteLine("\n=== RELATÓRIO FINAL ===\n");

            foreach (var viagem in viagens)
            {
                var listaPedidos = string.Join(", ", viagem.Pedidos.Select(p => p.Id));

                Console.WriteLine($@"
                        Drone: {viagem.Drone.Nome}
                        Pedidos: [{listaPedidos}]
                        Distância: {viagem.DistanciaTotalKm} km
                        Consumo: {viagem.ConsumoTotalPercentual}%
                        Bateria antes/depois: {viagem.BateriaAntes} -> {viagem.BateriaDepois}
                        Horário partida: {viagem.HorarioPartida}
                        Horário retorno: {viagem.HorarioRetorno}
                        Historico: {viagem.HistoricoStatus}
                        ");
            }

            Console.WriteLine("\nSimulação concluída.");
            Console.ReadLine();
        }
    }
}
