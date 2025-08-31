using Newtonsoft.Json.Linq;
using Reqnroll;
using RestSharp;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    internal class DeleteCartProduct
    {
        private RestRequest? request;
        private RestResponse? response;
        private MyTestContext context;

        public DeleteCartProduct(MyTestContext context)
        {
            this.context = context;
        }

        [When("create a request for the delete cart product")]
        public void CreateRequestForDeleteProduct()
        {
            request = new RestRequest($"/api/ecom/user/remove-from-cart/{context.UserId}/{context._ProductId}", Method.Delete);
            request.AddHeader("Authorization", context!.Token!);
        }

        [When("send request to the delete cart product")]
        public async Task SendRequestToDeleteCartProduct()
        {
            response = await context!.Client!.ExecuteAsync(request!);
        }

        [Then("Validate delete cart product response status code {int} and message {string}")]
        public void validateResponse(int code, string message)
        {
            string responseBody = response!.Content!;
            Console.WriteLine("=====>" + responseBody);
            JObject obj = JObject.Parse(responseBody);
            string deleteMessage = obj!["message"]!.ToString();

            Console.WriteLine($"Response code: {(int)response.StatusCode}");
            Console.WriteLine($"Delete message response: {deleteMessage}");
        }

    }
}
