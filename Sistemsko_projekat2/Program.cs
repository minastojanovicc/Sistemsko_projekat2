using Sistemsko_projekat2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemsko_projekat2
{

    public class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                await Logger.InfoAsync("Starting Spotify Web Server..");

                var cache = new CacheServices(TimeSpan.FromMinutes(10));

               
                var fetcher = new SpotifyClient();

                var server = new Server(cache, "http://localhost:8080/", fetcher);
                await server.Start();

                await Logger.InfoAsync("Server is running");
               
               
                Console.WriteLine("Press ENTER to stop");
                Console.ReadLine();

                await server.Stop();
             
                await Logger.InfoAsync("Server stopped");
            }
            catch (Exception ex)
            {
                await Logger.ErrorAsync($"Fatal error: {ex.Message}");
            }
        }

    }
    
}
