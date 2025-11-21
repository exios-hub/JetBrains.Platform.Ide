// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.SolutionClientSession
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Rd;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

public class SolutionClientSession : ClientSessionBase, ISolutionClientSession, IClientSession
{
  private SolutionPerClientComponents? myContainer;

  public SolutionClientSession(
    LifetimeDefinition ltDef,
    ClientId id,
    ClientType type,
    ISolution solution)
    : base(ltDef)
  {
    this.ClientId = id;
    this.ClientType = type;
    this.Solution = solution;
  }

  public override Lifetime Lifetime { get; internal set; } = Lifetime.Terminated;

  public override ClientId ClientId { get; }

  public override ClientType ClientType { get; }

  public ISolution Solution { get; }

  public SolutionPerClientComponents Container
  {
    get
    {
      return this.myContainer != null ? this.myContainer : throw new InvalidOperationException("Trying to access solution client session's component container before it was set");
    }
    set
    {
      if (this.myContainer == null)
        this.myContainer = value;
      else
        ILoggerEx.Warn(Logger.GetLogger(this.GetType()), "Trying to set component container for the solution client session though it's already initialized");
    }
  }

  public IShellClientSession ShellClientSession
  {
    get => this.Container.GetComponent<IShellClientSession>();
  }

  public override TComponent GetComponent<TComponent>()
  {
    return this.Container.GetComponent<TComponent>(this.ClientId);
  }

  public override TComponent? TryGetComponent<TComponent>()
  {
    return this.Container.TryGetComponent<TComponent>(this.ClientId);
  }

  public override IEnumerable<TComponent> GetComponents<TComponent>()
  {
    return this.Container.GetComponents<TComponent>(this.ClientId).Distinct<TComponent>();
  }
}
