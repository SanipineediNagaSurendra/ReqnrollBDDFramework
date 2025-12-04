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
    public class SettingsHomePage
    {
        private readonly ControlHelpers _controlHelpers;
        protected AppiumDriver<AndroidElement> _driver;
        public SettingsHomePage(AppiumDriver<AndroidElement> driver)
        {
            this._driver = driver;
            _controlHelpers = new ControlHelpers(_driver);
        }


        public void scrollandclick(string element)
        {
            _controlHelpers.Scrollandclick(element);
        }
    }
}
