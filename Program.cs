using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Clima Agora ===");
        Console.Write("Digite sua chave da API OpenWeather: ");
        string chaveApi = Console.ReadLine()?.Trim() ?? "";

        var servico = new ServicoClima(chaveApi);

        while (true)
        {
            Console.WriteLine("\nEscolha uma opção:");
            Console.WriteLine("1 - Clima atual");
            Console.WriteLine("2 - Previsão de 5 dias");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            string opcao = Console.ReadLine();

            if (opcao == "0") break;

            Console.Write("Digite o nome da cidade: ");
            string cidade = Console.ReadLine()?.Trim() ?? "";

            if (opcao == "1")
            {
                await servico.MostrarClima(cidade);
            }
            else if (opcao == "2")
            {
                await servico.MostrarPrevisao5Dias(cidade);
            }
            else
            {
                Console.WriteLine("❌ Opção inválida.");
            }
        }
    }
}