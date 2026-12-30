// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure.Constants;
using Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;
using NUnit.Framework;

namespace MachineArea.Pn.Test
{
    [TestFixture]
    public class OuterResourcesUTest : DbTestFixture
    {
        [Test]
        public async Task OuterResource_Save_DoesSave()
        {
           // Arrange
            OuterResource newOuterResource = new OuterResource()
            {
                Name = Guid.NewGuid().ToString()
            };
            // Act
            await newOuterResource.Create(DbContext);

            OuterResource area = DbContext.OuterResources.AsNoTracking().First();
            List<OuterResource> areaList = DbContext.OuterResources.AsNoTracking().ToList();
            List<OuterResourceVersion> versionList = DbContext.OuterResourceVersions.AsNoTracking().ToList();

            // Assert
            Assert.That(area, Is.Not.Null);
            Assert.That(areaList.Count, Is.EqualTo(1));
            Assert.That(versionList.Count, Is.EqualTo(1));

            Assert.That(area.Name, Is.EqualTo(newOuterResource.Name));
        }

        [Test]
        public async Task OuterResource_Update_DoesUpdate()
        {
            // Arrange
            OuterResource area = new OuterResource
            {
                Name = Guid.NewGuid().ToString()
            };

            await area.Create(DbContext);

            //Act

            var newName = Guid.NewGuid().ToString();

            area.Name = newName;
            await area.Update(DbContext);

            OuterResource dbOuterResource = DbContext.OuterResources.AsNoTracking().First();
            List<OuterResource> areaList = DbContext.OuterResources.AsNoTracking().ToList();
            List<OuterResourceVersion> versionList = DbContext.OuterResourceVersions.AsNoTracking().ToList();

            //Assert

            Assert.That(dbOuterResource, Is.Not.Null);
            Assert.That(areaList.Count, Is.EqualTo(1));
            Assert.That(versionList.Count, Is.EqualTo(2));

            Assert.That(dbOuterResource.Name, Is.EqualTo(newName));
        }

        [Test]
        public async Task OuterResource_UpdateBinding_DoesUpdate()
        {
            // Arrange
            InnerResource machine = new InnerResource
            {
                Name = Guid.NewGuid().ToString()
            };

            OuterResource area = new OuterResource
            {
                Name = Guid.NewGuid().ToString()
            };

            DbContext.InnerResources.Add(machine);
            DbContext.OuterResources.Add(area);
            DbContext.SaveChanges();

            //Act
            OuterResource selectedOuterResource = new OuterResource
            {
                Name = Guid.NewGuid().ToString(),
                Id = area.Id,
                OuterInnerResources = new List<Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities.OuterInnerResource>()
                {
                    new Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities.OuterInnerResource()
                    {
                        OuterResourceId = area.Id,
                        InnerResourceId = machine.Id
                    }
                }
            };

            await selectedOuterResource.Update(DbContext);

            //Assert
            Assert.That(machine.Id, Is.EqualTo(selectedOuterResource.OuterInnerResources.First().InnerResourceId));

        }

        [Test]
        public async Task OuterResource_Delete_DoesDelete()
        {
            //Arrange
            OuterResource area = new OuterResource
            {
                Name = Guid.NewGuid().ToString()
            };

            await area.Create(DbContext);

            //Act
            await area.Delete(DbContext);

            OuterResource dbOuterResource = DbContext.OuterResources.AsNoTracking().First();
            List<OuterResource> areaList = DbContext.OuterResources.AsNoTracking().ToList();
            List<OuterResourceVersion> versionList = DbContext.OuterResourceVersions.AsNoTracking().ToList();

            // Assert

            Assert.That(dbOuterResource, Is.Not.Null);
            Assert.That(areaList.Count, Is.EqualTo(1));
            Assert.That(versionList.Count, Is.EqualTo(2));

            Assert.That(Constants.WorkflowStates.Removed, Is.EqualTo(dbOuterResource.WorkflowState));
        }
    }
}