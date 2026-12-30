// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eForm.Infrastructure.Constants;

namespace OuterInnerResource.Pn.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using Microting.eFormApi.BasePn.Abstractions;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using Microting.eFormOuterInnerResourceBase.Infrastructure.Data;
    using Abstractions;
    using Infrastructure.Models.ResourceTimeRegistrations;
    public class ResourceTimeRegistrationService : IResourceTimeRegistrationService
    {
        private readonly OuterInnerResourcePnDbContext _dbContext;
        private readonly IEFormCoreService _coreService;
        private readonly List<KeyValuePair<int, string>> _deviceUserNames;
        private readonly List<KeyValuePair<int, string>> _outerResourceNames;
        private readonly List<KeyValuePair<int, string>> _innerResourceNames;

        public ResourceTimeRegistrationService(OuterInnerResourcePnDbContext dbContext,
            IEFormCoreService coreService)
        {
            _dbContext = dbContext;
            _coreService = coreService;
            _deviceUserNames = new List<KeyValuePair<int, string>>();
            _outerResourceNames = new List<KeyValuePair<int, string>>();
            _innerResourceNames = new List<KeyValuePair<int, string>>();
        }

        public async Task<OperationDataResult<ResourceTimeRegistrationsModel>> GetAllRegistrations(int lastRegistrationId)
        {
            var core = await _coreService.GetCore();
            var sdkDbContext = core.DbContextHelper.GetDbContext();
            var sites = await sdkDbContext.Sites.Where(x => x.WorkflowState != Constants.WorkflowStates.Removed).ToListAsync();
            var resourceTimeRegistrationsModel = new ResourceTimeRegistrationsModel
            {
                ResourceTimeRegistrationModels = new List<ResourceTimeRegistrationModel>()
            };

            var results = await _dbContext.ResourceTimeRegistrations.AsNoTracking()
                .Where(x => x.Id > lastRegistrationId)
                .Where(x => x.WorkflowState != Constants.WorkflowStates.Removed)
                .Take(10)
                .OrderBy(x => x.Id)
                .ToListAsync();
            foreach (var resourceTimeRegistration in results)
            {
                var registration = new ResourceTimeRegistrationModel()
                {
                    DoneAt = resourceTimeRegistration.DoneAt,
                    DoneByDeviceUserId = sites.Any(x => x.Id == resourceTimeRegistration.SDKSiteId)
                        ? (int)sites.Single(x => x.Id == resourceTimeRegistration.SDKSiteId).MicrotingUid
                        : resourceTimeRegistration.SDKSiteId,
                    DoneByDeviceUserName = "",
                    Id = resourceTimeRegistration.Id,
                    InnerResourceId = resourceTimeRegistration.InnerResourceId,
                    InnerResourceName = "",
                    OuterResourceId = resourceTimeRegistration.OuterResourceId,
                    OuterResourceName = "",
                    SdkCaseId = resourceTimeRegistration.SDKCaseId,
                    TimeInSeconds = resourceTimeRegistration.TimeInSeconds
                };

                if (_deviceUserNames.Any(x => x.Key == registration.DoneByDeviceUserId))
                {
                    registration.DoneByDeviceUserName =
                        _deviceUserNames.First(x => x.Key == registration.DoneByDeviceUserId).Value;
                }
                else
                {
                    try
                    {
                        registration.DoneByDeviceUserName = _coreService.GetCore().Result.SiteRead(registration.DoneByDeviceUserId)?.Result.SiteName;
                        _deviceUserNames.Add(new KeyValuePair<int, string>(registration.DoneByDeviceUserId, registration.DoneByDeviceUserName));
                    }
                    catch
                    {
                        // ignored
                    }
                }

                if (_outerResourceNames.Any(x => x.Key == registration.OuterResourceId))
                {
                    registration.OuterResourceName =
                        _outerResourceNames.First(x => x.Key == registration.OuterResourceId).Value;
                }
                else
                {
                    registration.OuterResourceName =
                        _dbContext.OuterResources.First(x => x.Id == registration.OuterResourceId).Name;
                    _outerResourceNames.Add(new KeyValuePair<int, string>(registration.OuterResourceId, registration.OuterResourceName));
                }

                if (_innerResourceNames.Any(x => x.Key == registration.InnerResourceId))
                {
                    registration.InnerResourceName =
                        _innerResourceNames.First(x => x.Key == registration.InnerResourceId).Value;
                }
                else
                {
                    registration.InnerResourceName =
                        _dbContext.InnerResources.First(x => x.Id == registration.InnerResourceId).Name;
                    _innerResourceNames.Add(new KeyValuePair<int, string>(registration.InnerResourceId, registration.InnerResourceName));
                }
                resourceTimeRegistrationsModel.ResourceTimeRegistrationModels.Add(registration);

            }

            if (results.Count > 0)
            {
                resourceTimeRegistrationsModel.LastResourceTimeRegistrationId = results.Last().Id;
            }

            return new OperationDataResult<ResourceTimeRegistrationsModel>(true, resourceTimeRegistrationsModel);
        }
    }
}