

using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using BankingProjectTests.Pages;

namespace BankingProjectTests.StepDefinitions
{
    [Binding]
    public class SortLastNameSteps
    {
        private IWebDriver driver;
        private BankManagerPage page;

        [BeforeScenario]
        public void BeforeScenario()
        {
            var options = new ChromeOptions();

            // Постійний профіль Chrome для повторних запусків
            options.AddArgument(
                "--user-data-dir=C:\\SeleniumChromeProfile");

            driver = new ChromeDriver(options);

            driver.Manage().Window.Maximize();

            page = new BankManagerPage(driver);
        }

        [Given("відкрито сторінку банківської системи")]
        public void GivenOpenedBankingPage()
        {
            page.Open();
        }

        [When("менеджер входить у Bank Manager Login")]
        public void WhenManagerLogsIn()
        {
            page.LoginAsBankManager();
        }

        [When("відкриває вкладку Customers")]
        public void WhenOpensCustomers()
        {
            page.OpenCustomers();
        }

        [When("сортує клієнтів за Last Name")]
        public void WhenSortsByLastName()
        {
            page.SortByLastName();
        }

        [Then("прізвища клієнтів відображаються за алфавітом")]
        public void ThenLastNamesAreSorted()
        {
            var names = page.GetLastNames();

            var expected = names
                .OrderBy(
                    name => name,
                    StringComparer.OrdinalIgnoreCase)
                .ToList();

            Assert.That(
                names,
                Is.EqualTo(expected),
                "Прізвища клієнтів мають бути відсортовані за алфавітом.");
        }
    }
}
