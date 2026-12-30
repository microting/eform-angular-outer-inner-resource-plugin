// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace OuterInnerResource.Pn.Infrastructure.Models.InnerResources
{
    public class InnerResourcesModel
    {
        public int Total { get; set; }
        public List<InnerResourceModel> InnerResourceList { get; set; }
        public string Name { get; set; }
    }
}