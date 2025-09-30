using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemsko_projekat2.Models
{
    public class Track
    {
        [JsonProperty("name")]
        public string Title { get; set; }

        [JsonProperty("artists")]
        public List<Artist> Artists { get; set; } = new List<Artist>();

        [JsonProperty("album")]
        public Album Album { get; set; }

        [JsonProperty("duration_ms")]
        public int DurationMs { get; set; } // dužina u milisekundama

    }
}

