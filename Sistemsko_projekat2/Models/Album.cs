using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemsko_projekat2.Models
{
    public class Album
    {
        [JsonProperty("name")]
        public string Title { get; set; }


        [JsonProperty("artists")]
        public List<Artist> Artists { get; set; } = new List<Artist>();


        [JsonProperty("release_date")]
        public string ReleaseDate { get; set; }
    }
}
