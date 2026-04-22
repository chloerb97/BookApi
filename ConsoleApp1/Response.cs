using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace ConsoleApp1
{
    internal class Response
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = "";

        [JsonPropertyName("code")]
        public int Code { get; set; } = 0;

        [JsonPropertyName("locale")]
        public string Locale { get; set; } = "";

        [JsonPropertyName("seed")]
        public string? Seed { get; set; } = null;

        [JsonPropertyName("total")]
        public int Total { get; set; } = 0;

        [JsonPropertyName("data")]
        public List<Book> Data { get; set; } = new List<Book>();
    }
}
