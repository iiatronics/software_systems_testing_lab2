using NUnit.Framework;
using OpenQA.Selenium;
using WikiAutomation.Pages;
using System.Collections.Generic;
using System.Linq;

namespace WikiAutomation.Tests
{
    public class HomePageTests : BaseTest
    {
        [Test]
        public void HomePage_SearchInput_TypesCorrectly()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/");
            WikiHomePage homePage = new WikiHomePage(driver);

            string searchQuery = "Selenium";
            homePage.EnterSearchText(searchQuery);

            IWebElement searchInput = driver.FindElement(By.XPath("//input[@id='searchInput']"));
            Assert.That(searchInput.GetAttribute("value"), Is.EqualTo(searchQuery));
        }

        [Test]
        public void HomePage_SearchDropdown_ShowsSuggestions()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/");
            WikiHomePage homePage = new WikiHomePage(driver);

            homePage.EnterSearchText("java");
            List<string> suggestions = homePage.GetSearchSuggestions();

            bool hasExpectedWord = suggestions.Any(s => s.Contains("javascript"));
            
            Assert.That(hasExpectedWord, Is.True, "Dropdown should contain 'javascript'");
        }

        [Test]
        public void HomePage_LoginLink_RedirectsToLoginPage()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/");
            WikiHomePage homePage = new WikiHomePage(driver);

            homePage.ClickLogin();
            
            Assert.That(driver.Url, Does.Contain("UserLogin"));
        }
    }
}