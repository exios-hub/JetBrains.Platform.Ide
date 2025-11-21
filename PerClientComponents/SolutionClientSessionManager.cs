// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.SolutionClientSessionManager
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Rd;
using JetBrains.Util;
using System;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

[SolutionComponent]
public class SolutionClientSessionManager : ClientSessionManagerBase
{
  public SolutionClientSessionManager(
    Lifetime lifetime,
    ILogger logger,
    ISolution solution,
    ShellClientSessionManager shellClientSessionManager)
    : base(lifetime, logger)
  {
    SolutionClientSessionManager clientSessionManager = this;
    ReactiveEx.AdviseNotNull<IClientSession>((ISource<IClientSession>) shellClientSessionManager.LocalSession, lifetime, (Action<IClientSession>) (localShellSession => ReactiveEx.WhenTrue((IReadonlyProperty<bool>) ClientSessionManagerBase.GetInitializationPropertyFrom(localShellSession), lifetime, (Action<Lifetime>) (_ => clientSessionManager.CreateLocalSolutionSession(lifetime, solution, localShellSession)))));
  }

  private void CreateLocalSolutionSession(
    Lifetime solutionContainerLifetime,
    ISolution solution,
    IClientSession localShellSession)
  {
    Lifetime containersLifetimeFrom = ClientSessionManagerBase.GetChildContainersLifetimeFrom(localShellSession);
    LifetimeDefinition lifetimeDefinition = Lifetime.DefineIntersection(solutionContainerLifetime, containersLifetimeFrom);
    LifetimeDefinition childContainersLtDef = Lifetime.Define(lifetimeDefinition.Lifetime, (string) null, (Action<LifetimeDefinition>) null);
    ClientId clientId = localShellSession.ClientId;
    this.BracketWithClientIdAssert(lifetimeDefinition.Lifetime, (Action) (() => this.LocalSession.Value = (IClientSession) new SolutionClientSession(childContainersLtDef, clientId, localShellSession.ClientType, solution)), (Action) (() =>
    {
      childContainersLtDef.Terminate();
      this.LocalSession.Value = (IClientSession) null;
    }), clientId);
  }
}
