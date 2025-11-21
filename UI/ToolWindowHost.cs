// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.ToolWindowHost
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.UI;

[ShellComponent]
[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
internal class ToolWindowHost : IToolWindowHost
{
  [NotNull]
  private readonly 
  #nullable disable
  UIAutomationInteractionModel myAutomationInteractionModel;

  public ToolWindowHost(
    [NotNull] UIAutomationInteractionModel automationInteractionModel)
  {
    this.myAutomationInteractionModel = automationInteractionModel;
  }

  public void Show(BeToolWindow toolWindow, Lifetime parentLifetime = default (Lifetime))
  {
    this.Show((Func<Lifetime, BeToolWindow>) (lt => toolWindow), parentLifetime);
  }

  public void Dismiss(string toolWindowId, string sessionId)
  {
    List<BeToolWindow> list1 = ((IEnumerable<BeToolWindow>) this.myAutomationInteractionModel.ActiveToolWindows).Where<BeToolWindow>((Func<BeToolWindow, bool>) (it => it.ControlId.Value.Equals(toolWindowId))).ToList<BeToolWindow>();
    if (!CollectionUtil.Any<BeToolWindow>((ICollection<BeToolWindow>) list1))
      return;
    foreach (BeToolWindow beToolWindow in list1)
    {
      List<BeTab> list2 = ((IEnumerable<BeTab>) beToolWindow.Content.Tabs).Where<BeTab>((Func<BeTab, bool>) (it => it.ControlId.Value.Equals(sessionId))).ToList<BeTab>();
      CollectionUtil.RemoveRange<BeTab, BeTab>((ICollection<BeTab>) beToolWindow.Content.Tabs, (IEnumerable<BeTab>) list2);
      if (CollectionUtil.IsEmpty<BeTab>((ICollection<BeTab>) beToolWindow.Content.Tabs))
        ((ICollection<BeToolWindow>) this.myAutomationInteractionModel.ActiveToolWindows).Remove(beToolWindow);
    }
  }

  public void Show(Func<Lifetime, BeToolWindow> getToolWindow, Lifetime parentLifetime = default (Lifetime))
  {
    Lifetime lifetime1 = parentLifetime;
    LifetimeDefinition lifetimeDefinition = ((Lifetime) ref lifetime1).CreateNested();
    BeToolWindow toolWindow = getToolWindow(lifetimeDefinition.Lifetime);
    if (toolWindow == null)
      return;
    ((ICollection<BeToolWindow>) this.myAutomationInteractionModel.ActiveToolWindows).Add(toolWindow);
    ReactiveEx.AdviseAddRemove<BeToolWindow>(this.myAutomationInteractionModel.ActiveToolWindows, lifetime1, (Action<AddRemove, int, BeToolWindow>) ((action, i, beToolWindow) =>
    {
      if (action != 1 || !((object) beToolWindow).Equals((object) toolWindow))
        return;
      Assertion.Assert(lifetimeDefinition != null, "Couldn't dispose dialog: no lifetime");
      Lifetime lifetime2 = lifetimeDefinition.Lifetime;
      if (!((Lifetime) ref lifetime2).IsAlive)
        return;
      lifetimeDefinition.Terminate();
    }));
    if (!Lifetime.op_Inequality(parentLifetime, new Lifetime()))
      return;
    ((Lifetime) ref parentLifetime).OnTermination((Action) (() =>
    {
      if (!((ICollection<BeToolWindow>) this.myAutomationInteractionModel.ActiveToolWindows).Contains(toolWindow))
        return;
      ((ICollection<BeToolWindow>) this.myAutomationInteractionModel.ActiveToolWindows).Remove(toolWindow);
    }));
  }
}
