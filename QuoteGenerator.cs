using Newtonsoft.Json.Linq;

namespace KanyeAndRon
{
    public class QuoteGenerator
    {
        public static void KanyeQuote()
        {
            var client = new HttpClient();
            var kanyeurl = "https://.api.kanye.rest";
            var kanyeResponse = client.GetStringAsync(kanyeurl).Result;
            var kanyeQuote = JObject.Parse(kanyeResponse).GetValue("quote").ToString();

            Console.WriteLine($"{kanyeQuote}");
            Console.WriteLine($"Kanye: '{kanyeQuote}'");
            Console.WriteLine($"-----------------");
        }
        
        public static void Ronquote()
        {
            var client = new HttpClient();
            var ronurl = "https://ron-swanson-quotes.herokuapp.com/";
            var ronResponse = client.GetStringAsync(ronurl).Result;
            var ronQuote = JArray.Parse(ronResponse).ToString().Replace('[', ' ').Replace(']', ' ');
            
            Console.WriteLine($"{ronQuote}");
            Console.WriteLine($"ron: '{ronQuote}'");
            Console.WriteLine($"------------------");
        }
        
    }
    
}