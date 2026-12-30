// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Microting.eFormOuterInnerResourceBase.Infrastructure.Data;
using Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Factories;
using NUnit.Framework;

namespace MachineArea.Pn.Test
{
    [TestFixture]
    public abstract class DbTestFixture
    {

        protected OuterInnerResourcePnDbContext DbContext;
        protected string ConnectionString;

        //public RentableItemsPnDbAnySql db;

        public void GetContext(string connectionStr)
        {
            OuterInnerResourcePnContextFactory contextFactory = new OuterInnerResourcePnContextFactory();
            DbContext = contextFactory.CreateDbContext(new[] {connectionStr});

            DbContext.Database.Migrate();
            DbContext.Database.EnsureCreated();
        }

        [SetUp]
        public void Setup()
        {
            ConnectionString = @"Server = localhost; port = 3306; Database = outer-inner-resource-pn-tests; user = root;password=secretpassword; Convert Zero Datetime = true;";

            GetContext(ConnectionString);

            DbContext.Database.SetCommandTimeout(300);

            try
            {
                ClearDb();
            }
            catch
            {
                DbContext.Database.Migrate();
            }

            DoSetup();
        }

        [TearDown]
        public void TearDown()
        {

            ClearDb();

            DbContext.Dispose();
        }

        private void ClearDb()
        {
            List<string> modelNames = new List<string>
            {
                "OuterResources",
                "OuterResourceVersions",
                "InnerResources",
                "InnerResourceVersions",
                "OuterInnerResources",
                "OuterInnerResourceVersions",
                "ResourceTimeRegistrations",
                "ResourceTimeRegistrationVersions",
                "PluginConfigurationValues",
                "PluginConfigurationValueVersions"
            };

            bool firstRunNotDone = true;

            foreach (var modelName in modelNames)
            {
                try
                {
                    if (firstRunNotDone)
                    {
                        DbContext.Database.ExecuteSqlRaw(
                            $"SET FOREIGN_KEY_CHECKS = 0;TRUNCATE `{modelName}`");
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message == "Unknown database 'outer-inner-resource-pn-tests'")
                    {
                        firstRunNotDone = false;
                    }
                    else
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }
        public virtual void DoSetup() { }

    }
}