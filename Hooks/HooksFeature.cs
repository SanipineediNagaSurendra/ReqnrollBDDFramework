using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Enums;
using Reqnroll;
using ReqnrollProjectBDD.Drivers;

namespace ReqnrollProjectBDD.Hooks
{
    [Binding]
    public sealed class HooksFeature
    {
        //private AppiumDriver<AndroidElement> _driver;
       
        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario()
        {
            DriverFactory.LauchTheApp();
        }

        [AfterScenario]
        public void AfterScenario()
        {
            DriverFactory.QuitApp();
        }
    }
}