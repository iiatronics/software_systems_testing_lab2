using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using WikiAutomation.Pages;
using System;

namespace WikiAutomation.Tests
{
    public class ArticlePageTests : BaseTest
    {
        [Test]
        public void ArticlePage_LanguageSwitch_ChangesUrl()
        {
            driver.Navigate().GoToUrl("https://uk.wikipedia.org/wiki/C_Sharp");
            WikiArticlePage articlePage = new WikiArticlePage(driver);

            articlePage.SwitchToEnglish();
            
            Assert.That(driver.Url, Does.Contain("en.wikipedia.org"));
        }

        [Test]
        public void ArticlePage_ChangeFontSize_UpdatesThemeClass()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/wiki/Foobar2000");
            WikiArticlePage articlePage = new WikiArticlePage(driver);

            articlePage.ChangeToLargeFont();
            
            IWebElement htmlTag = driver.FindElement(By.TagName("html"));
            Assert.That(htmlTag.GetAttribute("class"), Does.Contain("clientpref"));
        }

        [Test]
        public void ArticlePage_DownloadPdf_RedirectsToDownloadScreen()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/wiki/Foobar2000");
            WikiArticlePage articlePage = new WikiArticlePage(driver);

            articlePage.ClickDownloadPdf();
            
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("DownloadAsPdf"));
            
            Assert.That(driver.Url, Does.Contain("DownloadAsPdf"));
        }
    }
}