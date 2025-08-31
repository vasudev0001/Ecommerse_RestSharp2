using EcommerseAPIBDD.Hooks;
using EcommerseAPIBDD.ReportManager;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    internal class LoginStepDefinition
    {
        RestClient? restClient;
        RestRequest? request;
        RestResponse? response;

        [Given("I set the login API base URL to {string}")]
        public void GivenISetTheLoginAPIBaseURLTo(string baseUrl)
        {
             restClient = new RestClient(baseUrl);
             ReportGenerator.GetInstance().GetExtentTestInstance().Info("Rest client object is created for base URL.");
        }

        [Given("I prepare the login request with endpoint {string}")]
        public void PrepareTheReques(string end)
        {
            request = new RestRequest(end,Method.Post);
            ReportGenerator.GetInstance().GetExtentTestInstance().Info($"Rest is created for the end point: {end}");
            request.AddHeader("Content-Type", "application/json");
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("Set header to the Json");
        }

        [Given("I use login credentials with userName {string} and password {string}")]
        public void SendLoginCredentialsToRequest(string userName, string password)
        {
            var payload = new
            {
                userEmail = userName,
                userPassword = password
            };

            request!.AddJsonBody(payload);
            string json = JsonConvert.SerializeObject(payload, Formatting.Indented);
            ReportGenerator.GetInstance().GetExtentTestInstance().Info($"payload sent to the request: {json}");
        }

        [When("I send the POST request to the application login")]
        public async Task WhenISendThePOSTRequestTo()
        {
            response = await restClient!.ExecuteAsync(request!);
            int statusCode = (int)response.StatusCode;

            ReportGenerator.GetInstance().GetExtentTestInstance().Info("Response Status: " + response.StatusCode + " : " + statusCode);
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("Response Body: " + response.Content);
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int p0)
        {
            // Assert.That(response!.IsSuccessful, Is.True, "Login API failed");
            Assert.That((int)response!.StatusCode, Is.EqualTo(p0), $"Login API failed. Status: {response.StatusCode}, Body: {response.Content}");
            var content = JObject.Parse(response.Content!);
            // get the token from the response.
            string token = content["token"]?.ToString()!;
            // get the Id from the response
            string id = content["userId"]?.ToString()!;

            ReportGenerator.GetInstance().GetExtentTestInstance().Info($"Token:  {token}");
            ReportGenerator.GetInstance().GetExtentTestInstance().Info($"user id: {id}");
        }

    }
}
