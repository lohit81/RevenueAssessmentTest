using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;

namespace RevenueTests.API.ApiExecution
{
    public class ApiRestClient
    {
        private readonly RestClient _client;

        public ApiRestClient()
        {
            _client = new RestClient();
        }

        public RestResponse ExecuteRequest(string Id)
        {
            var request = new RestRequest($"https://openlibrary.org/authors/{Id}.json", Method.Get);
            return _client.Execute(request);
        }
    }
}
