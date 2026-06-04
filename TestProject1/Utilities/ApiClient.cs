using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;



namespace TestProject1.Utilities
{
    public class ApiClient
    {
        private readonly RestClient client;

        public ApiClient()
        {
            client = new RestClient(Config.BaseUrl);
        }

        public RestResponse ExecuteRequest(RestRequest request)
        {
            return client.Execute(request);
        }
    }
}
