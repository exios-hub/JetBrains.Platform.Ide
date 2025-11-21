// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Actions.Test.TestRequirementWithQueueingWriteActivityAfterDone
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Handlers;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Platform.RdFramework.Actions.Backend;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.Actions.Test;

[ZoneMarker]
[ShellComponent]
public class TestRequirementWithQueueingWriteActivityAfterDone : 
  IActionRequirement,
  IRequire<IRdActionsBackendZone>
{
  private const int Order = 2;
  private readonly ILogger myLogger;
  private readonly IShellLocks myShellLocks;
  private int myAttemptCounter;

  public TestRequirementWithQueueingWriteActivityAfterDone(
    Lifetime lifetime,
    ILogger logger,
    IShellLocks shellLocks)
  {
    this.Lifetime = lifetime;
    this.myLogger = logger;
    this.myShellLocks = shellLocks;
    this.Done = (ISignal<RequirementState>) new Signal<RequirementState>(lifetime, this.GetType().Name + "::FakeDone");
    this.Description = this.GetType().Name;
  }

  public bool IsReady
  {
    get
    {
      bool isReady = this.myAttemptCounter != 0 && this.myAttemptCounter % 2 == 0;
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
      ILoggerEx.Verbose(this.myLogger, "GetReady start async");
      IShellLocksEx.QueueReadLock(this.myShellLocks, OuterLifetime.op_Implicit(this.Lifetime), "Requirement's finished successfully", (Action) (() =>
      {
        int num = ++this.myAttemptCounter % 2;
        ILoggerEx.Verbose<int>(this.myLogger, "GetReady async elementModulo2={0}", num);
        if (num != 0)
          IThreadingEx.Queue((IThreading) this.myShellLocks, OuterLifetime.op_Implicit(this.Lifetime), "Test write activity after requirement's done.", (Action) (() =>
          {
            IShellLocksEx.UndoUsingWriteLock undoUsingWriteLock = IShellLocksEx.UsingWriteLock(this.myShellLocks, "Src\\Actions\\Test\\TestActionWithAcquiringWriteLockBeforeHandshake.cs", nameof (GetReady));
            try
            {
              ILoggerEx.Verbose(this.myLogger, "GetReady async writelock");
            }
            finally
            {
              ((IShellLocksEx.UndoUsingWriteLock) ref undoUsingWriteLock).Dispose();
            }
          }), "Src\\Actions\\Test\\TestActionWithAcquiringWriteLockBeforeHandshake.cs", nameof (GetReady));
        ILoggerEx.Verbose<RequirementState>(this.myLogger, "GetReady Fire {0}", (RequirementState) 1);
        this.Done.Fire((RequirementState) 1);
      }), "Src\\Actions\\Test\\TestActionWithAcquiringWriteLockBeforeHandshake.cs", nameof (GetReady));
    }
  }

  public ISignal<RequirementState> Done { get; }

  public Lifetime Lifetime { get; }

  public string Description { get; }
}
