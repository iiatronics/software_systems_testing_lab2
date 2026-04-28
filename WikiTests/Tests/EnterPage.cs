using NUnit.Framework;
using WikiAutomation.Pages;

namespace WikiAutomation.Tests
{
    public class LoginPageTests : BaseTest
    {
        [Test]
        public void LoginPage_InvalidCredentials_ShowsError()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/w/index.php?title=Special:UserLogin");
            WikiLoginPage loginPage = new WikiLoginPage(driver);

            loginPage.Login("FakeUser12345", "WrongPass789");
            
            string errorMsg = loginPage.GetErrorMessage();
            Assert.That(errorMsg, Is.Not.Empty);
        }

        [Test]
        public void LoginPage_EmptyCredentials_ShowsError()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/w/index.php?title=Special:UserLogin");
            WikiLoginPage loginPage = new WikiLoginPage(driver);

            loginPage.ClickLoginButtonOnly();

            string errorMsg = loginPage.GetErrorMessage();
            Assert.That(errorMsg, Is.Not.Empty);
        }

        [Test]
        public void LoginPage_PasswordField_IsMasked()
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/w/index.php?title=Special:UserLogin");
            WikiLoginPage loginPage = new WikiLoginPage(driver);

            string inputType = loginPage.GetPasswordFieldType();
            Assert.That(inputType, Is.EqualTo("password"));
        }
    }
}