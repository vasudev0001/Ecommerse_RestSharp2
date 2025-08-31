using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using NUnit.Framework;

namespace EcommerseAPIBDD.ReportManager
{
    internal class ReportGenerator
    {
        public static ExtentReports? reports;
        public ExtentTest? test;

        private ReportGenerator()
        {
        }

        private static ReportGenerator obj = new ReportGenerator();

        public static ReportGenerator GetInstance()
        {
            return obj;
        }


        public static ExtentReports ExtentReporterGenerator()
        {
            if (reports == null)
            {
                string projectPath = Environment.CurrentDirectory;
                DirectoryInfo s = Directory.GetParent(projectPath)!;
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string filePath = s.Parent!.Parent!.FullName + $"\\Reports\\extent_{timestamp}.html";
                Console.WriteLine(filePath);

                var htmlReporter = new ExtentSparkReporter(filePath);
                htmlReporter.Config.Theme = Theme.Dark;
                htmlReporter.Config.DocumentTitle = "Automation Report";
                htmlReporter.Config.ReportName = "Functional Test Report";

                reports = new ExtentReports();
                reports.AttachReporter(htmlReporter);
            }

            return reports;
        }

        public void CreateTest()
        {
            test = reports!.CreateTest("Test method started: " + TestContext.CurrentContext.Test.Name);
        }

        public ExtentTest GetExtentTestInstance()
        {
            return test!;
        }

    }
}
