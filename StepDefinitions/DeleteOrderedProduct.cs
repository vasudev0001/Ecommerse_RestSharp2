using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    internal class DeleteOrderedProduct
    {
        private RestRequest? request;
        private RestResponse? response;

        private MyTestContext context;

        public DeleteOrderedProduct(MyTestContext context)
        {
            this.context = context;
        }

        [When("Create a request for the delete order")]
        public void CreateOrderDeleteRequest()
        {
            request = new RestRequest($"/api/ecom/order/delete-order/{context!.OrderId}", Method.Delete);
            request.AddHeader("Authorization", context!.Token!);
        }

        [When("Send request to delete ordered product")]
        public async Task SendOrderDeleteRequest()
        {
            response = await context!.Client!.ExecuteAsync(request!);
        }

        [Then("Validate the delete order responce message {string} and {int}")]
        public void ValidateDeleteOrderResponse(string message, int code)
        {
            int statusCode = (int)response!.StatusCode;
            Assert.That(statusCode, Is.EqualTo(code),$"Actual status code: {statusCode}, Expected status Code: {code}");
            Console.WriteLine($"Actual status code: {statusCode}");

            string data = response.Content!;
            JObject obj = JObject.Parse(data);
            string responseMessage = obj["message"]!.ToString();
            Console.WriteLine($"Response Message: {responseMessage}");
            Assert.That(responseMessage, Is.EqualTo(message));
        }
    }
}
