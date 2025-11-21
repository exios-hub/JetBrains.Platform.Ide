// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.ABExperimentCounterCollector
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.ABExperiments;
using JetBrains.UsageStatistics.FUS.Collectors;
using JetBrains.UsageStatistics.FUS.EventLog;
using JetBrains.UsageStatistics.FUS.EventLog.Events;
using JetBrains.UsageStatistics.FUS.EventLog.Fus;
using System;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[CounterUsagesCollector]
public class ABExperimentCounterCollector : CounterUsagesCollector, IABExperimentNotifications
{
  private readonly EventLogGroup myGroup;
  private readonly EventId2<Type, bool> myIsEnabledCalledEvent;

  public ABExperimentCounterCollector(FeatureUsageLogger featureUsageLogger)
  {
    this.myGroup = new EventLogGroup("dotnet.abExperiments.events", "AB Experiment IsEnabled called", 1, featureUsageLogger);
    this.myIsEnabledCalledEvent = this.myGroup.RegisterEvent<Type, bool>("isEnabledCalled", "IsEnabled was called for this experiment and has returned this status", (EventField<Type>) EventFields.Type("experiment", "Experiment's class type"), (EventField<bool>) EventFields.Boolean("status", "Experiment's status: turned on/off"));
  }

  public void IsEnabledCalled(Type experimentType, bool isEnabled)
  {
    this.myIsEnabledCalledEvent.Log(experimentType, isEnabled);
  }

  public virtual EventLogGroup GetGroup() => this.myGroup;
}
