// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using OuterInnerResource.Pn.Infrastructure.Models.Report;

namespace OuterInnerResource.Pn.Abstractions
{
    public interface IExcelService
    {
        bool WriteRecordsExportModelsToExcelFile(
            ReportModel reportModel,
            GenerateReportModel generateReportModel,
            string destFile);
        string CopyTemplateForNewAccount(string templateName);
    }
}
