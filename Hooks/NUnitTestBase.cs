using EcommerseAPIBDD.ReportManager;
using NUnit.Framework;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerseAPIBDD.Hooks
{
    internal class NUnitTestBase
    {
        [OneTimeSetUp]
        public static void BeforeTestRun()
        {
            ReportGenerator.ExtentReporterGenerator();
        }

        [OneTimeTearDown]
        public static void AfterTestRun()
        {
            ReportGenerator.reports!.Flush();
        }

        [SetUp]
        public void BeforeScenario()
        {
            ReportGenerator.GetInstance().CreateTest();
        }
    }
}
