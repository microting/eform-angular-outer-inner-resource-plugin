// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using OuterInnerResource.Pn.Handlers;
using OuterInnerResource.Pn.Messages;
using Rebus.Handlers;

namespace OuterInnerResource.Pn.Installers
{
    public class RebusHandlerInstaller : IWindsorInstaller
    {
        public void Install(IWindsorContainer container, IConfigurationStore store)
        {
            container.Register(Component.For<IHandleMessages<OuterInnerResourceCreate>>().ImplementedBy<OuterInnerResourceCreateHandler>().LifestyleTransient());            
            container.Register(Component.For<IHandleMessages<OuterInnerResourceUpdate>>().ImplementedBy<OuterInnerResourceUpdateHandler>().LifestyleTransient());            
            container.Register(Component.For<IHandleMessages<OuterInnerResourceDelete>>().ImplementedBy<OuterInnerResourceDeleteHandler>().LifestyleTransient());            
            container.Register(Component.For<IHandleMessages<OuterInnerResourcePosteForm>>().ImplementedBy<OuterInnerResourcePosteFormHandler>().LifestyleTransient());            
            container.Register(Component.For<IHandleMessages<OuterInnerResourceDeleteFromServer>>().ImplementedBy<OuterInnerResourceDeleteFromServerHandler>().LifestyleTransient());            
        }
    }
}