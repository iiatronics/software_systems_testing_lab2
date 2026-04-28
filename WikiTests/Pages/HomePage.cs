using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Collections.Generic;
using System.Linq;

namespace WikiAutomation.Pages
{
    public class WikiHomePage : BasePage
    {
        // Locators
        private By SearchInput => By.XPath("//input[@id='searchInput']");
        private By SearchButton => By.XPath("//button[contains(@class, 'cdx-search-input__end-button')]");

        private By CreateAccountLink => By.XPath("//li[@id='pt-createaccount-2']/a");
        private By LoginLink => By.XPath("//li[@id='pt-login-2']/a");

        
        private By SearchSuggestions => By.CssSelector(".cdx-menu-item, .cdx-search-result-title");

        public WikiHomePage(IWebDriver driver) : base(driver) { }

        
        public void EnterSearchText(string text)
        {
            IWebElement searchInput = Driver.FindElement(SearchInput);
            searchInput.Click();
            searchInput.SendKeys(text);
        }

        public void ClickSearch()
        {
            Driver.FindElement(SearchButton).Click();
        }

        public void ClickCreateAccount()
        {
            Driver.FindElement(CreateAccountLink).Click();
        }

        public void ClickLogin()
        {
            Driver.FindElement(LoginLink).Click();
        }

        
        public List<string> GetSearchSuggestions()
        {
            Wait.Until(d => d.FindElements(SearchSuggestions).Count > 0);
            
            System.Threading.Thread.Sleep(500);
            
            var elements = Driver.FindElements(SearchSuggestions);
            return elements.Select(e => e.Text.ToLower()).ToList();
        }
    }
}