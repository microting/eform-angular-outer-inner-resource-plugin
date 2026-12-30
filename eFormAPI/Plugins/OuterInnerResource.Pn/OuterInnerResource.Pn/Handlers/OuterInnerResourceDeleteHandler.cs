// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.


using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eFormCore;
using Microting.eFormOuterInnerResourceBase.Infrastructure.Data;
using OuterInnerResource.Pn.Infrastructure.Helpers;
using OuterInnerResource.Pn.Infrastructure.Models.InnerResources;
using OuterInnerResource.Pn.Infrastructure.Models.OuterResources;
using OuterInnerResource.Pn.Messages;
using Microsoft.EntityFrameworkCore;
using Rebus.Handlers;

namespace OuterInnerResource.Pn.Handlers
{
    using OuterInnerResource = Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities.OuterInnerResource;

    public class OuterInnerResourceDeleteHandler : IHandleMessages<OuterInnerResourceDelete>
    {    
        private readonly Core _core;
        private readonly OuterInnerResourcePnDbContext _dbContext;        
        
        public OuterInnerResourceDeleteHandler(Core core, DbContextHelper dbContextHelper)
        {
            _core = core;
            _dbContext = dbContextHelper.GetDbContext();
        }
        
        #pragma warning disable 1998
        public async Task Handle(OuterInnerResourceDelete message)
        {            
            if (message.InnerResourceModel != null)
            {
                await DeleteFromInnerResource(message.InnerResourceModel);
            }
            else
            {
                await DeleteFromOuterResource(message.OuterResourceModel);
            }     
        }

        private async Task DeleteFromInnerResource(InnerResourceModel innerResourceModel)
        {
            var outerInnerResources =  await _dbContext.OuterInnerResources
                .Where(x => x.InnerResourceId == innerResourceModel.Id)
                .ToListAsync();
            await DeleteRelationships(outerInnerResources);
        }

        private async Task DeleteFromOuterResource(OuterResourceModel outerResourceModel)
        {
            var outerInnerResources = _dbContext.OuterInnerResources
                .Where(x => x.OuterResourceId == outerResourceModel.Id)
                .ToList();
            await DeleteRelationships(outerInnerResources);

        }

        private async Task DeleteRelationships(IEnumerable<OuterInnerResource> outerInnerResources)
        {
            foreach (var outerInnerResource in outerInnerResources)
            {
                var outerInnerResourceSites = _dbContext.OuterInnerResourceSites.Where(x => x.OuterInnerResourceId == outerInnerResource.Id);
                var numSites = outerInnerResourceSites.Count();
                var sitesDeleted = 0;
                foreach (var outerInnerResourceSite in outerInnerResourceSites.Where(x => x.MicrotingSdkCaseId != null))
                {
                    try
                    {
                        var result = await _core.CaseDelete((int)outerInnerResourceSite.MicrotingSdkCaseId);
                        if (result)
                        {
                            await outerInnerResourceSite.Delete(_dbContext);
                            sitesDeleted += 1;
                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }

                if (numSites == sitesDeleted)
                {
                    await outerInnerResource.Delete(_dbContext);
                }
            }
        }
    }
}