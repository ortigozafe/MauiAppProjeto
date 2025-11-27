using Newtonsoft.Json.Linq;

namespace MauiAppProjeto.Services
{
    public class WeatherService
    {
        private const string API_KEY = "SUA_CHAVE_API_AQUI";
        private const string BASE_URL = "https://api.openweathermap.org/data/2.5/weather";

        public async Task<(string Descricao, double Temperatura)?> GetClimaAsync(string cidade)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = $"{BASE_URL}?q={cidade}&appid={API_KEY}&units=metric&lang=pt_br";
                    var response = await client.GetStringAsync(url);
                    var json = JObject.Parse(response);

                    string descricao = json["weather"][0]["description"].ToString();
                    double temp = (double)json["main"]["temp"];

                    return (descricao, temp);
                }
                catch
                {
                    return null;
                }
            }
        }
    }
}