// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.BeControlsDataRuleProvider
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.DataContext;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
[ShellComponent]
public class BeControlsDataRuleProvider
{
  private readonly Dictionary<string, JetBrains.IDE.UI.Extensions.Properties.GetDataRules> myEnclosingControlToDataRuleProvider = new Dictionary<string, JetBrains.IDE.UI.Extensions.Properties.GetDataRules>();
  private static readonly ILogger ourLogger = Logger.GetLogger<BeControlsDataRuleProvider>();

  public IEnumerable<IDataRule> GetDataRules(RdDataConstant constant)
  {
    LogWithLevel? nullable = LogEx.Trace((ILog) BeControlsDataRuleProvider.ourLogger);
    ref LogWithLevel? local1 = ref nullable;
    LogWithLevel valueOrDefault;
    if (local1.HasValue)
    {
      valueOrDefault = local1.GetValueOrDefault();
      ((LogWithLevel) ref valueOrDefault).Log($"{nameof (GetDataRules)} constant: {constant}");
    }
    JetBrains.IDE.UI.Extensions.Properties.GetDataRules getDataRules;
    if (!(constant is BeControlConstant beControlConstant) || beControlConstant.EnclosingControlId == null || !this.myEnclosingControlToDataRuleProvider.TryGetValue(beControlConstant.EnclosingControlId, out getDataRules))
      return Enumerable.Empty<IDataRule>();
    nullable = LogEx.Trace((ILog) BeControlsDataRuleProvider.ourLogger);
    ref LogWithLevel? local2 = ref nullable;
    if (local2.HasValue)
    {
      valueOrDefault = local2.GetValueOrDefault();
      ((LogWithLevel) ref valueOrDefault).Log($"{nameof (GetDataRules)} for id: {beControlConstant.ControlId}");
    }
    return getDataRules(beControlConstant.ControlId);
  }

  public IEnumerable<IDataRule> GetDataRules(ActionTimestampModel timestampModel)
  {
    LogWithLevel? nullable = LogEx.Trace((ILog) BeControlsDataRuleProvider.ourLogger);
    ref LogWithLevel? local1 = ref nullable;
    LogWithLevel valueOrDefault;
    if (local1.HasValue)
    {
      valueOrDefault = local1.GetValueOrDefault();
      ((LogWithLevel) ref valueOrDefault).Log($"{nameof (GetDataRules)} constant: {timestampModel}");
    }
    JetBrains.IDE.UI.Extensions.Properties.GetDataRules getDataRules;
    if (!(timestampModel is BeControlTimestampModel controlTimestampModel) || controlTimestampModel.EnclosingControlId == null || !this.myEnclosingControlToDataRuleProvider.TryGetValue(controlTimestampModel.EnclosingControlId, out getDataRules))
      return Enumerable.Empty<IDataRule>();
    nullable = LogEx.Trace((ILog) BeControlsDataRuleProvider.ourLogger);
    ref LogWithLevel? local2 = ref nullable;
    if (local2.HasValue)
    {
      valueOrDefault = local2.GetValueOrDefault();
      ((LogWithLevel) ref valueOrDefault).Log($"{nameof (GetDataRules)} for id: {controlTimestampModel.ControlId}");
    }
    return getDataRules(controlTimestampModel.ControlId);
  }

  public void RegisterDataRuleProvider(
    Lifetime lifetime,
    string enclosingControlId,
    JetBrains.IDE.UI.Extensions.Properties.GetDataRules provider)
  {
    LogWithLevel? nullable1 = LogEx.Trace((ILog) BeControlsDataRuleProvider.ourLogger);
    ref LogWithLevel? local1 = ref nullable1;
    if (local1.HasValue)
    {
      LogWithLevel valueOrDefault = local1.GetValueOrDefault();
      ((LogWithLevel) ref valueOrDefault).Log($"{nameof (RegisterDataRuleProvider)}, enclosingId: {enclosingControlId},  provider: {provider}");
    }
    if (this.myEnclosingControlToDataRuleProvider.ContainsKey(enclosingControlId))
      throw new ApplicationException("Two data rule providers for one enclosing control: " + enclosingControlId);
    ((Lifetime) ref lifetime).Bracket((Action) (() => this.myEnclosingControlToDataRuleProvider.Add(enclosingControlId, provider)), (Action) (() =>
    {
      this.myEnclosingControlToDataRuleProvider.Remove(enclosingControlId);
      LogWithLevel? nullable2 = LogEx.Trace((ILog) BeControlsDataRuleProvider.ourLogger);
      ref LogWithLevel? local2 = ref nullable2;
      if (!local2.HasValue)
        return;
      LogWithLevel valueOrDefault = local2.GetValueOrDefault();
      ((LogWithLevel) ref valueOrDefault).Log($"Removed {nameof (RegisterDataRuleProvider)}, enclosingId: {enclosingControlId},  provider: {provider}");
    }));
  }
}
