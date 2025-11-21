// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.AllActivitiesUsedCondition
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.ActivityTrackingNew;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using System;
using System.Threading;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

public sealed class AllActivitiesUsedCondition : IActivityUsageCondition
{
  [NotNull]
  private readonly IActivityUsageCondition[] myActivityUsageConditions;

  [CanBeNull]
  public Action<IActivityUsageCondition> WhenSome { get; set; }

  public AllActivitiesUsedCondition(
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
    int conditionsCount = this.myActivityUsageConditions.Length;
    if (conditionsCount == 0)
      return Lifetime.Terminated;
    if (conditionsCount == 1)
      return this.myActivityUsageConditions[0].Advise(lifetime, statisticsCounters, action);
    int usedCount = 0;
    int terminatedCount = 0;
    LifetimeDefinition subscription = Lifetime.Define(lifetime, "AdviseAllActivitiesUsed", (Action<LifetimeDefinition>) null);
    foreach (IActivityUsageCondition activityUsageCondition in this.myActivityUsageConditions)
    {
      IActivityUsageCondition usageCondition = activityUsageCondition;
      Lifetime lifetime1 = usageCondition.Advise(lifetime, statisticsCounters, (Action) (() =>
      {
        Interlocked.Increment(ref usedCount);
        Action<IActivityUsageCondition> whenSome = this.WhenSome;
        if (whenSome == null)
          return;
        whenSome(usageCondition);
      }));
      if (!((Lifetime) ref lifetime1).TryOnTermination(new Action(OnConditionSubscriptionTerminated)))
        OnConditionSubscriptionTerminated();
    }
    return subscription.Lifetime;

    void OnConditionSubscriptionTerminated()
    {
      if (Interlocked.Increment(ref terminatedCount) != conditionsCount)
        return;
      if (usedCount >= conditionsCount)
        action();
      subscription.Terminate();
    }
  }
}
