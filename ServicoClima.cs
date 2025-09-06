using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

public class ServicoClima
{
    private static readonly HttpClient client = new HttpClient();
    private readonly string apiKey;

    public ServicoClima(string chaveApi)
    {
        apiKey = chaveApi;
    }

    public async Task MostrarClima(string cidade)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Console.WriteLine("❌ A chave da API não foi informada.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cidade))
            {
                Console.WriteLine("❌ O nome da cidade não pode estar vazio.");
                return;
            }

            string url = $"https://api.openweathermap.org/data/2.5/weather?q={cidade}&appid={apiKey}&units=metric&lang=pt_br";

            var resposta = await client.GetAsync(url);

            if (!resposta.IsSuccessStatusCode)
            {
                Console.WriteLine("❌ Erro ao consultar a API. Verifique a cidade ou sua chave de API.");
                return;
            }

            string json = await resposta.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            string descricao = doc.RootElement.GetProperty("weather")[0].GetProperty("description").GetString();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            double temperatura = doc.RootElement.GetProperty("main").GetProperty("temp").GetDouble();
            double sensacao = doc.RootElement.GetProperty("main").GetProperty("feels_like").GetDouble();

            Console.WriteLine($"\n🌍 Clima em {cidade}:");
            Console.WriteLine($"Descrição: {descricao}");
            Console.WriteLine($"Temperatura: {temperatura}°C");
            Console.WriteLine($"Sensação Térmica: {sensacao}°C\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Erro inesperado: {ex.Message}");
        }
    }

    public async Task MostrarPrevisao5Dias(string cidade)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Console.WriteLine("❌ A chave da API não foi informada.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cidade))
            {
                Console.WriteLine("❌ O nome da cidade não pode estar vazio.");
                return;
            }

            string url = $"https://api.openweathermap.org/data/2.5/forecast?q={cidade}&appid={apiKey}&units=metric&lang=pt_br";

            var resposta = await client.GetAsync(url);

            if (!resposta.IsSuccessStatusCode)
            {
                Console.WriteLine("❌ Erro ao consultar a API de previsão.");
                return;
            }

            string json = await resposta.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            Console.WriteLine($"\n📅 Previsão de 5 dias para {cidade}:");

            foreach (var item in doc.RootElement.GetProperty("list").EnumerateArray())
            {
                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                string dataHora = item.GetProperty("dt_txt").GetString();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
                double temp = item.GetProperty("main").GetProperty("temp").GetDouble();
                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                string descricao = item.GetProperty("weather")[0].GetProperty("description").GetString();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                Console.WriteLine($"{dataHora} → {temp}°C, {descricao}");
            }

            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Erro inesperado: {ex.Message}");
        }
    }
}