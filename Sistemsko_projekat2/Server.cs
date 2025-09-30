using Sistemsko_projekat2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Sistemsko_projekat2.Models;
using System.Collections;
using System.Runtime.Remoting;
using System.Xml;
using Newtonsoft.Json;

namespace Sistemsko_projekat2
{
    public class Server
    {
        private readonly HttpListener _listener = new HttpListener();
        private readonly CacheServices cache;
        private readonly SpotifyClient fetcher;
        private bool isRunning = false;

        public Server(CacheServices c, string prefix, SpotifyClient f)
        {
            _listener.Prefixes.Add(prefix);
            cache = c;
            fetcher = f;
        }
        public async Task Start()
        {
            if (isRunning) return;
            try
            {
                _listener.Start();
                isRunning = true;
               await Logger.InfoAsync($"Server started at {_listener.Prefixes}");

                // startujemo asinhrono osluskivanje
                _ = ListenAsync();
            }
            catch (Exception ex)
            {
               await Logger.ErrorAsync($"Failed to start server: {ex.Message}");
                throw;
            }
        }
        public async Task Stop()
        {
            if (!isRunning) 
                return;
            isRunning = false;
            try
            {
                _listener.Stop();
                _listener.Close();
               await Logger.InfoAsync("Server stopped.");
            }
            catch (Exception ex)
            {
                await Logger.ErrorAsync($"Error stopping server: {ex.Message}");
            }
        }
        private async Task ListenAsync()
        {
            while (isRunning)
            {
                try
                {
                    var context = await _listener.GetContextAsync(); // asinhrono čekanje na novi zahtev - ne blokiramo 
                    _ = Task.Run(() => RequestHandlerAsync(context));
                }
                catch (ObjectDisposedException)
                {
                   
                   await Logger.InfoAsync("Listener has been disposed. Server is shutting down.");
                    break;
                }
                catch (HttpListenerException ex)
                {
                    await Logger.InfoAsync($"Listener stopped. {ex.Message}");
                    break;
                }
                catch (Exception ex)
                {
                    await Logger.ErrorAsync($"Error accepting request: {ex.Message}");
                }
            }
        }
         
         private async Task RequestHandlerAsync(HttpListenerContext context)
         {
            var request = context.Request;

            try
            {
                if (request.HttpMethod != "GET")
                {
                    await SendNotAllowedAsync(context, "Only GET method is supported");
                    return;
                }

                string query = request.QueryString["query"];
                string type = request.QueryString["type"];
               

                if (string.IsNullOrEmpty(query) || string.IsNullOrEmpty(type))
                {
                    await SendBadRequestAsync(context, "Missing query parameter 'query' or 'type'");
                    return;
                }

                if (type == "track")
                {
                    var tracks =  await cache.GetTrackAsync(query);
                    if (tracks == null)
                    {
                        try
                        {
                            tracks = await fetcher.FetchTracksAsync(query); // async Spotify poziv
                            cache.AddTrack(query, tracks);
                            Logger.InfoAsync("Query=" + query + "  Type=" + type);           // logovanje odgovora
                        }
                        catch (Exception ex)
                        {
                            await  Logger.ErrorAsync("Track fetch error: " + ex.Message);
                            await SendErrorAsync(context, "Internal server error while fetching tracks");
                            Console.WriteLine(ex.Message);
                            return;
                        }
                    }
                    string resultJson = JsonConvert.SerializeObject(tracks, Newtonsoft.Json.Formatting.Indented);
                    await SendOkAsync(context, resultJson);
                    return;
                }

                if (type == "album")
                {
                    var albums = await cache.GetAlbumAsync(query);
                    if (albums == null)
                    {
                        try
                        {
                            albums = await fetcher.FetchAlbumsAsync(query); // async Spotify poziv
                            cache.AddAlbums(query, albums);
                            Logger.InfoAsync("Query=" + query + "  Type=" + type);           // logovanje odgovora
                        }
                        catch (Exception ex)
                        {
                            await  Logger.ErrorAsync("Album fetch error: " + ex.Message);
                            await SendErrorAsync(context, "Internal server error while fetching albums");
                            Console.WriteLine(ex.Message);
                            return;
                        }
                    }
                    string resultJson = JsonConvert.SerializeObject(albums, Newtonsoft.Json.Formatting.Indented);
                    await SendOkAsync(context, resultJson);
                    return;
                }
                await SendBadRequestAsync(context, "Invalid type parametar");
            }

            catch (Exception ex)
            {
                await Logger.ErrorAsync($"Error {ex.Message}");
                await SendErrorAsync(context, "Internal server error");
            }
         }

        private async Task SendOkAsync(HttpListenerContext ctx, string message)
        {
            var buffer = Encoding.UTF8.GetBytes(message);
            ctx.Response.StatusCode = (int)HttpStatusCode.OK;
            ctx.Response.ContentType = "application/json; charset=utf-8";
            await ctx.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            ctx.Response.Close();
        }
        private async Task SendBadRequestAsync(HttpListenerContext context, string message)
        {
            var buffer = Encoding.UTF8.GetBytes("{\"error\":\"" + message + "\"}");
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.Close();
        }
        private async Task SendErrorAsync(HttpListenerContext context, string message)
        {
            try
            {
                var buffer = Encoding.UTF8.GetBytes("{\"error\":\"" + message + "\"}");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                context.Response.Close();
            }
            catch
            {
                // ako je klijent već zatvorio konekciju
            }
        }

        private async Task SendNotAllowedAsync(HttpListenerContext context, string message)
        {
            var buffer = Encoding.UTF8.GetBytes("{\"error\":\"" + message + "\"}");
            context.Response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.Close();
        }


    }
}
