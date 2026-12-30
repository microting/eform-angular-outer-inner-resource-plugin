// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using OuterInnerResource.Pn.Abstractions;
using OuterInnerResource.Pn.Infrastructure.Models.ResourceTimeRegistrations;

namespace OuterInnerResource.Pn.Controllers
{
    [Authorize]
    public class ResourceTimeRegistrationsController : Controller
    {
        private readonly IResourceTimeRegistrationService _resourceTimeRegistrationService;
        
        public ResourceTimeRegistrationsController(IResourceTimeRegistrationService resourceTimeRegistrationService)
        {
            _resourceTimeRegistrationService = resourceTimeRegistrationService;
        }
        
        [HttpGet]
        [Route("api/outer-inner-resource-pn/resource-time-registrations/{lastRegistrationId}")]
        public async Task<OperationDataResult<ResourceTimeRegistrationsModel>> GetAllAreas(int lastRegistrationId)
        {
            return await _resourceTimeRegistrationService.GetAllRegistrations(lastRegistrationId);
        }
    }
}