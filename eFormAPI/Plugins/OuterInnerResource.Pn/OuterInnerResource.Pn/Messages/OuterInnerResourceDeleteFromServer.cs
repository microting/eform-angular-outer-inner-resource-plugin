// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace OuterInnerResource.Pn.Messages
{        

    public class OuterInnerResourceDeleteFromServer
    {
        public int OuterInnerResourceSiteId { get; protected set; }

        public OuterInnerResourceDeleteFromServer(int outerInnerResourceSiteId)
        {
            OuterInnerResourceSiteId = outerInnerResourceSiteId;
        }
    }
}