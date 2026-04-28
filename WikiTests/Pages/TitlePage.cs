using OpenQA.Selenium;

namespace WikiAutomation.Pages
{
    public class WikiArticlePage : BasePage
    {
        private By LanguageMenuCheckbox => By.XPath("//input[@id='p-lang-btn-checkbox']");
        private By EnglishLangLink => By.XPath("//li[contains(@class, 'interwiki-en')]/a");

        private By AppearanceMenuCheckbox => By.XPath("//input[@id='vector-appearance-dropdown-checkbox']");
        private By DarkModeOption => By.XPath("//input[@value='night']");

        // Locator for the large font size radio button
        private By LargeFontOption => By.XPath("//input[contains(@id, 'font-size') and (@value='2' or @value='large')]");

        private By DownloadPdfLink => By.XPath("//li[@id='coll-download-as-rl']/a");

        public WikiArticlePage(IWebDriver driver) : base(driver) { }

        public void SwitchToEnglish()
        {
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)Driver;
            IWebElement langMenu = Driver.FindElement(LanguageMenuCheckbox);
            jsExecutor.ExecuteScript("arguments[0].click();", langMenu);
            System.Threading.Thread.Sleep(500);
            IWebElement enLink = Driver.FindElement(EnglishLangLink);
            jsExecutor.ExecuteScript("arguments[0].click();", enLink);
        }

        public void ChangeToDarkMode()
        {
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)Driver;
            IWebElement appearanceMenu = Driver.FindElement(AppearanceMenuCheckbox);
            jsExecutor.ExecuteScript("arguments[0].click();", appearanceMenu);
            System.Threading.Thread.Sleep(500);
            IWebElement darkModeOption = Driver.FindElement(DarkModeOption);
            jsExecutor.ExecuteScript("arguments[0].click();", darkModeOption);
        }

        public void ChangeToLargeFont()
        {
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)Driver;
            IWebElement appearanceMenu = Driver.FindElement(AppearanceMenuCheckbox);
            jsExecutor.ExecuteScript("arguments[0].click();", appearanceMenu);
            System.Threading.Thread.Sleep(500);
            IWebElement largeFont = Driver.FindElement(LargeFontOption);
            jsExecutor.ExecuteScript("arguments[0].click();", largeFont);
        }

        public void ClickDownloadPdf()
        {
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)Driver;
            IWebElement downloadPdf = Driver.FindElement(DownloadPdfLink);
            jsExecutor.ExecuteScript("arguments[0].click();", downloadPdf);
        }
    }
}