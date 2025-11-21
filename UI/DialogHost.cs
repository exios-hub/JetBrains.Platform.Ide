// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.DialogHost
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using System;
using System.Collections.Generic;

#nullable enable
namespace JetBrains.IDE.UI;

[ShellComponent]
[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
internal class DialogHost : IDialogHost
{
  [NotNull]
  private readonly 
  #nullable disable
  UIAutomationInteractionModel myAutomationInteractionModel;

  public DialogHost(
    [NotNull] UIAutomationInteractionModel automationInteractionModel)
  {
    this.myAutomationInteractionModel = automationInteractionModel;
  }

  public void Show(BeDialog dialog, Lifetime parentLifetime = default (Lifetime), Action onDialogDispose = null)
  {
    Func<Lifetime, BeDialog> getDialog = (Func<Lifetime, BeDialog>) (lt => dialog);
    Action action = onDialogDispose;
    Lifetime parentLifetime1 = new Lifetime();
    Action onDialogDispose1 = action;
    this.Show(getDialog, parentLifetime1, onDialogDispose1);
  }

  public void Show(
    Func<Lifetime, BeDialog> getDialog,
    Lifetime parentLifetime = default (Lifetime),
    Action onDialogDispose = null)
  {
    LifetimeDefinition lifetimeDefinition = ((Lifetime) ref parentLifetime).CreateNested();
    try
    {
      BeDialog dialog = getDialog(lifetimeDefinition.Lifetime);
      if (dialog == null)
      {
        lifetimeDefinition.Terminate();
      }
      else
      {
        Lifetime lifetime;
        if (onDialogDispose != null)
        {
          lifetime = lifetimeDefinition.Lifetime;
          ((Lifetime) ref lifetime).OnTermination(onDialogDispose);
        }
        lifetime = lifetimeDefinition.Lifetime;
        ((Lifetime) ref lifetime).Bracket((Action) (() => ((ICollection<BeDialog>) this.myAutomationInteractionModel.ActiveDialogs).Add(dialog)), (Action) (() =>
        {
          if (!((ICollection<BeDialog>) this.myAutomationInteractionModel.ActiveDialogs).Contains(dialog))
            return;
          dialog.Result.Value = DialogResult.CLOSE;
          ((ICollection<BeDialog>) this.myAutomationInteractionModel.ActiveDialogs).Remove(dialog);
        }));
        ReactiveEx.AdviseAddRemove<BeDialog>(this.myAutomationInteractionModel.ActiveDialogs, lifetimeDefinition.Lifetime, (Action<AddRemove, int, BeDialog>) ((action, i, beDialog) =>
        {
          if (action != 1 || !((object) beDialog).Equals((object) dialog))
            return;
          lifetimeDefinition.Terminate();
        }));
      }
    }
    catch
    {
      lifetimeDefinition.Terminate();
      throw;
    }
  }
}
