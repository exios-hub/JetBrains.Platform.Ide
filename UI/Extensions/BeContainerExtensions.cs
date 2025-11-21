// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeContainerExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Help;
using JetBrains.Application.I18n;
using JetBrains.Application.UI.Help;
using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.Rd.Base;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Threading;
using JetBrains.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.UI.Extensions;

public static class BeContainerExtensions
{
  /// <summary>
  ///   Adds element to new tab with given name to tabbed control model
  /// </summary>
  /// <param name="tabbedControl" />
  /// <param name="control" />
  /// <param name="name">Tab name</param>
  /// <param name="lifetime" />
  /// <param name="actionDefs"></param>
  /// <returns>Same tabbed control</returns>
  [CoveredInTest]
  public static 
  #nullable disable
  BeTabbedControl AddTab(
    this BeTabbedControl tabbedControl,
    BeControl control,
    string name,
    Lifetime lifetime,
    string controlId = "")
  {
    return tabbedControl.AddTab((Func<BeControl>) (() => control), name, lifetime, controlId);
  }

  public static BeTabbedControl WithBackground(
    this BeTabbedControl tabbedControl,
    AbstractColor color)
  {
    tabbedControl.BackgroundColor.Value = color;
    return tabbedControl;
  }

  public static BeTabbedControl AddTab(
    this BeTabbedControl tabbedControl,
    Func<BeControl> getControl,
    string name,
    Lifetime lifetime,
    string controlId = "")
  {
    return tabbedControl.AddTab(getControl, name.GetBeLabel(), lifetime, controlId);
  }

  public static BeTabbedControl AddTab(
    this BeTabbedControl tabbedControl,
    Func<BeControl> getControl,
    BeLabel tabName,
    Lifetime lifetime,
    string controlId = "")
  {
    BeGrid grid = BeControls.GetGrid();
    BeTab control = new BeTab(tabName, (BeControl) grid);
    control.Init(controlId);
    int index = ((ICollection<BeTab>) tabbedControl.Tabs).Count;
    bool loaded = false;
    ((ISource<int>) tabbedControl.SelectedIndex).Advise(lifetime, (Action<int>) (v =>
    {
      if (v != index | loaded)
        return;
      grid.SetElement(getControl());
      loaded = true;
    }));
    ((ICollection<BeTab>) tabbedControl.Tabs).Add(control);
    return tabbedControl;
  }

  [CoveredInTest]
  public static BeCollapsiblePanel InCollapsiblePanel(
    this BeControl control,
    string title,
    bool initiallyExpanded = true,
    BeChangeOwnerSize changeOwnerSize = BeChangeOwnerSize.NONE)
  {
    BeCollapsiblePanel control1 = new BeCollapsiblePanel(changeOwnerSize, control);
    control1.Init();
    control1.HeaderText.Value = title;
    control1.IsExpanded.Value = initiallyExpanded;
    return control1;
  }

  [CoveredInTest]
  public static BeCollapsiblePanel InCollapsiblePanel(
    this BeControl control,
    Lifetime lifetime,
    string title,
    IProperty<bool> property,
    BeChangeOwnerSize changeOwnerSize = BeChangeOwnerSize.NONE)
  {
    BeCollapsiblePanel control1 = new BeCollapsiblePanel(changeOwnerSize, control);
    control1.Init();
    control1.HeaderText.Value = title;
    control1.IsExpanded.Value = property.Value;
    property.Bind<bool>(lifetime, control1.IsExpanded);
    return control1;
  }

  [CoveredInTest]
  public static BeScrollablePanel InScrollablePanel(
    this BeControl content,
    BeControlSize size = null,
    BeScrollbarPolicy scrollbarPolicy = BeScrollbarPolicy.BOTH)
  {
    return BeControls.GetScrollablePanel(content, size, scrollbarPolicy);
  }

