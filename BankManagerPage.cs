

using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingProjectTests.Pages
{
    public class BankManagerPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public BankManagerPage(IWebDriver driver)
        {
            this.driver = driver;

            wait = new WebDriverWait(
                driver,
                System.TimeSpan.FromSeconds(10));
        }

        private By BankManagerLoginButton =>
            By.XPath("//button[contains(., 'Bank Manager Login')]");

        private By CustomersButton =>
            By.XPath("//button[contains(., 'Customers')]");

        private By LastNameHeader =>
            By.XPath("//a[contains(., 'Last Name')]");

        private By CustomerLastNames =>
            By.XPath("//table//tbody/tr/td[2]");

        public void Open()
        {
            driver.Navigate().GoToUrl(
                "https://www.globalsqa.com/angularJs-protractor/BankingProject");
        }

        public void LoginAsBankManager()
        {
            wait.Until(d =>
                d.FindElement(BankManagerLoginButton).Displayed);

            driver.FindElement(BankManagerLoginButton).Click();
        }

        public void OpenCustomers()
        {
            wait.Until(d =>
                d.FindElement(CustomersButton).Displayed);

            driver.FindElement(CustomersButton).Click();

            wait.Until(d =>
                d.FindElements(CustomerLastNames).Count > 0);
        }

        public void SortByLastName()
        {
            wait.Until(d =>
                d.FindElement(LastNameHeader).Displayed);

            // Два натискання для отримання сортування за зростанням
            driver.FindElement(LastNameHeader).Click();
            driver.FindElement(LastNameHeader).Click();
        }

        public List<string> GetLastNames()
        {
            wait.Until(d =>
                d.FindElements(CustomerLastNames).Count > 0);

            return driver.FindElements(CustomerLastNames)
                .Select(element => element.Text.Trim())
                .Where(name => name.Length > 0)
                .ToList();
        }
    }
}
