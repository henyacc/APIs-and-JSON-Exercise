using System;
using Newtonsoft.Json.Linq;
using System.Net.Http;

namespace KanyeAndRon
{
    public class Program
    {
        static void Main(string[] args)
        {
            QuoteGenerator.KanyeQuote();
            QuoteGenerator.Ronquote();
        }
    }

}