  /// <summary>Get dialog with ok cancel buttons</summary>
  /// <param name="dialogContent"></param>
  /// <param name="lifetime"></param>
  /// <param name="id">This is id for identifying current dialog. Also used for saving position\size in settings</param>
  /// <param name="ok"></param>
  /// <param name="cancel"></param>
  /// <param name="modality"></param>
  /// <param name="title"></param>
  /// <param name="size">How to initially size dialog. Fits to size by default.</param>
  /// <param name="disableOKWhenInvalid"></param>
  /// <param name="layoutPersistenceMode">Whether save position, size or both</param>
  /// <returns></returns>
  [CoveredInTest]
  public static BeDialog GetBeOkCancelDialog(
    this BeControl dialogContent,
    Lifetime lifetime,
    [Localizable(false)] string id,
    Action ok,
    Action cancel,
    DialogModality modality,
    string title = null,
    BeControlSize size = null,
    bool disableOKWhenInvalid = true,
    DialogLayoutPersistenceMode layoutPersistenceMode = DialogLayoutPersistenceMode.SIZE_AND_POSITION,
    BeDialogControlBox controlBox = BeDialogControlBox.MINIMIZE_MAXIMIZE_AND_CLOSE,
    bool isResizable = true)
  {
    return dialogContent.InDialog(title, id, modality, size, layoutPersistenceMode, controlBox, isResizable: isResizable).WithOkButton(lifetime, ok, disableWhenInvalid: disableOKWhenInvalid).WithCancelButton(lifetime, cancel);
  }

  public static BeDialog WithSaveToButton(
    [NotNull] this BeDialog dialog,
    Lifetime lifetime,
    List<BeButton> items,
    IProperty<bool> enabled = null,
    bool disableWhenInvalid = true,
    string text = null)
  {
    if (text == null)
      text = JetBrains.IDE.Resources.Strings.SaveTo_Caption;
    foreach (BeButton beButton in items)
      ReactiveEx.Advise((ISource<Unit>) beButton.Action.Click, lifetime, (Action) (() => dialog.Result.Value = DialogResult.CLOSE));
    BeDialog beDialog = dialog.WithCustomDropDownButton(text, lifetime, items.Select<BeButton, BeControl>((Func<BeButton, BeControl>) (it => (BeControl) it)).ToList<BeControl>(), enabled, disableWhenInvalid);
    ((ISource<DialogResult>) beDialog.Result).Advise(lifetime, (Action<DialogResult>) (dialogResult =>
    {
      if (dialogResult != DialogResult.OK)
        return;
      ReentrancyGuardEx.Queue(ReentrancyGuard.Current, OuterLifetime.op_Implicit(lifetime), "BeDialog.ForceClosingInRider", (Action) (() => beDialog.Result.Value = DialogResult.CLOSE), "Src\\UI\\Extensions\\BeDialogExtensions.cs", nameof (WithSaveToButton));
    }));
    return beDialog;
  }

  public static BeDialog WithCustomDropDownButton(
    [NotNull] this BeDialog dialog,
    string text,
    Lifetime lifetime,
    List<BeControl> items,
    IProperty<bool> enabled = null,
    bool disableWhenInvalid = false)
  {
    BeDropDownButton dropDownButton = BeControls.GetDropDownButton(text, items);
    if (disableWhenInvalid)
      dialog.BindValidation(lifetime, dropDownButton.Enabled);
    if (enabled != null)
      enabled.Bind<bool>(lifetime, dropDownButton.Enabled);
    List<BeAbstractButton> list = dialog.Buttons.Value.ToList<BeAbstractButton>();
    list.Add((BeAbstractButton) dropDownButton);
    dialog.Buttons.Value = list;
    return dialog;
  }

  [CoveredInTest]
  [NotNull]
  public static BeDialog WithOkButton(
    [NotNull] this BeDialog dialog,
    Lifetime lifetime,
    Action ok = null,
    IProperty<bool> enabled = null,
    bool disableWhenInvalid = true,
    string text = null)
  {
    if (text == null)
      text = JetBrains.IDE.Resources.Strings.OK_Button_Text;
    BeDialog beDialog = dialog.WithCustomButton(text, lifetime, ok, BeCommonBehavior.DIALOG_ACCEPT_BUTTON, enabled, DialogResult.OK, disableWhenInvalid);
    ((ISource<DialogResult>) beDialog.Result).Advise(lifetime, (Action<DialogResult>) (dialogResult =>
    {
      if (dialogResult != DialogResult.OK)
        return;
      ReentrancyGuardEx.Queue(ReentrancyGuard.Current, OuterLifetime.op_Implicit(lifetime), "BeDialog.ForceClosingInRider", (Action) (() => beDialog.Result.Value = DialogResult.CLOSE), "Src\\UI\\Extensions\\BeDialogExtensions.cs", nameof (WithOkButton));
    }));
    return beDialog;
  }

