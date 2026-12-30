// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.Extensions.Localization;
using Microting.eFormApi.BasePn.Localization.Abstractions;
using OuterInnerResource.Pn.Abstractions;

namespace OuterInnerResource.Pn.Services
{
    public class OuterInnerResourceLocalizationService(IEformLocalizerFactory factory)
        : IOuterInnerResourceLocalizationService
    {
        private readonly IStringLocalizer _localizer = factory.Create(typeof(EformOuterInnerResourcePlugin));
 
        // ReSharper disable once SuggestBaseTypeForParameter

        public string GetString(string key)
        {
            LocalizedString str = _localizer[key];
            return str.Value;
        }

        public string GetString(string format, params object[] args)
        {
            LocalizedString message = _localizer[format];
            if (message?.Value == null)
            {
                return null;
            }

            return string.Format(message.Value, args);
        }
    }
}
