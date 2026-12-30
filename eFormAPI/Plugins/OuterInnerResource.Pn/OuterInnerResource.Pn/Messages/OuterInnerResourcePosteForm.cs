// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace OuterInnerResource.Pn.Messages
{
    public class OuterInnerResourcePosteForm
    {
        public int OuterInnerResourceSiteId { get; protected set; }
        public int SdkeFormId { get; protected set; }

        public OuterInnerResourcePosteForm(int outerInnerResourceSiteId, int sdkeFormId)
        {
            OuterInnerResourceSiteId = outerInnerResourceSiteId;
            SdkeFormId = sdkeFormId;
        }
    }
}