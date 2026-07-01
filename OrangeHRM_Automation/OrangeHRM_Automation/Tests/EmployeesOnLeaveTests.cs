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
    public class EmployeesOnLeaveTests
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
                "orangehrm_employees_on_leave_today.xlsx"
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
        public void TC_SETUP_01() => Run_TestCase("TC_SETUP_01");

        [Test, Order(2)]
        public void TC_SETUP_02() => Run_TestCase("TC_SETUP_02");

        [Test, Order(3)]
        public void TC_ESS_01() => Run_TestCase("TC_ESS_01");

        [Test, Order(4)]
        public void TC_ESS_02() => Run_TestCase("TC_ESS_02");

        [Test, Order(5)]
        public void TC_AD_01() => Run_TestCase("TC_AD_01");

        [Test, Order(6)]
        public void TC_AD_02() => Run_TestCase("TC_AD_02");

        [Test, Order(7)]
        public void TC_DB_AD_01() => Run_TestCase("TC_DB_AD_01");

        [Test, Order(8)]
        public void TC_DB_AD_02() => Run_TestCase("TC_DB_AD_02");

        [Test, Order(9)]
        public void TC_DB_ESS_01() => Run_TestCase("TC_DB_ESS_01");

        [Test, Order(10)]
        public void TC_DB_ESS_02() => Run_TestCase("TC_DB_ESS_02");

        public void Run_TestCase(string testCaseId)
        {
            var allSteps = ExcelReader.ReadSteps(_filePath, "Employees_On_Leave_Today_TC");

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
            foreach (var s in caseSteps)
            {
                TestContext.WriteLine(
                    $"TC=[{s.TestCaseId}] Step=[{s.StepNumber}] Action=[{s.AutomationAction}] Target=[{s.TargetElement}] Data=[{s.TestData}] Assertion=[{s.AssertionType}]"
                );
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
                    _page.ClickElement(step.TargetElement);

                    if (step.TargetElement == "leave_menu" ||
                        step.TargetElement == "entitlements_top_menu" ||
                        step.TargetElement == "add_entitlements_menu" ||
                        step.TargetElement == "apply_leave_menu" ||
                        step.TargetElement == "my_leave_menu" ||
                        step.TargetElement == "leave_list_menu" ||
                        step.TargetElement == "dashboard_menu" ||
                        step.TargetElement == "leave_type_dropdown")
                    {
                        Thread.Sleep(1200);
                    }

                    if (step.TargetElement == "save_button" ||
                        step.TargetElement == "confirm_button" ||
                        step.TargetElement == "approve_button" ||
                        step.TargetElement == "yes_confirm_button" ||
                        step.TargetElement == "reject_button" ||
                        step.TargetElement == "search_button" ||
                        step.TargetElement == "apply_button")
                    {
                        _page.WaitForLoaderDisappear();
                        Thread.Sleep(1500);
                    }

                    if (step.TargetElement == "employee_name_input")
                    {
                        Thread.Sleep(1000);
                    }

                    break;

                case "WAIT":
                    int seconds = 2;
                    int.TryParse(step.TestData, out seconds);
                    Thread.Sleep(seconds * 1000);
                    break;

                case "VERIFY_VISIBLE":
                case "VERIFY_NOT_EMPTY":
                case "VERIFY_TEXT":
                case "VERIFY_NOT_VISIBLE":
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

                case "TEXT":
                    _page.VerifyText(step.TargetElement, step.TestData);
                    break;

                case "NOT_VISIBLE":
                    Assert.That(_page.IsElementVisible(step.TargetElement), Is.False,
                        "Phần tử không được phép hiển thị: " + step.TargetElement);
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