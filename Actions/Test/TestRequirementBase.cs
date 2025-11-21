// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Actions.Test.TestRequirementBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Handlers;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.Actions.Test;

public abstract class TestRequirementBase : IActionRequirement
{
  private const int RequirementExecutionTimeoutMs = 100;
  private readonly int myOrder;
  private readonly IShellLocks myShellLocks;
  private readonly ILogger myLogger;
  private int myAttemptCounter;

  protected TestRequirementBase(
    Lifetime lifetime,
    ILogger logger,
    IShellLocks shellLocks,
    int order)
  {
    this.myLogger = logger;
    this.myShellLocks = shellLocks;
    this.Lifetime = lifetime;
    this.myOrder = Math.Max(order, 1);
    this.myAttemptCounter = order == 0 ? 1 : 0;
    this.Done = (ISignal<RequirementState>) new Signal<RequirementState>(lifetime, this.GetType().Name + "::FakeDone");
    this.Description = this.GetType().Name;
  }

  public bool IsReady
  {
    get
    {
      bool isReady = this.myAttemptCounter != 0 && this.myAttemptCounter % this.myOrder == 0;
      ILoggerEx.Verbose<bool>(this.myLogger, "IsReady -> {0}", isReady);
      return isReady;
    }
  }

  public void GetReady()
  {
    ILoggerEx.Verbose(this.myLogger, "GetReady started");
    Lifetime lifetime = this.Lifetime;
    if (((Lifetime) ref lifetime).IsNotAlive)
    {
      ILoggerEx.Verbose(this.myLogger, "GetReady cancelled, Lifetime.IsNotAlive");
    }
    else
    {
      int elementModuloOrder = ++this.myAttemptCounter % this.myOrder;
      ILoggerEx.Verbose<int>(this.myLogger, "GetReady start async elementModuloOrder={0}", elementModuloOrder);
      IThreadingEx.QueueAt((IThreading) this.myShellLocks, OuterLifetime.op_Implicit(this.Lifetime), "Requirement signal fire", TimeSpan.FromMilliseconds(100.0), (Action) (() =>
      {
        IShellLocksEx.UndoUsingReadLock undoUsingReadLock = IShellLocksEx.UsingReadLock(this.myShellLocks, "Src\\Actions\\Test\\TestRequirement.cs", nameof (GetReady));
        try
        {
          RequirementState requirementState = elementModuloOrder == 0 ? (RequirementState) 1 : (RequirementState) 2;
          ILoggerEx.Verbose<RequirementState>(this.myLogger, "GetReady Fire {0}", requirementState);
          this.Done.Fire(requirementState);
        }
        finally
        {
          ((IShellLocksEx.UndoUsingReadLock) ref undoUsingReadLock).Dispose();
        }
      }));
    }
  }

  public ISignal<RequirementState> Done { get; }

  public Lifetime Lifetime { get; }

  public string Description { get; }
}
