using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using OrangeHRM_Automation.Helpers;
using NUnit.Framework;
using System.Threading;

namespace OrangeHRM_Automation.Pages
{
    public class OrangeHRMPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public OrangeHRMPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }

        public void OpenUrl(string url)
        {
            _driver.Navigate().GoToUrl(url);
        }

        public void InputText(string targetElement, string value)
        {
            By locator = LocatorMap.GetLocator(targetElement);

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    IWebElement element = _wait.Until(ExpectedConditions.ElementIsVisible(locator));
                    ScrollIntoView(element);
                    element.Click();
                    element.SendKeys(Keys.Control + "a");
                    element.SendKeys(Keys.Delete);
                    element.SendKeys(value);
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }

            throw new Exception("Không nhập được dữ liệu vào phần tử: " + targetElement);
        }

        public void InputDate(string targetElement, string value)
        {
            WaitForLoaderDisappear();

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    if (string.Equals(value, "today", StringComparison.OrdinalIgnoreCase))
                    {
                        // Riêng cho Leave module
                        if (targetElement == "from_date_input")
                        {
                            IWebElement fromBtn = _wait.Until(
                                ExpectedConditions.ElementToBeClickable(LocatorMap.GetLocator("from_date_picker_button"))
                            );
                            ScrollIntoView(fromBtn);
                            fromBtn.Click();

                            IWebElement todayBtn = _wait.Until(
                                ExpectedConditions.ElementToBeClickable(LocatorMap.GetLocator("date_today_button"))
                            );
                            todayBtn.Click();
                            return;
                        }

                        if (targetElement == "to_date_input")
                        {
                            IWebElement toBtn = _wait.Until(
                                ExpectedConditions.ElementToBeClickable(LocatorMap.GetLocator("to_date_picker_button"))
                            );
                            ScrollIntoView(toBtn);
                            toBtn.Click();

                            IWebElement todayBtn = _wait.Until(
                                ExpectedConditions.ElementToBeClickable(LocatorMap.GetLocator("date_today_button"))
                            );
                            todayBtn.Click();
                            return;
                        }

                        // Logic cũ cho Time at Work
                        By oldLocator = LocatorMap.GetLocator(targetElement);
                        IWebElement oldElement = _wait.Until(ExpectedConditions.ElementIsVisible(oldLocator));
                        ScrollIntoView(oldElement);
                        oldElement.Click();

                        IWebElement oldTodayBtn = _wait.Until(
                            ExpectedConditions.ElementToBeClickable(LocatorMap.GetLocator("date_today_button"))
                        );
                        oldTodayBtn.Click();
                        return;
                    }

                    By locator = LocatorMap.GetLocator(targetElement);
                    IWebElement element = _wait.Until(ExpectedConditions.ElementIsVisible(locator));
                    ScrollIntoView(element);
                    element.Click();
                    element.SendKeys(Keys.Control + "a");
                    element.SendKeys(Keys.Delete);
                    element.SendKeys(value);
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    Thread.Sleep(1000);
                }
            }

            throw new Exception("Không nhập được Date: " + targetElement);
        }

        public void InputTime(string targetElement, string value)
        {
            WaitForLoaderDisappear();

            By locator = LocatorMap.GetLocator(targetElement);

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    IWebElement element = _wait.Until(ExpectedConditions.ElementIsVisible(locator));
                    ScrollIntoView(element);
                    element.Click();
                    element.SendKeys(Keys.Control + "a");
                    element.SendKeys(Keys.Delete);
                    element.SendKeys(value);

                    // Chốt giá trị time
                    element.SendKeys(Keys.Enter);
                    System.Threading.Thread.Sleep(800);

                    // Nếu popup time picker còn mở thì thoát ra
                    element.SendKeys(Keys.Tab);
                    System.Threading.Thread.Sleep(800);

                    return;
                }
                catch (StaleElementReferenceException)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }

            throw new Exception("Không nhập được Time vào phần tử: " + targetElement);
        }

        public void ClearText(string targetElement)
        {
            By locator = LocatorMap.GetLocator(targetElement);

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    IWebElement element = _wait.Until(ExpectedConditions.ElementIsVisible(locator));
                    ScrollIntoView(element);
                    element.Click();
                    element.SendKeys(Keys.Control + "a");
                    element.SendKeys(Keys.Delete);
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }

            throw new Exception("Không xóa được dữ liệu ở phần tử: " + targetElement);
        }

        public void ClickElement(string targetElement)
        {
            By locator = LocatorMap.GetLocator(targetElement);

            for (int i = 0; i < 4; i++)
            {
                try
                {
                    IWebElement element = _wait.Until(ExpectedConditions.ElementToBeClickable(locator));
                    ScrollIntoView(element);
                    element.Click();
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    System.Threading.Thread.Sleep(1000);
                }
                catch (ElementClickInterceptedException)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }

            throw new Exception("Không click được phần tử: " + targetElement);
        }

        public bool IsDisplayed(string targetElement, int timeoutSeconds = 10)
        {
            try
            {
                var shortWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
                return shortWait.Until(ExpectedConditions.ElementIsVisible(LocatorMap.GetLocator(targetElement))).Displayed;
            }
            catch
            {
                return false;
            }
        }
        public void ClickPunchButton()
        {
            By locator = LocatorMap.GetLocator("punch_button");

            for (int i = 0; i < 4; i++)
            {
                try
                {
                    IWebElement button = _wait.Until(ExpectedConditions.ElementExists(locator));
                    ScrollIntoView(button);

                    try
                    {
                        _wait.Until(ExpectedConditions.ElementToBeClickable(locator)).Click();
                    }
                    catch
                    {
                        IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
                        js.ExecuteScript("arguments[0].click();", button);
                    }

                    System.Threading.Thread.Sleep(2500);
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }

            throw new Exception("Không click được nút Punch In/Out.");
        }

        public void WaitForLoaderDisappear()
        {
            try
            {
                WebDriverWait shortWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

                shortWait.Until(driver =>
                {
                    var loaders = driver.FindElements(By.ClassName("oxd-form-loader"));
                    return loaders.Count == 0 || !loaders[0].Displayed;
                });
            }
            catch
            {
                // nếu không có loader thì bỏ qua
            }
        }
        public string GetText(string targetElement)
        {
            IWebElement element = _wait.Until(ExpectedConditions.ElementIsVisible(LocatorMap.GetLocator(targetElement)));
            return element.Text.Trim();
        }

        public string GetValue(string targetElement)
        {
            IWebElement element = _wait.Until(ExpectedConditions.ElementIsVisible(LocatorMap.GetLocator(targetElement)));
            return element.GetAttribute("value");
        }

        private void ScrollIntoView(IWebElement element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", element);
        }

        public void VerifyText(string targetElement, string expectedText)
        {
            WaitForLoaderDisappear();
            By locator = LocatorMap.GetLocator(targetElement);

            IWebElement element = _wait.Until(ExpectedConditions.ElementIsVisible(locator));
            ScrollIntoView(element);

            string actualText = element.Text.Trim();

            Assert.That(
            actualText.Contains(expectedText),
            Is.True,
            $"Expected text '{expectedText}' but actual text is '{actualText}'"
        );
        }

        public bool IsElementVisible(string targetElement)
        {
            try
            {
                WaitForLoaderDisappear();
                By locator = LocatorMap.GetLocator(targetElement);
                IWebElement element = _driver.FindElement(locator);
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }
    }
}