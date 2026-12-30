// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace OuterInnerResource.Pn.Infrastructure.Models.OuterResources
{
    public class OuterResourcesModel
    {
        public int Total { get; set; }
        public List<OuterResourceModel> OuterResourceList { get; set; }
        public string Name { get; set; }
    }
}