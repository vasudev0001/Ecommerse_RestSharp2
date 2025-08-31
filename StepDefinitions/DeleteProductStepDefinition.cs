using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    internal class DeleteProductStepDefinition
    {
        private MyTestContext? context;
        private RestRequest? deleteRequiest;
        private RestResponse? deleteOrderResponse;

        public DeleteProductStepDefinition(MyTestContext context)
        {
            this.context = context;
        }

        [When("create request for the delete product")]
        public void createRequest()
        {
            deleteRequiest = new RestRequest($"api/ecom/product/delete-product/{context!._ProductId}", Method.Delete);
            deleteRequiest.AddHeader("Authorization", context!.Token!);
        }

        [When("send request to delete order")]
        public async Task SendDeleteProductRequest()
        {
            deleteOrderResponse = await context!.Client!.ExecuteAsync(deleteRequiest!);
            Console.WriteLine(deleteOrderResponse.Content);
        }

        [Then("Validate the delete response status code {int} and message {string}")]
        public void ValidateDeleteProductResponse(int statusCode, string message)
        {
            JObject obj = JObject.Parse(deleteOrderResponse!.Content!);

            string deleteProductMessage = obj["message"]!.ToString();
            Console.WriteLine("Delete product response message: "+deleteProductMessage);
            Assert.That(deleteOrderResponse!.IsSuccessful, Is.True, $"Status: {deleteOrderResponse.StatusCode}, Body: {deleteOrderResponse.Content}");
            Console.WriteLine($"Delete product response code: {(int)deleteOrderResponse.StatusCode}");
        }

    }
}
