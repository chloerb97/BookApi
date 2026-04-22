using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ConsoleApp1
{
    internal class ApiClient
    {
        private static readonly string BASE_URL = "https://fakerapi.it/api/v1/books";

        public static async Task<Response> GetBooksAsync(string? language, int? page, int? quantity)
        {
            string url = $"{BASE_URL}?_locale={language}&_page={page}&_quantity={quantity}";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Response result = System.Text.Json.JsonSerializer.Deserialize<Response>(responseBody);
                    return result;
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Request error: {e.Message}");
                    return new Response { Status = "error", Code = 500, Locale = "en", Total = 0, Data = new List<Book>() };
                }
            }
        }
    }
}

