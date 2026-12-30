// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.Threading.Tasks;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using OuterInnerResource.Pn.Infrastructure.Models.Settings;

namespace OuterInnerResource.Pn.Abstractions
{
    public interface IOuterInnerResourceSettingsService
    {
        Task<OperationDataResult<OuterInnerResourceSettings>> GetSettings();
        Task<OperationResult> UpdateSettings(OuterInnerResourceSettings machineAreaSettingsModel);
        OperationDataResult<List<int>> GetSitesEnabled();
        Task<OperationResult> UpdateSitesEnabled(List<int> siteIds);
    }
}
