using OpenQA.Selenium;

namespace WikiAutomation.Pages
{
    public class WikiLoginPage : BasePage
    {
        private By UsernameField => By.XPath("//input[@id='wpName1']");
        private By PasswordField => By.XPath("//input[@id='wpPassword1']");
        private By LoginButton => By.XPath("//button[@id='wpLoginAttempt']");
        private By ErrorMessage => By.XPath("//div[contains(@class, 'cdx-message--error')]");

        public WikiLoginPage(IWebDriver driver) : base(driver) { }

        public void Login(string username, string password)
        {
            Driver.FindElement(UsernameField).SendKeys(username);
            Driver.FindElement(PasswordField).SendKeys(password);
            Driver.FindElement(LoginButton).Click();
        }

        public void ClickLoginButtonOnly()
        {
            Driver.FindElement(LoginButton).Click();
        }

        public string GetErrorMessage()
        {
            Wait.Until(d =>
            {
                var el = d.FindElement(ErrorMessage);
                return el.Displayed && !string.IsNullOrEmpty(el.Text);
            });
            return Driver.FindElement(ErrorMessage).Text;
        }

        public string GetPasswordFieldType()
        {
            return Driver.FindElement(PasswordField).GetAttribute("type") ?? "";
        }
    }
}