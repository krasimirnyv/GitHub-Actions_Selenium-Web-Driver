namespace TestProject1;

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

[TestFixture]
public class TestCalculator
{
    private IWebDriver _driver;
    private IWebElement _textBoxFirstNum;
    private IWebElement _textBoxSecondNum;
    private IWebElement _dropDownOperation;
    private IWebElement _calcBtn;
    private IWebElement _resetBtn;
    private IWebElement _divResult;
    private ChromeOptions _chromeOptions;
    
    [OneTimeSetUp]
    public void SetUp()
    {
        _chromeOptions = new ChromeOptions();
        _chromeOptions.AddArgument("--headless");
        _driver = new ChromeDriver(_chromeOptions);
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        _driver.Url = "https://calculatorhtml.onrender.com";

        _textBoxFirstNum = _driver.FindElement(By.Id("number1"));
        _dropDownOperation = _driver.FindElement(By.Id("operation"));
        _textBoxSecondNum = _driver.FindElement(By.Id("number2"));
        _calcBtn = _driver.FindElement(By.Id("calcButton"));
        _resetBtn = _driver.FindElement(By.Id("resetButton"));
        _divResult = _driver.FindElement(By.Id("result"));
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }

    private void PerformCalculation(string firstNumber, string operation, string secondNumber, string expectedResult)
    {
        // Click the [Reset] button
        _resetBtn.Click();

        // Send values to the corresponding fields if they are not empty
        if (!string.IsNullOrEmpty(firstNumber))
            _textBoxFirstNum.SendKeys(firstNumber);

        if (!string.IsNullOrEmpty(secondNumber))
            _textBoxSecondNum.SendKeys(secondNumber);

        if (!string.IsNullOrEmpty(operation))
            new SelectElement(_dropDownOperation).SelectByText(operation);

        // Click the [Calculate] button
        _calcBtn.Click();

        // Assert the expected and actual result text are equal
        Assert.That(_divResult.Text, Is.EqualTo(expectedResult));
    }

    [Test]
    [TestCase("5", "+ (sum)", "10", "Result: 15")]
    [TestCase("3.5", "- (subtract)", "1.2", "Result: 2.3")]
    [TestCase("2e2", "* (multiply)", "1.5", "Result: 300")]
    [TestCase("5", "/ (divide)", "0", "Result: Infinity")]
    [TestCase("invalid", "+ (sum)", "10", "Result: invalid input")]
    public void TestNumberCalculator(string firstNumber, string operation, string secondNumber, string expectedResult)
        => PerformCalculation(firstNumber, operation, secondNumber, expectedResult);
}