  [CoveredInTest]
  [NotNull]
  public static BeDialog WithCancelButton([NotNull] this BeDialog dialog, Lifetime lifetime, Action cancel = null)
  {
    return dialog.WithCustomButton(JetBrains.IDE.Resources.Strings.Cancel_Button_Text, lifetime, cancel, BeCommonBehavior.DIALOG_CANCEL_BUTTON, resultAfterClick: DialogResult.CANCEL);
  }

  [CoveredInTest]
  public static BeDialog WithCustomFooter(this BeDialog dialog, BeControl footer)
  {
    dialog.ExtraFooterContent.Value = footer;
    return dialog;
  }

  [NotNull]
  [CoveredInTest]
  public static BeDialog WithCustomButton(
    [NotNull] this BeDialog dialog,
    IProperty<string> text,
    Lifetime lifetime,
    Action onClick = null,
    BeCommonBehavior dialogButtonAction = BeCommonBehavior.NONE,
    IProperty<bool> enabled = null,
    DialogResult resultAfterClick = DialogResult.CLOSE,
    bool disableWhenInvalid = false,
    Action finish = null)
  {
    return dialog.WithCustomButton((BeAbstractText) text.GetBeLabel(lifetime), lifetime, onClick, dialogButtonAction, enabled, resultAfterClick, disableWhenInvalid, finish);
  }

  [NotNull]
  [CoveredInTest]
  public static BeDialog WithCustomButton(
    [NotNull] this BeDialog dialog,
    string text,
    Lifetime lifetime,
    Action onClick = null,
    BeCommonBehavior dialogButtonAction = BeCommonBehavior.NONE,
    IProperty<bool> enabled = null,
    DialogResult resultAfterClick = DialogResult.CLOSE,
    bool disableWhenInvalid = false,
    Action finish = null)
  {
    return dialog.WithCustomButton((BeAbstractText) text.GetBeLabelWithShortCut(lifetime: new Lifetime()), lifetime, onClick, dialogButtonAction, enabled, resultAfterClick, disableWhenInvalid, finish);
  }

  [NotNull]
  [CoveredInTest]
  public static BeDialog WithCustomButton(
    [NotNull] this BeDialog dialog,
    BeAbstractText text,
    Lifetime lifetime,
    Action onClick = null,
    BeCommonBehavior dialogButtonAction = BeCommonBehavior.NONE,
    IProperty<bool> enabled = null,
    DialogResult resultAfterClick = DialogResult.CLOSE,
    bool disableWhenInvalid = false,
    Action finish = null)
  {
    BePredefinedBehaviorButton predefinedBehaviorButton = BeControls.GetPredefinedBehaviorButton(text, dialogButtonAction, lifetime, (Action) (() =>
    {
      Action action1 = onClick;
      if (action1 != null)
        action1();
      if (resultAfterClick != DialogResult.NONE)
        dialog.Result.Value = resultAfterClick;
      Action action2 = finish;
      if (action2 == null)
        return;
      action2();
    }), id: $"{dialog.ControlId.Value}.{text}");
    if (disableWhenInvalid)
      dialog.BindValidation(lifetime, predefinedBehaviorButton.Enabled);
    if (enabled != null)
      enabled.Bind<bool>(lifetime, predefinedBehaviorButton.Enabled);
    BeContainerExtensions.AddDialogButton(dialog, dialogButtonAction, predefinedBehaviorButton);
    return dialog;
  }

