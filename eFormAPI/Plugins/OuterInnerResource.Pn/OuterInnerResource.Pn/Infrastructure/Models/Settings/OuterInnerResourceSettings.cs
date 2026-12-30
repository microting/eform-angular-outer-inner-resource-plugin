// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace OuterInnerResource.Pn.Infrastructure.Models.Settings
{
    public class OuterInnerResourceSettings
    {
        public string SdkConnectionString { get; set; }
        public string LogLevel { get; set; }
        public string LogLimit { get; set; }
        public string MaxParallelism { get; set; }
        public int NumberOfWorkers { get; set; }
        public string Token { get; set; }
        public string SdkeFormId { get; set; }
        public string EnabledSiteIds { get; set; }
        public bool QuickSyncEnabled { get; set; }
        public int ReportTimeType { get; set; }
        public string OuterResourceName { get; set; }
        public string InnerResourceName { get; set; }
        public string OuterTotalTimeName { get; set; }
        public string InnerTotalTimeName { get; set; }
        public bool ShouldCheckAllCases { get; set; }
    }
}