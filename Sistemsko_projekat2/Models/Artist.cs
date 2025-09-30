using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemsko_projekat2.Models
{
    public class Artist
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