  private static void AddDialogButton(
    BeDialog dialog,
    BeCommonBehavior dialogButtonAction,
    BePredefinedBehaviorButton button)
  {
    if (dialogButtonAction != BeCommonBehavior.DIALOG_ACCEPT_BUTTON)
    {
      if (dialogButtonAction == BeCommonBehavior.DIALOG_CANCEL_BUTTON)
      {
        Assertion.Assert(((IReadonlyProperty<BePredefinedBehaviorButton>) dialog.CancelButton).Maybe.Value == null, "Dialog can't have two cancel buttons");
        dialog.CancelButton.Value = button;
      }
      else
      {
        List<BeAbstractButton> list = dialog.Buttons.Value.ToList<BeAbstractButton>();
        list.Add((BeAbstractButton) button);
        dialog.Buttons.Value = list;
      }
    }
    else
    {
      Assertion.Assert(((IReadonlyProperty<BePredefinedBehaviorButton>) dialog.AcceptButton).Maybe.Value == null, "Dialog can't have two accept buttons");
      dialog.AcceptButton.Value = button;
    }
  }

  [NotNull]
  [CoveredInTest]
  public static BeDialog WithCustomButton(
    [NotNull] this BeDialog dialog,
    BeButton button,
    Lifetime lifetime,
    Action onClick = null,
    BeCommonBehavior dialogButtonAction = BeCommonBehavior.NONE,
    DialogResult resultAfterClick = DialogResult.CLOSE,
    bool disableWhenInvalid = false,
    Action finish = null)
  {
    BePredefinedBehaviorButton predefinedBehaviorButton = BeControls.GetPredefinedBehaviorButton(button.Content, dialogButtonAction, lifetime, (Action) (() =>
    {
      Action action1 = onClick;
      if (action1 != null)
        action1();
      if (resultAfterClick != DialogResult.NONE)
        dialog.Result.Value = resultAfterClick;
      Action action2 = finish;
      if (action2 == null)
        return;
      action2();
    }), id: $"{dialog.ControlId.Value}.{button.Content.GetText()}");
    if (disableWhenInvalid)
      dialog.BindValidation(lifetime, predefinedBehaviorButton.Enabled);
    button.Enabled.BindRd<bool>(lifetime, predefinedBehaviorButton.Enabled);
    button.Visible.BindRd<ControlVisibility>(lifetime, predefinedBehaviorButton.Visible);
    BeContainerExtensions.AddDialogButton(dialog, dialogButtonAction, predefinedBehaviorButton);
    return dialog;
  }

  [NotNull]
  public static BeDialog WithMaxSize([NotNull] this BeDialog dialog, BeControlSize size)
  {
    dialog.MaxSize.Value = size;
    return dialog;
  }

  [NotNull]
  public static BeDialog WithMinSize([NotNull] this BeDialog dialog, BeControlSize size)
  {
    dialog.MinSize.Value = size;
    return dialog;
  }

  [NotNull]
  public static BeDialog WithHelpTopic(
    [NotNull] this BeDialog dialog,
    [NotNull] Lifetime lifetime,
    HelpId helpTopicId,
    HelpSystem helpSystem)
  {
    dialog.HelpButton.Value = BeControls.GetPredefinedBehaviorButton((BeAbstractText) LocalizedStringExtensions.NON_LOCALIZABLE(helpTopicId.ToString()).GetBeLabel(), BeCommonBehavior.DIALOG_HELP, lifetime, (Action) (() => helpSystem.ShowProductHelp(helpTopicId, "")));
    return dialog;
  }

  public static void BindValidation(
    this BeControl content,
    Lifetime lifetime,
    IViewableProperty<bool> enabled)
  {
    CollectionUtil.AsArray<IViewableProperty<ValidationResult>>(CollectionUtil.SelectNotNull<BeControlWithValidation, IViewableProperty<ValidationResult>>(content.Descendants<BeControlWithValidation>(), (Func<BeControlWithValidation, IViewableProperty<ValidationResult>>) (p => p.ValidationResult))).BindValidation(lifetime, (IProperty<bool>) null, enabled);
  }

