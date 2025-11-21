// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.BePopupHost
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.DataFlow;
using JetBrains.IDE.UI.Extensions;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.TextControl;
using JetBrains.TextControl.TextControlsManagement;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI;

[ShellComponent]
[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
internal class BePopupHost : IBePopupHost
{
  [NotNull]
  private readonly UIAutomationInteractionModel myAutomationInteractionModel;

  public BePopupHost(
    [NotNull] UIAutomationInteractionModel automationInteractionModel)
  {
    this.myAutomationInteractionModel = automationInteractionModel;
  }

  public void Show(
    Func<Lifetime, BePopup> getPopup,
    Lifetime parentLifetime = default (Lifetime),
    Action onDialogDispose = null)
  {
    Lifetime lifetime = parentLifetime;
    LifetimeDefinition nested = ((Lifetime) ref lifetime).CreateNested();
    BePopup balloon = getPopup(nested.Lifetime);
    if (balloon == null)
      return;
    ((Lifetime) ref lifetime).OnTermination((Action) (() => balloon.IsClosed.Value = true));
    this.myAutomationInteractionModel.CurrentPopup.Value = balloon;
  }

  public BeValidationLabel ShowValidationPopup(
    IProperty<string> propertyToValidate,
    Lifetime lifetime,
    ITextControl textControl,
    TextRange range,
    ITextControlIdHost textControlIdHost)
  {
    BeValidationLabel validationLabel = BeControls.GetValidationLabel(propertyToValidate, lifetime);
    BeGrid contentGrid = BeControls.GetAutoGrid(GridOrientation.Vertical, (BeControl) validationLabel);
    BePopup bePopup = BeControls.GetPopup((BeControl) contentGrid, "PopupHost.ValidationPopup", textControl, textControlIdHost, range);
    this.Show((Func<Lifetime, BePopup>) (lt => bePopup), lifetime, (Action) null);
    ((IReadonlyProperty<ValidationResult>) validationLabel.ValidationResult).Change.Advise(lifetime, (Action<ValidationResult>) (v =>
    {
      contentGrid.Visible.Value = !StringUtil.IsNullOrEmpty(v.ResultMessage) ? ControlVisibility.Visible : ControlVisibility.Collapsed;
      bePopup.Resize.Fire(Unit.Instance);
    }));
    return validationLabel;
  }
}
