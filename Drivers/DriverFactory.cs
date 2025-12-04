using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollProjectBDD.Drivers
{
    public class DriverFactory
    {
        public static AppiumDriver<AndroidElement> _driver { get; set; }

        public static void LauchTheApp()
        {
            //Desired Capabilities
            var options = new AppiumOptions();
            options.AddAdditionalCapability(MobileCapabilityType.PlatformName, "Android");
            options.AddAdditionalCapability(MobileCapabilityType.DeviceName, "emulator-5554");
            options.AddAdditionalCapability(MobileCapabilityType.AutomationName, "UiAutomator2");
            options.AddAdditionalCapability("appPackage", "com.android.settings");
            options.AddAdditionalCapability("appActivity", "com.android.settings.Settings");
            options.AddAdditionalCapability("ignoreHiddenApiPolicyError", "true");
            options.AddAdditionalCapability("appWaitDuration", 60000);

            AppiumDriver<AndroidElement> driver = new AndroidDriver<AndroidElement>(new Uri("http://127.0.0.1:4723/wd/hub/"), options);
            _driver = driver;

            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

        }

        public static void QuitApp()
        {
            if (_driver != null)
            {
               _driver.Quit();
            }
        }
    }
}