  [CoveredInTest]
  public static BeDialog InDialog(
    this BeControl dialogContent,
    string title,
    [Localizable(false)] string id,
    DialogModality modality = DialogModality.NON_MODAL,
    BeControlSize size = null,
    DialogLayoutPersistenceMode layoutPersistenceMode = DialogLayoutPersistenceMode.SIZE_AND_POSITION,
    BeDialogControlBox controlBox = BeDialogControlBox.MINIMIZE_MAXIMIZE_AND_CLOSE,
    BeDialogStyle style = BeDialogStyle.SIMPLE,
    bool isResizable = true)
  {
    return BeControls.GetDialog(dialogContent, title, id, modality, size, layoutPersistenceMode, controlBox, style, isResizable);
  }

  [NotNull]
  public static BeToolbar InToolbar(
    this BeControl content,
    string id = "",
    BeDock dock = BeDock.TOP,
    ToolbarStyle toolbarStyle = ToolbarStyle.DEFAULT)
  {
    return BeControls.GetToolbar(content, dock, StringUtil.IsNullOrEmpty(id) ? string.Empty : id, toolbarStyle);
  }

  public static BeToolbar Clear([NotNull] this BeToolbar toolbar)
  {
    RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryLeftItems, new List<BeControl>());
    return toolbar;
  }

  [CoveredInTest]
  [NotNull]
  public static BeToolbar AddItem([NotNull] this BeToolbar toolbar, BeControl control)
  {
    RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryLeftItems, new List<BeControl>((IEnumerable<BeControl>) toolbar.PrimaryLeftItems.Value)
    {
      control
    });
    return toolbar;
  }

  public static BeToolbar AddItem([NotNull] this BeToolbar toolbar, Lifetime lifetime, BeControl control)
  {
    RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryLeftItems, new List<BeControl>((IEnumerable<BeControl>) toolbar.PrimaryLeftItems.Value)
    {
      control
    });
    ((Lifetime) ref lifetime).OnTermination((Action) (() =>
    {
      List<BeControl> beControlList = new List<BeControl>((IEnumerable<BeControl>) toolbar.PrimaryLeftItems.Value);
      beControlList.Remove(control);
      RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryLeftItems, beControlList);
    }));
    return toolbar;
  }

  public static BeToolbar InsertItem([NotNull] this BeToolbar toolbar, int index, BeControl control)
  {
    if (index < 0 || index > toolbar.ItemsCount())
      throw new ArgumentOutOfRangeException("Invalid index: failed insert control into BeToolBar");
    List<BeControl> beControlList = new List<BeControl>((IEnumerable<BeControl>) toolbar.PrimaryLeftItems.Value);
    beControlList.Insert(index, control);
    RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryLeftItems, beControlList);
    return toolbar;
  }

  public static BeToolbar RemoveItem([NotNull] this BeToolbar toolbar, int index)
  {
    if (index < 0 || index > toolbar.ItemsCount())
      throw new ArgumentOutOfRangeException("Invalid index: failed remove control from BeToolBar");
    List<BeControl> beControlList = new List<BeControl>((IEnumerable<BeControl>) toolbar.PrimaryLeftItems.Value);
    beControlList.RemoveAt(index);
    RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryLeftItems, beControlList);
    return toolbar;
  }

  public static BeToolbar AddItems(this BeToolbar toolbar, params BeControl[] beControl)
  {
    foreach (BeControl control in beControl)
      toolbar.AddItem(control);
    return toolbar;
  }

  public static BeToolbar AddItems(this BeToolbar toolbar, IEnumerable<BeControl> beControls)
  {
    foreach (BeControl beControl in beControls)
      toolbar.AddItem(beControl);
    return toolbar;
  }

  public static int ItemsCount(this BeToolbar toolbar)
  {
    return !ReactiveEx.HasValue<List<BeControl>>((IReadonlyProperty<List<BeControl>>) toolbar.PrimaryLeftItems) ? 0 : toolbar.PrimaryLeftItems.Value.Count;
  }

  [CoveredInTest]
  public static BeToolbar AddActionButton(this BeToolbar toolbar, string groupId, string actionId)
  {
    return toolbar.AddItem(BeControls.GetActionButton(groupId, actionId));
  }

  [ReadyForTest]
  public static BeToolbar AddPredefinedActionButton(
    this BeToolbar toolbar,
    Lifetime lifetime,
    BeToolbarAction behavior,
    IIconHost host,
    bool enabled = true,
    Action onClick = null,
    BeButtonStyle style = BeButtonStyle.ICON)
  {
    BePredefinedBehaviorButton predefinedBehaviorButton = BeControls.GetPredefinedBehaviorButton((BeAbstractText) behavior.Description().GetBeLabelWithShortCut(behavior.IconId(host), new Lifetime()), behavior.Behavior(), lifetime, BeContainerExtensions.GetAction(toolbar, behavior, onClick), style);
    predefinedBehaviorButton.Enabled.Value = enabled;
    return toolbar.AddItem((BeControl) predefinedBehaviorButton);
  }

  public static BeToolbar AddPredefinedActionButton(
    this BeToolbar toolbar,
    Lifetime lifetime,
    BeToolbarAction behavior,
    IIconHost host,
    IProperty<bool> enabled,
    Action onClick = null,
    BeButtonStyle style = BeButtonStyle.ICON)
  {
    BePredefinedBehaviorButton predefinedBehaviorButton = BeControls.GetPredefinedBehaviorButton((BeAbstractText) behavior.Description().GetBeLabelWithShortCut(behavior.IconId(host), new Lifetime()), behavior.Behavior(), lifetime, BeContainerExtensions.GetAction(toolbar, behavior, onClick), style);
    enabled.FlowIntoRd<bool>(lifetime, predefinedBehaviorButton.Enabled);
    return toolbar.AddItem((BeControl) predefinedBehaviorButton);
  }

  private static Action GetAction(BeToolbar toolbar, BeToolbarAction behavior, Action onClick = null)
  {
    return (Action) (() =>
    {
      switch (behavior)
      {
        case BeToolbarAction.EXPAND_ALL:
        case BeToolbarAction.COLLAPSE_ALL:
          if (toolbar.Content is BeCheckBoxTreeModel content3)
          {
            if (behavior == BeToolbarAction.EXPAND_ALL)
            {
              content3.ExpandAll.Fire(Unit.Instance);
              break;
            }
            content3.CollapseAll.Fire(Unit.Instance);
            break;
          }
          if (toolbar.Content is BeTreeGrid content4 && !content4.Configuration.ShowAsList)
          {
            ProcessLinesExpanded(content4.FakeRoot, behavior == BeToolbarAction.EXPAND_ALL);
            break;
          }
          break;
        case BeToolbarAction.CLOSE:
          toolbar.Visible.Value = ControlVisibility.Collapsed;
          break;
      }
      Action action = onClick;
      if (action == null)
        return;
      action();
    });

    static void ProcessLinesExpanded(BeTreeGridLine beTreeGridLine, bool value)
    {
      foreach (BeTreeGridLine beTreeGridLine1 in CollectionUtil.SafeOfType<BeTreeGridLine>((IEnumerable) beTreeGridLine.Children))
      {
        beTreeGridLine1.IsExpanded.Value = value;
        ProcessLinesExpanded(beTreeGridLine1, value);
      }
    }
  }

  [CoveredInTest]
  public static BeToolbar AddButtonWithListAction<T>(
    this BeToolbar toolbar,
    BeListAddAction action,
    Func<int, T> getNewElement,
    Func<int, bool> canExecute = null,
    string id = null,
    BeButtonStyle style = BeButtonStyle.HYBRID,
    string customTooltip = null)
  {
    if (customTooltip == null)
      customTooltip = string.Empty;
    TreeGridActionData<T> extended = toolbar.GetExtended<TreeGridActionData<T>>();
    Assertion.AssertNotNull((object) extended, "This method should be called after GetSingleSelectionListWithToolbar or TreeGridActionData should be specified in extension");
    bool disableWhenEmpty;
    Action onClick = BeContainerExtensions.InitOnClick<T>(extended, action, getNewElement, out disableWhenEmpty);
    Property<bool> enabledProperty = new Property<bool>("BeToolbar.ListButton.Enabled", true);
    BeContainerExtensions.InitActions<T>(extended, canExecute, disableWhenEmpty, (IProperty<bool>) enabledProperty);
    return toolbar.AddItem((BeControl) BeContainerExtensions.GetButton(extended.Lifetime, (Enum) action, id, style, customTooltip, onClick, extended.IconHost, enabledProperty));
  }

  [CoveredInTest]
  public static BeToolbar AddButtonWithListAction<T>(
    this BeToolbar toolbar,
    BeListAction action,
    Action<int> onExecute = null,
    Func<int, bool> canExecute = null,
    string id = null,
    string customTooltip = null,
    BeButtonStyle style = BeButtonStyle.HYBRID)
  {
    if (customTooltip == null)
      customTooltip = string.Empty;
    TreeGridActionData<T> extended = toolbar.GetExtended<TreeGridActionData<T>>();
    Assertion.AssertNotNull((object) extended, "This method should be called after GetSingleSelectionListWithToolbar or TreeGridActionData should be specified in extension");
    Property<bool> enabledProperty;
    Action onClick = BeContainerExtensions.InitOnClick<T>(extended, action, onExecute, out enabledProperty);
    BeContainerExtensions.InitActions<T>(extended, canExecute, true, (IProperty<bool>) enabledProperty);
    return toolbar.AddItem((BeControl) BeContainerExtensions.GetButton(extended.Lifetime, (Enum) action, id, style, customTooltip, onClick, extended.IconHost, enabledProperty));
  }

  [NotNull]
  public static BeToolbar AddButton(
    [NotNull] this BeToolbar toolbar,
    IconModel icon,
    string tooltip,
    Action onClick,
    Lifetime lifetime,
    IProperty<bool> enabled = null,
    string id = "",
    bool withShortcut = true,
    BeButtonStyle style = BeButtonStyle.DEFAULT)
  {
    BeButton toolbarButton = BeControls.GetToolbarButton(icon, tooltip, lifetime, onClick, id);
    if (enabled != null)
      enabled.Bind<bool>(lifetime, toolbarButton.Enabled);
    return toolbar.AddItem((BeControl) toolbarButton);
  }

  [ReadyForTest]
  public static BeAbstractButton GetButton(
    Lifetime lifetime,
    Enum action,
    string id,
    BeButtonStyle style,
    string customTooltip,
    Action onClick,
    IIconHost iconHost,
    [CanBeNull] Property<bool> enabledProperty = null)
  {
    BeLabel labelWithShortCut = (StringUtil.IsNullOrEmpty(customTooltip) ? action.Description() : customTooltip).GetBeLabelWithShortCut(action.IconId(iconHost), new Lifetime());
    BeLabel control = labelWithShortCut;
    int action1 = (int) action.Behavior();
    Lifetime lifetime1 = lifetime;
    Action onClick1 = onClick;
    string str = id;
    int style1 = (int) style;
    string id1 = str;
    BePredefinedBehaviorButton predefinedBehaviorButton = BeControls.GetPredefinedBehaviorButton((BeAbstractText) control, (BeCommonBehavior) action1, lifetime1, onClick1, (BeButtonStyle) style1, id1);
    if (style == BeButtonStyle.ICON)
      predefinedBehaviorButton.Tooltip.Value = labelWithShortCut.GetText();
    if (enabledProperty != null)
      ((IProperty<bool>) enabledProperty).FlowIntoRd<bool>(lifetime, predefinedBehaviorButton.Enabled);
    return (BeAbstractButton) predefinedBehaviorButton;
  }

  private static void InitActions<T>(
    TreeGridActionData<T> data,
    Func<int, bool> canExecute,
    bool disableWhenEmpty,
    IProperty<bool> enabledProperty)
  {
    IPropertySignalEx.Advise_HasNew<T>(data.SelectedElement.Change, data.Lifetime, (Action<PropertyChangedEventArgs<T>>) (value =>
    {
      if (!value.HasNew || (object) value.New == null)
        return;
      enabledProperty.Value = CanExecute(value.New);
    }));
    if (!disableWhenEmpty)
      return;
    ISignalEx.Advise<AddRemoveIndexEventArgs<T>>(((IReadonlyListEvents<T>) data.Collection).AddRemove, data.Lifetime, (Action) (() => enabledProperty.Value = ((IEnumerable<T>) data.Collection).Count<T>() > 0 && CanExecute(data.SelectedElement.Value)));

    bool CanExecute(T value)
    {
      if ((object) value == null)
        return true;
      int num = ((IList<T>) data.Collection).IndexOf(value);
      return canExecute == null || canExecute(num);
    }
  }

  private static Action InitOnClick<T>(
    TreeGridActionData<T> data,
    BeListAddAction action,
    Func<int, T> getNewElement,
    out bool disableWhenEmpty,
    Action onFinish = null)
  {
    Action onClick = (Action) (() => { });
    disableWhenEmpty = false;
    if (action == BeListAddAction.ADD || action == BeListAddAction.ADD_AFTER_SELECTED)
      onClick = new Action(OnCreate);
    if (action == BeListAddAction.CLONE)
    {
      disableWhenEmpty = true;
      onClick = new Action(OnCopy);
    }
    return (Action) (() =>
    {
      onClick();
      data.ControlContent.Focus.Fire(Unit.Instance);
      Action action1 = onFinish;
      if (action1 == null)
        return;
      action1();
    });

    void OnCreate()
    {
      T obj1 = data.SelectedElement.Value;
      data.SelectedElement.Value = default (T);
      int num = ((IList<T>) data.Collection).IndexOf(obj1);
      T obj2 = getNewElement(num);
      if ((object) obj2 == null)
        return;
      if (action == BeListAddAction.ADD || num < 0)
        ((ICollection<T>) data.Collection).Add(obj2);
      else
        ((IList<T>) data.Collection).Insert(num + 1, obj2);
      data.SelectedElement.Value = obj2;
    }

    void OnCopy()
    {
      T obj1 = data.SelectedElement.Value;
      data.SelectedElement.Value = default (T);
      int num = ((IList<T>) data.Collection).IndexOf(obj1);
      if (num < 0)
        return;
      T obj2 = getNewElement(num);
      ((IList<T>) data.Collection).Insert(num + 1, obj2);
      data.SelectedElement.Value = obj1;
    }
  }

  private static Action InitOnClick<T>(
    TreeGridActionData<T> data,
    BeListAction action,
    Action<int> onExecute,
    out Property<bool> enabledProperty,
    Action onFinish = null)
  {
    Action onClick = (Action) (() => { });
    enabledProperty = new Property<bool>("BeToolbar.ListButton.Enabled");
    if (action == BeListAction.REMOVE)
      onClick = new Action(OnRemove);
    if (action == BeListAction.MOVE_UP || action == BeListAction.MOVE_DOWN)
    {
      int movePosition = action == BeListAction.MOVE_UP ? -1 : 1;
      onClick = new Action(OnMove);

      void OnMove()
      {
        T obj = data.SelectedElement.Value;
        data.SelectedElement.Value = default (T);
        int num = ((IList<T>) data.Collection).IndexOf(obj);
        if (num < 0 || num + movePosition < 0 || num + movePosition >= ((ICollectionEvents<T>) data.Collection).Count)
          return;
        Action<int> action = onExecute;
        if (action != null)
          action(num);
        ((ICollection<T>) data.Collection).Remove(obj);
        ((IList<T>) data.Collection).Insert(num + movePosition, obj);
        data.SelectedElement.Value = obj;
      }
    }
    return (Action) (() =>
    {
      onClick();
      data.ControlContent.Focus.Fire(Unit.Instance);
      Action action1 = onFinish;
      if (action1 == null)
        return;
      action1();
    });

    void OnRemove()
    {
      T obj = data.SelectedElement.Value;
      data.SelectedElement.Value = default (T);
      int num = ((IList<T>) data.Collection).IndexOf(obj);
      if (num < 0)
        return;
      Action<int> action = onExecute;
      if (action != null)
        action(num);
      ((ICollection<T>) data.Collection).Remove(obj);
      data.SelectedElement.Value = ((ICollectionEvents<T>) data.Collection).Count > num ? data.Collection[num] : ((IEnumerable<T>) data.Collection).LastOrDefault<T>();
    }
  }
}
