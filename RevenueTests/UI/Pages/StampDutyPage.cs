using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public class StampDutyPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;


    public StampDutyPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void NavigateToStampDutyPage()
    {
        _driver.Navigate().GoToUrl("https://www.service.nsw.gov.au/transaction/check-motor-vehicle-stamp-duty");
    }


    public void ClickCheckOnlineButton()
    {
        var checkOnlineButton = _driver.FindElement(By.CssSelector("a[aria-label='Check online. External website']"));
        checkOnlineButton.Click();
    }


    public void SelectUsedVehicleYes()
    {
        _wait.Until(d => d.FindElement(By.ClassName("nsw-form-radio__label"))).Click();
    }

    public void EnterVehicleAmount(string amount)
    {
        _wait.Until(d => d.FindElement(By.Id("purchasePrice"))).SendKeys(amount);
    }

    public void ClickCalculate()
    {
        _wait.Until(d => d.FindElement(By.CssSelector("button.btn.btn-primary"))).Click();
    }

    public string GetResultText()
    {
        var result = _wait.Until(d => d.FindElement(By.Id("//*[@id='modalPopup247735894Body']/table/tbody/tr/td[1]/h4")));
        return result.Text;
    }

    public void ClickClose()
    {
        _wait.Until(d => d.FindElement(By.CssSelector("button.btn.btn-default"))).Click();
    }
}