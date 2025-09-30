using Newtonsoft.Json;
using Sistemsko_projekat2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Sistemsko_projekat2.Services
{
    public class SpotifyClient
    {
        public class SpotifyResponse<T>
        {
            public Container<T> albums { get; set; }
            public Container<T> tracks { get; set; }
        }

        public class Container<T>
        {
            public List<T> items { get; set; }
        }

        private readonly string _clientId = "1c4f26cce340430186cbda344cf58f8d";
        private readonly string _clientSecret = "503a769d50c1453580aaf3d1341e8862";
        private readonly HttpClient client;
        private string _accessToken = string.Empty;

        public SpotifyClient()
        {
           
            client = new HttpClient();
        }

        private async Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken))
                return _accessToken;

            var auth = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}")
            );

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", auth);

            var response = await client.PostAsync(
                "https://accounts.spotify.com/api/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                { "grant_type", "client_credentials" }
                })
            );

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                await Logger.ErrorAsync($"Token fetch failed ({response.StatusCode}): {responseBody}");
                throw new Exception($"Spotify token fetch failed: {responseBody}");
            }

            dynamic obj = JsonConvert.DeserializeObject(responseBody);
            _accessToken = obj.access_token;
            return _accessToken;

        }

        public async Task<List<Album>> FetchAlbumsAsync(string query)
        {
            var token = await GetAccessTokenAsync();
            var url = $"https://api.spotify.com/v1/search?q={Uri.EscapeDataString(query)}&type=album&limit=5";

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await client.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    
                    await Logger.ErrorAsync($"Album fetch failed ({response.StatusCode}): {responseBody}");
                    throw new Exception("Spotify album fetch failed");
                }

                
                var root = JsonConvert.DeserializeObject<SpotifyResponse<Album>>(responseBody);

                return root.albums.items;
            }
        }


        public async Task<List<Track>> FetchTracksAsync(string query)
        {
            var token = await GetAccessTokenAsync();
            var url = $"https://api.spotify.com/v1/search?q={Uri.EscapeDataString(query)}&type=track&limit=5";

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await client.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                   
                    await Logger.ErrorAsync($"Track fetch failed ({response.StatusCode}): {responseBody}");
                    throw new Exception($"Spotify API error {response.StatusCode}: {responseBody}");
                }

                
                var root = JsonConvert.DeserializeObject<SpotifyResponse<Track>>(responseBody);

                return root.tracks.items;
            }

        }

    }
}
