// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ShellClientSessionManager
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Lifetimes;
using JetBrains.Rd;
using JetBrains.Util;
using System;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

[ShellComponent]
public class ShellClientSessionManager : ClientSessionManagerBase
{
  public ShellClientSessionManager(Lifetime lifetime, ILogger logger)
    : base(lifetime, logger)
  {
    this.CreateLocalShellSession(lifetime);
  }

  private void CreateLocalShellSession(Lifetime shellContainerLifetime)
  {
    LifetimeDefinition childContainersLtDef = ((Lifetime) ref shellContainerLifetime).CreateNested();
    ClientId localId = ClientId.LocalId;
    this.BracketWithClientIdAssert(shellContainerLifetime, (Action) (() => this.LocalSession.Value = (IClientSession) new ShellClientSession(childContainersLtDef, localId, ClientType.Local)), (Action) (() =>
    {
      childContainersLtDef.Terminate();
      this.LocalSession.Value = (IClientSession) null;
    }), localId);
  }
}
