namespace TestProject2;

using System.Collections.ObjectModel;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;

[TestFixture]
public class WorkingWithWebTable
{
    private IWebDriver _driver;
    private ChromeOptions _chromeOptions;

    [SetUp]
    public void SetUp()
    {
        // Create object of ChromeDriver
        _chromeOptions = new ChromeOptions();
        _chromeOptions.AddArgument("--headless");
        _driver = new ChromeDriver(_chromeOptions);
        
        // Add implicit wait
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
    }

    [TearDown]
    public void TearDown()
    {
        // Quit the driver
        _driver.Quit();
        _driver.Dispose();
    }
    
    [Test]
    public void TestExtractProductInformation()
    {
        // Launch Chrome browser with the given URL
        _driver.Url = "http://practice.bpbonline.com/";

        // Identify the web table
        IWebElement productTable = _driver.FindElement(By.XPath("//*[@id='bodyContent']/div/div[2]/table"));

        // Find the number of rows
        ReadOnlyCollection<IWebElement> tableRows = productTable.FindElements(By.XPath("//tbody/tr"));

        // Path to save the CSV file
        string path = Directory.GetCurrentDirectory() + "/productinformation.csv";

        // If the file exists in the location, delete it
        if (File.Exists(path))
            File.Delete(path);

        // Traverse through table rows to find the table columns
        foreach (IWebElement trow in tableRows)
        {
            ReadOnlyCollection<IWebElement> tableCols = trow.FindElements(By.XPath("td"));
            foreach (IWebElement tableCol in tableCols)
            {
                // Extract product name and cost
                String data = tableCol.Text;
                String[] productinfo = data.Split('\n');
                String printProductinfo = productinfo[0].Trim() + "," + productinfo[1].Trim() + "\n";

                // Write product information extracted to the file
                File.AppendAllText(path, printProductinfo);
            }
        }

        // Verify the file was created and has content
        Assert.That(File.Exists(path), Is.True, "CSV file was not created");
        Assert.That(new FileInfo(path).Length, Is.GreaterThan(0), "CSV file is empty");
    }
}