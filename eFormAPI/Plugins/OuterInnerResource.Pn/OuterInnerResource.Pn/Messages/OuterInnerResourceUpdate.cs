// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace OuterInnerResource.Pn.Messages
{
    public class OuterInnerResourceUpdate
    {
        public int OuterInnerResourceId { get; protected set; }

        public string OldInnerResourceName { get; protected set; }

        public string NewInnerResourceName { get; protected set; }

        public int? OldInnerResourceExternalId { get; protected set; }

        public string OldOuterResourceName { get; protected set; }

        public int? OldOuterResourceExternalId { get; protected set; }

        public OuterInnerResourceUpdate(int outerInnerResourceId, string oldInnerResourceName, int? oldInnerResourceExternalId, string oldOuterResourceName, int? oldOuterResourceExternalId, string newInnerResourceName)
        {
            OuterInnerResourceId = outerInnerResourceId;
            OldInnerResourceName = oldInnerResourceName;
            OldInnerResourceExternalId = oldInnerResourceExternalId;
            OldOuterResourceName = oldOuterResourceName;
            OldOuterResourceExternalId = oldOuterResourceExternalId;
            NewInnerResourceName = newInnerResourceName;
        }
    }
}