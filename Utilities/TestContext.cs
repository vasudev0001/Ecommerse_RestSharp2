using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerseAPIBDD.Utilities
{
    public class TestContext
    {
        public RestClient? Client { get; set; }
        public string? Token { get; set; }
        public string? UserId { get; set; }
        public string? _ProductId { get; set; }
        public string? OrderId { get; set; }

    }
}
