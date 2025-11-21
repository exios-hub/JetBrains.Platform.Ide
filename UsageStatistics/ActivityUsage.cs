// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.ActivityUsage
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.ActivityTrackingNew;
using JetBrains.Application.UI.ActionsRevised.Loader;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

public static class ActivityUsage
{
  [NotNull]
  public static ActivityUsedNTimesCondition UsedAtLeastOnce(
    this ActivityDescriptor activityDescriptor)
  {
    return new ActivityUsedNTimesCondition(activityDescriptor, 1);
  }

  [NotNull]
  public static ActivityUsedNTimesCondition UsedAtLeastOnce([NotNull] this IActionDefWithId actionDef)
  {
    return actionDef.ToActivityDescriptor().UsedAtLeastOnce();
  }

  [NotNull]
  public static ActivityUsedNTimesCondition UsedAtLeastTwice(
    this ActivityDescriptor activityDescriptor)
  {
    return new ActivityUsedNTimesCondition(activityDescriptor, 2);
  }

  [NotNull]
  public static ActivityUsedNTimesCondition UsedAtLeastTwice([NotNull] this IActionDefWithId actionDef)
  {
    return actionDef.ToActivityDescriptor().UsedAtLeastTwice();
  }

  [NotNull]
  public static ActivityUsedNTimesCondition UsedAtLeastNTimes(
    this ActivityDescriptor activityDescriptor,
    int times)
  {
    return new ActivityUsedNTimesCondition(activityDescriptor, times);
  }

  [NotNull]
  public static ActivityUsedNTimesCondition UsedAtLeastNTimes(
    [NotNull] this IActionDefWithId actionDef,
    int times)
  {
    return actionDef.ToActivityDescriptor().UsedAtLeastNTimes(times);
  }

  [NotNull]
  public static AnyActivityUsedCondition WhenAny(
    [NotNull] params IActivityUsageCondition[] activityUsageConditions)
  {
    return new AnyActivityUsedCondition(activityUsageConditions);
  }

  [NotNull]
  public static AnyActivityUsedCondition WhenAny(
    [NotNull] IEnumerable<IActivityUsageCondition> activityUsageTriggers)
  {
    return new AnyActivityUsedCondition(activityUsageTriggers.ToArray<IActivityUsageCondition>());
  }

  [NotNull]
  public static AllActivitiesUsedCondition WhenAll(
    [NotNull] params IActivityUsageCondition[] activityUsageConditions)
  {
    return new AllActivitiesUsedCondition(activityUsageConditions);
  }

  [NotNull]
  public static AllActivitiesUsedCondition WhenAll(
    [NotNull] IEnumerable<IActivityUsageCondition> activityUsageTriggers)
  {
    return new AllActivitiesUsedCondition(activityUsageTriggers.ToArray<IActivityUsageCondition>());
  }

  public static ActivityDescriptor ToActivityDescriptor([NotNull] this IActionDefWithId action)
  {
    return ActivityDescriptor.OfAction(((IActionDefWithIdDescriptor) action).ActionId);
  }
}
