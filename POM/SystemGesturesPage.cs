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
    public class SystemGesturesPage
    {
        protected AppiumDriver<AndroidElement> _driver;
        private readonly ControlHelpers _controlHelpers;
        public SystemGesturesPage(AppiumDriver<AndroidElement>driver)
        {
            this._driver = driver;
            _controlHelpers = new ControlHelpers(_driver);
        }

        protected By Doublepresspowerbutton(string element) => By.XPath($"//android.widget.TextView[text(), '{element}']");


        public void ClickElement(string element)
        {
            _controlHelpers.SafeClick(Doublepresspowerbutton(element));
        }
    }
}
