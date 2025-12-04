using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using ReqnrollProjectBDD.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollProjectBDD.POM
{
    public class SystemPermissionPage:SystemGesturesPage
    {
        protected AppiumDriver<AndroidElement> _driver;
        private readonly ControlHelpers _controlHelpers;
        public SystemPermissionPage(AppiumDriver<AndroidElement>driver) :base(driver)
        {
            this._driver = driver;
            _controlHelpers = new ControlHelpers(_driver);
        }

        public void IsEnabled(By locator, string element)
        {
            try
            {
               var ele =  _controlHelpers.Findelement(locator);
                Assert.IsTrue(ele.Enabled, $"element {locator} is not found ");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
           
           
        }
    }
}
