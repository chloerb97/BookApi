using ConsoleApp1;

class Program
{
    public static async Task Main(string[] args)
    {
        var response = await ApiClient.GetBooksAsync("en", 1, 10);
        if (response != null)
        {
            Console.WriteLine($"Status: {response.Status}");
            Console.WriteLine($"Code: {response.Code}");
            Console.WriteLine($"Locale: {response.Locale}");
            Console.WriteLine($"Seed: {response.Seed}");
            Console.WriteLine($"Total: {response.Total}");
            Console.WriteLine("Books:");
            foreach (var book in response.Data)
            {
                Console.WriteLine($"- Title: {book.Title}, Author: {book.Author}, Year: {book.Published}");
            }
        }
        else
        {
            Console.WriteLine("Failed to retrieve books.");
        }
    }
}

