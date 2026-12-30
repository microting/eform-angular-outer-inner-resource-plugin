// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using OuterInnerResource.Pn.Infrastructure.Enums;

namespace OuterInnerResource.Pn.Infrastructure.Models.Report
{
    public class ReportModel
    {
        public List<ReportEntityHeaderModel> ReportHeaders { get; set; }
        public List<SubReportModel> SubReports { get; set; } = new();
        public ReportRelationshipType Relationship { get; set; }
        public string HumanReadableName { get; set; }
    }
}
