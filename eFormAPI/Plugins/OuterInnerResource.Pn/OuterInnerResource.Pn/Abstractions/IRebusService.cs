// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using Castle.Windsor;
using Rebus.Bus;

namespace OuterInnerResource.Pn.Abstractions
{
    public interface IRebusService
    {
        Task Start(string connectionString);
        IBus GetBus();
        WindsorContainer GetContainer();
    }
}