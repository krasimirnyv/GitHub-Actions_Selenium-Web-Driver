namespace TestProject3;

using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Collections.ObjectModel;

[TestFixture]
public class WorkingWithDropDown
{
    IWebDriver _driver;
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
    public void TestSelectFromDropDown()
    {
        // Launch Chrome browser with the given URL
        _driver.Url = "http://practice.bpbonline.com/";

        //Create a text file to save manufacturer information
        string path = Directory.GetCurrentDirectory() + "/manufacturer.txt";

        // If the file exists in the location, delete it
        if (File.Exists(path))
            File.Delete(path);

        //Locate the dropdown element by its name attribute
        SelectElement manufactureDropdown = new SelectElement(_driver.FindElement(By.Name("manufacturers_id")));

        // Fetch all the options from drop down
        IList<IWebElement> allManufacturers = manufactureDropdown.Options;

        // Create a string list to fill in all manufacturers
        List<string> manufactureNames = new List<string>();

        // Fetch all manufacturer names in a List
        foreach (IWebElement manufactureName in allManufacturers)
        {
            manufactureNames.Add(manufactureName.Text);
        }

        // Remove the "Please Select" option from the list
        manufactureNames.RemoveAt(0);

        // Iterate through the manufacturers to fetch the product information related to it

        foreach (string manufactureName in manufactureNames)
        {
            manufactureDropdown.SelectByText(manufactureName);
            manufactureDropdown =
                new SelectElement(_driver.FindElement(By.XPath("//select[@name='manufacturers_id']")));

            if (_driver.PageSource.Contains("There are no products available in this category."))
                File.AppendAllText(path, $"The manufacturer {manufactureName} has no products\n");
            else
            {
                // Create the table element
                IWebElement productTable = _driver.FindElement(By.ClassName("productListingData"));

                // Fetch all table rows
                File.AppendAllText(path, $"\n\nThe manufacturer {manufactureName} products are listed--\n");
                ReadOnlyCollection<IWebElement> rows = productTable.FindElements(By.XPath("//tbody/tr"));

                // Print the product information in the file
                foreach (IWebElement row in rows)
                    File.AppendAllText(path, row.Text + "\n");
            }
        }
    }
}