// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
using Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Constants;

namespace OuterInnerResource.Pn.Infrastructure.Data.Seed.Data
{
    public class OuterInnerResourcePermissionsSeedData
    {
        public static PluginPermission[] Data => new[]
        {
            new PluginPermission()
            {
                PermissionName = "Access OuterInnerResource Plugin",
                ClaimName = OuterInnerResourceClaims.AccessOuterInnerResourcePlugin
            },
            new PluginPermission()
            {
                PermissionName = "Create Machines",
                ClaimName = OuterInnerResourceClaims.CreateMachines
            },
        };
    }
}
