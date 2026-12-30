// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Abstractions;
using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;

namespace OuterInnerResource.Pn.Infrastructure.Data.Seed.Data
{
    public class OuterInnerResourceConfigurationSeedData : IPluginConfigurationSeedData
    {
        private const string OuterInnerResourceSettingsName = "OuterInnerResourceSettings";

        public PluginConfigurationValue[] Data => new[]
        {
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:SdkConnectionString",
                Value = ""
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:LogLevel",
                Value = "4"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:LogLimit",
                Value = "25000"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:MaxParallelism",
                Value = "1"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:NumberOfWorkers",
                Value = "1"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:Token",
                Value = ""
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:SdkeFormId",
                Value = ""
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:EnabledSiteIds",
                Value = ""
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:QuickSyncEnabled",
                Value = "false"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:ReportTimeType",
                Value = "1"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:OuterResourceName",
                Value = "Outer resources"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:InnerResourceName",
                Value = "Inner resources"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:OuterTotalTimeName",
                Value = "Working day"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:InnerTotalTimeName",
                Value = "Time tracking for the whole day"
            },
            new PluginConfigurationValue()
            {
                Name = $"{OuterInnerResourceSettingsName}:ShouldCheckAllCases",
                Value = "false"
            },
        };
    }
}
