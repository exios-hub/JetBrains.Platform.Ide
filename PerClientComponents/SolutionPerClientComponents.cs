// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.SolutionPerClientComponents
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Components;
using JetBrains.Application.Environment;
using JetBrains.Application.Threading;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.IDE.Resources;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Impl;
using JetBrains.ProjectModel.Tasks;
using JetBrains.Rd;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

[SolutionComponent]
public class SolutionPerClientComponents(
  Lifetime lifetime,
  ILogger logger,
  SolutionElement solution,
  IClientSessionManager clientSessionManager,
  ShellPartCatalogSet catalogueSet,
  IComponentContainer parentContainer,
  ShellPerClientComponents shellPerClientComponents,
  IThreading shellLocks,
  ISolutionLoadTasksScheduler taskScheduler) : 
  PerClientComponentsBase<SolutionPerClientComponentAttribute>(lifetime, logger, shellLocks, clientSessionManager, catalogueSet, parentContainer, (Func<ClientId, IInitializationStrategy>) (clientId => !ClientIdEx.IsLocal(clientId) ? (IInitializationStrategy) null : solution.SolutionInstance.InitializationStrategy), (Action<ComponentContainer>) (container =>
  {
    IComponentContainer container1 = shellPerClientComponents.TryGetContainer();
    if (container1 == null)
      return;
    DelegatingContainer.ChainTo(container, container1);
  }), (Action<ComponentContainer, IInitializationStrategy, ClientSessionBase>) ((_, strategy, solutionClientSession) =>
  {
    solutionClientSession.IsInitialized.Value = true;
    if (strategy == null)
      return;
    ISolutionLoadTasksBarrierCookie waitForSolutionPerClientComponents = taskScheduler.SetTasksBarrier(typeof (SolutionPerClientComponents), SolutionLoadTaskKinds.SolutionContainerComposed, Strings.WaitSolutionPerClientComponentsCompose_Text);
    InitializationStrategyEx.WaitOnce(strategy, (Action) (() => waitForSolutionPerClientComponents.Dispose()), lifetime, "WaitFor_VsSolutionPerClientComponentContainer.Compose");
  }))
{
  protected override void PrepareSession(Lifetime clientLifetime, IClientSession session)
  {
    if (session is SolutionClientSession solutionClientSession)
    {
      solutionClientSession.Lifetime = clientLifetime;
      solutionClientSession.Container = this;
    }
    else
    {
      ILogger logger = this.Logger;
      ILogger ilogger = logger;
      bool flag;
      JetLogErrorInterpolatedStringHandler interpolatedStringHandler = new JetLogErrorInterpolatedStringHandler(28, 3, (ILog) logger, ref flag);
      if (flag)
      {
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<IClientSession>(session);
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" is expected to be ");
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<Type>(typeof (ISolutionClientSession));
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" but was ");
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<Type>(session.GetType());
      }
      ref JetLogErrorInterpolatedStringHandler local = ref interpolatedStringHandler;
      ILoggerEx.Error(ilogger, ref local);
    }
  }
}
