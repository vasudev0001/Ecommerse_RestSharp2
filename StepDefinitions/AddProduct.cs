using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    public class AddProduct
    {
        private RestRequest? addProductRequest;
        private RestResponse? addProductResponse;
        string? id;
        private MyTestContext context;

        public AddProduct(MyTestContext context)
        {
            this.context = context;
        }

        [Given("Login to the application")]
        public async Task LoginToApplication()
        {
            context!.Client = new RestClient("https://rahulshettyacademy.com");
            var loginRequest = new RestRequest("/api/ecom/auth/login", Method.Post);
            loginRequest.AddHeader("Content-Type", "application/json");
            var payload = new
            {
                userEmail = "vasuK12@gmail.com",
                userPassword = "vsK12345678@"
            };

            loginRequest.AddJsonBody(payload);

            var response = await context!.Client.ExecuteAsync(loginRequest);

            Console.WriteLine("Response Status: " + response.StatusCode);
            Console.WriteLine("Response Body: " + response.Content);

            Assert.That(response.IsSuccessful, Is.True, "Login API failed");

            var content = JObject.Parse(response.Content!);
            // get the token from the response.
            context.Token = content["token"]?.ToString()!;
            // get the Id from the response
            id = content["userId"]?.ToString()!;
            context.UserId = id!;
            Console.WriteLine($"Token:  {context.Token!}");
            Console.WriteLine($"user id: {id}");
        }

        [Given("create a request to add a product")]
        public void CreateRequesToAddProduct()
        {
            addProductRequest = new RestRequest("api/ecom/product/add-product", Method.Post);
            addProductRequest.AddHeader("authorization", context.Token!);
        }

        [Given("add product details with form data")]
        public void AddProductDetails()
        {

            // Path to your JSON file
            string filePath = @"C:\Users\LENOVO\source\repos\EcommerseAPIBDD\EcommerseAPIBDD\TestData\productDetails.json";

            // Read and parse JSON file
            string jsonContent = File.ReadAllText(filePath);
            JObject data = JObject.Parse(jsonContent);

            // Use the values
            addProductRequest!.AddParameter("productName", data["productName"]?.ToString());
            addProductRequest!.AddParameter("productAddedBy", id);
            addProductRequest!.AddParameter("productCategory", data["productCategory"]?.ToString());
            addProductRequest!.AddParameter("productSubCategory", data["productSubCategory"]?.ToString());
            addProductRequest!.AddParameter("productPrice", data["productPrice"]?.ToString());
            addProductRequest!.AddParameter("productDescription", data["productDescription"]?.ToString());
            addProductRequest!.AddParameter("productFor", data["productFor"]?.ToString());

            // Step 4: Add the image
            string imagePath = data["productImage"]!.ToString();
            if (File.Exists(imagePath))
            {
                addProductRequest!.AddFile("productImage", imagePath);
            }
            else
            {
                throw new FileNotFoundException("Image file not found at path: " + imagePath);
            }
        }

        [When("send reques to add a product")]
        public async Task SendRequestToAddProducts()
        {
            addProductResponse = await context!.Client!.ExecuteAsync(addProductRequest!);

            // Response content
            string jsonResponse = addProductResponse.Content!;
            JToken addProductContentResponse = JToken.Parse(jsonResponse);
            JObject? obj = addProductContentResponse! as JObject;

            // print product Id
            string productId = obj!["productId"]!.ToString();
            Console.WriteLine($"product Id (In add product):  {productId}");
            context!._ProductId = productId;
        }

        [Then("Check the response message {string} and status code {int}")]
        public void ValidateResponse(string message, int code)
        {
            Assert.That(addProductResponse!.IsSuccessful, Is.True, $"Status: {addProductResponse.StatusCode}, Body: {addProductResponse.Content}");
            var addProductcontent = JObject.Parse(addProductResponse.Content!);

            // Response content
            string jsonResponse = addProductResponse.Content!;
            JToken addProductContentResponse = JToken.Parse(jsonResponse);
            JObject? obj = addProductContentResponse! as JObject;

            // print status code
            Console.WriteLine($"Add product Response status code: {(int)addProductResponse.StatusCode}");

            // print product Id
            string productId = obj!["productId"]!.ToString();
            Console.WriteLine($"product Id:  {productId}");
            context!._ProductId = productId;

            // verify the success message
            string AddProductMessage = obj!["message"]!.ToString();
            Assert.That(AddProductMessage, Is.EqualTo(message));
            Console.WriteLine($"Add product request message: {obj!["message"]!.ToString()}");

            // response
            Console.WriteLine("Add product response: " + jsonResponse);
        }

    }
}
