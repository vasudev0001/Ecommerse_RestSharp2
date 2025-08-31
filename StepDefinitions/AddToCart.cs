using Newtonsoft.Json.Linq;
using Reqnroll;
using RestSharp;
using System.Net.Http.Json;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    internal class AddToCart
    {
        private RestRequest? request;
        private RestResponse? response;
        private MyTestContext? context;
        private JObject? payload;
        private static JObject? allData;

        public AddToCart(MyTestContext context)
        {
            this.context = context;
        }

        [When("create a request for product Add to cart button")]
        public void CreateRequestForAddToCartButton()
        {
            request = new RestRequest("/api/ecom/user/add-to-cart", Method.Post);
            request.AddHeader("Authorization", context!.Token!);
            request.AddHeader("Content-Type", "application/json");
        }

        [When("get the payload from the json data {string}")]
        public void LoadPayloadDataFromJson(string dataSetName)
        {
            if (allData == null)
            {
                string projectRoot = FindProjectRoot(AppContext.BaseDirectory);
                string filePath = Path.Combine(projectRoot, "TestData", "AddToCartData.json");
                string jsonContent = File.ReadAllText(filePath);
                allData = JObject.Parse(jsonContent);
            }

            if (!allData.ContainsKey(dataSetName))
            {
                throw new KeyNotFoundException($"Dataset '{dataSetName}' not found in AddToCartData.json");
            }

            payload = (JObject)allData[dataSetName]!;
            Console.WriteLine(payload.ToString());
        }

        [When("Add product details to add a Add to cart")]
        public async Task AddDetailsToRequist()
        {
            string jsonPayload = payload!.ToString(Newtonsoft.Json.Formatting.None);
            request!.AddStringBody(jsonPayload, DataFormat.Json);

            JObject product = (JObject)payload["product"]!;
            string productId = product["_id"]!.ToString();
            context!._ProductId = productId;
            response = await context!.Client!.ExecuteAsync(request!);
        }

        [Then("Validate the Add to cart response status code {int} and message {string}")]
        public void ValidateResponse(int code, string message)
        {
            int statucCode = (int)response!.StatusCode;
            Console.WriteLine($"Status code: {statucCode}");

            string responseData = response!.Content!;
            JObject obj = JObject.Parse(responseData);
            string responseMessage = obj!["message"]!.ToString();
            Console.WriteLine($"Response message: {responseMessage}");
        }

        string FindProjectRoot(string startDir)
        {
            var dir = new DirectoryInfo(startDir);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "EcommerseAPIBDD2.csproj")))
            {
                dir = dir.Parent;
            }
            if (dir == null)
                throw new Exception("Project root not found");
            return dir.FullName;
        }
    }
}
