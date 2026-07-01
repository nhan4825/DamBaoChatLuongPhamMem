using System;
using System.Collections.Generic;
using ClosedXML.Excel;

namespace OrangeHRM_Automation.Helpers
{
    public static class ExcelReader
    {
        public static List<ExcelStep> ReadSteps(string filePath, string sheetName)
        {
            var results = new List<ExcelStep>();

            using (var workbook = new XLWorkbook(filePath))
            {
                var sheet = workbook.Worksheet(sheetName);
                int lastRow = sheet.LastRowUsed().RowNumber();

                string lastReqId = "";
                string lastTcId = "";
                string lastObjective = "";
                string lastPre = "";

                for (int row = 1; row <= lastRow; row++)
                {
                    string reqId = sheet.Cell(row, 2).GetString().Trim();
                    string tcId = sheet.Cell(row, 3).GetString().Trim().Replace("\n", "").Replace("\r", "");
                    string objective = sheet.Cell(row, 4).GetString().Trim();
                    string pre = sheet.Cell(row, 5).GetString().Trim();

                    if (!string.IsNullOrWhiteSpace(reqId)) lastReqId = reqId;
                    if (!string.IsNullOrWhiteSpace(tcId)) lastTcId = tcId;
                    if (!string.IsNullOrWhiteSpace(objective)) lastObjective = objective;
                    if (!string.IsNullOrWhiteSpace(pre)) lastPre = pre;

                    if (string.IsNullOrWhiteSpace(sheet.Cell(row, 6).GetString().Trim()) ||
                        string.IsNullOrWhiteSpace(sheet.Cell(row, 7).GetString().Trim()))
                    {
                        continue;
                    }

                    var step = new ExcelStep
                    {
                        No = ParseInt(sheet.Cell(row, 1).GetString()),
                        TestRequirementId = lastReqId,
                        TestCaseId = lastTcId,
                        TestObjective = lastObjective,
                        PreConditions = lastPre,
                        StepNumber = ParseInt(sheet.Cell(row, 6).GetString()),
                        StepAction = sheet.Cell(row, 7).GetString().Trim(),
                        TestData = sheet.Cell(row, 8).GetString().Trim(),
                        ExpectedResult = sheet.Cell(row, 9).GetString().Trim(),
                        ActualResult = sheet.Cell(row, 10).GetString().Trim(),
                        Status = sheet.Cell(row, 11).GetString().Trim(),
                        AutomationAction = sheet.Cell(row, 12).GetString().Trim(),
                        TargetElement = sheet.Cell(row, 13).GetString().Trim(),
                        AssertionType = sheet.Cell(row, 14).GetString().Trim(),
                        AutomationNote = sheet.Cell(row, 15).GetString().Trim()
                    };

                    if (!string.IsNullOrWhiteSpace(step.TestCaseId))
                    {
                        results.Add(step);
                    }
                }
            }

            return results;
        }

        private static int ParseInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }
    }
}