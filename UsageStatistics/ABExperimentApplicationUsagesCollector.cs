// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.ABExperimentApplicationUsagesCollector
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.ABExperiments;
using JetBrains.Application.Components;
using JetBrains.Application.Threading;
using JetBrains.Lifetimes;
using JetBrains.UsageStatistics.FUS.Collectors;
using JetBrains.UsageStatistics.FUS.EventLog;
using JetBrains.UsageStatistics.FUS.EventLog.Events;
using JetBrains.UsageStatistics.FUS.EventLog.Fus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[ShellComponent]
public class ABExperimentApplicationUsagesCollector : ApplicationUsagesCollector
{
  private readonly ILazy<ABExperimentController> myAbExperimentController;
  private readonly EventId2<Type, bool> myExperimentStatusEvent;
  private readonly EventLogGroup myGroup;
  private readonly EventId2<Type, int> myGroupLimitEvent;
  private readonly EventId1<int> myPointPerMilleEvent;

  public ABExperimentApplicationUsagesCollector(
    FeatureUsageLogger featureUsageLogger,
    IThreading threading,
    ILazy<ABExperimentController> abExperimentController)
  {
    this.myAbExperimentController = abExperimentController;
    this.myGroup = new EventLogGroup("dotnet.abExperiments.info", "AB Experiments Info", 1, featureUsageLogger);
    this.myPointPerMilleEvent = this.myGroup.RegisterEvent<int>("userInfo", "User Point Per Mille", (EventField<int>) EventFields.Int("pointPerMille", "Point per mille for the user"));
    this.myExperimentStatusEvent = this.myGroup.RegisterEvent<Type, bool>("experimentStatus", "Experiment Status", (EventField<Type>) EventFields.Type("experiment", "Experiment's class type"), (EventField<bool>) EventFields.Boolean("status", "Experiment's status: turned on [true] or off [false]"));
    this.myGroupLimitEvent = this.myGroup.RegisterEvent<Type, int>("groupLimit", "Group limit for the experiment", (EventField<Type>) EventFields.Type("experiment", "Experiment's class type"), (EventField<int>) EventFields.Int("limit", "Experiment's group limit"));
  }

  public virtual EventLogGroup GetGroup() => this.myGroup;

  public virtual Task<ISet<MetricEvent>> GetMetricsAsync(Lifetime lifetime)
  {
    List<MetricEvent> metricEventList = new List<MetricEvent>();
    (int num1, List<(Type, bool)> tupleList1, List<(Type, int)> tupleList2) = this.myAbExperimentController.Value.GetDataForStatistics();
    metricEventList.Add(this.myPointPerMilleEvent.Metric(num1));
    foreach ((Type type, bool flag) in tupleList1)
      metricEventList.Add(this.myExperimentStatusEvent.Metric(type, flag));
    foreach ((Type type, int num2) in tupleList2)
      metricEventList.Add(this.myGroupLimitEvent.Metric(type, num2));
    return Task.FromResult<ISet<MetricEvent>>(EnumerableExJet.ToSet<MetricEvent>((IEnumerable<MetricEvent>) metricEventList));
  }
}
