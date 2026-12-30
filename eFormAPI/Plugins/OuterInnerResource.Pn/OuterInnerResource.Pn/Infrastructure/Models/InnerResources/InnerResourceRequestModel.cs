// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace OuterInnerResource.Pn.Infrastructure.Models.InnerResources
{
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

    public class InnerResourceRequestModel: PaginationModel
    {
        public string Sort { get; set; }
        public bool IsSortDsc { get; set; }
    }
}