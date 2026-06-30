using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
namespace DzParsNET;
class Program
{
    static async Task Main()
    {
        Console.Write("Search: ");
        string q = Console.ReadLine();

        using HttpClient client = new HttpClient();

        string url = $"https://api.duckduckgo.com/?q={WebUtility.UrlEncode(q)}&format=json&pretty=1";

        string json = await client.GetStringAsync(url);

        Console.WriteLine(json);
    }
}