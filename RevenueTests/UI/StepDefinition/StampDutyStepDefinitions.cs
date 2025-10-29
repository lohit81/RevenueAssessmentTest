using FluentAssertions;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;

namespace RevenueTests.UI.StepDefinition
{
    [Binding]
    public class StampDutyStepDefinitions
    {
        private IWebDriver _driver;
        private StampDutyPage _page;

        #region AppHooks
        [BeforeScenario]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _page = new StampDutyPage(_driver);
        }

        [AfterScenario]
        public void TearDown()
        {
            _driver.Quit();
        }

        #endregion

        [Given("I am on the Service NSW stamp duty calculator page")]
        public void GivenIAmOnTheServiceNSWStampDutyCalculatorPage()
        {
            _page.NavigateToStampDutyPage();
        }

        [When("I click the (.*) button")]
        public void WhenIClickTheButton(string buttonLabel)
        {
            if (buttonLabel.Contains("Check online"))
            {
                _page.ClickCheckOnlineButton();
            }
            else
            {
                throw new NotImplementedException($"Button '{buttonLabel}' not handled.");
            }

        }

        [Then("I should be redirected to (.*)")]
        public void ThenIShouldBeRedirectedTo(string subsequentURL)
        {
            //Add explicit wait
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.Url.StartsWith(subsequentURL.Trim()));
            _driver.Url.Should().StartWith(subsequentURL.Trim());

        }

        [Then("I should see message (.*) on subsequent page")]
        public void ThenIShouldSeeMessageOnSubsequentPage(string strMessage)
        {
            Assert.IsTrue(_driver.PageSource.Contains(strMessage));
        }


        [When("I select Yes for Is the vehicle used")]
        public void WhenISelectForIsTheVehicleUsed()
        {
            try
            {
                _page.SelectUsedVehicleYes();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");

            }
        }

        [When("I enter (.*) as the vehicle amount")]
        public void WhenIEnterAsTheVehicleAmount(string amount)
        {
            _page.EnterVehicleAmount(amount);

        }

        [When("I click (.*) button on the stamp duty calculator page")]
        public void WhenIClickButton(string btnCalculate)
        {
            _page.ClickCalculate();

        }


        [Then("I can see (.*) label on the pop up window")]
        public void ThenICanSeeLabelOnThePopUpWindow(string strLabel)
        {
            Assert.IsTrue(_page.GetResultText().Contains(strLabel));
        }

        [StepDefinition("I hit Close button to close the window pop up")]
        public void ThenIHitButtonToCloseTheWindowPopUp()
        {
            _page.ClickClose();
        }

    }
}
