// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace OuterInnerResource.Pn.Infrastructure.Models.Report
{
    public class ReportEntityModel
    {
        public decimal TotalTime { get; set; }
        public List<decimal> TimePerTimeUnit { get; set; }
        public string EntityName { get; set; }
        public string RelatedEntityName { get; set; }
        public int? RelatedEntityId { get; set; }
        public int EntityId { get; set; }
    }
}
