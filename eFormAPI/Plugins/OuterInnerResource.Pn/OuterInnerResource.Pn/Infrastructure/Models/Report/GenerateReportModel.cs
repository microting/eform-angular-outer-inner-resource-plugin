// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using OuterInnerResource.Pn.Infrastructure.Enums;

namespace OuterInnerResource.Pn.Infrastructure.Models.Report
{
    public class GenerateReportModel
    {
        public ReportType Type { get; set; }
        public ReportRelationshipType Relationship { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}
