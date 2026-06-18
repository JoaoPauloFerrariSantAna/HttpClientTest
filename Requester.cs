using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace NChallenger
{
    class Requester : IRequest<Todo>
    {
        private const string api = "https://jsonplaceholder.typicode.com";

        // TODO: make it better
        private static readonly HttpClient requester = new HttpClient { BaseAddress = new Uri(api) };

        public async Task<string> Get(string route)
        {
            HttpResponseMessage response = await requester.GetAsync(route);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<List<Todo>> GetAsList(string route)
        {
            var response = await requester.GetFromJsonAsync<List<Todo>>(route);
            return response;
        }
    }
}
