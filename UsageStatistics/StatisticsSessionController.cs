// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.StatisticsSessionController
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.UsageStatistics;
using System;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[SolutionComponent]
public class StatisticsSessionController
{
  public StatisticsSessionController(
    Lifetime lifetime,
    ISolutionOwner solutionOwner,
    ActivityTracking activityTrackingImpl)
  {
    if (!solutionOwner.IsRealSolutionOwner)
      return;
    ((ISignal<bool>) solutionOwner.SolutionManagerEvents.BeforeSolutionClosed).Advise(lifetime, (Action<bool>) (b => activityTrackingImpl.StopSession()));
  }
}
