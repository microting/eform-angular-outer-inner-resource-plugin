// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace OuterInnerResource.Pn.Infrastructure.Models.InnerResources
{
    public class InnerResourceModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? ExternalId { get; set; }
        public List<int> RelatedOuterResourcesIds { get; set; }
    }
}
