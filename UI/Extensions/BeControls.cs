// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeControls
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.I18n;
using JetBrains.Application.Progress;
using JetBrains.Application.Threading.Tasks;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.IDE.UI.Extensions.PathActions;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.IDE.UI.Extensions.Validation;
using JetBrains.Lifetimes;
using JetBrains.Platform.RdFramework.Util;
using JetBrains.Rd.Base;
using JetBrains.Rd.Tasks;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.Refactorings;
using JetBrains.Rider.Model.ResxEditor;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.TextControl;
using JetBrains.TextControl.TextControlsManagement;
using JetBrains.Threading;
using JetBrains.UI.Icons;
using JetBrains.UI.RichText;
using JetBrains.Util;
using JetBrains.Util.Extension;
using JetBrains.Util.Logging;
using JetBrains.Util.Media;
using JetBrains.Util.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

#nullable enable
namespace JetBrains.IDE.UI.Extensions;

/// <summary>
/// This is main class for different BeControls generation.
/// There are common elements for every BeControl:
/// 
/// "Id/ControlId" is value which defines control inside tree. So if control can be searched inside some scope
/// or it's will have some accessibility shortcut - id should be specified
/// </summary>
public static class BeControls
{
  [NotNull]
  private static 
  #nullable disable
  BeButton CreateButton(
    [NotNull] BeAbstractText control,
    [CanBeNull] BeUserAction beButtonAction = null,
    BeButtonStyle beButtonStyle = BeButtonStyle.DEFAULT,
    [CanBeNull] string id = "")
  {
    BeButton control1 = new BeButton((BeButtonAction) (beButtonAction ?? new BeUserAction()), control, beButtonStyle);
    control1.Init(id);
    return control1;
  }

  [NotNull]
  private static BePredefinedBehaviorButton CreatePredefinedBehaviorButton(
    [NotNull] BeAbstractText control,
    BeCommonBehavior action,
    [CanBeNull] BeUserAction beButtonAction = null,
    BeButtonStyle beButtonStyle = BeButtonStyle.DEFAULT,
    [CanBeNull] string id = "")
  {
    BePredefinedBehaviorButton control1 = new BePredefinedBehaviorButton(action, (BeButtonAction) (beButtonAction ?? new BeUserAction()), control, beButtonStyle);
    control1.Enabled.Value = true;
    control1.Init(id);
    return control1;
  }

  [NotNull]
  public static BePredefinedBehaviorButton GetPredefinedBehaviorButton(
    BeAbstractText control,
    BeCommonBehavior action,
    Lifetime lifetime = default (Lifetime),
    Action onClick = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    string id = "")
  {
    return BeControls.CreatePredefinedBehaviorButton(control, action, BeControls.ToBeUserAction(lifetime, onClick), style, id);
  }

  /// <summary>Get new button control</summary>
  /// <param name="control"></param>
  /// <param name="onClick"></param>
  /// <param name="style"></param>
  /// <param name="id"><see cref="T:JetBrains.IDE.UI.Extensions.BeControls" />&gt;</param>
  /// <param name="lifetime"></param>
  /// <returns>New button control presentation</returns>
  [CoveredInTest]
  [NotNull]
  public static BeButton GetButton(
    BeAbstractText control,
    Lifetime lifetime = default (Lifetime),
    Action onClick = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    string id = "")
  {
    return BeControls.CreateButton(control, BeControls.ToBeUserAction(lifetime, onClick), style, id);
  }

  /// <summary>
  /// 
  /// </summary>
  /// <param name="icon"></param>
  /// <param name="onClick"></param>
  /// <param name="id"></param>
  /// <param name="lifetime"></param>
  /// <returns></returns>
  [CoveredInTest]
  [NotNull]
  public static BeButton GetButton(IconModel icon, Lifetime lifetime = default (Lifetime), Action onClick = null, string id = "")
  {
    return BeControls.GetButton((BeAbstractText) string.Empty.GetBeLabel(icon), lifetime, onClick, BeButtonStyle.ICON, id);
  }

  public static BeButton GetButton(
    string description,
    Lifetime lifetime,
    Action onClick,
    IconModel icon = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    bool withShortCut = true)
  {
    return BeControls.GetButton(withShortCut ? (BeAbstractText) description.GetBeLabelWithShortCut(icon, lifetime) : (BeAbstractText) description.GetBeLabel(icon), lifetime, onClick, style);
  }

  public static BeButton GetButton(
    string description,
    Lifetime lifetime,
    SimpleSignal onClick,
    IconModel icon = null,
    bool withShortCut = true)
  {
    return BeControls.GetButton(!withShortCut ? (BeAbstractText) description.GetBeLabel(icon) : (BeAbstractText) description.GetBeLabelWithShortCut(icon, lifetime), lifetime, new Action(onClick.Fire));
  }

  internal static BeUserAction ToBeUserAction(Lifetime lifetime, [CanBeNull] Action onClick)
  {
    BeUserAction beUserAction = new BeUserAction();
    ((ISource<Unit>) beUserAction.Click).Advise(lifetime, (Action<Unit>) (v =>
    {
      Action action = onClick;
      if (action == null)
        return;
      action();
    }));
    return beUserAction;
  }

  public static BeControl GetActionButton(string groupId, string actionId, string id = "")
  {
    return (BeControl) new BeResharperAction(groupId, actionId, "");
  }

  [NotNull]
  public static BeButton GetToolbarButton(
    IconModel icon,
    string description,
    Lifetime lifetime,
    Action onClick,
    string id = "",
    bool addShortcut = true)
  {
    string text = description.GetBeLabelWithShortCut(icon, lifetime).GetText();
    BeButton button = BeControls.GetButton(icon, lifetime, onClick, id);
    button.Tooltip.Value = text;
    return button;
  }

  [CoveredInTest]
  public static BeLink GetLinkButton(
    string linkText,
    Lifetime lifetime,
    Action onClick,
    string id = "",
    string prefix = null,
    string postfix = null,
    bool isExternal = false)
  {
    if (prefix == null)
      prefix = string.Empty;
    if (postfix == null)
      postfix = string.Empty;
    return BeControls.GetLinkButton(linkText, lifetime, onClick, BeControls.GetRichText(prefix), BeControls.GetRichText(postfix), id, isExternal: isExternal);
  }

  [CoveredInTest]
  public static BeLink GetLinkButton(
    string linkText,
    Lifetime lifetime,
    Action onClick,
    BeRichText prefix,
    BeRichText postfix,
    string id = "",
    bool wrapText = false,
    bool isExternal = false)
  {
    return new BeLink((BeAbstractText) prefix, linkText, (BeAbstractText) postfix, BeControls.ToBeUserAction(lifetime, onClick), wrapText, isExternal);
  }

  public static BeControl GetLinkButton(
    IProperty<string> linkTextProperty,
    Lifetime lifetime,
    Action onClick,
    string prefix = null,
    string postfix = null)
  {
    BeGrid grid = BeControls.GetEmptyGrid(intercellSpacing: BeMarginType.None).AddElement((BeControl) BeControls.GetLinkButton(linkTextProperty.Value, lifetime, onClick, prefix, postfix));
    IPropertySignalEx.Advise_NoAcknowledgement<string>(linkTextProperty.Change, lifetime, (Action<PropertyChangedEventArgs<string>>) (p => grid.SetElement((BeControl) BeControls.GetLinkButton(linkTextProperty.Value, lifetime, onClick, prefix, postfix))));
    return (BeControl) grid;
  }

  public static BeDropDownButton GetDropDownButton(string text, List<BeControl> items)
  {
    BeDropDownButton control = new BeDropDownButton((BeAbstractText) text.GetBeLabelWithShortCut(lifetime: new Lifetime()));
    RdReactiveEx.SetValue<List<BeControl>>(control.Values, items);
    control.Init();
    return control;
  }

  [CoveredInTest]
  public static BeButton GetOpenDialogButton(
    Lifetime lifetime,
    BeAbstractText control,
    Func<BeDialog> dialog,
    IDialogHost host,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    string id = "")
  {
    BeUserAction beButtonAction = new BeUserAction();
    ((ISource<Unit>) beButtonAction.Click).Advise(lifetime, (Action<Unit>) (_ => host.Show((Func<Lifetime, BeDialog>) (lt => dialog()), lifetime)));
    return BeControls.CreateButton(control, beButtonAction, style, id);
  }

  [CoveredInTest]
  public static BeButton GetOpenDialogButton(
    Lifetime lifetime,
    IconModel icon,
    Func<BeDialog> dialog,
    IDialogHost host)
  {
    return BeControls.GetOpenDialogButton(lifetime, (BeAbstractText) string.Empty.GetBeLabel(icon), dialog, host, BeButtonStyle.ICON);
  }

  public static BeButton GetOpenDialogButton(
    Lifetime lifetime,
    string description,
    Func<BeDialog> dialog,
    IDialogHost host,
    IconModel icon = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT)
  {
    return BeControls.GetOpenDialogButton(lifetime, (BeAbstractText) description.GetBeLabel(icon), dialog, host, style);
  }

