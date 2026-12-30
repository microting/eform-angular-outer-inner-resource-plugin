// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace OuterInnerResource.Pn.Infrastructure.Consts
{
    public class ExcelConsts
    {
        public static int MachineAreaReportSheetNumber = 1;
        public static string ExcelTemplatesDir = "Templates";

        public static class EmployeeReport
        {
            // Period from
            public static int PeriodFromTitleRow = 2;
            public static int PeriodFromTitleCol = 2;
            public static int PeriodFromRow = 2;
            public static int PeriodFromCol = 3;

            // Period from
            public static int PeriodToTitleRow = 3;
            public static int PeriodToTitleCol = 2;
            public static int PeriodToRow = 3;
            public static int PeriodToCol = 3;

            // Period type
            public static int PeriodTypeTitleRow = 5;
            public static int PeriodTypeTitleCol = 2;
            public static int PeriodTypeRow = 5;
            public static int PeriodTypeCol = 3;

            // Report name
            public static int ReportTitleRow = 6;
            public static int ReportTitleCol = 2;
            public static int ReportNameRow = 6;
            public static int ReportNameCol = 3;

            // Entity name start position
            public static int EntityNameStartRow = 9;
            public static int EntityNameStartCol = 2;

            // Related entity name start position
            public static int RelatedEntityNameStartRow = 9;
            public static int RelatedEntityNameStartCol = 3;

            // Vertical sum start position
            public static int VerticalSumStartRow = 9;
            public static int VerticalSumStartCol = 5;
            public static int VerticalSumTitleRow = 8;
            public static int VerticalSumTitleCol = 5;

            // Horizontal sum start position
            public static int HorizontalSumStartCol = 6;

            // Header start position
            public static int HeaderStartRow = 8;
            public static int HeaderStartCol = 6;

            // Data start position
            public static int DataStartRow = 9;
            public static int DataStartCol = 6;

            // Report SUM position
            public static int TotalSumCol = 5;
            public static int TotalSumTitleCol = 4;
        }

        public static class AreaReport
        {
        }
    }
}