// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using OuterInnerResource.Pn.Infrastructure.Models.InnerResources;
using OuterInnerResource.Pn.Infrastructure.Models.OuterResources;

namespace OuterInnerResource.Pn.Messages
{
    public class OuterInnerResourceCreate
    {
        public InnerResourceModel InnerResourceModel { get; protected set; }
        public OuterResourceModel OuterResourceModel { get; protected set; }

        public OuterInnerResourceCreate(InnerResourceModel innerResourceModel, OuterResourceModel outerResourceModel)
        {
            InnerResourceModel = innerResourceModel;
            OuterResourceModel = outerResourceModel;
        }
    }
}