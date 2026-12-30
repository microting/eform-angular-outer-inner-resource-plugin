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
    public class InnerResourcesUTest : DbTestFixture
    {
        [Test]
        public async Task Machine_Save_DoesSave()
        {
            // Arrange
            InnerResource newInnerResource = new InnerResource
            {
                Name = Guid.NewGuid().ToString()
            };

            // Act
            await newInnerResource.Create(DbContext);

            InnerResource innerResource = DbContext.InnerResources.AsNoTracking().First();
            List<InnerResource> innerResourceList = DbContext.InnerResources.AsNoTracking().ToList();
            List<InnerResourceVersion> versionList = DbContext.InnerResourceVersions.AsNoTracking().ToList();

            // Assert
            Assert.That(innerResource, Is.Not.Null);
            Assert.That(innerResourceList.Count, Is.EqualTo(1));
            Assert.That(versionList.Count, Is.EqualTo(1));

            Assert.That(innerResource.Name, Is.EqualTo(newInnerResource.Name));
        }

        [Test]
        public async Task Machine_Update_DoesUpdate()
        {
            // Arrange
            InnerResource innerResource = new InnerResource
            {
                Name = Guid.NewGuid().ToString()
            };

            await innerResource.Create(DbContext);

            //Act
            var newName = Guid.NewGuid().ToString();
            innerResource.Name = newName;

            await innerResource.Update(DbContext);

            InnerResource dbInnerResource = DbContext.InnerResources.AsNoTracking().First();
            List<InnerResource> innerResourceList = DbContext.InnerResources.AsNoTracking().ToList();
            List<InnerResourceVersion> versionList = DbContext.InnerResourceVersions.AsNoTracking().ToList();

            //Assert

            Assert.That(dbInnerResource, Is.Not.Null);
            Assert.That(innerResourceList.Count, Is.EqualTo(1));
            Assert.That(versionList.Count, Is.EqualTo(2));

            Assert.That(dbInnerResource.Name, Is.EqualTo(newName));

        }

        [Test]
        public async Task Machine_UpdateBinding_DoesUpdate()
        {
            // Arrange
            InnerResource innerResource = new InnerResource
            {
                Name = Guid.NewGuid().ToString()
            };

            OuterResource area = new OuterResource
            {
                Name = Guid.NewGuid().ToString()
            };

            DbContext.InnerResources.Add(innerResource);
            DbContext.OuterResources.Add(area);
            DbContext.SaveChanges();

            //Act
            InnerResource selectedInnerResource = new InnerResource
            {
                Name = Guid.NewGuid().ToString(),
                Id = innerResource.Id,
                OuterInnerResources = new List<Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities.OuterInnerResource>()
                {
                    new Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities.OuterInnerResource()
                    {
                        OuterResourceId = area.Id,
                        InnerResourceId = innerResource.Id
                    }
                }
            };

            await selectedInnerResource.Update(DbContext);

            //Assert
            Assert.That(area.Id, Is.EqualTo(selectedInnerResource.OuterInnerResources.First().OuterResourceId));

        }

        [Test]
        public async Task Machine_Delete_DoesDelete()
        {
            //Arrange
            InnerResource innerResource = new InnerResource
            {
                Name = Guid.NewGuid().ToString()
            };

            // DbContext.InnerResources.Add(innerResource);
            // DbContext.SaveChanges();
            await innerResource.Create(DbContext);

            //Act
            // InnerResource selectedInnerResource = new InnerResource
            // {
            //     Name = innerResource.Name,
            //     Id = innerResource.Id
            // };

            await innerResource.Delete(DbContext);

            InnerResource dbInnerResource = DbContext.InnerResources.AsNoTracking().First();
            List<InnerResource> innerResourceList = DbContext.InnerResources.AsNoTracking().ToList();
            List<InnerResourceVersion> versionList = DbContext.InnerResourceVersions.AsNoTracking().ToList();

            // Assert
            Assert.That(dbInnerResource, Is.Not.Null);
            Assert.That(innerResourceList.Count, Is.EqualTo(1));
            Assert.That(versionList.Count, Is.EqualTo(2));

            Assert.That(Constants.WorkflowStates.Removed, Is.EqualTo(dbInnerResource.WorkflowState));
        }
    }
}