// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using OuterInnerResource.Pn.Infrastructure.Models.OuterResources;

namespace OuterInnerResource.Pn.Abstractions
{
    public interface IOuterResourceService
    {
        Task<OperationResult> Create(OuterResourceModel model);
        Task<OperationResult> Delete(int outerResourceId);
        Task<OperationDataResult<OuterResourcesModel>> Index(OuterResourceRequestModel requestModel);
        Task<OperationDataResult<OuterResourceModel>> Get(int id);
        Task<OperationResult> Update(OuterResourceModel model);
    }
}