using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Revisión_Precios_APITest;
using System;
using System.IO;
using System.Threading;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;

namespace SeleniumExtentReportTest
{
    [TestFixture]
    public class SeleniumExtentReport
    {
        public IWebDriver driver;
        protected ExtentReports _extent;
        public ExtentTest _test;
        public WebDriverWait wait;

        public string pathFile;
        public string nombreVehiculo;
        public string userEnviorement;
        public string enviorement;
        public string[] arrNameImage;
        public string[,] arrVehiculos;
        public string carPrice2;
        public string errorMessage;
        public string nameDealer;
        public string urlDealer;
        public bool seoCheck;
        public bool fichaCheck;

        //Crear la dirección y el template del reporte en HTML
        [OneTimeSetUp]
        public void BeforeClass()
        {
            try
            {
                //Crear directorio del reporte y agregar datos

                _extent = new ExtentReports();
                var dir = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin\\Debug", "");
                DirectoryInfo di = Directory.CreateDirectory(dir + "\\Test_Execution_Reports");
                DateTime fechaHoraActual = DateTime.Now;

                var fechaArchivo = fechaHoraActual.ToString("yyyyMMdd_HHmmss");
                var htmlReporter = new ExtentHtmlReporter(dir + "\\Test_Execution_Reports" + "\\Automation_Report_" + fechaArchivo + ".html");

                _extent.AttachReporter(htmlReporter);
            }
            catch (Exception e)
            {
                throw (e);
            }
        }

        //Obtener el nombre de la ejecución actual

        [SetUp]
        public void BeforeTest()
        {
            try
            {
                _test = _extent.CreateTest(TestContext.CurrentContext.Test.Name);
                /* var dir = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin\\Debug", "");
                   pathFile = dir + "Dealers.xlsx";

                   using (FileStream fileStream = new FileStream(pathFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                   {
                       using (StreamReader streamReader = new StreamReader(fileStream))
                       {
                           var slDocument = new SLDocument(fileStream);

                           int iRow = 2;
                           int iColumn = 1;
                           arrVehiculos = new string[iRow - 1, 35];

                           while (!string.IsNullOrEmpty(slDocument.GetCellValueAsString(iRow, 1)))
                           {
                               string[,] newArray = new string[iRow - 1, 35];
                               Array.Copy(arrVehiculos, newArray, arrVehiculos.Length);
                               arrVehiculos = newArray;
                               iColumn = 1;
                               while (!string.IsNullOrEmpty(slDocument.GetCellValueAsString(iRow, iColumn)))
                               {
                                   nombreVehiculo = slDocument.GetCellValueAsString(iRow, iColumn);
                                   arrVehiculos[iRow - 2, iColumn - 1] = nombreVehiculo;
                                   iColumn++;
                               }
                               iRow++;
                               iColumn = 1;
                           }
                       }
                   }*/

                seoCheck = false;
                fichaCheck = true;

                string chromeProfilePath = @"C:\Users\manuelvelasco\source\repos\Perfil-1";
                var chromeOptions = new ChromeOptions();
                chromeOptions.AddArgument($"user-data-dir={chromeProfilePath}");

                chromeOptions.AddArguments("--no-sandbox");
                chromeOptions.AddArguments("--disable-extensions");
                chromeOptions.AddArguments("--disable-infobars");
                chromeOptions.AddArguments("--remote-debugging-port=9222");

                new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);
                driver = new ChromeDriver(chromeOptions);
            }
            catch (Exception e)
            {
                throw (e);
            }
        }

        [Test]
        public void AbMazdaMXSite()
        {
            try
            {
                DealerSession dealerSession = new DealerSession(driver);
                String s = string.Empty;
                dealerSession.reviewWebSite();
            }
            catch (TypeInitializationException err)
            {
                throw err.InnerException ?? new Exception("Error: ", err);
            }
        }

        //Finalmente ejecutar y registrar los detalles en el reporte

        [TearDown]
        //Agregar Codigo para el TearDown
        public void AfterTest()
        {
            try
            {
                var status = TestContext.CurrentContext.Result.Outcome.Status;
                var stacktrace = "" + TestContext.CurrentContext.Result.StackTrace + "";
                var errorMessage = TestContext.CurrentContext.Result.Message;

                Status logstatus;
                switch (status)
                {
                    case NUnit.Framework.Interfaces.TestStatus.Failed:
                        logstatus = Status.Fail;
                        string screenShotPath = Capture(driver, TestContext.CurrentContext.Test.Name);
                        _test.Log(logstatus, "Estatus de la Prueba: " + logstatus + " – " + errorMessage);
                        _test.Log(logstatus, "Print del Error: " + _test.AddScreenCaptureFromPath(screenShotPath));
                        break;
                    case NUnit.Framework.Interfaces.TestStatus.Skipped:
                        logstatus = Status.Skip;
                        _test.Log(logstatus, "Estatus de la Prueba: " + logstatus);
                        break;
                    default:
                        logstatus = Status.Pass;
                        screenShotPath = Capture(driver, TestContext.CurrentContext.Test.Name);
                        _test.Log(logstatus, "Estatus de la Prueba: " + logstatus);
                        _test.Log(logstatus, "Print" + _test.AddScreenCaptureFromPath(screenShotPath));
                        break;
                }
                driver.Quit();
            }
            catch (Exception e)
            {
                throw (e);
            }
        }

        //Se crea y almacena el reporte en la ruta establecida
        [OneTimeTearDown]
        public void AfterClass()
        {
            try
            {
                _extent.Flush();
            }
            catch (Exception e)
            {
                throw (e);
            }
            //driver.Quit();
        }

        //Capturar Pantallas para agregar al reporte.
        public string Capture(IWebDriver driver, string screenShotName)
        {
            string localpath = "";
            try
            {
                DateTime fechaTakeScreen = DateTime.Now;
                var fechaArchivo = fechaTakeScreen.ToString("yyyyMMdd_HHmmss");

                Thread.Sleep(4000);
                ITakesScreenshot ts = (ITakesScreenshot)driver;
                Screenshot screenshot = ts.GetScreenshot();
                string pth = System.Reflection.Assembly.GetCallingAssembly().CodeBase;
                var dir = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin\\Debug", "");
                DirectoryInfo di = Directory.CreateDirectory(dir + "\\Defect_Screenshots\\");
                string finalpth = pth.Substring(0, pth.LastIndexOf("bin")) + "\\Defect_Screenshots\\" + screenShotName + "_" + fechaTakeScreen.ToString("yyyyMMdd_HHmmss") + ".png";
                localpath = new Uri(finalpth).LocalPath;
                screenshot.SaveAsFile(localpath);
            }
            catch (Exception e)
            {
                throw (e);
            }
            return localpath;
        }
    }
}
