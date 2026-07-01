namespace OrangeHRM_Automation.Helpers
{
    public class ExcelStep
    {
        public int No { get; set; }
        public string TestRequirementId { get; set; }
        public string TestCaseId { get; set; }
        public string TestObjective { get; set; }
        public string PreConditions { get; set; }
        public int StepNumber { get; set; }
        public string StepAction { get; set; }
        public string TestData { get; set; }
        public string ExpectedResult { get; set; }
        public string ActualResult { get; set; }
        public string Status { get; set; }
        public string AutomationAction { get; set; }
        public string TargetElement { get; set; }
        public string AssertionType { get; set; }
        public string AutomationNote { get; set; }
    }
}