  [CoveredInTest]
  public static BeButton GetPathSelectionButton(
    BeAbstractText content,
    IProperty<string> value,
    BrowsePathOptions pathOptions,
    Lifetime lifetime,
    ICommonFileDialogs dialogs,
    ChooseFileType[] chooseFileTypes = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    Action<FileSystemPath> onFinished = null,
    string id = "")
  {
    return BeControls.GetPathSelectionButton(content, value.SelectTwoWay<string, FileSystemPath>(lifetime, (Func<string, FileSystemPath>) (s => FileSystemPath.TryParse(s, (FileSystemPathInternStrategy) 0)), (Func<FileSystemPath, string>) (path => ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path)?.FullPath ?? ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) FileSystemPath.TryParse(value.Value, (FileSystemPathInternStrategy) 0)).FullPath)), pathOptions, lifetime, dialogs, chooseFileTypes, style, onFinished, id);
  }

  public static BeButton GetPathSelectionButton(
    BeAbstractText content,
    BrowsePathOptions pathOptions,
    Lifetime lifetime,
    ICommonFileDialogs dialogs,
    FileSystemPath initialPath = null,
    ChooseFileType[] chooseFileTypes = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    Action<FileSystemPath> onFinished = null,
    string id = "")
  {
    return BeControls.GetButton(content, lifetime, new Action(OnClick), style, id);

    void OnClick()
    {
      FileSystemPath parent = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialPath)?.Parent;
      FileSystemPath fileSystemPath = initialPath;
      switch (pathOptions)
      {
        case BrowsePathOptions.OpenFile:
          fileSystemPath = dialogs.BrowseForOpenFile(JetBrains.IDE.Resources.Strings.SelectFile_Caption, chooseFileTypes ?? ChooseFileType.AllFilesOnly, parent);
          break;
        case BrowsePathOptions.SaveFile:
          fileSystemPath = dialogs.BrowseForSaveFile(JetBrains.IDE.Resources.Strings.SaveAs_Caption, chooseFileTypes ?? ChooseFileType.AllFilesOnly, parent, ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialPath)?.Name);
          break;
        case BrowsePathOptions.OpenFolder:
          fileSystemPath = dialogs.BrowseForFolder((string) null, initialPath, (IWindowOwner) null);
          break;
      }
      if (FileSystemPathEx.IsNullOrEmpty(fileSystemPath))
        return;
      Action<FileSystemPath> action = onFinished;
      if (action == null)
        return;
      action(fileSystemPath);
    }
  }

  public static BeButton GetPathSelectionButton(
    BeAbstractText content,
    IProperty<DataForPathSelectionDialog> pathSelectionDialogData,
    Lifetime lifetime,
    ICommonFileDialogs dialogs,
    FileSystemPath initialPath = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    Action<FileSystemPath> onFinished = null,
    string id = "")
  {
    return BeControls.GetButton(content, lifetime, new Action(OnClick), style, id);

    void OnClick()
    {
      FileSystemPath parent = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialPath)?.Parent;
      FileSystemPath fileSystemPath = initialPath;
      switch (pathSelectionDialogData.Value.PathChooser)
      {
        case BrowsePathOptions.OpenFile:
          fileSystemPath = dialogs.BrowseForOpenFile(JetBrains.IDE.Resources.Strings.SelectFile_Caption, pathSelectionDialogData.Value.FileTypes ?? ChooseFileType.AllFilesOnly, parent);
          break;
        case BrowsePathOptions.SaveFile:
          fileSystemPath = dialogs.BrowseForSaveFile(JetBrains.IDE.Resources.Strings.SaveAs_Caption, pathSelectionDialogData.Value.FileTypes ?? ChooseFileType.AllFilesOnly, parent, ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialPath)?.Name);
          break;
        case BrowsePathOptions.OpenFolder:
          fileSystemPath = dialogs.BrowseForFolder((string) null, initialPath, (IWindowOwner) null);
          break;
      }
      if (FileSystemPathEx.IsNullOrEmpty(fileSystemPath))
        return;
      Action<FileSystemPath> action = onFinished;
      if (action == null)
        return;
      action(fileSystemPath);
    }
  }

  public static BeButton GetPathSelectionButton(
    BeAbstractText content,
    IProperty<FileSystemPath> value,
    BrowsePathOptions pathOptions,
    Lifetime lifetime,
    ICommonFileDialogs dialogs,
    ChooseFileType[] chooseFileTypes = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    Action<FileSystemPath> onFinished = null,
    string id = "")
  {
    return BeControls.GetPathSelectionButton(content, pathOptions, lifetime, dialogs, value.Value, chooseFileTypes, style, (Action<FileSystemPath>) (selectedPath =>
    {
      value.Value = selectedPath;
      Action<FileSystemPath> action = onFinished;
      if (action == null)
        return;
      action(selectedPath);
    }), id);
  }

  public static BeButton GetPathSelectionButton(
    BeAbstractText content,
    IProperty<FileSystemPath> value,
    IProperty<DataForPathSelectionDialog> pathSelectionDialogData,
    Lifetime lifetime,
    ICommonFileDialogs dialogs,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    Action<FileSystemPath> onFinished = null,
    string id = "")
  {
    return BeControls.GetPathSelectionButton(content, pathSelectionDialogData, lifetime, dialogs, value.Value, style, (Action<FileSystemPath>) (selectedPath =>
    {
      value.Value = selectedPath;
      Action<FileSystemPath> action = onFinished;
      if (action == null)
        return;
      action(selectedPath);
    }), id);
  }

  [NotReadyForTest]
  public static BeButton GetMultiplePathSelectionButton(
    [NotNull] BeAbstractText content,
    [NotNull] FileSystemPath initialPath,
    BrowsePathOptions pathOptions,
    Lifetime lifetime,
    [NotNull] ICommonFileDialogs dialogs,
    ChooseFileType[] chooseFileTypes = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT,
    Action<ICollection<FileSystemPath>> onFinished = null,
    [NotNull] string id = "")
  {
    return BeControls.GetButton(content, lifetime, new Action(OnClick), style, id);

    void OnClick()
    {
      FileSystemPath parent = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialPath).Parent;
      ICollection<FileSystemPath> fileSystemPaths = (ICollection<FileSystemPath>) null;
      switch (pathOptions)
      {
        case BrowsePathOptions.OpenFile:
          fileSystemPaths = dialogs.BrowseForOpenMultipleFiles(JetBrains.IDE.Resources.Strings.SelectFiles_Caption, chooseFileTypes ?? ChooseFileType.AllFilesOnly, parent);
          break;
        case BrowsePathOptions.SaveFile:
          fileSystemPaths = (ICollection<FileSystemPath>) new FileSystemPath[1]
          {
            dialogs.BrowseForSaveFile(JetBrains.IDE.Resources.Strings.SaveAs_Caption, chooseFileTypes ?? ChooseFileType.AllFilesOnly, parent, ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialPath)?.Name)
          };
          break;
        case BrowsePathOptions.OpenFolder:
          fileSystemPaths = dialogs.BrowseForOpenMultipleFiles(JetBrains.IDE.Resources.Strings.SelectFiles_Caption, chooseFileTypes ?? ChooseFileType.AllFilesOnly, initialPath);
          break;
      }
      if (CollectionUtil.IsNullOrEmpty<FileSystemPath>(fileSystemPaths))
        return;
      Action<ICollection<FileSystemPath>> action = onFinished;
      if (action == null)
        return;
      action(fileSystemPaths);
    }
  }

  [CoveredInTest]
  public static BeGrid GetPathSelectionElement<T>(
    IPathControlData<T> data,
    Lifetime lifetime,
    [CanBeNull] IIconHost iconHost,
    ICommonFileDialogs dialogs,
    [CanBeNull] string description = null,
    ValidationStyle validationStyle = ValidationStyle.Border)
    where T : BeControlWithEditableText
  {
    return data.GetPathSelectionElement<T>(lifetime, iconHost, dialogs, data.GetControl(lifetime), new Action<FileSystemPath>(data.ProcessPath), description, validationStyle);
  }

  public static BeComboBox GetComboBox<T>(
    Lifetime lifetime,
    IEnumerable<T> values,
    PresentComboItem<T, BeControl> presentation = null,
    T selectedValue = null,
    string id = "",
    [CanBeNull] Action<T> handleSelected = null)
  {
    return BeUtil.GetPropertyWithHandler<T>(lifetime, nameof (id), handleSelected, selectedValue).GetBeComboBox<T>(lifetime, values, presentation);
  }

  [ReadyForTest]
  public static BeComboBox GetComboBox<T>(
    Lifetime lifetime,
    IEnumerable<T> values,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation,
    T selectedValue = null,
    string id = "",
    [CanBeNull] Action<T> handleSelected = null)
  {
    return BeUtil.GetPropertyWithHandler<T>(lifetime, nameof (id), handleSelected, selectedValue).GetBeComboBox<T>(lifetime, values, presentation);
  }

  public static BeComboBox GetComboBoxFromEnum<T>(
    Lifetime lifetime,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation,
    T selectedValue = default (T),
    string id = "",
    [CanBeNull] Action<T> handleSelected = null,
    bool reverse = false)
    where T : struct
  {
    return BeUtil.GetPropertyWithHandler<T>(lifetime, nameof (id), handleSelected, selectedValue).GetBeComboBoxFromEnum<T>(lifetime, presentation);
  }

  [CoveredInTest]
  public static BeComboBox GetComboBoxFromEnum<T>(
    Lifetime lifetime,
    PresentComboItem<T, BeControl> presentation = null,
    T selectedValue = default (T),
    string id = "",
    [CanBeNull] Action<T> handleSelected = null,
    IEnumerable<T> except = null,
    bool reverse = false)
    where T : struct
  {
    return BeUtil.GetPropertyWithHandler<T>(lifetime, nameof (id), handleSelected, selectedValue).GetBeComboBoxFromEnum<T>(lifetime, presentation, except, reverse);
  }

  [NotReadyForTest]
  public static BeComboBox GetCustomComboBox<T>(
    Lifetime lifetime,
    IList<T> values,
    string initialPresentation,
    Func<string> updateText,
    BeControls.PresentCustomComboItem<T, BeControl> presentation)
  {
    Property<T> property = new Property<T>(lifetime, "CustomCombo.InnerProperty");
    SimpleSignal signalUpdate = new SimpleSignal(lifetime, "BeControls.PresentComboItem");
    BeComboBox customBeComboBox = ((IProperty<T>) property).GetBeComboBox<T>(lifetime, (IEnumerable<T>) values, (PresentComboItem<T, BeControl>) ((lt, e, p) => presentation(lt, e, p, signalUpdate)));
    ISignalEx.Advise<bool>((ISignal<bool>) signalUpdate, lifetime, (Action) (() => customBeComboBox.Text.Value = updateText()));
    customBeComboBox.Settings.Readonly.Value = true;
    customBeComboBox.IsEditable.Value = true;
    return customBeComboBox;
  }

  public static BeComboBox WithDefaultPresentationWhenEmpty(
    this BeComboBox comboBox,
    string defaultPresentation,
    Lifetime lifetime)
  {
    return comboBox.WithDefaultPresentationWhenEmpty((BeAbstractText) defaultPresentation.GetBeLabel(), lifetime);
  }

  public static BeComboBox WithDefaultPresentationWhenEmpty(
    this BeComboBox comboBox,
    IProperty<string> defaultPresentation,
    Lifetime lifetime)
  {
    return comboBox.WithDefaultPresentationWhenEmpty((BeAbstractText) defaultPresentation.GetBeLabel(lifetime), lifetime);
  }

  public static BeComboBox WithDefaultPresentationWhenEmpty(
    this BeComboBox comboBox,
    BeAbstractText defaultPresentation,
    Lifetime lifetime)
  {
    Property<bool> property = new Property<bool>(lifetime, "BeComboBox.ConditionProperty", !CollectionUtil.Any<BeControl>((ICollection<BeControl>) comboBox.Values));
    BeLocalCookie cookie = new BeLocalCookie();
    ReactiveEx.AdviseAddRemove<BeControl>(comboBox.Values, lifetime, (Action<AddRemove, int, BeControl>) ((kind, i, control) => cookie.Execute((Action) (() =>
    {
      AddRemove addRemove = kind;
      if (addRemove != null)
      {
        if (addRemove != 1)
          throw new ArgumentOutOfRangeException(nameof (kind), (object) kind, (string) null);
        if (!CollectionUtil.IsEmpty<BeControl>((ICollection<BeControl>) comboBox.Values))
          return;
        property.Value = true;
      }
      else
      {
        if (((object) control).Equals((object) defaultPresentation))
          return;
        property.Value = false;
      }
    }))));
    return comboBox.WithDefaultPresentationOnCondition(defaultPresentation, (IProperty<bool>) property, lifetime);
  }

  public static BeComboBox WithDefaultPresentationOnCondition(
    this BeComboBox comboBox,
    BeAbstractText defaultPresentation,
    IProperty<bool> condition,
    Lifetime lifetime,
    Action whenDefault = null)
  {
    IPropertySignalEx.Advise_HasNew<bool>(condition.Change, lifetime, (Action<PropertyChangedEventArgs<bool>>) (v =>
    {
      IViewableList<BeControl> values = comboBox.Values;
      if (v.New)
      {
        ((ICollection<BeControl>) values).Add((BeControl) defaultPresentation);
        JetDispatcher.CurrentDispatcher.BeginInvoke(OuterLifetime.op_Implicit(lifetime), "BeCombobox.SetDefaultPresentation", (Action) (() => comboBox.SelectedIndex.Value = ((ICollection<BeControl>) values).Count - 1), (TaskPriority) 0, "Src\\UI\\Extensions\\BeComboBoxExtensions.cs", nameof (WithDefaultPresentationOnCondition));
        Action action = whenDefault;
        if (action != null)
          action();
        comboBox.Enabled.Value = false;
      }
      else
      {
        if (!((ICollection<BeControl>) values).Contains((BeControl) defaultPresentation))
          return;
        JetDispatcher.CurrentDispatcher.BeginInvoke(OuterLifetime.op_Implicit(lifetime), "BeCombobox.SetDefaultPresentation", (Action) (() => ((ICollection<BeControl>) values).Remove((BeControl) defaultPresentation)), (TaskPriority) 0, "Src\\UI\\Extensions\\BeComboBoxExtensions.cs", nameof (WithDefaultPresentationOnCondition));
        comboBox.Enabled.Value = true;
      }
    }));
    return comboBox;
  }

  [CoveredInTest]
  public static BeTabbedControl GetTabbedControl(BeTabbedStyle style = BeTabbedStyle.HORIZONTAL)
  {
    return new BeTabbedControl(style: style)
    {
      SelectedIndex = {
        Value = 0
      }
    };
  }

  [CoveredInTest]
  [NotNull]
  public static BeSplitControl GetSplitControl(
    [NotNull] BeControl firstPanel,
    [NotNull] BeControl secondPanel,
    float proportion = 0.5f,
    bool isVertical = true,
    SplitterLayoutPersistenceMode persistenceMode = SplitterLayoutPersistenceMode.NONE)
  {
    return new BeSplitControl(firstPanel, secondPanel, isVertical, proportion, persistenceMode);
  }

  public static BeScrollablePanel GetScrollablePanel(
    BeControl content,
    BeControlSize size = null,
    BeScrollbarPolicy scrollbarPolicy = BeScrollbarPolicy.NONE)
  {
    BeScrollablePanel control = new BeScrollablePanel(scrollbarPolicy, size ?? BeControlSizes.GetDefaultSize(), content);
    control.Init();
    return control;
  }

  public static void Init(
    this BeControl control,
    string id = "",
    [CanBeNull] string tooltip = null,
    bool enabled = true,
    ControlVisibility visibility = ControlVisibility.Visible)
  {
    control.Enabled.Value = enabled;
    control.Visible.Value = visibility;
    control.ControlId.Value = id ?? "";
    control.Tooltip.Value = StringUtil.IsNullOrWhitespace(tooltip) ? (string) null : tooltip;
  }

  public static void InitWithDependency(
    this BeControl control,
    Lifetime lifetime,
    BeControl content,
    BeDependancy dependency = BeDependancy.BOTH)
  {
    BeControl beControl1 = dependency == BeDependancy.CONTENT_TO_WRAPPER ? control : content;
    BeControl beControl2 = dependency == BeDependancy.CONTENT_TO_WRAPPER ? content : control;
    control.Enabled.Value = !((IReadonlyProperty<bool>) content.Enabled).Maybe.HasValue || content.Enabled.Value;
    control.Visible.Value = !((IReadonlyProperty<ControlVisibility>) content.Visible).Maybe.HasValue ? ControlVisibility.Visible : content.Visible.Value;
    if (Lifetime.op_Equality(lifetime, new Lifetime()))
      return;
    switch (dependency)
    {
      case BeDependancy.WRAPPER_TO_CONTENT:
      case BeDependancy.CONTENT_TO_WRAPPER:
        beControl2.Enabled.FlowIntoRd<bool>(lifetime, beControl1.Enabled);
        beControl2.Visible.FlowIntoRd<ControlVisibility>(lifetime, beControl1.Visible);
        break;
      case BeDependancy.BOTH:
        BeLocalCookie beLocalCookie = new BeLocalCookie();
        BindProperties<bool>(beLocalCookie, beControl2.Enabled, beControl1.Enabled);
        BindProperties<ControlVisibility>(beLocalCookie, beControl2.Visible, beControl1.Visible);
        BindProperties<bool>(beLocalCookie, beControl1.Enabled, beControl2.Enabled);
        BindProperties<ControlVisibility>(beLocalCookie, beControl1.Visible, beControl2.Visible);
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (dependency), (object) dependency, (string) null);
    }

    void BindProperties<T>(
      BeLocalCookie beLocalCookie,
      IViewableProperty<T> donorProperty,
      IViewableProperty<T> recipientProperty)
    {
      ((IReadonlyProperty<T>) donorProperty).Change.Advise(lifetime, (Action<T>) (v => beLocalCookie.Execute((Action) (() => recipientProperty.Value = v))));
    }
  }

  public static T EnableWhen<T>(
    this T control,
    Lifetime lifetime,
    IViewableProperty<bool?> enableCondition)
    where T : BeControl
  {
    enableCondition.FlowIntoRd(lifetime, control.Enabled);
    return control;
  }

  public static T EnableWhen<T>(
    this T control,
    Lifetime lifetime,
    IViewableProperty<bool> enableCondition)
    where T : BeControl
  {
    enableCondition.FlowIntoRd<bool>(lifetime, control.Enabled);
    return control;
  }

  public static BeSearchBox GetSearchBox(
    Lifetime lifetime,
    IProperty<string> textToSearch,
    Place place = Place.ToolbarLeft)
  {
    BeSearchBox searchBox = new BeSearchBox(place);
    ((IReadonlyProperty<string>) searchBox.Text).FlowInto<string>(lifetime, textToSearch);
    return searchBox;
  }

  public static BeUsageFrequencyIndicator GetIndicator() => new BeUsageFrequencyIndicator();

  [ReadyForTest]
  public static BeProgress GetProgressBar()
  {
    BeProgress control = new BeProgress();
    control.Init();
    return control;
  }

  public static BeProgress StartIndefinite(this BeProgress beProgress)
  {
    IndefiniteProgress indefiniteProgress = BeControls.GetIndefiniteProgress();
    beProgress.Execute.Value = (AbstractProgress) indefiniteProgress;
    beProgress.Visible.Value = ControlVisibility.Visible;
    return beProgress;
  }

  public static BeProgress Start(this BeProgress beProgress)
  {
    DefiniteProgress definiteProgress = BeControls.GetDefiniteProgress();
    beProgress.Execute.Value = (AbstractProgress) definiteProgress;
    beProgress.Visible.Value = ControlVisibility.Visible;
    return beProgress;
  }

  public static BeProgress Start(
    this BeProgress beProgress,
    Lifetime lifetime,
    IProperty<double> fraction,
    IProperty<string> stepName = null,
    IProperty<string> taskName = null)
  {
    DefiniteProgress progressWithText = BeControls.GetDefiniteProgressWithText(lifetime, fraction, stepName, taskName);
    beProgress.Execute.Value = (AbstractProgress) progressWithText;
    beProgress.Visible.Value = ControlVisibility.Visible;
    return beProgress;
  }

  public static BeProgress Start(
    this BeProgress beProgress,
    Lifetime lifetime,
    IProperty<double> fraction,
    AbstractColor color,
    IProperty<string> stepName = null,
    IProperty<string> taskName = null)
  {
    CustomColorProgress customColorProgress = BeControls.GetCustomColorProgress(lifetime, fraction, color, taskName, stepName);
    beProgress.Execute.Value = (AbstractProgress) customColorProgress;
    beProgress.Visible.Value = ControlVisibility.Visible;
    return beProgress;
  }

  public static BeProgress Start(
    this BeProgress beProgress,
    Lifetime lifetime,
    IProgressIndicatorModel pi)
  {
    DefiniteProgress progressWithText = BeControls.GetDefiniteProgressWithText(lifetime, pi.Fraction, pi.StepName, pi.TaskName);
    beProgress.Execute.Value = (AbstractProgress) progressWithText;
    beProgress.Visible.Value = ControlVisibility.Visible;
    IPropertySignalEx.Advise_HasNew<bool>(pi.IsCanceled.Change, lifetime, (Action<PropertyChangedEventArgs<bool>>) (args =>
    {
      if (!args.New)
        return;
      beProgress.Cancel();
    }));
    return beProgress;
  }

  public static BeProgress Advance(this BeProgress beProgress, double fraction, string text = null)
  {
    IndefiniteProgress indefiniteProgress = BeControls.GetIndefiniteProgress();
    beProgress.Execute.Value = (AbstractProgress) indefiniteProgress;
    beProgress.Visible.Value = ControlVisibility.Visible;
    return beProgress;
  }

  public static BeProgress Stop(this BeProgress beProgress)
  {
    switch (((IReadonlyProperty<AbstractProgress>) beProgress.Execute).Maybe.ValueOrDefault)
    {
      case DefiniteProgress definiteProgress:
        definiteProgress.Fraction.Value = 100.0;
        break;
      case IndefiniteProgress indefiniteProgress:
        indefiniteProgress.InProgress.Value = false;
        break;
    }
    beProgress.Execute.Value = (AbstractProgress) null;
    return beProgress;
  }

  public static BeProgress Cancel(this BeProgress beProgress)
  {
    switch (beProgress.Execute.Value)
    {
      case CancelableProgress cancelableProgress:
        cancelableProgress.Cancel.Fire(Unit.Instance);
        break;
      case DefiniteProgress definiteProgress:
        definiteProgress.Fraction.Value = 0.0;
        break;
      case IndefiniteProgress indefiniteProgress:
        indefiniteProgress.InProgress.Value = false;
        break;
    }
    beProgress.Execute.Value = (AbstractProgress) null;
    return beProgress;
  }

  public static IndefiniteProgress GetIndefiniteProgress()
  {
    return new IndefiniteProgress()
    {
      InProgress = {
        Value = true
      }
    };
  }

  public static DefiniteProgress GetDefiniteProgressWithText(
    Lifetime lifetime = default (Lifetime),
    IProperty<string> stepName = null,
    IProperty<string> taskName = null)
  {
    return new DefiniteProgress(stepName != null ? (BeAbstractText) BeControls.GetRichText(stepName, lifetime, (JetFontStyles) 0) : (BeAbstractText) BeControls.GetRichText(), taskName != null ? (BeAbstractText) BeControls.GetRichText(taskName, lifetime, (JetFontStyles) 0) : (BeAbstractText) BeControls.GetRichText())
    {
      Fraction = {
        Value = 0.0
      }
    };
  }

  public static DefiniteProgress GetDefiniteProgress()
  {
    return new DefiniteProgress((BeAbstractText) null, (BeAbstractText) null)
    {
      Fraction = {
        Value = 0.0
      }
    };
  }

  public static DefiniteProgress GetDefiniteProgressWithText(
    Lifetime lifetime,
    IProperty<double> fraction,
    IProperty<string> stepName = null,
    IProperty<string> taskName = null)
  {
    DefiniteProgress progress = BeControls.GetDefiniteProgressWithText(lifetime, taskName, stepName);
    IPropertySignalEx.Advise_HasNew<double>(fraction.Change, lifetime, (Action<PropertyChangedEventArgs<double>>) (v =>
    {
      double num = v.New;
      if (num < 0.0)
        progress.Fraction.Value = 0.0;
      else if (num > 100.0)
        progress.Fraction.Value = 100.0;
      else
        progress.Fraction.Value = num;
    }));
    return progress;
  }

  public static DefiniteProgress GetDefiniteProgress(Lifetime lifetime, IProperty<double> fraction)
  {
    DefiniteProgress progress = BeControls.GetDefiniteProgress();
    IPropertySignalEx.Advise_HasNew<double>(fraction.Change, lifetime, (Action<PropertyChangedEventArgs<double>>) (v =>
    {
      double num = v.New;
      if (num < 0.0)
        progress.Fraction.Value = 0.0;
      else if (num > 100.0)
        progress.Fraction.Value = 100.0;
      else
        progress.Fraction.Value = num;
    }));
    return progress;
  }

  public static BeProgress GetVolumeSize(
    double fraction,
    VolumeSize volumeSize,
    string header,
    string info = "")
  {
    BeRichText richText = BeControls.GetRichText(header, new JetFontStyles?((JetFontStyles) 1));
    JetBrains.Rider.Model.UIAutomation.BeLabel beLabel = info != "" ? info.GetBeLabel() : (JetBrains.Rider.Model.UIAutomation.BeLabel) null;
    CustomColorProgress customColorProgress = new CustomColorProgress(BeControls.GetColorFromVolume(volumeSize), (BeAbstractText) richText, (BeAbstractText) beLabel);
    if (fraction < 0.0)
      customColorProgress.Fraction.Value = 0.0;
    else if (fraction > 100.0)
      customColorProgress.Fraction.Value = 100.0;
    else
      customColorProgress.Fraction.Value = fraction;
    BeProgress progressBar = BeControls.GetProgressBar();
    progressBar.Execute.Value = (AbstractProgress) customColorProgress;
    progressBar.Visible.Value = ControlVisibility.Visible;
    return progressBar;
  }

  public static CustomColorProgress GetCustomColorProgress(
    Lifetime lifetime,
    IProperty<double> fraction,
    AbstractColor color,
    IProperty<string> taskName = null,
    IProperty<string> stepName = null)
  {
    BeRichText taskName1 = stepName != null ? BeControls.GetRichText(stepName, lifetime, (JetFontStyles) 1) : BeControls.GetRichText();
    BeRichText stepName1 = taskName != null ? BeControls.GetRichText(taskName, lifetime, (JetFontStyles) 0) : BeControls.GetRichText();
    CustomColorProgress progress = new CustomColorProgress(color, (BeAbstractText) taskName1, (BeAbstractText) stepName1);
    IPropertySignalEx.Advise_HasNew<double>(fraction.Change, lifetime, (Action<PropertyChangedEventArgs<double>>) (v =>
    {
      double num = v.New;
      if (num < 0.0)
        progress.Fraction.Value = 0.0;
      else if (num > 100.0)
        progress.Fraction.Value = 100.0;
      else
        progress.Fraction.Value = num;
    }));
    return progress;
  }

  public static AbstractColor GetColorFromVolume(VolumeSize volumeSize)
  {
    switch (volumeSize)
    {
      case VolumeSize.EMPTY:
        return (AbstractColor) new RgbColor(144 /*0x90*/, 144 /*0x90*/, 144 /*0x90*/);
      case VolumeSize.LOW:
        return (AbstractColor) new RgbColor(196, 43, 28);
      case VolumeSize.MEDIUM:
        return (AbstractColor) new RgbColor(0, 95, 184);
      case VolumeSize.HIGH:
        return (AbstractColor) new RgbColor(0, 95, 184);
      default:
        throw new InvalidEnumArgumentException();
    }
  }

  public static BeUnitSize GetUnitSize(BeSizingType type, int multiplier = 1)
  {
    return new BeUnitSize(type, multiplier);
  }

  public static BeBackendContextMenu GetContextMenu(
    ActionGroupHost host,
    string contextMenuActionGroupId,
    [CanBeNull] string doubleClickActionId = null,
    [CanBeNull] ActionModelTransformer transformer = null)
  {
    BeBackendContextMenu contextMenu = new BeBackendContextMenu(contextMenuActionGroupId, doubleClickActionId);
    if (transformer == null)
    {
      host.SendGroupId(contextMenuActionGroupId);
      return contextMenu;
    }
    host.SendGroupId(contextMenuActionGroupId, transformer);
    return contextMenu;
  }

  public static BeNotification GetNotification(
    Lifetime lifetime,
    IProperty<string> text,
    BeNotificationType beNotificationType,
    bool hasBorder = true,
    IProperty<IconModel> customIcon = null,
    BeNotificationClose canBeClosed = BeNotificationClose.NONE)
  {
    JetBrains.Rider.Model.UIAutomation.BeLabel beLabel = text.GetBeLabel(lifetime);
    if (customIcon != null)
      customIcon.FlowIntoRd<IconModel>(lifetime, beLabel.Icon);
    BeNotification control = new BeNotification((BeControl) beLabel, BeControls.GetToolbar((BeControl) BeControls.GetSpacer()), beNotificationType, hasBorder, canBeClosed);
    control.Init();
    return control;
  }

  public static BeNotification GetNotification(
    string text,
    BeNotificationType beNotificationType,
    bool hasBorder = true,
    IconModel customIcon = null,
    BeNotificationClose canBeClosed = BeNotificationClose.NONE)
  {
    BeNotification control = new BeNotification((BeControl) text.GetBeLabel(customIcon), BeControls.GetToolbar((BeControl) BeControls.GetSpacer()), beNotificationType, hasBorder, canBeClosed);
    control.Init();
    return control;
  }

  public static BeNotification GetNotification(
    JetBrains.UI.RichText.RichText text,
    BeNotificationType beNotificationType,
    bool hasBorder = true,
    IconModel customIcon = null,
    BeNotificationClose canBeClosed = BeNotificationClose.NONE)
  {
    BeNotification control = new BeNotification((BeControl) text.GetBeRichText(customIcon), BeControls.GetToolbar((BeControl) BeControls.GetSpacer()), beNotificationType, hasBorder, canBeClosed);
    control.Init();
    return control;
  }

  public static BeNotification WithLink(this BeNotification notification, BeLink link)
  {
    ((ICollection<BeLink>) notification.Links).Add(link);
    return notification;
  }

  public static BeNotification WithLink(
    this BeNotification notification,
    Lifetime lifetime,
    string text,
    Action onClick)
  {
    return notification.WithLink(BeControls.GetLinkButton(text, lifetime, onClick));
  }

  public static BeValueEditorWithCustomBeControlPopup GetChangeOrderBox(
    this IListEvents<string> orderedValues,
    Lifetime lifetime,
    [CanBeNull] Action<IEnumerable<string>> handleSelected = null)
  {
    return orderedValues == null ? (BeValueEditorWithCustomBeControlPopup) null : orderedValues.GetBeChangeOrderBox(lifetime, handleSelected);
  }

  public static BeValueEditorWithCustomBeControlPopup GetMultiselectBox<T>(
    Lifetime lifetime,
    IList<T> values,
    Func<T, string> getString = null,
    IListEvents<T> selectedValues = null,
    [CanBeNull] Action<IEnumerable<T>> handleSelected = null)
  {
    return selectedValues == null ? (BeValueEditorWithCustomBeControlPopup) null : selectedValues.GetBeMultiselectBox<T>(lifetime, values, getString, handleSelected);
  }

  [NoTestNeeded]
  public static BeDataGrid GetBeDataGrid(
    BeDataGridConfiguration configuration,
    Func<int, int, IEnumerable<BeVirtualizingDataViewItem>> fetch,
    Func<BeVirtualizingDataViewCommitRequest, BeVirtualizingDataViewCommitResponse> commit,
    ITaskHost taskHost = null)
  {
    BeDataGrid beDataGrid1 = new BeDataGrid(configuration);
    BeVirtualizingDataView dataView = beDataGrid1.DataView;
    if (taskHost != null)
    {
      dataView.CommitAsync.Set((Func<Lifetime, BeVirtualizingDataViewCommitRequest, RdTask<BeVirtualizingDataViewCommitResponse>>) ((lt, request) => RdTaskEx.ToRdTask<BeVirtualizingDataViewCommitResponse>(taskHost.Start<BeVirtualizingDataViewCommitResponse>(taskHost.Create<BeVirtualizingDataViewCommitResponse>(lt, (Func<BeVirtualizingDataViewCommitResponse>) (() => commit(request)), (InterruptionSet) null, TaskCreationOptions.None, (TaskJetProperties) null, "Src\\UI\\Extensions\\BeDataGridExtensions.cs", nameof (GetBeDataGrid))))), (IScheduler) null, (IScheduler) null);
      dataView.FetchAsync.Set((Func<Lifetime, BeVirtualizingDataViewFetchRequest, RdTask<BeVirtualizingDataViewItemCollection>>) ((lt, range) => RdTaskEx.ToRdTask<BeVirtualizingDataViewItemCollection>(taskHost.Start<BeVirtualizingDataViewItemCollection>(taskHost.Create<BeVirtualizingDataViewItemCollection>(lt, (Func<BeVirtualizingDataViewItemCollection>) (() => new BeVirtualizingDataViewItemCollection(CollectionUtil.ToList<BeVirtualizingDataViewItem, BeVirtualizingDataViewItem>(fetch(range.From, range.To), (Func<BeVirtualizingDataViewItem, BeVirtualizingDataViewItem>) (item => item)))), (InterruptionSet) null, TaskCreationOptions.None, (TaskJetProperties) null, "Src\\UI\\Extensions\\BeDataGridExtensions.cs", nameof (GetBeDataGrid))))), (IScheduler) null, (IScheduler) null);
      return beDataGrid1;
    }
    dataView.CommitAsync.Set((Func<Lifetime, BeVirtualizingDataViewCommitRequest, RdTask<BeVirtualizingDataViewCommitResponse>>) ((lt, request) =>
    {
      BeVirtualizingDataViewCommitResponse viewCommitResponse = commit(request);
      RdTask<BeVirtualizingDataViewCommitResponse> beDataGrid2 = new RdTask<BeVirtualizingDataViewCommitResponse>();
      beDataGrid2.Set(viewCommitResponse);
      return beDataGrid2;
    }), (IScheduler) null, (IScheduler) null);
    dataView.FetchAsync.Set((Func<Lifetime, BeVirtualizingDataViewFetchRequest, RdTask<BeVirtualizingDataViewItemCollection>>) ((lt, range) =>
    {
      BeVirtualizingDataViewItemCollection viewItemCollection = new BeVirtualizingDataViewItemCollection(CollectionUtil.ToList<BeVirtualizingDataViewItem, BeVirtualizingDataViewItem>(fetch(range.From, range.To), (Func<BeVirtualizingDataViewItem, BeVirtualizingDataViewItem>) (item => item)));
      RdTask<BeVirtualizingDataViewItemCollection> beDataGrid3 = new RdTask<BeVirtualizingDataViewItemCollection>();
      beDataGrid3.Set(viewItemCollection);
      return beDataGrid3;
    }), (IScheduler) null, (IScheduler) null);
    return beDataGrid1;
  }

  public static BeDataGridConfiguration GetBeDataGridConfiguration(
    IEnumerable<BeDataGridColumnDefinition> columnDefinitions,
    int frozenColumnCount = 0)
  {
    return new BeDataGridConfiguration(CollectionUtil.ToList<BeDataGridColumnDefinition, BeDataGridColumnDefinition>(columnDefinitions, (Func<BeDataGridColumnDefinition, BeDataGridColumnDefinition>) (item => item)), frozenColumnCount);
  }

  [NotNull]
  [CoveredInTest]
  public static BeDialog GetDialog(
    BeControl dialogContent,
    string title,
    string id,
    DialogModality modality = DialogModality.NON_MODAL,
    BeControlSize size = null,
    DialogLayoutPersistenceMode layoutPersistenceMode = DialogLayoutPersistenceMode.SIZE_AND_POSITION,
    BeDialogControlBox controlBox = BeDialogControlBox.MINIMIZE_MAXIMIZE_AND_CLOSE,
    BeDialogStyle style = BeDialogStyle.SIMPLE,
    bool isResizable = true)
  {
    BeDialog control = new BeDialog(BeControls.SharedRdProjectIdHolder.RdProjectId, modality, title, size ?? BeControlSizes.GetDefaultSize(), isResizable, BeMargins.Create(BeMarginType.DefaultDialogMargin, BeMarginType.DefaultDialogMargin, BeMarginType.DefaultDialogMargin, BeMarginType.DefaultDialogMargin), (BeEventLog) null, !StringUtil.IsNullOrWhitespace(id) ? layoutPersistenceMode : DialogLayoutPersistenceMode.NONE, controlBox, style);
    control.Content.Value = dialogContent;
    control.HelpButton.Value = (BePredefinedBehaviorButton) null;
    control.AcceptButton.Value = (BePredefinedBehaviorButton) null;
    control.CancelButton.Value = (BePredefinedBehaviorButton) null;
    control.Loaded.Value = false;
    control.MinSize.Value = BeControlSizes.GetDefaultSize();
    control.MaxSize.Value = (BeControlSize) null;
    control.Init(id);
    control.Buttons.Value = new List<BeAbstractButton>();
    control.ExtraFooterContent.Value = (BeControl) new BeSpacer();
    return control;
  }

  public static BeTextArea GetTextArea(
    Lifetime lifetime,
    IProperty<string> text,
    string placeholder = "")
  {
    BeTextArea textArea = new BeTextArea(placeholder: placeholder);
    text.Bind<string>(lifetime, textArea.Text);
    return textArea;
  }

  public static BeTextControl GetTextControl(
    string initialText = "",
    bool isReadonly = true,
    RdLanguage rdLanguage = null,
    string id = "")
  {
    BeTextControl control = new BeTextControl(new BeTextBoxSettings());
    control.Init(id);
    control.Text.Value = initialText;
    control.Settings.Readonly.Value = isReadonly;
    control.Settings.TextSettings.FontStyle.Value = BeFontStyle.DEFAULT;
    control.Settings.TextSettings.FontSize.Value = BeFontSize.DEFAULT;
    control.Settings.UseCamelHumps.Value = false;
    return control;
  }

  [CoveredInTest]
  public static BeTextControl GetTextControl(
    IProperty<string> property,
    Lifetime lifetime,
    bool isReadonly = true,
    RdLanguage rdLanguage = null,
    string id = "")
  {
    BeTextControl textControl = BeControls.GetTextControl(property.Value, isReadonly, rdLanguage, PropertyId<string>.op_Implicit(property.Id));
    property.Bind<string>(lifetime, textControl.Text);
    return textControl;
  }

  [NotReadyForTest]
  public static BeTextControlWithLanguage GetLanguageTextControl(
    [CanBeNull] RdProjectId projectId,
    string initialText = "",
    bool isReadonly = true,
    RdLanguage rdLanguage = null,
    string id = "")
  {
    BeTextControl textControl = BeControls.GetTextControl(initialText, isReadonly, rdLanguage, id);
    BeTextControlWithLanguage control = new BeTextControlWithLanguage(projectId, textControl, rdLanguage, (string) null, false);
    control.Init();
    return control;
  }

  [ReadyForTest]
  public static BeEditor GetEditor([CanBeNull] RdProjectId projectId, RdLanguage rdLanguage, string id = "")
  {
    return BeControls.GetEditor(projectId, (BeRichAttributedText) null, rdLanguage, id);
  }

  [ReadyForTest]
  public static BeEditor GetEditor(
    [CanBeNull] RdProjectId projectId,
    BeRichAttributedText initialText = null,
    RdLanguage rdLanguage = null,
    string id = "")
  {
    BeEditor control = new BeEditor(projectId, initialText ?? BeControls.GetRichAttributedText(), rdLanguage);
    control.Init(id);
    return control;
  }

  [ReadyForTest]
  public static BeEditor Add(
    this BeEditor editor,
    [NotNull] ITextAttributesKeyProvider keyProvider,
    string text,
    AttributeId id = null)
  {
    editor.Text.Text.Value.Append(keyProvider, text, id);
    return editor;
  }

  [ReadyForTest]
  public static BeEditor SetText(this BeEditor editor, RichAttributedTextModel text)
  {
    editor.Text.Text.Value = text;
    return editor;
  }

  [ReadyForTest]
  public static BeTextControlWithLanguage GetLanguageTextControl(
    [CanBeNull] RdProjectId projectId,
    IProperty<string> property,
    Lifetime lifetime,
    bool isReadonly = true,
    RdLanguage rdLanguage = null,
    string customFileName = null,
    bool createPsiFile = false)
  {
    BeTextControl textControl = BeControls.GetTextControl(property, lifetime, isReadonly, rdLanguage, PropertyId<string>.op_Implicit(property.Id));
    BeTextControlWithLanguage control = new BeTextControlWithLanguage(projectId ?? BeControls.SharedRdProjectIdHolder.RdProjectId, textControl, rdLanguage, LocalizedStringExtensions.NON_LOCALIZABLE(customFileName), createPsiFile);
    control.Init();
    return control;
  }

  [CoveredInTest]
  public static BeSpacer GetSpacer() => new BeSpacer();

  [CoveredInTest]
  public static BeSeparator GetSeparator(GridOrientation orientation = GridOrientation.Horizontal)
  {
    return new BeSeparator(orientation);
  }

  /// <summary>
  /// 
  /// </summary>
  /// <param name="lifetime"></param>
  /// <param name="isReadOnly">shows is this textBox editable (false) or read-only (true) </param>
  /// <param name="id">id of the textBox</param>
  /// <param name="style">Enum, specifies the validation style</param>
  /// <param name="initialText">initial text displayed in textBox</param>
  /// <param name="onUpdate">Specifies action triggered on update</param>
  /// <param name="updateSourceTrigger">Enum, specifies when update should be triggered</param>
  /// <param name="placeholder">Background text displayed when no input from user</param>
  /// <returns></returns>
  [NotNull]
  public static BeTextBox GetTextBox(
    Lifetime lifetime,
    bool isReadOnly = false,
    string id = "",
    ValidationStyle style = ValidationStyle.Border,
    string initialText = "",
    Action<string> onUpdate = null,
    UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.TextChanged,
    string placeholder = "")
  {
    BeTextBox beTextBox = new BeTextBox(new BeTextBoxSettings(updateSourceTrigger));
    beTextBox.Init(id);
    beTextBox.ValidationResult.Value = new ValidationResult()
    {
      Icon = {
        Value = (IconModel) null
      }
    };
    beTextBox.HandledByParent.Value = false;
    beTextBox.ValidationResult.Value.Icon.Value = (IconModel) null;
    beTextBox.ValidationStyle.Value = style;
    ((ISource<ValidationTrigger>) beTextBox.Revalidate).Advise(lifetime, (Action<ValidationTrigger>) (s => { }));
    beTextBox.CompletionItems.Value = new List<BeCompletionElement>();
    beTextBox.Text.Value = initialText;
    beTextBox.Placeholder.Value = placeholder;
    beTextBox.Settings.Caret.Value = 0;
    beTextBox.Settings.SelectionLength.Value = beTextBox.Text.Value.Length;
    beTextBox.Settings.Readonly.Value = isReadOnly;
    beTextBox.Settings.TextSettings.FontStyle.Value = BeFontStyle.DEFAULT;
    beTextBox.Settings.TextSettings.FontSize.Value = BeFontSize.DEFAULT;
    beTextBox.Settings.UseCamelHumps.Value = false;
    beTextBox.LeftActions.Value = new List<BeAbstractButton>();
    beTextBox.RightActions.Value = new List<BeAbstractButton>();
    ((ISource<string>) beTextBox.Text).Advise(lifetime, (Action<string>) (t =>
    {
      Action<string> action = onUpdate;
      if (action != null)
        action(t);
      if (updateSourceTrigger != UpdateSourceTrigger.TextChanged || !beTextBox.IsBound)
        return;
      beTextBox.Revalidate.Fire(ValidationTrigger.ValueChanged);
    }));
    return beTextBox;
  }

  public static BeHtmlViewer GetHtmlViewer(
    Lifetime lifetime,
    IProperty<string> property,
    bool isReadOnly = false)
  {
    BeHtmlViewer htmlViewer = new BeHtmlViewer(isReadOnly);
    property.Bind<string>(lifetime, htmlViewer.Text);
    return htmlViewer;
  }

  public static (BePasswordTextBox password, BePasswordTextBox confirmation) GetBePasswordTextBoxWithConfirmation(
    Lifetime lifetime,
    IProperty<string> property)
  {
    BePasswordTextBox bePasswordTextBox1 = BeControls.GetBePasswordTextBox(lifetime, property).WithValidationRule<BePasswordTextBox, string>(lifetime, (Func<string, bool>) (v => v == property.Value), JetBrains.IDE.Resources.Strings.PasswordShouldNotBeEmpty_Text);
    BePasswordTextBox passwordConfirmationTextBox = BeControls.GetBePasswordTextBox(lifetime, "PasswordConfirmationProperty");
    passwordConfirmationTextBox.WithValidationRule<BePasswordTextBox, string>(lifetime, (Func<string, bool>) (v => v == property.Value), JetBrains.IDE.Resources.Strings.PasswordsMustMatch_Text);
    IPropertySignalEx.Advise_HasNew<string>(property.Change, lifetime, (Action) (() =>
    {
      if (!passwordConfirmationTextBox.IsBound)
        return;
      passwordConfirmationTextBox.Revalidate.Fire(ValidationTrigger.ValueChanged);
    }));
    BePasswordTextBox bePasswordTextBox2 = passwordConfirmationTextBox;
    return (bePasswordTextBox1, bePasswordTextBox2);
  }

  public static BePasswordTextBox GetBePasswordTextBox(
    Lifetime lifetime,
    IProperty<string> property)
  {
    BePasswordTextBox bePasswordTextBox = BeControls.GetBePasswordTextBox(lifetime, PropertyId<string>.op_Implicit(property.Id));
    property.Bind<string>(lifetime, bePasswordTextBox.Text);
    return bePasswordTextBox;
  }

  public static BePasswordTextBox GetBePasswordTextBox(Lifetime lifetime, string id = "")
  {
    BePasswordTextBox bePasswordTextBox = new BePasswordTextBox();
    bePasswordTextBox.ControlId.Value = id;
    return bePasswordTextBox;
  }

  [NoTestNeeded]
  public static BeArrowControl GetLeftArrow(
    string text,
    JetRgbaColor color,
    (Lifetime lt, Action action) onClick = default ((Lifetime lt, Action action)))
  {
    BeArrowControl arrow = BeControls.GetArrow(text, string.Empty, color, JetRgbaColors.Transparent, onClick);
    arrow.ArrowOrientation.Value = ArrowOrientation.LEFT;
    return arrow;
  }

  [NoTestNeeded]
  public static BeArrowControl GetRightArrow(
    string text,
    JetRgbaColor color,
    (Lifetime lt, Action action) onClick = default ((Lifetime lt, Action action)))
  {
    BeArrowControl arrow = BeControls.GetArrow(string.Empty, text, JetRgbaColors.Transparent, color, onClick);
    arrow.ArrowOrientation.Value = ArrowOrientation.RIGHT;
    return arrow;
  }

  private static BeArrowControl GetArrow(
    string leftText,
    string rightText,
    JetRgbaColor leftColor,
    JetRgbaColor rightColor,
    (Lifetime lt, Action action) onClick = default ((Lifetime lt, Action action)))
  {
    BeArrowControl control = new BeArrowControl((AbstractColor) leftColor.ToModel(), (AbstractColor) rightColor.ToModel(), leftText, rightText);
    control.Init();
    (Lifetime lt, Action action) tuple = onClick;
    if (Lifetime.op_Inequality(tuple.lt, new Lifetime()) || (Delegate) tuple.action != (Delegate) null)
      ((ISource<Unit>) control.Click).Advise(onClick.lt, (Action<Unit>) (unit => onClick.action()));
    return control;
  }

  [NoTestNeeded]
  public static BeArrowControl GetDoubleEndArrow(
    string leftText,
    string rightText,
    JetRgbaColor leftColor,
    JetRgbaColor rightColor,
    (Lifetime lt, Action action) onClick = default ((Lifetime lt, Action action)))
  {
    BeArrowControl arrow = BeControls.GetArrow(leftText, rightText, leftColor, rightColor, onClick);
    arrow.ArrowOrientation.Value = ArrowOrientation.BOTH;
    return arrow;
  }

  /// <summary>
  ///   Get one-dimension directional grid control, where all elements get size they need
  /// </summary>
  /// <param name="orientation">Direction of grid</param>
  /// <param name="controls">List of controls to add</param>
  /// <returns>New grid control</returns>
  [CoveredInTest]
  public static BeGrid GetAutoGrid(GridOrientation orientation = GridOrientation.Vertical, params BeControl[] controls)
  {
    return BeControls.GetEmptyGrid(orientation).AddElements(controls);
  }

  /// <summary>
  ///   Get one-dimension directional grid control, where all elements get specified size either * or auto
  /// </summary>
  /// <param name="orientation">Direction</param>
  /// <param name="controls">List of elements and corresponding sizes (* or auto)</param>
  /// <returns>New grid control</returns>
  [NotNull]
  [CoveredInTest]
  public static BeGrid GetGrid(
    GridOrientation orientation = GridOrientation.Vertical,
    params (BeControl, BeSizingType)[] controls)
  {
    return BeControls.GetEmptyGrid(orientation).AddElements(controls);
  }

  /// <summary>Get empty one-dimension directional grid control</summary>
  /// <param name="orientation">Direction of grid</param>
  /// <param name="intercellSpacing">defines size of space between cells in grid</param>
  /// <returns>New grid control</returns>
  [NotNull]
  [CoveredInTest]
  public static BeGrid GetEmptyGrid(GridOrientation orientation = GridOrientation.Vertical, BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    BeGrid control = new BeGrid(orientation, intercellSpacing);
    control.Init();
    control.Items.Value = new List<BeGridElement>();
    return control;
  }

  /// <summary>
  ///   Get layout grid control, which can have multiple columns.
  ///   Elements inside can fill multiple columns, but not rows.
  /// </summary>
  /// <param name="columnSizes">sizes of columns(auto\*) splitted by ','</param>
  /// <param name="intercellSpacing"></param>
  /// <returns>New control</returns>
  [CoveredInTest]
  public static BeSpanGrid GetSpanGrid([Localizable(false)] string columnSizes, BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    int result;
    return BeControls.GetSpanGrid(((IEnumerable<string>) columnSizes.Split(',')).Select<string, (BeSizingType, int, string)>((Func<string, (BeSizingType, int, string)>) (it => !it.EndsWith("*") ? (BeSizingType.Fit, 1, "") : (BeSizingType.Fill, int.TryParse(StringExtensions.SubstringBefore(it, "*"), out result) ? result : 1, ""))), intercellSpacing);
  }

  public static BeSpanGrid GetSpanGrid(
    (BeSizingType columnSize, string columnName)[] columns,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.GetSpanGrid(((IEnumerable<(BeSizingType, string)>) columns).Select<(BeSizingType, string), (BeSizingType, int, string)>((Func<(BeSizingType, string), (BeSizingType, int, string)>) (it => (it.columnSize, 1, it.columnName))), intercellSpacing);
  }

  public static BeSpanGrid GetSpanGrid(
    IEnumerable<(BeSizingType columnSize, int multiplier, string columnName)> columns,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    BeSpanGrid control = new BeSpanGrid(CollectionUtil.AsList<BeGridColumnDefinition>(columns.Select<(BeSizingType, int, string), BeGridColumnDefinition>((Func<(BeSizingType, int, string), BeGridColumnDefinition>) (it => new BeGridColumnDefinition(BeControls.GetUnitSize(it.columnSize, it.multiplier), it.columnName)))), intercellSpacing);
    control.Init();
    return control;
  }

  public static BeControl ExcludeFromSearchResultHighlighting(this BeControl control)
  {
    return (BeControl) new BeSearchResultHighlightingControl(false, control);
  }

  public static BeDynamicControlContainer GetDynamicControlContainer()
  {
    return new BeDynamicControlContainer();
  }

  public static BeMutableGrid MutableGrid(
    GridOrientation orientation = GridOrientation.Vertical,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    BeMutableGrid beMutableGrid = new BeMutableGrid(orientation, intercellSpacing);
    beMutableGrid.Enabled.Value = true;
    beMutableGrid.Visible.Value = ControlVisibility.Visible;
    return beMutableGrid;
  }

  public static BeMutableGrid MutableHorizontalGrid(BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.MutableGrid(GridOrientation.Horizontal, intercellSpacing);
  }

  public static BeMutableGrid MutableVerticalGrid(BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.MutableGrid(intercellSpacing: intercellSpacing);
  }

  public static BeMutableSpanGrid MutableSpanGrid(
    List<BeUnitSize> columns,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    BeMutableSpanGrid beMutableSpanGrid = new BeMutableSpanGrid(columns, intercellSpacing);
    beMutableSpanGrid.Enabled.Value = true;
    beMutableSpanGrid.Visible.Value = ControlVisibility.Visible;
    return beMutableSpanGrid;
  }

  public static BeMutableSpanGrid MutableSpanGrid(string columnSizes, BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.MutableSpanGrid(CollectionUtil.AsList<BeUnitSize>(((IEnumerable<string>) columnSizes.Split(',')).Select<string, BeUnitSize>((Func<string, BeUnitSize>) (it => BeControls.GetUnitSize(it.Trim() == "*" ? BeSizingType.Fill : BeSizingType.Fit)))), intercellSpacing);
  }

  public static BeMutableSpanGrid MutableSpanGrid<T>(
    Lifetime lifetime,
    ListEvents<T> elements,
    PresentColumnElements<T> getPresentation,
    string columnSizes,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.MutableSpanGrid<T>(lifetime, elements, (PresentColumnElementsWithSpan<T>) ((lt, element, properties) => getPresentation(lt, element, properties).Select<(BeControl, BeSizingType), (BeControl, BeSizingType, int)>((Func<(BeControl, BeSizingType), (BeControl, BeSizingType, int)>) (e => (e.control, e.type, 1))).ToList<(BeControl, BeSizingType, int)>()), columnSizes, intercellSpacing);
  }

  public static BeMutableSpanGrid MutableSpanGrid<T>(
    Lifetime lifetime,
    ListEvents<T> elements,
    PresentColumnElementWithFill<T> getPresentation,
    string columnSizes,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.MutableSpanGrid<T>(lifetime, elements, (PresentColumnElementsWithSpan<T>) ((lt, element, properties) => getPresentation(lt, element, properties).Select<BeControl, (BeControl, BeSizingType, int)>((Func<BeControl, (BeControl, BeSizingType, int)>) (e => (e, BeSizingType.Fill, 1))).ToList<(BeControl, BeSizingType, int)>()), columnSizes, intercellSpacing);
  }

  public static BeMutableSpanGrid MutableAutoSpanGrid<T>(
    Lifetime lifetime,
    ListEvents<T> elements,
    PresentColumnElementWithMinSize<T> getPresentation,
    string columnSizes,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.MutableSpanGrid<T>(lifetime, elements, (PresentColumnElementsWithSpan<T>) ((lt, element, properties) => getPresentation(lt, element, properties).Select<BeControl, (BeControl, BeSizingType, int)>((Func<BeControl, (BeControl, BeSizingType, int)>) (e => (e, BeSizingType.Fit, 1))).ToList<(BeControl, BeSizingType, int)>()), columnSizes, intercellSpacing);
  }

  public static BeMutableSpanGrid MutableSpanGrid<T>(
    Lifetime lifetime,
    ListEvents<T> elements,
    PresentColumnElementsWithSpan<T> getPresentation,
    string columnSizes,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    BeMutableSpanGrid spanGrid = BeControls.MutableSpanGrid(columnSizes, intercellSpacing);
    elements.AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (e =>
    {
      int index = e.Index;
      AddRemove action = ((AddRemoveEventArgs<T>) e).Action;
      if (action != null)
      {
        if (action != 1)
          throw new ArgumentOutOfRangeException();
        if (((ICollection<BeSpanRowElement>) spanGrid.Items).Count <= index)
          return;
        spanGrid.Remove(index);
      }
      else
      {
        SpanGridRowProperties listNodeProperties = new SpanGridRowProperties();
        List<(BeControl, BeSizingType, int)> valueTupleList = getPresentation(lifetime, ((EventArgs<T>) e).Value, listNodeProperties);
        spanGrid.InsertRow(index, listNodeProperties.RowSize.Value, false, CollectionUtil.AsArray<(BeControl, BeSizingType, int)>((IEnumerable<(BeControl, BeSizingType, int)>) valueTupleList));
      }
    }));
    return spanGrid;
  }

  public static BeMenuItem GetMenuFromEnum<T>(
    IProperty<T> property,
    Lifetime lifetime,
    IIconHost iconHost,
    MenuView headerView = MenuView.ICON_AND_TEXT,
    IEnumerable<T> except = null,
    Action<T, T> updateOnClick = null,
    string requiredTextHeader = null)
  {
    IProperty<string> description = IPropertyEx.Select<T, string>(property, lifetime, "BeControls.MenuEnum.Description", (Func<T, string>) (i => (i is Enum eValue1 ? eValue1.Description() : (string) null) ?? string.Empty));
    IProperty<IconModel> point1 = IPropertyEx.Select<T, IconModel>(property, lifetime, "BeControls.MenuEnum.Description", (Func<T, IconModel>) (i => !(i is Enum eValue2) ? (IconModel) null : eValue2.IconId(iconHost)));
    JetBrains.Rider.Model.UIAutomation.BeLabel header = requiredTextHeader == null ? description.GetBeLabel(lifetime) : requiredTextHeader.GetBeLabel();
    switch (headerView)
    {
      case MenuView.ICON:
        header = BeControls.GetLabel();
        point1.Bind<IconModel>(lifetime, header.Icon);
        IPropertySignalEx.Advise_HasNew<string>(description.Change, lifetime, (Action<PropertyChangedEventArgs<string>>) (d => header.Tooltip.Value = d.New));
        goto case MenuView.TEXT;
      case MenuView.ICON_AND_TEXT:
        point1.Bind<IconModel>(lifetime, header.Icon);
        goto case MenuView.TEXT;
      case MenuView.TEXT:
        return BeControls.GetMenuFromEnum<T>(property, (BeControl) header, lifetime, iconHost, except, updateOnClick);
      default:
        throw new ArgumentOutOfRangeException(nameof (headerView), (object) headerView, (string) null);
    }
  }

  public static BeMenuItem GetMenuItem(string header, Lifetime lifetime = default (Lifetime), Action onClick = null)
  {
    BeMenuItem control = new BeMenuItem();
    control.Init();
    control.Header.Value = (BeControl) BeControls.GetButton((BeAbstractText) header.GetBeLabel(), lifetime, onClick, BeButtonStyle.NO_BORDER);
    return control;
  }

  public static BeControl GetMenu(string header, IEnumerable<BeControl> menuItems)
  {
    return (BeControl) BeControls.GetGrid(GridOrientation.Horizontal).AddElement((BeControl) header.GetBeLabel().GetMenuItem(menuItems));
  }

  public static BeMenuItem GetMenuItem(this BeControl header, IEnumerable<BeControl> innerItems = null)
  {
    BeMenuItem control = new BeMenuItem();
    control.Init();
    control.Header.Value = header;
    if (innerItems != null)
      control.InnerMenuItems.Value = innerItems.ToList<BeControl>();
    return control;
  }

  public static BeMenuItem GetMenu<T>(
    IProperty<T> property,
    Func<T, T, BeControl> reloadHeaderPresentation,
    Lifetime lifetime,
    IEnumerable<T> values,
    Func<T, BeAbstractText> getItemsPresentation)
  {
    BeMenuItem beMenuItem = new BeMenuItem();
    beMenuItem.Init();
    beMenuItem.Header.Value = reloadHeaderPresentation(default (T), property.Value) ?? (BeControl) BeControls.GetSpacer();
    IEnumerable<BeButton> source = values.Select<T, BeButton>((Func<T, BeButton>) (t => BeControls.GetButton(getItemsPresentation(t), lifetime, (Action) (() =>
    {
      BeControl beControl = reloadHeaderPresentation(property.Value, t);
      if (beControl != null)
        beMenuItem.Header.Value = beControl;
      property.Value = t;
    }), BeButtonStyle.NO_BORDER)));
    beMenuItem.InnerMenuItems.Value = source.Cast<BeControl>().ToList<BeControl>();
    return beMenuItem;
  }

  public static BeMenuItem GetMenuFromEnum<T>(
    IProperty<T> property,
    Func<T, T, BeControl> getHeader,
    Func<T, BeAbstractText> getPresentation,
    Lifetime lifetime,
    IEnumerable<T> except = null,
    Action<T, T> updateOnClick = null)
    where T : class
  {
    IEnumerable<T> enumValues = BeUtil.GetEnumValues<T>();
    return BeControls.GetMenu<T>(property, getHeader, lifetime, except != null ? enumValues.Except<T>(except) : enumValues, getPresentation);
  }

  public static BeMenuItem GetMenuFromEnum<T>(
    IProperty<T> property,
    Func<T, BeAbstractText> getPresentation,
    Lifetime lifetime,
    IEnumerable<T> except = null,
    Action<T, T> updateOnClick = null)
  {
    IEnumerable<T> enumValues = BeUtil.GetEnumValues<T>();
    return BeControls.GetMenu<T>(property, (Func<T, T, BeControl>) ((ot, nt) => (BeControl) getPresentation(nt)), lifetime, except != null ? enumValues.Except<T>(except) : enumValues, getPresentation);
  }

  public static BeMenuItem GetMenuFromEnum<T>(
    IProperty<T> property,
    BeControl headerPresentation,
    Lifetime lifetime,
    IIconHost iconHost,
    IEnumerable<T> except = null,
    Action<T, T> updateOnClick = null)
  {
    IEnumerable<T> enumValues = BeUtil.GetEnumValues<T>();
    return BeControls.GetMenu<T>(property, (Func<T, T, BeControl>) ((ot, nt) =>
    {
      Action<T, T> action = updateOnClick;
      if (action != null)
        action(ot, nt);
      return headerPresentation;
    }), lifetime, except != null ? enumValues.Except<T>(except) : enumValues, (Func<T, BeAbstractText>) (t =>
    {
      Enum eValue = (object) t as Enum;
      return (BeAbstractText) eValue.Description().GetBeLabel(eValue.IconId(iconHost));
    }));
  }

  public static BeControl GetMenu(this BeControl mainItem, IEnumerable<BeControl> menuItems)
  {
    return (BeControl) BeControls.GetGrid(GridOrientation.Horizontal).AddElement((BeControl) mainItem.GetMenuItem(menuItems));
  }

  public static BeMenuItem GetMenuFromEnum<T>(
    IProperty<T> property,
    Func<T, T, BeControl> updateHeader,
    Lifetime lifetime,
    IIconHost iconHost,
    IEnumerable<T> except = null,
    Action<T, T> updateOnClick = null)
  {
    IEnumerable<T> enumValues = BeUtil.GetEnumValues<T>();
    return BeControls.GetMenu<T>(property, updateHeader, lifetime, except != null ? enumValues.Except<T>(except) : enumValues, (Func<T, BeAbstractText>) (t =>
    {
      Enum eValue = (object) t as Enum;
      return (BeAbstractText) eValue.Description().GetBeLabel(eValue.IconId(iconHost));
    }));
  }

  public static BeControl GetPathChooser(
    Lifetime lifetime,
    IProperty<string> stringPathProperty,
    FileSystemPath initialValue,
    FileSystemPath valueToRevertTo,
    [CanBeNull] IIconHost iconHost,
    ICommonFileDialogs dialogs,
    BrowsePathOptions pathChooser,
    IEnumerable<string> predefinedValues = null,
    string prefix = "",
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    if (FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>.op_Inequality((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialValue, (FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) null) && FileSystemPathEx.IsNullOrEmpty(FileSystemPath.TryParse(stringPathProperty.Value, (FileSystemPathInternStrategy) 0)))
      stringPathProperty.Value = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialValue).FullPath;
    if (!(predefinedValues is string[] strArray))
      strArray = predefinedValues != null ? predefinedValues.ToArray<string>() : (string[]) null;
    string[] predefinedValues1 = strArray;
    IPathControlData<BeControlWithEditableText> data = CollectionUtil.IsNullOrEmpty<string>((ICollection<string>) predefinedValues1) || CollectionUtil.IsSingle<string>((ICollection<string>) predefinedValues1) && (predefinedValues1[0].Equals(((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) initialValue)?.FullPath) || predefinedValues1[0].Equals(((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) valueToRevertTo)?.FullPath)) ? (IPathControlData<BeControlWithEditableText>) new TextBoxInGridPathData(stringPathProperty, defaultValue: valueToRevertTo, pathChooser: pathChooser, rules: simpleRules) : (IPathControlData<BeControlWithEditableText>) new EditableComboPathControlData(stringPathProperty, defaultValue: valueToRevertTo, predefinedValues: (IEnumerable<string>) predefinedValues1, pathChooser: pathChooser, rules: simpleRules);
    data.Validate = (Func<IPath, (string, IconModel, ValidationStates)>) (v =>
    {
      Func<FileSystemPath, (string, ValidationStates)> func = additionalValidation;
      (string, ValidationStates) valueTuple = func != null ? func((FileSystemPath) v) : ("", ValidationStates.validationPassed);
      return (valueTuple.Item1, (IconModel) null, valueTuple.Item2);
    });
    if (resetHandler != null)
      data.ResetHandler = resetHandler;
    return (BeControl) BeControls.GetPathSelectionElement<BeControlWithEditableText>(data, lifetime, iconHost, dialogs, prefix);
  }

  public static BeControl GetFolderChooser(
    Lifetime lifetime,
    IProperty<FileSystemPath> setting,
    string toolTipText,
    FileSystemPath initialValue,
    [CanBeNull] IconHostBase iconHost,
    ICommonFileDialogs dialogs,
    FileSystemPath valueToRevertTo = null,
    bool canBeEmpty = false,
    string prefix = "",
    IEnumerable<string> predefinedValues = null,
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    Property<string> stringPathProperty = new Property<string>(lifetime, "BeControls.AddFileChooserOption.String." + PropertyId<FileSystemPath>.op_Implicit(setting.Id));
    PropertyBinding.CreateBidirectional<FileSystemPath, string>(lifetime, setting, (IProperty<string>) stringPathProperty, (Func<FileSystemPath, string>) (path => ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path)?.FullPath ?? ""), (Func<string, FileSystemPath>) (path => FileSystemPath.Parse(path ?? "", (FileSystemPathInternStrategy) 1)));
    return BeControls.GetPathChooser(lifetime, (IProperty<string>) stringPathProperty, initialValue, valueToRevertTo, (IIconHost) iconHost, dialogs, BrowsePathOptions.OpenFolder, predefinedValues, prefix, simpleRules, additionalValidation, resetHandler);
  }

  public static BeControl GetFileChooser(
    Lifetime lifetime,
    IProperty<FileSystemPath> setting,
    string toolTipText,
    FileSystemPath initialValue,
    [CanBeNull] IconHostBase iconHost,
    ICommonFileDialogs dialogs,
    FileSystemPath valueToRevertTo = null,
    bool canBeEmpty = false,
    string prefix = "",
    IEnumerable<string> predefinedValues = null,
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    Property<string> stringPathProperty = new Property<string>(lifetime, "BeControls.AddFileChooserOption.String." + PropertyId<FileSystemPath>.op_Implicit(setting.Id));
    PropertyBinding.CreateBidirectional<FileSystemPath, string>(lifetime, setting, (IProperty<string>) stringPathProperty, (Func<FileSystemPath, string>) (path => ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path)?.FullPath ?? ""), (Func<string, FileSystemPath>) (path => FileSystemPath.Parse(path ?? "", (FileSystemPathInternStrategy) 1)));
    return BeControls.GetPathChooser(lifetime, (IProperty<string>) stringPathProperty, initialValue, valueToRevertTo, (IIconHost) iconHost, dialogs, BrowsePathOptions.OpenFile, predefinedValues, prefix, simpleRules, additionalValidation, resetHandler);
  }

  [NotReadyForTest]
  public static BePopup GetPopup(
    BeControl dialogContent,
    string id,
    ITextControl textControl,
    ITextControlIdHost textControlIdHost,
    TextRange range,
    BeMargin popupMargin = null)
  {
    BePopup control = new BePopup(popupMargin == null ? dialogContent : dialogContent.WithMargin(popupMargin, new Lifetime()), new RdTextRange(((TextRange) ref range).StartOffset, ((TextRange) ref range).EndOffset), textControlIdHost.GetTextControlId(textControl));
    control.Init();
    control.Extend<ITextControl>(textControl);
    return control;
  }

  [NotNull]
  public static RichTextModel GetModelRichText(string text) => new JetBrains.UI.RichText.RichText(text).ToModelRichText();

  public static BeRichText GetRichText(
    string text,
    JetFontStyles? fontStyle = null,
    JetRgbaColor? fgColor = null,
    [CanBeNull] IconModel iconId = null,
    bool wrap = false)
  {
    return new JetBrains.UI.RichText.RichText(text, new TextStyle(fontStyle.GetValueOrDefault(), fgColor.GetValueOrDefault())).ToModelRichText().GetBeRichText(iconId, wrap);
  }

  public static BeRichText GetRichText(bool wrap = false)
  {
    BeRichText richText = new BeRichText(wrap);
    richText.Icon.Value = (IconModel) null;
    richText.Text.Value = new JetBrains.UI.RichText.RichText().ToModelRichText();
    richText.ShortcutIndex.Value = -1;
    richText.Target.Value = "";
    richText.ControlId.Value = "";
    richText.Settings.FontSize.Value = BeFontSize.DEFAULT;
    richText.Settings.FontStyle.Value = BeFontStyle.DEFAULT;
    return richText;
  }

  public static BeRichText GetRichText(
    IProperty<string> description,
    Lifetime lifetime,
    JetFontStyles fontStyle,
    JetRgbaColor? fgColor = null,
    [CanBeNull] IconModel icon = null,
    bool wrap = false)
  {
    return BeControls.GetRichText(description, lifetime, new TextStyle(fontStyle, fgColor.GetValueOrDefault()), icon, wrap);
  }

  public static BeRichText GetRichText(
    IProperty<string> description,
    Lifetime lifetime,
    TextStyle textStyle,
    [CanBeNull] IconModel icon = null,
    bool wrap = false)
  {
    BeRichText beRichText = IPropertyEx.Select<string, RichTextModel>(description, lifetime, "BeRichText.ConvertFromString", (Func<Lifetime, string, RichTextModel>) ((lt, s) => new JetBrains.UI.RichText.RichText(s, textStyle).ToModelRichText())).GetBeRichText(lifetime, wrap);
    if (icon != null)
      beRichText.Icon.Value = icon;
    return beRichText;
  }

  public static BeRichAttributedText GetRichAttributedText(string text, bool wrap = false)
  {
    BeRichAttributedText richAttributedText = BeControls.GetRichAttributedText(wrap);
    richAttributedText.SetText(text);
    return richAttributedText;
  }

  public static BeRichAttributedText GetRichAttributedText(bool wrap = false)
  {
    BeRichAttributedText richAttributedText = new BeRichAttributedText(wrap);
    richAttributedText.Icon.Value = (IconModel) null;
    richAttributedText.Text.Value = new RichAttributedTextModel(new List<RichAttributedStringModel>());
    richAttributedText.ShortcutIndex.Value = -1;
    richAttributedText.Target.Value = "";
    richAttributedText.ControlId.Value = "";
    richAttributedText.Enabled.Value = true;
    richAttributedText.Visible.Value = ControlVisibility.Visible;
    return richAttributedText;
  }

  public static JetBrains.Rider.Model.UIAutomation.BeLabel GetLabel(bool wrap = false)
  {
    JetBrains.Rider.Model.UIAutomation.BeLabel control = new JetBrains.Rider.Model.UIAutomation.BeLabel(wrap);
    control.Init();
    control.Icon.Value = (IconModel) null;
    control.Text.Value = "";
    control.ShortcutIndex.Value = -1;
    control.Target.Value = "";
    control.Settings.FontSize.Value = BeFontSize.DEFAULT;
    control.Settings.FontStyle.Value = BeFontStyle.DEFAULT;
    return control;
  }

  public static JetBrains.Rider.Model.UIAutomation.BeLabel BeLabel(string text, bool wrap = false)
  {
    return text.GetBeLabel(wrapText: wrap);
  }

  public static BeValidationLabel GetValidationLabel(
    IProperty<string> propertyToValidate,
    Lifetime lifetime,
    IconModel icon = null,
    bool wrapText = false)
  {
    BeRichText beLabel = BeControls.GetRichText(wrapText);
    BeValidationLabel validationLabel = new BeValidationLabel(beLabel);
    ((ISource<ValidationTrigger>) validationLabel.Revalidate).Advise(lifetime, (Action<ValidationTrigger>) (vr => { }));
    propertyToValidate.FlowIntoRd<string>(lifetime, validationLabel.Text);
    ((IReadonlyProperty<ValidationResult>) validationLabel.ValidationResult).Change.Advise(lifetime, (Action<ValidationResult>) (vr => beLabel.Text.Value = new JetBrains.UI.RichText.RichText(vr.ResultMessage).ToModelRichText()));
    return validationLabel;
  }

  [CoveredInTest]
  public static BeControl GetMultilineLabel(
    string description,
    string delimiter,
    Lifetime lifetime = default (Lifetime),
    IconModel iconId = null)
  {
    return (BeControl) new JetBrains.UI.RichText.RichText(LocalizedStringExtensions.TODO(description.Replace(delimiter, "\n"))).ToModelRichText().GetBeRichText(iconId, true);
  }

  /// <summary>
  /// Get header control model
  /// Header is essentially a label, but intended to separate groups of controls from one another.
  /// </summary>
  /// <param name="description">Text in header</param>
  /// <param name="iconId">If not null - given icon will be displayed before the header</param>
  /// <returns>New header control</returns>
  public static BeHeader GetHeader(string description, [CanBeNull] IconModel iconId = null, HeaderStyle headerStyle = HeaderStyle.SEPARATOR)
  {
    BeHeader control = new BeHeader(headerStyle)
    {
      Text = {
        Value = description
      },
      FontSize = {
        Value = BeFontSize.DEFAULT
      }
    };
    if (iconId != null)
      control.Icon.Value = iconId;
    control.Init();
    return control;
  }

  /// <summary>Get icon control model</summary>
  [CanBeNull]
  [ContractAnnotation("null=>null;notnull=>notnull")]
  public static BeIcon GetBeIcon([CanBeNull] this IconModel icon)
  {
    return new BeIcon() { Icon = { Value = icon } };
  }

  [CanBeNull]
  [ContractAnnotation("icon:null=>null;icon:notnull=>notnull")]
  public static IconModel GetIcon([CanBeNull] this IconId icon, [NotNull] IIconHost iconHost)
  {
    return !IconId.op_Equality(icon, (IconId) null) ? iconHost.Transform(icon) : (IconModel) null;
  }

  [CanBeNull]
  [ContractAnnotation("icon:null=>null;icon:notnull=>notnull")]
  public static BeIcon GetBeIcon([CanBeNull] this IconId icon, [NotNull] IIconHost iconHost)
  {
    return !IconId.op_Equality(icon, (IconId) null) ? iconHost.Transform(icon).GetBeIcon() : (BeIcon) null;
  }

  /// <returns>New radio button control</returns>
  [CoveredInTest]
  public static BeRadioButton GetRadioButton(
    string description,
    bool initialValue = false,
    bool enabled = true,
    string controlId = "",
    bool wrapText = false)
  {
    string title = description;
    bool flag = wrapText;
    Lifetime lifetime = new Lifetime();
    int num = flag ? 1 : 0;
    return BeControls.GetRadioButton((BeAbstractText) title.GetBeLabelWithShortCut(lifetime: lifetime, wrapText: num != 0), initialValue, enabled, controlId);
  }

  public static BeRadioButton GetRadioButton(
    BeAbstractText content,
    bool initialValue = false,
    bool enabled = true,
    string controlId = "")
  {
    BeRadioButton control = new BeRadioButton(content);
    control.Init(controlId, enabled: enabled);
    control.Property.Value = initialValue;
    return control;
  }

  /// <summary>
  /// Get check box control with description from given string.
  /// </summary>
  /// <param name="description"> Text in check box. Can have '_' for accelerator</param>
  /// <param name="controlId">Id for search this checkbox inside containing element </param>
  /// <param name="lifetime">If text in checkbox doesn't change can be null</param>
  /// <param name="enabled"></param>
  /// <param name="initialValue"></param>
  /// <param name="wrapText"></param>
  /// <returns>New check box control</returns>
  public static BeCheckbox GetCheckBox(
    string description,
    string controlId,
    Lifetime lifetime = default (Lifetime),
    bool enabled = true,
    bool initialValue = false,
    bool wrapText = false)
  {
    return BeControls.GetCheckBox((BeAbstractText) description.GetBeLabelWithShortCut(lifetime: lifetime), initialValue, enabled, controlId);
  }

  public static BeCheckbox GetCheckBox(
    BeAbstractText control,
    bool initialValue = false,
    bool enabled = true,
    string controlId = "")
  {
    BeCheckbox control1 = new BeCheckbox(control);
    control1.Init(controlId, enabled: enabled);
    control1.Property.Value = new bool?(initialValue);
    return control1;
  }

  public static BeControl GetRadioGroup(
    Lifetime lifetime,
    JetBrains.UI.RichText.RichText description,
    BeRadioButton[] radioValues,
    string id = "",
    bool horizontal = false)
  {
    BeGrid grid = horizontal ? BeControls.GetEmptyGrid(GridOrientation.Horizontal, BeMarginType.IncreasedIntercellSpacing) : BeControls.GetAutoGrid();
    BeMarginType indent = BeMarginType.None;
    if (!RichTextEx.IsNullOrEmpty(description))
    {
      grid.AddElement((BeControl) description.GetBeRichText(wrap: true));
      indent = BeMarginType.RadioButton;
    }
    ((IEnumerable<BeRadioButton>) radioValues).SetSingleSelection(lifetime);
    BeControl[] array = ((IEnumerable<BeRadioButton>) radioValues).Select<BeRadioButton, BeControl>((Func<BeRadioButton, BeControl>) (r => r.WithMargin(BeMargins.Create(indent), new Lifetime()))).ToArray<BeControl>();
    grid.AddElements(array);
    grid.Enabled.Value = true;
    grid.ControlId.Value = id;
    return (BeControl) grid;
  }

  public static BeControl GetRadioGroup<T>(
    Lifetime lifetime,
    T selectedValue,
    string description,
    Func<T, RadioButtonProperties, string> present,
    string id,
    IList<T> values)
  {
    return ((IProperty<T>) new Property<T>(lifetime, "RadioGroup.Property", selectedValue)).GetBeRadioGroup<T>(lifetime, description, values, present);
  }

  internal static BeGrid GetRadioGroup<T>(
    Lifetime lifetime,
    [CanBeNull] T description,
    [CanBeNull] Action<T, BeControl[]> processValues,
    (BeRadioButton radioButton, BeControl additionalOptionContent)[] radioTuples,
    string id)
    where T : BeControl
  {
    BeGrid autoGrid = BeControls.GetAutoGrid();
    int num = (object) description == null || (object) description is BeSpacer ? 1 : (!(description is BeAbstractText model) ? 0 : (StringUtil.IsNullOrEmpty(model.GetText()) ? 1 : 0));
    BeMarginType indent = BeMarginType.None;
    if (num == 0)
    {
      indent = BeMarginType.RadioButton;
      autoGrid.AddElement((BeControl) description);
    }
    BeControl[] radioGridElements = BeControls.GetRealRadioGridElements(autoGrid, lifetime, radioTuples, indent);
    autoGrid.AddElements(radioGridElements);
    if (processValues != null)
      processValues(description, radioGridElements);
    autoGrid.Enabled.Value = true;
    autoGrid.ControlId.Value = id;
    return autoGrid;
  }

  private static BeControl[] GetRealRadioGridElements(
    BeGrid radioGroupAutomation,
    Lifetime lifetime,
    (BeRadioButton radioButton, BeControl additionalOptionContent)[] radioTuples,
    BeMarginType indent)
  {
    ((IEnumerable<(BeRadioButton, BeControl)>) radioTuples).Select<(BeRadioButton, BeControl), BeRadioButton>((Func<(BeRadioButton, BeControl), BeRadioButton>) (r => r.radioButton)).SetSingleSelection(lifetime);
    return ((IEnumerable<(BeRadioButton, BeControl)>) radioTuples).Select<(BeRadioButton, BeControl), BeControl>((Func<(BeRadioButton, BeControl), BeControl>) (r =>
    {
      BeControl beControl = r.additionalOptionContent.WithMargin(BeMargins.Create(BeMarginType.RadioButton), new Lifetime());
      r.radioButton.Property.FlowIntoRd<bool>(lifetime, beControl.Enabled);
      radioGroupAutomation.Enabled.FlowIntoRd<bool>(lifetime, r.radioButton.Enabled);
      BeControl control;
      if (r.additionalOptionContent is BeSpacer)
        control = (BeControl) r.radioButton;
      else
        control = (BeControl) BeControls.GetAutoGrid(GridOrientation.Vertical, (BeControl) r.radioButton, beControl);
      BeMargin margin = BeMargins.Create(indent);
      Lifetime lifetime1 = new Lifetime();
      return control.WithMargin(margin, lifetime1);
    })).ToArray<BeControl>();
  }

  public static BeToggleButton GetToggleButton(
    [NotNull] BeAbstractText beControl,
    Lifetime lifetime,
    [CanBeNull] IProperty<string> tooltip = null,
    string id = "",
    Action<bool> onClick = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT)
  {
    BeToggleButton control = new BeToggleButton(beControl, style);
    control.Init(id);
    if (tooltip != null)
      tooltip.Bind<string>(lifetime, control.Tooltip);
    ((IReadonlyProperty<bool>) control.IsChecked).Change.Advise(lifetime, (Action<bool>) (v =>
    {
      Action<bool> action = onClick;
      if (action == null)
        return;
      action(v);
    }));
    return control;
  }

  public static BeToggleButton GetToggleButton(
    [NotNull] BeAbstractText beControl,
    Lifetime lifetime,
    string tooltip,
    string id = "",
    Action<bool> onClick = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT)
  {
    Property<string> tooltip1 = new Property<string>("BeToggleButton.TooltipProperty", tooltip);
    return BeControls.GetToggleButton(beControl, lifetime, (IProperty<string>) tooltip1, id, onClick, style);
  }

  public static BeToggleButton GetToggleButton(
    [NotNull] IconModel icon,
    Lifetime lifetime,
    string tooltip,
    string id = "",
    Action<bool> onClick = null)
  {
    Property<string> tooltip1 = new Property<string>("BeToggleButton.TooltipProperty", tooltip);
    return BeControls.GetToggleButton((BeAbstractText) string.Empty.GetBeLabel(icon), lifetime, (IProperty<string>) tooltip1, id, onClick, BeButtonStyle.ICON);
  }

  [NotNull]
  [CoveredInTest]
  public static BeToolbar GetToolbar(
    BeControl content,
    BeDock dock = BeDock.TOP,
    string toolbarID = null,
    ToolbarStyle toolbarStyle = ToolbarStyle.DEFAULT)
  {
    BeToolbar toolbar = new BeToolbar(content, dock, toolbarStyle);
    toolbar.Visible.Value = ControlVisibility.Visible;
    toolbar.Enabled.Value = true;
    toolbar.ControlId.Value = StringUtil.IsNullOrEmpty(toolbarID) ? string.Empty : toolbarID;
    RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryLeftItems, new List<BeControl>());
    RdReactiveEx.SetValue<List<BeControl>>(toolbar.PrimaryRightItems, new List<BeControl>());
    return toolbar;
  }

  [NotNull]
  public static BeToolWindow GetToolWindow(
    [NotNull] JetBrains.Rider.Model.UIAutomation.BeLabel title,
    string id,
    bool isSingleInstance = true,
    GridOrientation orientation = GridOrientation.Horizontal,
    BePosition position = BePosition.BOTTOM,
    bool canCloseContents = false)
  {
    RdProjectId rdProjectId = BeControls.SharedRdProjectIdHolder.RdProjectId;
    BeToolWindow control = new BeToolWindow(title, BeControls.GetTabbedControl(), canCloseContents, position, false, isSingleInstance, orientation, rdProjectId);
    control.Init(id);
    control.State.Value = BeToolWindowState.ActiveAndFocused;
    return control;
  }

  [NotNull]
  public static BeToolWindow GetToolWindow(
    [NotNull] string title,
    string id,
    bool isSingleInstance = true,
    GridOrientation orientation = GridOrientation.Horizontal,
    BePosition position = BePosition.BOTTOM,
    bool canCloseContents = false)
  {
    return BeControls.GetToolWindow(title.GetBeLabelWithShortCut(lifetime: new Lifetime()), id, isSingleInstance, orientation, position, canCloseContents);
  }

  [NotNull]
  public static BeToolWindow GetToolWindow(
    [NotNull] JetBrains.Rider.Model.UIAutomation.BeLabel title,
    string toolWindowId,
    BeControl content,
    Lifetime lifetime,
    bool isSingleInstance = true,
    GridOrientation orientation = GridOrientation.Horizontal,
    BePosition position = BePosition.BOTTOM,
    IViewableProperty<BeToolWindowState> state = null,
    string tabName = null,
    string tabId = null)
  {
    if (tabId == null)
      tabId = "";
    if (tabName == null)
      tabName = string.Empty;
    BeToolWindow toolWindow = BeControls.GetToolWindow(title, toolWindowId, isSingleInstance, orientation, position).AddToolWindowTab(content, tabName, tabId, lifetime);
    if (state != null)
      state.FlowIntoRd<BeToolWindowState>(lifetime, toolWindow.State);
    return toolWindow;
  }

  public static BeTreeGrid GetBeTree<T>(
    T root,
    Lifetime lifetime,
    PresentTreeLine<T> presentLine,
    Func<T, IEnumerable<T>> getChildren,
    TreeConfiguration configuration,
    string id = "")
  {
    return ((IEnumerable<T>) new T[1]{ root }).GetBeTree<T>(lifetime, presentLine, (Func<T, IListEvents<T>>) (t => getChildren(t).ToListEvents<T>("GetBeTreeWrapper")), configuration, id);
  }

  [NotNull]
  public delegate TResult PresentCustomComboItem<T, out TResult>(
    Lifetime lifetime,
    T element,
    ComboItemProperties nodeProperties,
    SimpleSignal updateText);

  public static class SharedRdProjectIdHolder
  {
    private static readonly ILogger ourLogger = Logger.GetLogger(typeof (BeControls.SharedRdProjectIdHolder));
    [CanBeNull]
    internal static RdProjectId RdProjectId;

    public static void SetSharedRdProjectId(Lifetime lifetime, RdProjectId rdProjectId)
    {
      ((Lifetime) ref lifetime).Bracket((Action) (() =>
      {
        Assertion.Assert(Interlocked.CompareExchange<RdProjectId>(ref BeControls.SharedRdProjectIdHolder.RdProjectId, rdProjectId, (RdProjectId) null) == null, "oldValue == null");
        ILogger logger = BeControls.SharedRdProjectIdHolder.ourLogger;
        ILogger ilogger = logger;
        bool flag;
        JetLogVerboseInterpolatedStringHandler interpolatedStringHandler = new JetLogVerboseInterpolatedStringHandler(17, 1, (ILog) logger, ref flag);
        if (flag)
        {
          ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("Set RdProjectId: ");
          ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<RdProjectId>(rdProjectId);
        }
        ref JetLogVerboseInterpolatedStringHandler local = ref interpolatedStringHandler;
        ILoggerEx.Verbose(ilogger, ref local);
      }), (Action) (() =>
      {
        Interlocked.Exchange<RdProjectId>(ref BeControls.SharedRdProjectIdHolder.RdProjectId, (RdProjectId) null);
        ILogger logger = BeControls.SharedRdProjectIdHolder.ourLogger;
        ILogger ilogger = logger;
        bool flag;
        JetLogVerboseInterpolatedStringHandler interpolatedStringHandler = new JetLogVerboseInterpolatedStringHandler(19, 1, (ILog) logger, ref flag);
        if (flag)
        {
          ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("Reset RdProjectId: ");
          ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<RdProjectId>(rdProjectId);
        }
        ref JetLogVerboseInterpolatedStringHandler local = ref interpolatedStringHandler;
        ILoggerEx.Verbose(ilogger, ref local);
      }));
    }
  }
}
