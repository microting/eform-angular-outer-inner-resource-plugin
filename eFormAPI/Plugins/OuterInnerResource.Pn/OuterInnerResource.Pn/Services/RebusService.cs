// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Castle.MicroKernel.Registration;
using Castle.Windsor;
using eFormCore;
using Microting.eForm.Dto;
using Microting.eFormApi.BasePn.Abstractions;
using Microting.eFormOuterInnerResourceBase.Infrastructure.Data;
using Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Factories;
using OuterInnerResource.Pn.Abstractions;
using OuterInnerResource.Pn.Infrastructure.Helpers;
using OuterInnerResource.Pn.Installers;
using Rebus.Bus;

namespace OuterInnerResource.Pn.Services
{
    public class RebusService : IRebusService
    {
        private IBus _bus;
        private IWindsorContainer _container;
        private string _connectionString;
        private readonly IEFormCoreService _coreHelper;
        private DbContextHelper _dbContextHelper;


        public RebusService(IEFormCoreService coreHelper)
        {
            //_dbContext = dbContext;
            _coreHelper = coreHelper;
            _container = new WindsorContainer();
        }

        public async Task Start(string connectionString)
        {
            _connectionString = connectionString;

            Core core = await _coreHelper.GetCore();
            _connectionString = connectionString;
            var dbPrefix = Regex.Match(_connectionString, @"Database=(\d*)_").Groups[1].Value;
            var rabbitmqHost = core.GetSdkSetting(Settings.rabbitMqHost).GetAwaiter().GetResult();
            Console.WriteLine($"rabbitmqHost: {rabbitmqHost}");
            var rabbitMqUser = core.GetSdkSetting(Settings.rabbitMqUser).GetAwaiter().GetResult();
            Console.WriteLine($"rabbitMqUser: {rabbitMqUser}");
            var rabbitMqPassword = core.GetSdkSetting(Settings.rabbitMqPassword).GetAwaiter().GetResult();
            _dbContextHelper = new DbContextHelper(connectionString);
            _container.Register(Component.For<Core>().Instance(core));
            _container.Register(Component.For<DbContextHelper>().Instance(_dbContextHelper));
            _container.Install(
                new RebusHandlerInstaller()
                , new RebusInstaller(dbPrefix, connectionString, 1, 1, rabbitMqUser, rabbitMqPassword, rabbitmqHost)
            );

            _bus = _container.Resolve<IBus>();
        }

        public IBus GetBus()
        {
            return _bus;
        }

        private OuterInnerResourcePnDbContext GetContext()
        {
            OuterInnerResourcePnContextFactory contextFactory = new OuterInnerResourcePnContextFactory();
            return contextFactory.CreateDbContext(new[] {_connectionString});

        }

        public WindsorContainer GetContainer()
        {
            return (WindsorContainer)_container;
        }
    }
}