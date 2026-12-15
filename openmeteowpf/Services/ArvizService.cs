using openmeteowpf.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace openmeteowpf.Services
{
    internal class ArvizService
    {
        private static readonly HttpClient client = new HttpClient();
        public static async Task<Vizhozam> GetVizhozam(string url)
        {
            return await client.GetFromJsonAsync<Vizhozam>(url);
        }
    }
}
