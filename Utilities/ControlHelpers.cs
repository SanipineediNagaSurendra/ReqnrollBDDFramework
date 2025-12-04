using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using ReqnrollProjectBDD.Drivers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollProjectBDD.Utilities
{
     public class ControlHelpers
     {
        protected AppiumDriver<AndroidElement> _driver;

        public ControlHelpers(AppiumDriver<AndroidElement> driver)
        {
            this._driver = driver;
        }

        public void Scrollandclick(string element)
        {
            var ele = Findelement(MobileBy.AndroidUIAutomator($"new UiScrollable(new UiSelector().scrollable(true)).scrollIntoView(new UiSelector().textContains(\"{element}\"))"));
            ele.Click();
        }

        public IWebElement Findelement(By locator)
        {
           return DriverFactory._driver.FindElement(locator);
        }

        public void SafeClick(By locator)
        {
           var ele =  Findelement(locator);
            ele.Click();
        }
     }
}
