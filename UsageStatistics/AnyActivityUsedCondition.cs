// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.AnyActivityUsedCondition
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.ActivityTrackingNew;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using System;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

public sealed class AnyActivityUsedCondition : IActivityUsageCondition
{
  [NotNull]
  private readonly IActivityUsageCondition[] myActivityUsageConditions;

  public AnyActivityUsedCondition(
    [NotNull] params IActivityUsageCondition[] activityUsageConditions)
  {
    this.myActivityUsageConditions = activityUsageConditions;
  }

  public Lifetime Advise(
    Lifetime lifetime,
    IUsageStatisticsCounters statisticsCounters,
    Action action)
  {
    Assertion.AssertNotNull((object) statisticsCounters, nameof (statisticsCounters));
    Assertion.AssertNotNull((object) action, nameof (action));
    if (this.myActivityUsageConditions.Length == 0)
      return Lifetime.Terminated;
    if (this.myActivityUsageConditions.Length == 1)
      return this.myActivityUsageConditions[0].Advise(lifetime, statisticsCounters, action);
    bool isAnyUsed = false;
    Lifetime[] lifetimeArray = new Lifetime[this.myActivityUsageConditions.Length];
    for (int index = 0; index < this.myActivityUsageConditions.Length; ++index)
      lifetimeArray[index] = this.myActivityUsageConditions[index].Advise(lifetime, statisticsCounters, new Action(MarkAnyUsed));
    LifetimeDefinition lifetimeDefinition = Lifetime.DefineIntersection(lifetimeArray);
    Lifetime lifetime1 = lifetimeDefinition.Lifetime;
    if (((Lifetime) ref lifetime1).IsNotAlive)
    {
      if (isAnyUsed)
        action();
    }
    else
    {
      Lifetime lifetime2 = lifetimeDefinition.Lifetime;
      ((Lifetime) ref lifetime2).OnTermination((Action) (() =>
      {
        if (!isAnyUsed)
          return;
        action();
      }));
    }
    return lifetimeDefinition.Lifetime;

    void MarkAnyUsed() => isAnyUsed = true;
  }
}
