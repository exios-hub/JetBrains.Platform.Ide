// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.SolutionActivityTrackingComponent
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Tasks;
using JetBrains.UsageStatistics;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[SolutionComponent]
public class SolutionActivityTrackingComponent(
  ISolution solution,
  IActivityTrackingImpl activityTracking) : 
  ISolutionLoadTasksAsLateAsPossibleListener,
  ISolutionLoadTasksListenerBase
{
  public Task OnSolutionLoadAsLateAsPossibleAsync(
    OuterLifetime lifetime,
    ISolutionLoadTasksSchedulerThreading threading)
  {
    if (solution.SolutionOwner.IsRealSolutionOwner)
      activityTracking.EnsureSessionStarted();
    return Task.CompletedTask;
  }
}
