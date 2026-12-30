// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace OuterInnerResource.Pn.Infrastructure.Models.ResourceTimeRegistrations
{
    public class ResourceTimeRegistrationsModel
    {
        public List<ResourceTimeRegistrationModel> ResourceTimeRegistrationModels { get; set; }
        public int LastResourceTimeRegistrationId { get; set; }
    }
}