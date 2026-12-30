// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace OuterInnerResource.Pn.Abstractions
{
    public interface IOuterInnerResourceLocalizationService
    {
        string GetString(string key);
        string GetString(string format, params object[] args);
    }
}