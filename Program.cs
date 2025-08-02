using ProjetoEstacionamento.Models;

Estacionamento estacionamento = new Estacionamento();

Console.WriteLine("Seja bem vindo ao sistema de estacionamento!\n" +
"Digite o preço inicial:");

estacionamento.PrecoInicial = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Agora digite o preço por hora:");

estacionamento.PrecoHora = Convert.ToDecimal(Console.ReadLine());

bool menu = true;

while (menu)
{
    Console.Clear();
    Console.WriteLine("Digite a sua opção:");
    Console.WriteLine("1 - Adicionar veículo");
    Console.WriteLine("2 - Remover veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Encerrar");

    int opcao = Convert.ToInt32(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            estacionamento.AdicionarVeiculos();
            break;

        case 2:
            estacionamento.RemoverVeiculos();
            Console.WriteLine("Pressione qualquer tecla para continuar!");
            Console.ReadLine();
            break;

        case 3:
            estacionamento.ListarVeiculos();
            Console.WriteLine("Pressione qualquer tecla para continuar!");
            Console.ReadLine();
            break;

        case 4:
            menu = false;
            Console.WriteLine("Programa encerrado");
            Console.WriteLine("Pressione qualquer tecla");
            Console.ReadLine();
            break;

        default:
            Console.WriteLine("Opção Inválida!");
            Console.ReadLine();
            break;
    }


}
