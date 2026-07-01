using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OrangeHRM_Automation.Helpers;
using OrangeHRM_Automation.Pages;
using System;
using System.IO;
using System.Linq;
using System.Threading;

namespace OrangeHRM_Automation.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class AdminTimeAtWorkTests
    {
        private IWebDriver _driver;
        private OrangeHRMPage _page;
        private string _filePath;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            _driver = new ChromeDriver(options);
            _page = new OrangeHRMPage(_driver);

            _filePath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "Data",
                "Time_at_Work_TestCases_Automation_Ready.xlsx"
            );

            TestContext.WriteLine("FILE PATH = " + _filePath);
            TestContext.WriteLine("FILE EXISTS = " + File.Exists(_filePath));
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _driver.Quit();
        }

        [Test, Order(1)]
        public void TC_AD_01() => Run_Admin_TestCase("TC_AD_01");

        [Test, Order(2)]
        public void TC_AD_02() => Run_Admin_TestCase("TC_AD_02");

        [Test, Order(3)]
        public void TC_AD_03() => Run_Admin_TestCase("TC_AD_03");

        [Test, Order(4)]
        public void TC_AD_04() => Run_Admin_TestCase("TC_AD_04");

        [Test, Order(5)]
        public void TC_AD_05() => Run_Admin_TestCase("TC_AD_05");

        [Test, Order(6)]
        public void TC_AD_06() => Run_Admin_TestCase("TC_AD_06");

        [Test, Order(7)]
        public void TC_AD_07() => Run_Admin_TestCase("TC_AD_07");

        public void Run_Admin_TestCase(string testCaseId)
        {
            var allSteps = ExcelReader.ReadSteps(_filePath, "ADMIN - Time at Work");

            TestContext.WriteLine("TONG STEP DOC DUOC = " + allSteps.Count);
            foreach (var s in allSteps.Take(5))
            {
                TestContext.WriteLine("TCID = [" + s.TestCaseId + "] STEP = " + s.StepNumber);
            }

            var caseSteps = allSteps
                .Where(x => x.TestCaseId != null &&
                            x.TestCaseId.Trim().Equals(testCaseId.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.StepNumber)
                .ToList();

            Assert.That(caseSteps.Count, Is.GreaterThan(0),
                "Không đọc được step nào cho test case: " + testCaseId);

            foreach (var step in caseSteps)
            {
                TestContext.WriteLine($"[{testCaseId}] Step {step.StepNumber} - {step.StepAction}");
                ExecuteAction(step);
                ExecuteAssertion(step);
            }
        }

        private void ExecuteAction(ExcelStep step)
        {
            string action = (step.AutomationAction ?? "").Trim().ToUpperInvariant();

            switch (action)
            {
                case "OPEN_URL":
                    _page.OpenUrl(step.TestData);
                    break;

                case "INPUT_TEXT":
                    _page.InputText(step.TargetElement, step.TestData);
                    break;

                case "INPUT_DATE":
                    _page.InputDate(step.TargetElement, step.TestData);
                    break;

                case "INPUT_TIME":
                    _page.InputTime(step.TargetElement, step.TestData);
                    break;

                case "CLEAR_TEXT":
                    _page.ClearText(step.TargetElement);
                    break;

                case "CLICK":
                    if (step.TargetElement == "punch_button")
                    {
                        _page.ClickPunchButton();
                        Thread.Sleep(2500);
                    }
                    else
                    {
                        _page.ClickElement(step.TargetElement);

                        if (step.TargetElement == "attendance_punch_menu")
                        {
                            _page.WaitForLoaderDisappear();
                        }

                        if (step.TargetElement == "time_menu" ||
                            step.TargetElement == "attendance_top_menu" ||
                            step.TargetElement == "attendance_punch_menu" ||
                            step.TargetElement == "date_picker_button" ||
                            step.TargetElement == "date_clear_button")
                        {
                            Thread.Sleep(1200);
                        }
                    }
                    break;

                case "WAIT":
                    int seconds = 2;
                    int.TryParse(step.TestData, out seconds);
                    Thread.Sleep(seconds * 1000);
                    break;

                case "VERIFY_VISIBLE":
                case "VERIFY_NOT_EMPTY":
                    break;

                default:
                    break;
            }
        }

        private void ExecuteAssertion(ExcelStep step)
        {
            string assertion = (step.AssertionType ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(assertion))
                return;

            switch (assertion)
            {
                case "NAVIGATION":
                    break;

                case "INPUT":
                    break;

                case "VISIBLE":
                    Assert.That(_page.IsDisplayed(step.TargetElement), Is.True,
                        "Không thấy phần tử: " + step.TargetElement);
                    break;

                case "NOT_EMPTY":
                    string text = _page.GetText(step.TargetElement);
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        text = _page.GetValue(step.TargetElement);
                    }

                    Assert.That(string.IsNullOrWhiteSpace(text), Is.False,
                        "Phần tử rỗng: " + step.TargetElement);
                    break;

                case "SUBMIT":
                    break;

                case "SUBMIT_BLOCKED":
                    break;

                case "WAIT":
                    int seconds = 2;
                    int.TryParse(step.TestData, out seconds);
                    Thread.Sleep(seconds * 1000);
                    break;

                default:
                    Assert.Fail("Assertion Type chưa được xử lý: " + step.AssertionType);
                    break;
            }
        }
    }
}