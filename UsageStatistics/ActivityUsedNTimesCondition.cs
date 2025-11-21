// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.ActivityUsedNTimesCondition
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.ActivityTrackingNew;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using System;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

public sealed class ActivityUsedNTimesCondition : IActivityUsageCondition
{
  public ActivityDescriptor ActivityDescriptor { get; }

  public int Threshold { get; }

  public ActivityUsedNTimesCondition(ActivityDescriptor activityDescriptor, int threshold)
  {
    this.ActivityDescriptor = activityDescriptor;
    this.Threshold = threshold;
  }

  public Lifetime Advise(
    Lifetime lifetime,
    IUsageStatisticsCounters statisticsCounters,
    Action action)
  {
    Assertion.AssertNotNull((object) statisticsCounters, nameof (statisticsCounters));
    Assertion.AssertNotNull((object) action, nameof (action));
    LifetimeDefinition subscription = Lifetime.Define(lifetime, "AdviseActionUsedInternal", (Action<LifetimeDefinition>) null);
    IProperty<int> activityUsageCounter = statisticsCounters.GetActivityUsageCounter(subscription.Lifetime, this.ActivityDescriptor);
    if (activityUsageCounter.Value >= this.Threshold)
    {
      action();
      return Lifetime.Terminated;
    }
    bool isActionCalled = false;
    IPropertySignalEx.Advise_HasNew<int>(activityUsageCounter.Change, subscription.Lifetime, (Action<PropertyChangedEventArgs<int>>) (args =>
    {
      if (args.New < this.Threshold)
        return;
      if (!isActionCalled)
      {
        action();
        isActionCalled = true;
      }
      else
        subscription.Terminate();
    }));
    return subscription.Lifetime;
  }
}
