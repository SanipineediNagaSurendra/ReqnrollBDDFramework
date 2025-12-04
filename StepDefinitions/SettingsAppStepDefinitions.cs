using System;
using Reqnroll;
using ReqnrollProjectBDD.Drivers;
using ReqnrollProjectBDD.POM;

namespace ReqnrollProjectBDD.StepDefinitions
{
    [Binding]
    public class SettingsAppStepDefinitions
    {
        SettingsHomePage homePage = new SettingsHomePage(DriverFactory._driver);
        SettingsSystemPage systemPage = new SettingsSystemPage(DriverFactory._driver);
        SystemGesturesPage gesturespage = new SystemGesturesPage(DriverFactory._driver);

        [Given("I Lauch the app")]
        public void GivenILauchTheApp()
        {
            Console.WriteLine("App is already lauched in Hooks class ...");
        }

        [When("User select the {string} plugin")]
        public void WhenUserSelectThePlugin(string system)
        {
            homePage.scrollandclick(system);
        }

        [When("User selects {string} plugin")]
        public void WhenUserSelectsPlugin(string gestures)
        {
           systemPage.scrollandclick(gestures);
        }

        [When("User select {string} plugin")]
        public void WhenUserSelectPlugin(string element)
        {
            gesturespage.ClickElement(element);
        }


        [Then("verify {string} button disable")]
        public void ThenVerifyButtonDisable(string btn)
        {
            
        }

    }
}
