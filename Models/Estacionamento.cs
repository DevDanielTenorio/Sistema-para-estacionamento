using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjetoEstacionamento.Models
{
    public class Estacionamento
    {
        public decimal PrecoInicial { get; set; }
        public decimal PrecoHora { get; set; }
        public List<String?> Veiculos { get; set; } = [];

        public void AdicionarVeiculos()
        {
            Console.WriteLine("Digite a placa do veículo:");
            Veiculos.Add(Console.ReadLine());
        }

        public void RemoverVeiculos()
        {
            Console.WriteLine("Digite a placa do veículo:");
            string? placa = Console.ReadLine();


            if (Veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");

                int horas = Convert.ToInt32(Console.ReadLine());
                decimal valorTotal = PrecoInicial + (PrecoHora * horas);

                Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de: R$ {valorTotal}");
            }
            else
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente");
            }

        }

        public void ListarVeiculos()
        {
            
          if (Veiculos.Count != 0)
                {
                    Console.WriteLine("Os veículos estacionados são:");
                    foreach (string? veiculo in Veiculos)
                    {
                        Console.WriteLine(veiculo);
                    }
                }
                else
                {
                    Console.WriteLine("Não há veículos estacionados.");
                }  
        }
    }
}