using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using Sistemsko_projekat2.Models;

namespace Sistemsko_projekat2.Services
{
 
    public class CacheServices
    {
        private readonly ConcurrentDictionary<string, CacheEntry> cache = new ConcurrentDictionary<string, CacheEntry>();
        private readonly TimeSpan _ttl;

        public CacheServices(TimeSpan ttl)
        {
            _ttl = ttl;
        }

        private string MakeKey(string query, string type)
        {
            return string.Concat(query, "_", type).ToLower();
        }
        public async Task<List<Track>> GetTrackAsync(string query)
        {
            var key = MakeKey(query, "track");

            CacheEntry entry;
            if (cache.TryGetValue(key, out entry))
            {
                if (!entry.IsExpired)
                {
                    await Logger.InfoAsync("Pribavljamo iz cacha: " + query + " track"); // iz log-a
                    return (List<Track>)entry.Data;
                }
                else
                {
                    cache.TryRemove(key, out _);//
                }
            }
            return null; 
        }

        public void AddTrack(string query, List<Track> tracks)
        {
            var key = MakeKey(query, "track");
            cache[key] = new CacheEntry(tracks, _ttl);
        }

        public async Task<List<Album>> GetAlbumAsync(string query)
        {
            var key = MakeKey(query, "album");

            CacheEntry entry;
            if (cache.TryGetValue(key, out entry))
            {
                if (!entry.IsExpired)
                {
                    await Logger.InfoAsync("Pribavljamo iz cacha: " + query + " album");  // iz log-a
                    return (List<Album>)entry.Data;
                }
                else
                {
                    cache.TryRemove(key, out _);//
                }
            }
            return null;
        }

        public void AddAlbums(string query, List<Album> albums)
        {
            var key = MakeKey(query, "album");
            cache[key] = new CacheEntry(albums, _ttl);
        }
    }


}
