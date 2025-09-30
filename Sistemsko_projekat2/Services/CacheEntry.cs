using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemsko_projekat2.Services
{
    public class CacheEntry
    {
        public object Data { get; }
        public DateTime Isteklo { get; }

        public CacheEntry(object data, TimeSpan ttl)
        {
            Data = data;
            Isteklo = DateTime.Now.Add(ttl);
        }
        public bool IsExpired => DateTime.Now > Isteklo;
    }
}
