using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    internal class OrderProductStepDefinition
    {
        private MyTestContext? context;
        private RestRequest? request;
        private RestResponse? createOrderResponse;

        public OrderProductStepDefinition(MyTestContext context)
        {
            this.context = context;
        }

        [When("create and send request for create order")]
        public async Task CreateOrderRequest()
        {
            request = new RestRequest("/api/ecom/order/create-order", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("authorization", context!.Token!);

            var createOrderPayload = new
            {
                orders = new[]
                {
                    new
                    {
                        country = "India",
                        productOrderedId = context!._ProductId
                    }
                }
            };
            request.AddJsonBody(createOrderPayload);
            createOrderResponse = await context!.Client!.ExecuteAsync(request);

            // Response content
            string jsonResponse = createOrderResponse.Content!;
            JToken addProductContentResponse = JToken.Parse(jsonResponse);
            JObject? obj = addProductContentResponse! as JObject;

            // Product ID
            JArray? productIdFromResponse = obj!["productOrderId"] as JArray;
            Console.WriteLine($"product Id: {productIdFromResponse![0]}");

            // Product order ID
            JArray? productOrderId = obj!["orders"] as JArray;
            Console.WriteLine($"product order Id: {productOrderId![0].ToString()}");
            context!.OrderId = productOrderId![0].ToString();
        }

        [Then("Validate the create order response status code {int} and message {string}")]
        public void ValidateResponse(int code, string message)
        {
            Assert.That(createOrderResponse!.IsSuccessful, Is.True, $"Order product failed. Status: {createOrderResponse.StatusCode}, Body: {createOrderResponse.Content}");
            var addProductcontent = JObject.Parse(createOrderResponse.Content!);

            // Response content
            string jsonResponse = createOrderResponse.Content!;
            JToken addProductContentResponse = JToken.Parse(jsonResponse);
            JObject? obj = addProductContentResponse! as JObject;

            // print status code
            Console.WriteLine($"Add product Response status code: {(int)createOrderResponse.StatusCode}");

            // verify the success message
            string AddProductMessage = obj!["message"]!.ToString();
            Assert.That(AddProductMessage, Is.EqualTo(message));
            Console.WriteLine($"Add product request message: {obj!["message"]!.ToString()}");

             // Product ID
            JArray? productIdFromResponse = obj!["productOrderId"] as JArray;
            Console.WriteLine($"product Id: {productIdFromResponse![0]}");

            // Product order ID
            JArray? productOrderId = obj!["orders"] as JArray;
            Console.WriteLine($"product order Id: {productOrderId![0]}");
        }

    }
}
