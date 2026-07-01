using System;
using OpenQA.Selenium;

namespace OrangeHRM_Automation.Helpers
{
    public static class LocatorMap
    {
        public static By GetLocator(string elementName)
        {
            switch (elementName)
            {
                case "username_input":
                    return By.XPath("//input[@placeholder='Username']");

                case "password_input":
                    return By.XPath("//input[@placeholder='Password']");

                case "login_button":
                    return By.XPath("//button[@type='submit']");

                case "dashboard_title":
                    return By.XPath("//h6[normalize-space()='Dashboard']");

                case "dashboard_menu":
                    return By.XPath("//span[normalize-space()='Dashboard']");

                case "time_at_work_title":
                    return By.XPath("//*[contains(normalize-space(),'Time at Work')]");

                case "time_at_work_value":
                    return By.XPath("(//*[contains(normalize-space(),'Time at Work')]/ancestor::div[contains(@class,'orangehrm-dashboard-widget')]//*[contains(@class,'oxd-text')])[2]");

                case "time_menu":
                    return By.XPath("//span[normalize-space()='Time']");

                case "attendance_top_menu":
                    return By.XPath("//span[normalize-space()='Attendance']/ancestor::li[1]");

                case "attendance_punch_menu":
                    return By.XPath("//a[normalize-space()='Punch In/Out']");

                case "date_input":
                    return By.XPath("//label[normalize-space()='Date']/ancestor::div[contains(@class,'oxd-input-group')]//input");

                case "time_input":
                    return By.XPath("//label[normalize-space()='Time']/ancestor::div[contains(@class,'oxd-input-group')]//input");

                case "punch_button":
                    return By.XPath("//button[normalize-space()='In' or normalize-space()='Out' or contains(normalize-space(.),'Punch In') or contains(normalize-space(.),'Punch Out')]");

                case "required_error":
                    return By.XPath("//span[normalize-space()='Required']");

                case "out_earlier_error":
                    return By.XPath("//*[contains(normalize-space(),'Punch out Time Should Be Later Than Punch in Time')]");

                case "overlap_error":
                    return By.XPath("//*[contains(normalize-space(),'Overlapping Records Found')]");

                case "date_today_button":
                    return By.XPath("//div[contains(@class,'oxd-date-input-calendar')]//*[normalize-space()='Today']");

                case "date_picker_button":
                    return By.XPath("//label[normalize-space()='Date']/ancestor::div[contains(@class,'oxd-input-group')]//i | //label[normalize-space()='Date']/ancestor::div[contains(@class,'oxd-input-group')]//button");

                case "date_clear_button":
                    return By.XPath("//div[contains(@class,'oxd-date-input-calendar')]//*[normalize-space()='Clear']");

                case "date_close_button":
                    return By.XPath("//div[contains(@class,'oxd-date-input-calendar')]//*[normalize-space()='Close']");

                // ===== LEAVE / EMPLOYEES ON LEAVE TODAY =====

                case "leave_menu":
                    return By.XPath("//span[normalize-space()='Leave']");

                case "entitlements_top_menu":
                    return By.XPath("//span[normalize-space()='Entitlements']/ancestor::li[1]");

                case "add_entitlements_menu":
                    return By.XPath("//a[normalize-space()='Add Entitlements']");

                case "employee_name_input":
                    return By.XPath("//input[@placeholder='Type for hints...']");

                case "employee_option_ess1":
                    return By.XPath("//div[@role='option']//span[normalize-space()='Test Ess 1']");

                case "employee_option_ess2":
                    return By.XPath("//div[@role='option']//span[normalize-space()='Test Ess 2']");

                case "leave_type_dropdown":
                    return By.XPath("//label[normalize-space()='Leave Type*']/ancestor::div[contains(@class,'oxd-input-group')]//div[contains(@class,'oxd-select-text')] | //label[normalize-space()='Leave Type']/ancestor::div[contains(@class,'oxd-input-group')]//div[contains(@class,'oxd-select-text')]");

                case "leave_type_option_personal":
                    return By.XPath("//div[@role='listbox']//span[normalize-space()='CAN - Personal']");

                case "leave_period_value":
                    return By.XPath("//label[contains(normalize-space(),'Leave Period')]/ancestor::div[contains(@class,'oxd-input-group')]//input | //label[contains(normalize-space(),'Leave Period')]/ancestor::div[contains(@class,'oxd-input-group')]//div[contains(@class,'oxd-select-text-input')]");

                case "entitlement_input":
                    return By.XPath("//label[normalize-space()='Entitlement*']/ancestor::div[contains(@class,'oxd-input-group')]//input | //label[normalize-space()='Entitlement']/ancestor::div[contains(@class,'oxd-input-group')]//input");

                case "save_button":
                    return By.XPath("//button[normalize-space()='Save']");

                case "success_message":
                    return By.XPath("//*[contains(@class,'oxd-toast-content') and contains(.,'Success')] | //*[contains(@class,'oxd-toast-content') and contains(.,'Successfully')]");

                case "apply_leave_menu":
                    return By.XPath("//a[normalize-space()='Apply']");

                case "my_leave_menu":
                    return By.XPath("//a[normalize-space()='My Leave']");

                case "from_date_input":
                    return By.XPath("//label[normalize-space()='From Date*']/ancestor::div[contains(@class,'oxd-input-group')]//input");

                case "to_date_input":
                    return By.XPath("//label[normalize-space()='To Date*']/ancestor::div[contains(@class,'oxd-input-group')]//input");

                case "apply_button":
                    return By.XPath("//button[normalize-space()='Apply']");

                case "leave_list_menu":
                    return By.XPath("//a[normalize-space()='Leave List']");

                case "search_button":
                    return By.XPath("//button[normalize-space()='Search']");

                case "leave_checkbox":
                    return By.XPath("(//div[@role='row']//input[@type='checkbox']/following-sibling::span)[1] | (//div[contains(@class,'oxd-table-card')]//input[@type='checkbox']/following-sibling::span)[1]");

                case "approve_button":
                    return By.XPath("//button[normalize-space()='Approve']");

                case "reject_button":
                    return By.XPath("//button[normalize-space()='Reject']");

                case "leave_status":
                    return By.XPath("(//div[@role='row']//div[@role='cell'])[5] | (//div[contains(@class,'oxd-table-card')]//div[contains(@class,'oxd-table-cell')])[5]");

                case "employees_on_leave_today_widget":
                    return By.XPath("//*[normalize-space()='Employees on Leave Today']");

                case "leave_today_employee_name":
                    return By.XPath("//*[normalize-space()='Employees on Leave Today']/ancestor::div[contains(@class,'orangehrm-dashboard-widget')]//*[contains(normalize-space(),'Test Ess 1')]");

                case "leave_today_employee_name_ess2":
                    return By.XPath("//*[normalize-space()='Employees on Leave Today']/ancestor::div[contains(@class,'orangehrm-dashboard-widget')]//*[contains(normalize-space(),'Test Ess 2')]");

                case "confirm_button":
                    return By.XPath("//button[normalize-space()='Confirm']");

                case "from_date_picker_button":
                    return By.XPath("(//input[@placeholder='yyyy-dd-mm']/ancestor::div[contains(@class,'oxd-date-input')]//i)[1] | (//input[@placeholder='yyyy-mm-dd']/ancestor::div[contains(@class,'oxd-date-input')]//i)[1]");

                case "yes_confirm_button":
                    return By.XPath("//button[normalize-space()='Yes, Confirm']");

                case "to_date_picker_button":
                    return By.XPath("(//input[@placeholder='yyyy-dd-mm']/ancestor::div[contains(@class,'oxd-date-input')]//i)[2] | (//input[@placeholder='yyyy-mm-dd']/ancestor::div[contains(@class,'oxd-date-input')]//i)[2]");
                default:
                    throw new Exception("Không tìm thấy locator cho Target Element: " + elementName);
            }
        }
    }
}