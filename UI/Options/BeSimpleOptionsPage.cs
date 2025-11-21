// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.BeSimpleOptionsPage
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.BuildScript.Application;
using JetBrains.Application.Help;
using JetBrains.Application.I18n;
using JetBrains.Application.Settings;
using JetBrains.Application.Settings.Calculated.Extensions;
using JetBrains.Application.Settings.Calculated.Interface;
using JetBrains.Application.UI.Controls;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.Application.UI.Extensions;
using JetBrains.Application.UI.Help;
using JetBrains.Application.UI.Options;
using JetBrains.Application.UI.Options.OptionsDialog;
using JetBrains.Application.UI.Options.OptionsDialog.SimpleOptions;
using JetBrains.Application.UI.Options.OptionsDialog.SimpleOptions.ViewModel;
using JetBrains.Application.UI.UIAutomation;
using JetBrains.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.DataFlow;
using JetBrains.IDE.UI.Extensions;
using JetBrains.IDE.UI.Extensions.PathActions;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.IDE.UI.Extensions.Validation;
using JetBrains.Lifetimes;
using JetBrains.Platform.RdFramework.Util;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.UI.Icons;
using JetBrains.UI.RichText;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

#nullable enable
namespace JetBrains.IDE.UI.Options;

public class BeSimpleOptionsPage : 
  AAutomation,
  IReloadableOptionsPage,
  IOptionsPage,
  IAutomation,
  INotifyPropertyChanged,
  ISearchablePage,
  IFilterable
{
  protected const int TopMargin = 0;
  protected const int SideMargin = 5;
  public readonly Lifetime Lifetime;
  public readonly 
  #nullable disable
  OptionsPageContext OptionsPageContext;
  public readonly OptionsSettingsSmartContext OptionsSettingsSmartContext;
  private bool myWrapInScrollablePanel;
  private int myIndent;
  private readonly List<BeControl> myOptionEntities = new List<BeControl>();
  private readonly Dictionary<BeControl, bool> myIsStar = new Dictionary<BeControl, bool>();
  private readonly List<OptionsPageKeyword> myKeywords = new List<OptionsPageKeyword>();
  private BeControl myContent;

  public void AddControl(BeControl control, bool isStar = false, BeMargin margin = null)
  {
    this.AddControl(control, new Lifetime(), isStar, margin);
  }

  public void AddControl(BeControl control, Lifetime lifetime, bool isStar = false, BeMargin margin = null)
  {
    BeControl key;
    if (margin != null)
    {
      key = control.WithMargin(margin, lifetime);
      this.myOptionEntities.Add(key);
    }
    else
    {
      key = control.WithMargin(BeMargins.Create(this.myIndent > 0 ? (BeMarginType.Checkbox, this.myIndent) : (BeMarginType.None, 1), (BeMarginType.OnePx, 7), (BeMarginType.OnePx, 5), (BeMarginType.None, 1)), lifetime);
      this.myOptionEntities.Add(key);
    }
    if (!isStar)
      return;
    this.myIsStar[key] = true;
  }

  public void SetCustomTooltip(
    BeControl beControl,
    string title,
    string text,
    IIconHost iconHost,
    BeLink link = null)
  {
    if (!(this.myOptionEntities.FirstOrDefault<BeControl>((Func<BeControl, bool>) (it =>
    {
      if (((object) it).Equals((object) beControl))
        return true;
      return it is BeStyleControl beStyleControl2 && ((object) beStyleControl2.Content).Equals((object) beControl);
    })) is BeStyleControl beStyleControl3))
      return;
    int index = this.myOptionEntities.IndexOf((BeControl) beStyleControl3);
    this.myOptionEntities.Remove((BeControl) beStyleControl3);
    BeMargin margin = beStyleControl3.Margin.Value.Margin;
    bool flag = this.myIsStar.ContainsKey((BeControl) beStyleControl3);
    BeControl key = BeControls.GetGrid(GridOrientation.Horizontal).AddElement((BeControl) beStyleControl3, flag ? BeSizingType.Fill : BeSizingType.Fit).AddElement(JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.QuestionMark.Id.GetBeIcon(iconHost).WithCustomTooltip(title, text, link, new Lifetime())).WithMargin(margin, new Lifetime());
    this.myOptionEntities.Insert(index, key);
    beStyleControl3.Margin.Value = (BeMarginModifier) null;
    if (!flag)
      return;
    this.myIsStar[key] = true;
  }

  protected TControl WrapControlForDisabled<TKeyClass, TEntryMemberType, TControl>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    Func<IProperty<TEntryMemberType>, TControl> getControl,
    string customTooltip = null,
    ICalculatedSettingsSchema calculatedSettingsSchema = null)
    where TControl : BeControl
  {
    SettingsScalarEntry scalarEntry = this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, TEntryMemberType>(lambdaExpression);
    IProperty<TEntryMemberType> source = calculatedSettingsSchema == null ? this.OptionsSettingsSmartContext.GetValueProperty<TEntryMemberType>(this.Lifetime, scalarEntry, (IDictionary<SettingsKey, object>) null) : CalculatedSettingsExtensions.GetValueProperty<TKeyClass, TEntryMemberType>((IContextBoundSettingsStoreLive) this.OptionsSettingsSmartContext, calculatedSettingsSchema, this.Lifetime, lambdaExpression, (IDictionary<SettingsKey, object>) null);
    string tooltipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) scalarEntry, (string) null, customTooltip);
    return this.WrapControlForDisabled<TEntryMemberType, TControl>(source, getControl, tooltipText);
  }

  protected TControl AddControl<TKeyClass, TEntryMemberType, TControl>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    Func<IProperty<TEntryMemberType>, TControl> getControl,
    bool isStar = false,
    BeMargin margin = null,
    ICalculatedSettingsSchema calculatedSettingsSchema = null)
    where TControl : BeControl
  {
    TControl control = this.WrapControlForDisabled<TKeyClass, TEntryMemberType, TControl>(lambdaExpression, getControl, calculatedSettingsSchema: calculatedSettingsSchema);
    this.AddControl((BeControl) control, isStar, margin);
    return control;
  }

  protected TControl WrapControlForDisabled<T, TControl>(
    IProperty<T> source,
    Func<IProperty<T>, TControl> getControl,
    string customTooltip = null)
    where TControl : BeControl
  {
    if (customTooltip == null)
      customTooltip = string.Empty;
    Property<T> uiProperty = new Property<T>(this.Lifetime, $"{((object) this).GetType()}_OptionViewModel_enabledProperty", source.Value);
    TControl beControl = getControl((IProperty<T>) uiProperty);
    ((TControl) beControl).Tooltip.Value = customTooltip;
    BeLocalCookie localCookie = new BeLocalCookie();
    IPropertyEx.FlowChangesInto<T, T>((IProperty<T>) uiProperty, this.Lifetime, source, (Func<T, T>) (b => localCookie.Execute<T>((Func<T>) (() => !beControl.Enabled.Value ? source.Value : b), source.Value)));
    IPropertyEx.FlowChangesInto<T, T>(source, this.Lifetime, (IProperty<T>) uiProperty, (Func<T, T>) (b => localCookie.Execute<T>((Func<T>) (() => b), uiProperty.Value)));
    return beControl;
  }

  protected TControl AddControlWithProperty<T, TControl>(
    IProperty<T> source,
    Func<IProperty<T>, TControl> getControl,
    bool isStar = false,
    BeMargin margin = null,
    string customTooltip = null)
    where TControl : BeControl
  {
    if (customTooltip == null)
      customTooltip = string.Empty;
    TControl control = this.WrapControlForDisabled<T, TControl>(source, getControl, customTooltip);
    this.AddControl((BeControl) control, isStar, margin);
    return control;
  }

  protected void PlaceLastControlsHorizontally(int number)
  {
    LocalList<BeControl> localList = new LocalList<BeControl>(number);
    int index1 = this.myOptionEntities.Count - number;
    for (int index2 = 0; index2 < number; ++index2)
    {
      localList.Add(this.myOptionEntities[index1]);
      this.myOptionEntities.RemoveAt(index1);
    }
    this.myOptionEntities.Add((BeControl) BeControls.GetAutoGrid(GridOrientation.Horizontal, localList.ToArray()));
  }

  protected void AddCommentText(string text)
  {
    this.AddControl((BeControl) BeSimpleOptionsPage.CreateCommentText(text));
    this.AddKeyword(text);
  }

  public void AddTextBox<TKeyClass>(
    Lifetime lifetime,
    Expression<Func<TKeyClass, string>> lambdaExpression,
    string description,
    string id)
  {
    Property<string> property = new Property<string>(lifetime, id);
    SettingsStoreEx.SetBinding<TKeyClass, string>((IContextBoundSettingsStore) this.OptionsSettingsSmartContext, lifetime, lambdaExpression, (IProperty<string>) property, (IDictionary<SettingsKey, object>) null);
    this.AddControl(((IProperty<string>) property).GetBeTextBox(lifetime).WithDescription(description, lifetime));
    this.AddKeyword(description);
  }

  public static BeRichText CreateCommentText(string text)
  {
    return new RichTextModel(new List<RichStringModel>()
    {
      new RichStringModel(text, (AbstractColor) new ThemeColorId(ColorId.Gray))
    }).GetBeRichText(wrap: true);
  }

  public BeControl AddFolderChooserOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string id,
    FileSystemPath initialValue,
    IconHostBase iconHost,
    ICommonFileDialogs dialogs,
    List<FileSystemPath> defaultValues = null,
    string prefix = null,
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    Property<string> stringPathProperty = new Property<string>(this.Lifetime, "BeSimpleOptionsPage.AddFileChooserOption.String." + id);
    SettingsStoreEx.SetBinding<string>((IContextBoundSettingsStore) this.OptionsSettingsSmartContext, this.Lifetime, this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, TEntryMemberType>(lambdaExpression), (IProperty<string>) stringPathProperty, (IDictionary<SettingsKey, object>) null);
    return this.AddFolderChooserOption((IProperty<string>) stringPathProperty, initialValue, initialValue, (IIconHost) iconHost, dialogs, defaultValues != null ? defaultValues.Select<FileSystemPath, string>((Func<FileSystemPath, string>) (d => ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) d).FullPath)) : (IEnumerable<string>) null, prefix, simpleRules, additionalValidation, resetHandler);
  }

  public BeControl AddFolderChooserOption<TKeyClass>(
    Expression<Func<TKeyClass, string>> lambdaExpression,
    string id,
    FileSystemPath initialValue,
    IIconHost iconHost,
    ICommonFileDialogs dialogs,
    string prefix = null,
    List<FileSystemPath> defaultValues = null,
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    return this.AddFolderChooserOption(this.GetProperty<TKeyClass, string>(lambdaExpression), initialValue, initialValue, iconHost, dialogs, defaultValues != null ? defaultValues.Select<FileSystemPath, string>((Func<FileSystemPath, string>) (d => ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) d).FullPath)) : (IEnumerable<string>) null, prefix, simpleRules, additionalValidation, resetHandler);
  }

  protected BeControl AddFolderChooserOption(
    IProperty<string> stringPathProperty,
    FileSystemPath initialValue,
    FileSystemPath valueToRevertTo,
    IIconHost iconHost,
    ICommonFileDialogs dialogs,
    IEnumerable<string> predefinedValues = null,
    string prefix = null,
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    return this.AddControlWithProperty<string, BeControl>(stringPathProperty, (Func<IProperty<string>, BeControl>) (property => BeControls.GetPathChooser(this.Lifetime, property, initialValue, valueToRevertTo, iconHost, dialogs, BrowsePathOptions.OpenFolder, predefinedValues, prefix, simpleRules, additionalValidation, resetHandler)));
  }

  public BeControl AddFileChooserOption(
    IProperty<FileSystemPath> setting,
    string toolTipText,
    FileSystemPath initialValue,
    [CanBeNull] IconHostBase iconHost,
    ICommonFileDialogs dialogs,
    FileSystemPath valueToRevertTo = null,
    bool canBeEmpty = false,
    string prefix = null,
    IEnumerable<string> predefinedValues = null,
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    return this.AddControlWithProperty<FileSystemPath, BeControl>(setting, (Func<IProperty<FileSystemPath>, BeControl>) (property => BeControls.GetFileChooser(this.Lifetime, setting, toolTipText, initialValue, iconHost, dialogs, valueToRevertTo, canBeEmpty, prefix ?? string.Empty, predefinedValues, simpleRules, additionalValidation, resetHandler)));
  }

  public BeControl AddFileChooserOption(
    IProperty<FileSystemPath> setting,
    string toolTipText,
    FileSystemPath initialValue,
    [CanBeNull] IconHostBase iconHost,
    ICommonFileDialogs dialogs,
    FileSystemPath valueToRevertTo = null,
    bool canBeEmpty = false,
    string prefix = null,
    (BeSimplePathValidationRules rule, ValidationStates state)[] simpleRules = null,
    Func<FileSystemPath, (string, ValidationStates)> additionalValidation = null,
    Func<FileSystemPath> resetHandler = null)
  {
    return this.AddFileChooserOption(setting, toolTipText, initialValue, iconHost, dialogs, valueToRevertTo, canBeEmpty, prefix, (IEnumerable<string>) null, simpleRules, additionalValidation, resetHandler);
  }

  protected BeControl AddTableOption<TKeyClass, TEntryClass, TEntryValue>(
    Expression<Func<TKeyClass, IIndexedEntry<TEntryClass, TEntryValue>>> lambdaExpression,
    OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> configuration,
    IIconHost iconHost,
    string description = null,
    bool fillExistingSpace = false,
    BeBackendContextMenu contextMenu = null)
  {
    BeControl tableOption = this.GetTableOption<TKeyClass, TEntryClass, TEntryValue>(lambdaExpression, configuration, iconHost, description ?? string.Empty, contextMenu);
    this.AddControl(tableOption, fillExistingSpace);
    return tableOption;
  }

  protected BeControl GetTableOption<TKeyClass, TEntryClass, TEntryValue>(
    Expression<Func<TKeyClass, IIndexedEntry<TEntryClass, TEntryValue>>> lambdaExpression,
    OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> configuration,
    IIconHost iconHost,
    string description = null,
    BeBackendContextMenu contextMenu = null)
  {
    BeToolbar table = configuration.GetTable(this.Lifetime, lambdaExpression, this.OptionsSettingsSmartContext, iconHost, contextMenu);
    return configuration.LoadToolbar(table).WithDescription(description ?? string.Empty, this.Lifetime, GridOrientation.Vertical);
  }

  protected BeControl AddTextBox<TKeyClass>(
    [NotNull] Expression<Func<TKeyClass, string>> lambdaExpression,
    string description)
  {
    BeControl control = this.OptionsSettingsSmartContext.GetValueProperty<TKeyClass, string>(this.Lifetime, lambdaExpression, (IDictionary<SettingsKey, object>) null).GetBeTextBox(this.Lifetime).WithDescription(description, this.Lifetime);
    this.AddControl(control);
    this.AddKeyword(description);
    return control;
  }

  public BeControl AddRadioOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string caption,
    params RadioOptionPoint[] radioOptionPoints)
  {
    BeControl control = this.AddRadioOption<TEntryMemberType>(this.GetProperty<TKeyClass, TEntryMemberType>(lambdaExpression), caption, radioOptionPoints);
    control.DisableDescendantsWhenDisabled(this.Lifetime);
    return control;
  }

  public BeControl AddRadioOption<TEntryMemberType>(
    IProperty<TEntryMemberType> sourceProperty,
    string caption,
    params RadioOptionPoint[] radioOptionPoints)
  {
    return this.AddControlWithProperty<TEntryMemberType, BeControl>(sourceProperty, (Func<IProperty<TEntryMemberType>, BeControl>) (property =>
    {
      IProperty<TEntryMemberType> storageProperty = property;
      Lifetime lifetime = this.Lifetime;
      string title = caption;
      BeLabel labelWithShortCut = title != null ? title.GetBeLabelWithShortCut(lifetime: new Lifetime(), wrapText: true) : (BeLabel) null;
      IList<RadioOptionPoint> ilist = CollectionUtil.ToIList<RadioOptionPoint>(ArrayUtil.WhereNotNull<RadioOptionPoint>(radioOptionPoints));
      Func<RadioOptionPoint, BeAbstractText> present = new Func<RadioOptionPoint, BeAbstractText>(this.GetPresentationFromRadioOptionPoint);
      Func<RadioOptionPoint, BeControl> additionalOptionContent = new Func<RadioOptionPoint, BeControl>(this.GetAdditionalContentFromRadioOptionPoint);
      return storageProperty.GetBeRadioGroup<RadioOptionPoint, TEntryMemberType>(lifetime, (BeControl) labelWithShortCut, ilist, (Func<RadioOptionPoint, TEntryMemberType>) (rop => (TEntryMemberType) rop.Value), present, additionalOptionContent);
    }));
  }

  private BeControl AddRadioOption<TEntryMemberType>(
    IProperty<TEntryMemberType> sourceProperty,
    BeControl caption,
    RadioOptionPoint[] radioOptionPoints)
  {
    return this.AddControlWithProperty<TEntryMemberType, BeControl>(sourceProperty, (Func<IProperty<TEntryMemberType>, BeControl>) (property => property.GetBeRadioGroup<RadioOptionPoint, TEntryMemberType>(this.Lifetime, caption, (IList<RadioOptionPoint>) ArrayUtil.WhereNotNull<RadioOptionPoint>(radioOptionPoints), (Func<RadioOptionPoint, TEntryMemberType>) (rop => (TEntryMemberType) rop.Value), new Func<RadioOptionPoint, BeAbstractText>(this.GetPresentationFromRadioOptionPoint), new Func<RadioOptionPoint, BeControl>(this.GetAdditionalContentFromRadioOptionPoint))));
  }

  private BeControl GetAdditionalContentFromRadioOptionPoint(RadioOptionPoint point)
  {
    BeControl beControl = (BeControl) null;
    if (RichTextEx.IsNullOrEmpty(point.Comment))
      return beControl ?? (BeControl) BeControls.GetSpacer();
    BeRichText beRichText = point.Comment.GetBeRichText(wrap: true);
    if (beControl == null)
      return (BeControl) beRichText;
    return (BeControl) BeControls.GetAutoGrid(GridOrientation.Vertical, (BeControl) beRichText, beControl);
  }

  private BeAbstractText GetPresentationFromRadioOptionPoint(RadioOptionPoint rop)
  {
    BeRichText textWithShortCut = new JetBrains.UI.RichText.RichText(rop.Text).GetBeRichTextWithShortCut(wrap: true);
    textWithShortCut.Tooltip.Value = rop.ToolTipText;
    return (BeAbstractText) textWithShortCut;
  }

  public BeControl AddRadioOptionWithComment<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string caption,
    string suffixCommentText,
    params RadioOptionPoint[] radioOptionPoints)
  {
    IProperty<TEntryMemberType> property = this.GetProperty<TKeyClass, TEntryMemberType>(lambdaExpression);
    BeGrid header = ((IEnumerable<BeControl>) new BeControl[2]
    {
      (BeControl) caption.GetBeLabel(wrapText: true),
      (BeControl) BeSimpleOptionsPage.CreateCommentText(suffixCommentText)
    }).GetGrid(GridOrientation.Horizontal);
    BeControl control = this.AddControlWithProperty<TEntryMemberType, BeControl>(property, new Func<IProperty<TEntryMemberType>, BeControl>(GetGrid));
    control.DisableDescendantsWhenDisabled(this.Lifetime);
    return control;

    [NotNull]
    BeControl GetRadioGroup(IProperty<TEntryMemberType> property)
    {
      return property.GetBeRadioGroup<RadioOptionPoint, TEntryMemberType>(this.Lifetime, "", (IList<RadioOptionPoint>) radioOptionPoints, (Func<RadioOptionPoint, TEntryMemberType>) (rop => (TEntryMemberType) rop.Value), (Func<RadioOptionPoint, string>) (rop => rop.Text)).WithMargin(BeMargins.Create(BeMarginType.RadioButton), new Lifetime());
    }

    [NotNull]
    BeControl GetGrid(IProperty<TEntryMemberType> property)
    {
      return (BeControl) BeControls.GetAutoGrid(GridOrientation.Vertical, (BeControl) header, GetRadioGroup(property));
    }
  }

  public BeControl AddComboOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    IEnumerable<TEntryMemberType> values,
    Func<TEntryMemberType, JetBrains.UI.RichText.RichText> getPresentation = null,
    Func<TEntryMemberType, TEntryMemberType> defaultValue = null,
    string prefix = null,
    string suffix = null)
  {
    if (prefix == null)
      prefix = string.Empty;
    if (suffix == null)
      suffix = string.Empty;
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (p => this.GetBeComboBox<TEntryMemberType>(values, (Func<TEntryMemberType, BeControl>) (e =>
    {
      Func<TEntryMemberType, JetBrains.UI.RichText.RichText> func = getPresentation;
      return (BeControl) ((func != null ? func(e) : (JetBrains.UI.RichText.RichText) null) ?? JetBrains.UI.RichText.RichText.op_Implicit(e.ToString())).GetBeRichText();
    }), p)), defaultValue, prefix, suffix);
  }

  public BeControl AddComboOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    IEnumerable<TEntryMemberType> values,
    Func<TEntryMemberType, string> getPresentation = null,
    Func<TEntryMemberType, TEntryMemberType> defaultValue = null,
    string prefix = null,
    string suffix = null)
  {
    if (prefix == null)
      prefix = string.Empty;
    if (suffix == null)
      suffix = string.Empty;
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (p => this.GetBeComboBox<TEntryMemberType>(values, (Func<TEntryMemberType, BeControl>) (e =>
    {
      Func<TEntryMemberType, string> func = getPresentation;
      return (BeControl) ((func != null ? func(e) : (string) null) ?? LocalizedStringExtensions.TODO(e.ToString())).GetBeLabel();
    }), p)), defaultValue, prefix, suffix);
  }

  protected BeControl AddComboOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    Func<IProperty<TEntryMemberType>, BeComboBox> getPresentation,
    Func<TEntryMemberType, TEntryMemberType> defaultValue = null,
    string prefix = null,
    string suffix = null)
  {
    if (prefix == null)
      prefix = string.Empty;
    if (suffix == null)
      suffix = string.Empty;
    BeGrid control = this.AddControl<TKeyClass, TEntryMemberType, BeGrid>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeGrid>) (p =>
    {
      if (defaultValue != null)
        p.Value = defaultValue(p.Value);
      BeComboBox beComboBox = getPresentation(p);
      return ((IEnumerable<BeControl>) new BeControl[3]
      {
        (BeControl) prefix.GetBeLabel(),
        (BeControl) beComboBox,
        (BeControl) suffix.GetBeLabel()
      }).GetGrid(GridOrientation.Horizontal);
    }));
    control.DisableDescendantsWhenDisabled(this.Lifetime);
    return (BeControl) control;
  }

  public BeControl AddComboOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    IListEvents<TEntryMemberType> values,
    Func<TEntryMemberType, string> getPresentation = null,
    Func<TEntryMemberType, TEntryMemberType> defaultValue = null,
    string prefix = "",
    string suffix = "")
  {
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (p => this.GetBeComboBox<TEntryMemberType>(values, (Func<TEntryMemberType, BeControl>) (e =>
    {
      Func<TEntryMemberType, string> func = getPresentation;
      return (BeControl) ((func != null ? func(e) : (string) null) ?? e.ToString()).GetBeLabel();
    }), p)), defaultValue, prefix, suffix);
  }

  private BeComboBox GetBeComboBox<TEntryMemberType>(
    IEnumerable<TEntryMemberType> values,
    Func<TEntryMemberType, BeControl> getPresentation,
    IProperty<TEntryMemberType> propertySourceToSettings)
  {
    return propertySourceToSettings.GetBeComboBox<TEntryMemberType>(this.Lifetime, values, (PresentComboItem<TEntryMemberType, BeControl>) ((lt, e, p) =>
    {
      Func<TEntryMemberType, BeControl> func = getPresentation;
      return (func != null ? func(e) : (BeControl) null) ?? (BeControl) LocalizedStringExtensions.TODO(e.ToString()).GetBeLabel();
    }));
  }

  private BeComboBox GetBeComboBox<TEntryMemberType>(
    IListEvents<TEntryMemberType> values,
    Func<TEntryMemberType, BeControl> getPresentation,
    IProperty<TEntryMemberType> propertySourceToSettings)
  {
    return propertySourceToSettings.GetBeComboBox<TEntryMemberType>(this.Lifetime, values, (PresentComboItem<TEntryMemberType, BeControl>) ((lt, e, p) =>
    {
      Func<TEntryMemberType, BeControl> func = getPresentation;
      return (func != null ? func(e) : (BeControl) null) ?? (BeControl) e.ToString().GetBeLabel();
    }));
  }

  public BeControl AddComboOptionFromEnum<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    Func<TEntryMemberType, string> getPresentation = null,
    IEnumerable<TEntryMemberType> exclude = null,
    string prefix = null,
    string suffix = null)
  {
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, new Func<IProperty<TEntryMemberType>, BeComboBox>(GetCombo), prefix: prefix ?? string.Empty, suffix: suffix ?? string.Empty);

    BeComboBox GetCombo(IProperty<TEntryMemberType> property)
    {
      return property.GetBeComboBoxFromEnum<TEntryMemberType>(this.Lifetime, (PresentComboItem<TEntryMemberType, string>) ((lt, e, p) =>
      {
        Func<TEntryMemberType, string> func = getPresentation;
        return (func != null ? func(e) : (string) null) ?? e.ToString();
      }), exclude);
    }
  }

  public BeControl AddComboOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string prefix = null,
    string suffix = null,
    string tooltip = null,
    params RadioOptionPoint[] values)
  {
    return this.AddComboOption<TEntryMemberType>(this.GetProperty<TKeyClass, TEntryMemberType>(lambdaExpression), prefix, suffix, tooltip, (IEnumerable<RadioOptionPoint>) values);
  }

  [PublicAPI]
  public BeControl AddComboOption(
    IProperty<object> valueProperty,
    [CanBeNull] string prefix,
    [CanBeNull] string suffix,
    [CanBeNull] string tooltip,
    RadioOptionPoint[] values)
  {
    return this.AddComboOption<object>(valueProperty, prefix, suffix, tooltip, (IEnumerable<RadioOptionPoint>) values);
  }

  [PublicAPI]
  private BeControl AddComboOption<T>(
    IProperty<T> valueProperty,
    [CanBeNull] string prefix,
    [CanBeNull] string suffix,
    [CanBeNull] string tooltip,
    IEnumerable<RadioOptionPoint> values)
  {
    if (!(values is RadioOptionPoint[] radioOptionPointArray))
      radioOptionPointArray = values.ToArray<RadioOptionPoint>();
    RadioOptionPoint[] radioOptionPoints = radioOptionPointArray;
    BeGrid control = this.AddControlWithProperty<T, BeGrid>(valueProperty, (Func<IProperty<T>, BeGrid>) (property =>
    {
      BeComboBox beComboBox = property.GetBeComboBox<T>(this.Lifetime, (IEnumerable<T>) CollectionUtil.ToIList<T>(CollectionUtil.WhereNotNull<T>(((IEnumerable<RadioOptionPoint>) radioOptionPoints).Select<RadioOptionPoint, T>((Func<RadioOptionPoint, T>) (it => (T) it.Value)))), (PresentComboItem<T, string>) ((lt, it, p) => ((IEnumerable<RadioOptionPoint>) radioOptionPoints).First<RadioOptionPoint>((Func<RadioOptionPoint, bool>) (v => v.Value.Equals((object) it))).Text));
      if (tooltip != null)
        beComboBox.Tooltip.Value = tooltip;
      return ((IEnumerable<BeControl>) new BeControl[3]
      {
        (BeControl) prefix.GetBeLabel(),
        (BeControl) beComboBox,
        (BeControl) suffix.GetBeLabel()
      }).GetGrid(GridOrientation.Horizontal);
    }), customTooltip: tooltip);
    control.DisableDescendantsWhenDisabled(this.Lifetime);
    return (BeControl) control;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public BeControl AddComboEnum<TKeyClass, TEntryMemberType>(
    [NotNull] Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string caption)
  {
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (property => property.GetBeComboBoxFromEnum<TEntryMemberType>(this.Lifetime, (PresentComboItem<TEntryMemberType, BeControl>) ((lt, e, p) => (BeControl) LocalizedStringExtensions.TODO((string) EnumDescriptionCache.GetValue(typeof (TEntryMemberType), (object) e, true)).GetBeLabel()))), prefix: caption);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public BeControl AddComboEnum<TKeyClass, TEntryMemberType>(
    [NotNull] Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string caption,
    IEnumerable<TEntryMemberType> except)
  {
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (property => property.GetBeComboBoxFromEnum<TEntryMemberType>(this.Lifetime, (PresentComboItem<TEntryMemberType, BeControl>) ((lt, e, p) => (BeControl) LocalizedStringExtensions.TODO((string) EnumDescriptionCache.GetValue(typeof (TEntryMemberType), (object) e, true)).GetBeLabel()), except)), prefix: caption);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public BeControl AddComboEnum<TKeyClass, TEntryMemberType>(
    [NotNull] Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string caption,
    Func<TEntryMemberType, string> getPresentation)
  {
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (property => property.GetBeComboBoxFromEnum<TEntryMemberType>(this.Lifetime, (PresentComboItem<TEntryMemberType, BeControl>) ((lt, e, p) =>
    {
      Func<TEntryMemberType, string> func = getPresentation;
      return (BeControl) ((func != null ? func(e) : (string) null) ?? LocalizedStringExtensions.TODO(e.ToString())).GetBeLabel();
    }))), prefix: caption);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public BeControl AddComboEnum<TKeyClass, TEntryMemberType>(
    [NotNull] Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string caption,
    Func<TEntryMemberType, string> getPresentation,
    IEnumerable<TEntryMemberType> except)
  {
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (property => property.GetBeComboBoxFromEnum<TEntryMemberType>(this.Lifetime, (PresentComboItem<TEntryMemberType, BeControl>) ((lt, e, p) =>
    {
      Func<TEntryMemberType, string> func = getPresentation;
      return (BeControl) ((func != null ? func(e) : (string) null) ?? LocalizedStringExtensions.TODO(e.ToString())).GetBeLabel();
    }), except)), prefix: caption);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public BeControl AddComboEnum<TKeyClass, TEntryMemberType>(
    [NotNull] Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    string caption,
    Func<TEntryMemberType, JetBrains.UI.RichText.RichText> getPresentation)
  {
    return this.AddComboOption<TKeyClass, TEntryMemberType>(lambdaExpression, (Func<IProperty<TEntryMemberType>, BeComboBox>) (property => property.GetBeComboBoxFromEnum<TEntryMemberType>(this.Lifetime, (PresentComboItem<TEntryMemberType, BeControl>) ((lt, e, p) =>
    {
      Func<TEntryMemberType, JetBrains.UI.RichText.RichText> func = getPresentation;
      return (BeControl) ((func != null ? func(e) : (JetBrains.UI.RichText.RichText) null) ?? JetBrains.UI.RichText.RichText.op_Implicit(e.ToString())).GetBeRichText();
    }))), prefix: caption);
  }

  public BeSimpleOptionsPage(
    Lifetime lifetime,
    OptionsPageContext optionsPageContext,
    OptionsSettingsSmartContext optionsSettingsSmartContext,
    bool wrapInScrollablePanel = false)
  {
    this.Reload = (ISignal<Unit>) new Signal<Unit>(nameof (Reload));
    this.Lifetime = lifetime;
    this.OptionsPageContext = optionsPageContext;
    this.OptionsSettingsSmartContext = optionsSettingsSmartContext;
    this.myWrapInScrollablePanel = wrapInScrollablePanel;
    this.Id = this.GetOptionPageAttribute().Id;
    this.SearchFilter = (IProperty<OptionsFilterResult>) new Property<OptionsFilterResult>($"Filter for {((object) this).GetType()}");
  }

  public ISignal<Unit> Reload { get; }

  public bool IsAutoScrollEnabled
  {
    set => this.myWrapInScrollablePanel = value;
  }

  protected OptionsPageAttribute GetOptionPageAttribute()
  {
    Type type = ((object) this).GetType();
    return CustomAttributeProviderExtensions.GetAttribute<OptionsPageAttribute>((ICustomAttributeProvider) type, true) ?? throw new InvalidOperationException($"The page {type} should be marked with {"OptionsPageAttribute"}.");
  }

  private BeUnitSize GetControlSize(BeControl control)
  {
    return BeControls.GetUnitSize(this.myIsStar.ContainsKey(control) ? BeSizingType.Fill : BeSizingType.Fit);
  }

  protected virtual void BeforeControlCreated()
  {
  }

  [NotNull]
  private BeControl CreateControl()
  {
    this.BeforeControlCreated();
    BeGrid emptyGrid = BeControls.GetEmptyGrid(intercellSpacing: BeMarginType.None);
    emptyGrid.Items.Value = CollectionUtil.ToList<BeControl, BeGridElement>(this.myOptionEntities, (Func<BeControl, BeGridElement>) (it => new BeGridElement(it, this.GetControlSize(it))));
    this.myKeywords.AddRange(CollectionUtil.SelectNotNull<BeAbstractText, OptionsPageKeyword>(emptyGrid.Descendants<BeAbstractText>(), (Func<BeAbstractText, OptionsPageKeyword>) (t => new OptionsPageKeyword(t.GetText()))));
    BeControl content = this.OptionsPageContext.IsRider ? (BeControl) emptyGrid : emptyGrid.WithMargin(BeMargins.Create(5, right: 5), new Lifetime());
    return !this.myWrapInScrollablePanel ? content : (BeControl) content.InScrollablePanel(scrollbarPolicy: BeScrollbarPolicy.VERTICAL);
  }

  [NotNull]
  public BeControl Content => this.EnsureContentCreated();

  private BeControl EnsureContentCreated()
  {
    return this.myContent ?? (this.myContent = this.CreateControl());
  }

  public string Id { get; }

  public virtual bool OnOk() => true;

  public IProperty<OptionsFilterResult> SearchFilter { get; }

  public virtual OptionsPageKeywords GetKeywords()
  {
    this.EnsureContentCreated();
    return new OptionsPageKeywords((IEnumerable<OptionsPageKeyword>) this.myKeywords);
  }

  public virtual IEnumerable<string> GetTagKeywordsForPage()
  {
    return (IEnumerable<string>) EmptyList<string>.InstanceList;
  }

  public void HighLightKeyword(OptionsFilterResult text) => this.SearchFilter.Value = text;

  public void AddKeyword(OptionsPageKeyword keyword) => this.myKeywords.Add(keyword);

  [PublicAPI]
  public void AddKeyword([CanBeNull] string keyword, [ItemCanBeNull] params string[] extraKeywords)
  {
    if (keyword == null)
      return;
    OptionsPageKeyword optionsPageKeyword = new OptionsPageKeyword(keyword);
    this.myKeywords.Add(optionsPageKeyword);
    foreach (string extraKeyword in extraKeywords)
    {
      if (extraKeyword != null)
        this.myKeywords.Add((OptionsPageKeyword) new HiddenOptionsPageKeyword(extraKeyword, optionsPageKeyword));
    }
  }

  [PublicAPI]
  public BeControl AddHeader(string text)
  {
    return this.AddHeaderWithoutCapitalization(LocalizedStringExtensions.ForceCapitalization(text));
  }

  [PublicAPI]
  public BeControl AddHeaderWithoutCapitalization(string text)
  {
    BeHeader header = BeControls.GetHeader(text);
    this.AddControl((BeControl) header);
    this.AddKeyword(text);
    return (BeControl) header;
  }

  [PublicAPI]
  public BeControl AddText(string text, BeFontSize fontSize = BeFontSize.DEFAULT)
  {
    BeLabel beLabel = text.GetBeLabel(wrapText: true);
    beLabel.Settings.FontSize.Value = fontSize;
    this.AddControl((BeControl) beLabel);
    this.AddKeyword(text);
    return (BeControl) beLabel;
  }

  [PublicAPI]
  public BeControl AddLinkButton(string id, string text, Action onClick)
  {
    BeLink linkButton = BeControls.GetLinkButton(text, this.Lifetime, onClick, "BeSimpleOptionsPage." + id);
    this.AddControl((BeControl) linkButton);
    this.AddKeyword(text);
    return (BeControl) linkButton;
  }

  [PublicAPI]
  public BeCheckbox AddBoolOption<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    TEntryMemberType trueValue,
    TEntryMemberType falseValue,
    JetBrains.UI.RichText.RichText text,
    string toolTipText = null)
  {
    string tooltipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, TEntryMemberType>(lambdaExpression), text.Text, toolTipText);
    IProperty<TEntryMemberType> checkedProperty = this.GetProperty<TKeyClass, TEntryMemberType>(lambdaExpression);
    bool flag = checkedProperty.Value.Equals((object) trueValue);
    Property<bool> checkedProperty1 = new Property<bool>(this.Lifetime, $"{((object) this).GetType()}_BoolOptionViewModel_{text}_uiProperty", flag);
    BeCheckbox beCheckbox = this.AddBoolOption((IProperty<bool>) checkedProperty1, text, tooltipText);
    IPropertySignalEx.Advise_NoAcknowledgement<bool>(checkedProperty1.Change, this.Lifetime, (Action<PropertyChangedEventArgs<bool>>) (args => checkedProperty.Value = args.New ? trueValue : falseValue));
    return beCheckbox;
  }

  [PublicAPI]
  public BeCheckbox AddBoolOption(
    IProperty<bool> checkedProperty,
    JetBrains.UI.RichText.RichText text,
    string finalToolTipText)
  {
    return this.AddBoolOption(checkedProperty, text, finalToolTipText, false);
  }

  public BeCheckbox AddBoolOption(
    IProperty<bool> checkedProperty,
    JetBrains.UI.RichText.RichText text,
    string finalToolTipText,
    bool valueIfDisabled)
  {
    BeCheckbox beCheckbox = this.AddControlWithProperty<bool, BeCheckbox>(checkedProperty, (Func<IProperty<bool>, BeCheckbox>) (p =>
    {
      BeCheckbox beCheckBox = p.GetBeCheckBox(this.Lifetime, text.Text, wrapText: true);
      beCheckBox.WithDefaultValueWhenDisabled(this.Lifetime, valueIfDisabled);
      beCheckBox.Tooltip.Value = finalToolTipText;
      if (((IReadonlyProperty<string>) beCheckBox.Tooltip).Maybe.ValueOrDefault == text.Text)
        beCheckBox.Tooltip.Value = LocalizedStringExtensions.NON_LOCALIZABLE("");
      return beCheckBox;
    }), customTooltip: finalToolTipText);
    this.AddKeyword(text.Text);
    this.AddKeyword(finalToolTipText);
    return beCheckbox;
  }

  public BeCheckbox AddBoolOption<TKeyClass>(
    Expression<Func<TKeyClass, bool>> lambdaExpression,
    JetBrains.UI.RichText.RichText text,
    string toolTipText = null,
    bool valueIfDisabled = false)
  {
    return this.AddBoolOption<TKeyClass>(lambdaExpression, text, toolTipText, valueIfDisabled, false, (ICalculatedSettingsSchema) null);
  }

  public BeCheckbox AddBoolOption<TKeyClass>(
    Expression<Func<TKeyClass, bool>> lambdaExpression,
    JetBrains.UI.RichText.RichText text,
    bool boldText,
    ICalculatedSettingsSchema calculatedSettingsSchema)
  {
    return this.AddBoolOption<TKeyClass>(lambdaExpression, text, (string) null, false, boldText, calculatedSettingsSchema);
  }

  public BeCheckbox AddBoolOption<TKeyClass>(
    Expression<Func<TKeyClass, bool>> lambdaExpression,
    JetBrains.UI.RichText.RichText text,
    string toolTipText,
    bool valueIfDisabled,
    bool boldText,
    ICalculatedSettingsSchema calculatedSettingsSchema)
  {
    BeCheckbox beCheckbox = this.AddControl<TKeyClass, bool, BeCheckbox>(lambdaExpression, (Func<IProperty<bool>, BeCheckbox>) (p => p.GetBeCheckBox(this.Lifetime, text.Text, true, true, boldText).WithDefaultValueWhenDisabled(this.Lifetime, valueIfDisabled)), calculatedSettingsSchema: calculatedSettingsSchema);
    if (toolTipText != null)
      beCheckbox.Tooltip.Value = toolTipText;
    if (beCheckbox.Tooltip.Value == text.Text)
      beCheckbox.Tooltip.Value = (string) null;
    this.AddKeyword(text.Text);
    this.AddKeyword(toolTipText);
    return beCheckbox;
  }

  public BeCheckbox AddBoolOptionWithComment<TKeyClass>(
    Expression<Func<TKeyClass, bool>> lambdaExpression,
    string text,
    string suffixCommentText)
  {
    BeCheckbox checkbox = (BeCheckbox) null;
    this.AddControl<TKeyClass, bool, BeGrid>(lambdaExpression, (Func<IProperty<bool>, BeGrid>) (p => ((IEnumerable<BeControl>) new BeControl[2]
    {
      (BeControl) (checkbox = p.GetBeCheckBox(this.Lifetime, text, wrapText: true).WithDefaultValueWhenDisabled(this.Lifetime)),
      (BeControl) BeSimpleOptionsPage.CreateCommentText(suffixCommentText)
    }).GetGrid(GridOrientation.Horizontal)));
    this.AddKeyword(text);
    return checkbox;
  }

  [Obsolete("Use using(Indent()) instead")]
  public void SetIndent(BeControl control, int indent)
  {
  }

  protected BeSimpleOptionsPage.IndentCookie Indent() => new BeSimpleOptionsPage.IndentCookie(this);

  public void AddBinding<TKeyClass, TEntryMemberType>(
    BeControl target,
    BindingStyle bindingStyle,
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression,
    Func<TEntryMemberType, object> convertFunc)
  {
    this.AddBinding<TEntryMemberType>(target, bindingStyle, this.OptionsSettingsSmartContext.GetValueProperty<TKeyClass, TEntryMemberType>(this.Lifetime, lambdaExpression, (IDictionary<SettingsKey, object>) null), convertFunc);
  }

  [PublicAPI]
  public void AddBinding<TEntryMemberType>(
    BeControl target,
    BindingStyle bindingStyle,
    IProperty<TEntryMemberType> sourceProperty,
    Func<TEntryMemberType, object> convertFunc)
  {
    if (bindingStyle != null)
    {
      if (bindingStyle != 1)
        throw new ArgumentOutOfRangeException(nameof (bindingStyle));
      IViewableProperty<ControlVisibility> visible = target.Visible;
      IPropertyEx.Select<TEntryMemberType, ControlVisibility>(sourceProperty, this.Lifetime, nameof (convertFunc), (Func<TEntryMemberType, ControlVisibility>) (it => !(bool) convertFunc(it) ? ControlVisibility.Collapsed : ControlVisibility.Visible)).FlowInto<ControlVisibility>(this.Lifetime, visible);
    }
    else
    {
      IViewableProperty<bool> isEnabledProperty = target.Enabled;
      MultiPropertyBoolValueCalculator multiPropertyBoolValueCalculator = target.GetOrCreateExtension<MultiPropertyBoolValueCalculator>("BeSimpleOptionsPage.EnabledCalculator", (Func<MultiPropertyBoolValueCalculator>) (() => new MultiPropertyBoolValueCalculator()));
      multiPropertyBoolValueCalculator.Add((Func<object>) (() => (object) sourceProperty.Value), (Func<object, object>) (x => convertFunc((TEntryMemberType) x)));
      int num = isEnabledProperty.Value ? 1 : 0;
      isEnabledProperty.Value = multiPropertyBoolValueCalculator.GetCurrentValue();
      ISignalEx.Advise<PropertyChangedEventArgs<TEntryMemberType>>(sourceProperty.Change, this.Lifetime, (Action) (() => isEnabledProperty.Value = multiPropertyBoolValueCalculator.GetCurrentValue()));
    }
  }

  protected BeControl AddStringOptionWithValidation<TKeyClass>(
    Lifetime lifetime,
    Expression<Func<TKeyClass, string>> lambdaExpression,
    string text,
    Func<string, bool> validate,
    string errorMessage,
    string toolTipText = null,
    bool acceptsReturn = false)
  {
    string finalToolTipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, string>(lambdaExpression), text, toolTipText);
    return this.AddControlWithProperty<string, BeControl>(this.GetProperty<TKeyClass, string>(lambdaExpression), (Func<IProperty<string>, BeControl>) (property =>
    {
      BeTextBox beTextBox = property.GetBeTextBox(this.Lifetime);
      beTextBox.Tooltip.Value = finalToolTipText;
      beTextBox.WithValidationRule<BeTextBox, string>(lifetime, validate, errorMessage);
      return beTextBox.WithDescription(text, this.Lifetime);
    }));
  }

  protected BeControl AddStringOptionWithMultipleValidationRules<TKeyClass>(
    Lifetime lifetime,
    Expression<Func<TKeyClass, string>> lambdaExpression,
    string text,
    string toolTipText = null,
    bool acceptsReturn = false,
    BeInvalidValuePropagation propagateInvalidValue = BeInvalidValuePropagation.LAST_VALID,
    params BeSimpleOptionsPage.BeTextValidationData[] validationRules)
  {
    string finalToolTipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, string>(lambdaExpression), text, toolTipText);
    return this.AddControlWithProperty<string, BeControl>(this.GetProperty<TKeyClass, string>(lambdaExpression), (Func<IProperty<string>, BeControl>) (property =>
    {
      BeTextBox beTextBox = property.GetBeTextBox(this.Lifetime, propagateValueWhenInvalid: propagateInvalidValue);
      beTextBox.Tooltip.Value = finalToolTipText;
      foreach (BeSimpleOptionsPage.BeTextValidationData validationRule in validationRules)
        beTextBox.WithValidationRule<BeTextBox, string>(lifetime, validationRule.ValidationRule, validationRule.ValidationErrorMessage);
      return beTextBox.WithDescription(text, this.Lifetime);
    }));
  }

  public BeControl AddRichText(JetBrains.UI.RichText.RichText richText)
  {
    BeRichText beRichText = richText.GetBeRichText(wrap: true);
    this.AddControl((BeControl) beRichText);
    this.AddKeyword(richText.Text);
    return (BeControl) beRichText;
  }

  public BeSpacer AddSpacer()
  {
    BeSpacer control = new BeSpacer();
    this.AddControl((BeControl) control);
    return control;
  }

  public BeControl AddButton(string caption, Action action)
  {
    BeGrid grid = BeControls.GetGrid(GridOrientation.Horizontal, ((BeControl) BeControls.GetButton(caption, this.Lifetime, action), BeSizingType.Fit));
    this.AddControl((BeControl) grid);
    this.AddKeyword(caption);
    return (BeControl) grid;
  }

  protected IProperty<TEntryMemberType> GetProperty<TKeyClass, TEntryMemberType>(
    Expression<Func<TKeyClass, TEntryMemberType>> lambdaExpression)
  {
    return this.OptionsSettingsSmartContext.GetValueProperty<TEntryMemberType>(this.Lifetime, this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, TEntryMemberType>(lambdaExpression), (IDictionary<SettingsKey, object>) null);
  }

  protected BeControl AddIntOption<TKeyClass>(
    Expression<Func<TKeyClass, int>> lambdaExpression,
    string text,
    string toolTipText = null,
    int minValue = 1,
    int step = 1,
    int maxValue = 2147483647 /*0x7FFFFFFF*/,
    string postfixText = null)
  {
    string tooltipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, int>(lambdaExpression), text, toolTipText);
    return this.AddIntOption<TKeyClass>(text, this.GetProperty<TKeyClass, int>(lambdaExpression), minValue, step, maxValue, postfixText != null ? postfixText.GetBeLabel() : (BeLabel) null, tooltipText);
  }

  protected BeControl AddIntOption<TKeyClass>(
    Expression<Func<TKeyClass, int>> lambdaExpression,
    string text,
    Func<int, string> postfixText,
    string toolTipText = null,
    int minValue = 1,
    int step = 1,
    int maxValue = 2147483647 /*0x7FFFFFFF*/)
  {
    string tooltipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, int>(lambdaExpression), text, toolTipText);
    IProperty<int> property = this.GetProperty<TKeyClass, int>(lambdaExpression);
    BeLabel beLabel = postfixText == null ? (BeLabel) null : IPropertyEx.Select<int, string>(property, this.Lifetime, "BeSimpleOptionsPage.IntOption.Postfix", postfixText).GetBeLabel(this.Lifetime);
    return this.AddIntOption<TKeyClass>(text, property, minValue, step, maxValue, beLabel, tooltipText);
  }

  private BeControl AddIntOption<TKeyClass>(
    string text,
    IProperty<int> sourceProperty,
    int minValue = 1,
    int step = 1,
    int maxValue = 2147483647 /*0x7FFFFFFF*/,
    BeLabel postfixLabel = null,
    string finalToolTipText = null)
  {
    return (BeControl) this.AddControlWithProperty<int, BeGrid>(sourceProperty, (Func<IProperty<int>, BeGrid>) (property =>
    {
      BeSpinner beSpinner = property.GetBeSpinner(this.Lifetime, minValue, maxValue, step);
      beSpinner.Tooltip.Value = finalToolTipText;
      return this.WrapWithPrefixAndSuffix(text, (BeControl) postfixLabel, (BeControl) beSpinner);
    }));
  }

  protected BeControl AddIntOption<TKeyClass, T>(
    Expression<Func<TKeyClass, T>> lambdaExpression,
    string text,
    Func<T, int> convert,
    Func<int, T> convertBack,
    string toolTipText = null,
    int minValue = 1,
    int step = 1,
    int maxValue = 2147483647 /*0x7FFFFFFF*/,
    string postfixText = null)
  {
    SettingsScalarEntry scalarEntry = this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, T>(lambdaExpression);
    string finalToolTipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) scalarEntry, text, toolTipText);
    if (StringUtil.IsNullOrEmpty(finalToolTipText))
      finalToolTipText = ((SettingsEntry) scalarEntry).Description;
    IProperty<int> sourceProperty = this.GetProperty<TKeyClass, T>(lambdaExpression).SelectTwoWay<T, int>(this.Lifetime, convert, convertBack);
    return this.AddIntOption<TKeyClass>(text, sourceProperty, minValue, step, maxValue, postfixText != null ? postfixText.GetBeLabel() : (BeLabel) null, finalToolTipText);
  }

  protected BeControl AddStringOption<TKeyClass>(
    Expression<Func<TKeyClass, string>> lambdaExpression,
    string text,
    string toolTipText = null,
    bool acceptsReturn = false)
  {
    string finalToolTipText = SettingsEntryExtension.GetTooltipText((SettingsEntry) this.OptionsSettingsSmartContext.Schema.GetScalarEntry<TKeyClass, string>(lambdaExpression), text, toolTipText);
    return this.AddControlWithProperty<string, BeControl>(this.GetProperty<TKeyClass, string>(lambdaExpression), (Func<IProperty<string>, BeControl>) (property =>
    {
      BeTextBox beTextBox = property.GetBeTextBox(this.Lifetime);
      beTextBox.Tooltip.Value = finalToolTipText;
      return beTextBox.WithDescription(text, this.Lifetime);
    }));
  }

  private BeGrid WrapWithPrefixAndSuffix(string prefix, BeControl suffix, BeControl beComboBox)
  {
    BeControl control = beComboBox;
    if (!StringUtil.IsNullOrEmpty(prefix))
      control = control.WithDescription(prefix, this.Lifetime, size: BeSizingType.Fit);
    BeGrid grid = control is BeGrid beGrid ? beGrid : control.InGrid(GridOrientation.Horizontal);
    if (suffix != null)
      grid.AddElement(suffix);
    return grid;
  }

  protected void AddEmptyLine() => this.AddControl((BeControl) string.Empty.GetBeLabel());

  protected void AddVolumeSize(
    Lifetime lifetime,
    double fraction,
    VolumeSize volumeSize,
    string header,
    string info = "")
  {
    this.AddControl((BeControl) BeControls.GetVolumeSize(fraction, volumeSize, header, info));
  }

  public static OptionsSettingsSmartContext GetOptionsSettingsSmartContextForSolutionIfAvailable(
    OptionsSettingsSmartContext origin,
    ISettingsStore settingsStore,
    Lifetime lifetime,
    ISolution solution,
    IContextBoundSettingsStoreLive storeCleanTransactionForLayer)
  {
    if (solution == null)
      return origin;
    ContextRange contextRange = ContextRange.Custom(solution.ToDataContext(), solution.ToDataContext());
    return new OptionsSettingsSmartContext(settingsStore.BindToContextLive(lifetime, contextRange, (BindToContextFlags) 0), storeCleanTransactionForLayer);
  }

  public static void AddSolutionLayerIsDefaultNotification(
    BeSimpleOptionsPage optionsPage,
    Lifetime lifetime,
    IIconHost iconHost,
    HelpSystem helpSystem,
    bool isResharper)
  {
    optionsPage.AddControl(BeSimpleOptionsPage.GetSolutionLayerIsDefaultNotification(lifetime, iconHost, helpSystem, isResharper));
  }

  public static BeControl GetSolutionLayerIsDefaultNotification(
    Lifetime lifetime,
    IIconHost iconHost,
    HelpSystem helpSystem,
    bool isResharper,
    bool isSectionNotification = false)
  {
    BeControl[] beControlArray = new BeControl[2]
    {
      (BeControl) (isSectionNotification ? JetBrains.IDE.Resources.Strings.ChangesInThisSectionWillBeSavedForTheCurrent_Text : JetBrains.IDE.Resources.Strings.ChangesOnThisPageWillBeSavedForTheCurrent_Text).GetBeLabel(wrapText: true),
      (BeControl) BeControls.GetLinkButton(JetBrains.IDE.Resources.Strings.HowItWorks_Text, lifetime, (Action) (() => helpSystem.ShowProductHelp((HelpId) 314, "")), prefix: isResharper ? JetBrains.IDE.Resources.Strings.ToSaveTheChangesGloballyClickSaveTo_Text : JetBrains.IDE.Resources.Strings.ToSaveTheChangesGloballyChooseThisComputer_Text)
    };
    return BeControls.GetGrid(GridOrientation.Horizontal).AddElement((BeControl) JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Info.Id.GetBeIcon(iconHost).WithMargin(BeMargins.CheckBoxMargin, new Lifetime()).InGrid()).AddElement(BeControls.GetAutoGrid(GridOrientation.Vertical, beControlArray).WithColor(BeSimpleOptionsPage.Colors.NotificationColor, lifetime), BeSizingType.Fill).WithMargin(BeMargins.Create(5, 5, 5, 5), new Lifetime()).WithColor(BeSimpleOptionsPage.Colors.NotificationColor, lifetime);
  }

  protected void AddNotification(
    string text,
    IIconHost iconHost,
    HelpId helpTopicId,
    HelpSystem helpSystem,
    string linkText = "More...")
  {
    this.AddNotification(text, iconHost, (Action) (() => helpSystem.ShowProductHelp(helpTopicId, "")));
  }

  protected BeControl AddNotification(
    string text,
    IIconHost iconHost,
    Action action,
    string linkText = "More...")
  {
    BeControl notificationControl = BeSimpleOptionsPage.GetNotificationControl(this.Lifetime, iconHost, new BeControl[1]
    {
      (BeControl) BeControls.GetLinkButton(linkText, this.Lifetime, action, prefix: text)
    });
    this.AddControl(notificationControl);
    return notificationControl;
  }

  public void AddNotification(string text, IIconHost iconHost)
  {
    this.AddControl(BeSimpleOptionsPage.GetNotificationControl(this.Lifetime, iconHost, new BeControl[1]
    {
      (BeControl) text.GetBeLabel()
    }));
  }

  private static BeControl GetNotificationControl(
    Lifetime lifetime,
    IIconHost iconHost,
    BeControl[] controls)
  {
    return BeControls.GetGrid(GridOrientation.Horizontal).AddElement((BeControl) JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Info.Id.GetBeIcon(iconHost).WithMargin(BeMargins.CheckBoxMargin, new Lifetime()).InGrid()).AddElement(BeControls.GetAutoGrid(GridOrientation.Vertical, controls).WithColor(BeSimpleOptionsPage.Colors.NotificationColor, lifetime), BeSizingType.Fill).WithMargin(BeMargins.Create(5, 5, 5, 5), new Lifetime()).WithColor(BeSimpleOptionsPage.Colors.NotificationColor, lifetime);
  }

  protected BeControl GetStringListWithCheckBoxes(
    Func<IEnumerable<KeyValuePair<string, bool>>> getValues,
    Action<string, bool> setValue,
    Action<string> removeValue,
    string description,
    string addButtonText,
    string secondaryEmptyText,
    IIconHost iconHost,
    IDialogHost dialogHost,
    IWindowBranding windowBranding,
    Action<IList<BeSimpleOptionsPage.CheckedItemPresenter>, BeSimpleOptionsPage.CheckedItemPresenter> addOrEditValue,
    Func<IReadOnlyCollection<BeSimpleOptionsPage.CheckedItemPresenter>, string> getItemsRemovalConfirmationText,
    Func<string, (IconId, RichTextModel)> valuePresenter = null)
  {
    ListEvents<BeSimpleOptionsPage.CheckedItemPresenter> items = new ListEvents<BeSimpleOptionsPage.CheckedItemPresenter>(this.Lifetime, "StringListWithCheckBoxes.Items");
    foreach (KeyValuePair<string, bool> keyValuePair in getValues())
    {
      string str1;
      bool flag1;
      JetKeyValuePair.Deconstruct<string, bool>(keyValuePair, ref str1, ref flag1);
      string str2 = str1;
      bool flag2 = flag1;
      ((CollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter>) items).Add(new BeSimpleOptionsPage.CheckedItemPresenter(this.Lifetime, LocalizedStringExtensions.TODO(str2))
      {
        Enabled = {
          Value = flag2
        }
      });
    }
    CollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter> selectedItems = new CollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter>(this.Lifetime, "StringListWithCheckBoxes.SelectedItems");
    ICollectionSignalEx.Advise_NoAcknowledgement<BeSimpleOptionsPage.CheckedItemPresenter>(items.AddRemove, this.Lifetime, (Action<AddRemoveIndexEventArgs<BeSimpleOptionsPage.CheckedItemPresenter>>) (args =>
    {
      if (((AddRemoveEventArgs<BeSimpleOptionsPage.CheckedItemPresenter>) args).IsRemoving)
        removeValue(((EventArgs<BeSimpleOptionsPage.CheckedItemPresenter>) args).Value.Value);
      else
        setValue(((EventArgs<BeSimpleOptionsPage.CheckedItemPresenter>) args).Value.Value, ((EventArgs<BeSimpleOptionsPage.CheckedItemPresenter>) args).Value.Enabled.Value);
    }));
    ((CollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter>) items).View(this.Lifetime, (Action<Lifetime, BeSimpleOptionsPage.CheckedItemPresenter>) ((lt, item) =>
    {
      IPropertySignalEx.Advise_HasNew<bool>(item.Enabled.Change, lt, (Action) (() => setValue(item.Value, item.Enabled.Value)));
      IPropertyEx.WhenTrue(item.Selected, lt, (Action<Lifetime>) (selLt => ICollectionEventsEx.Add<BeSimpleOptionsPage.CheckedItemPresenter>((ICollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter>) selectedItems, selLt, item, (object) null)));
    }));
    BeTreeGrid listWithCheckBoxes = ((IListEvents<BeSimpleOptionsPage.CheckedItemPresenter>) items).GetBeListWithCheckBoxes<BeSimpleOptionsPage.CheckedItemPresenter>(this.Lifetime, (BeTreeGridExtensions.CheckedListLinePresentation<BeSimpleOptionsPage.CheckedItemPresenter>) ((lt, item, checkBoxListNodeProperties) =>
    {
      checkBoxListNodeProperties.Included.Value = item.Enabled.Value;
      ((IProperty<bool>) checkBoxListNodeProperties.Included).Bind<bool>(lt, item.Enabled);
      checkBoxListNodeProperties.ListNodeProperties.Selected.Bind<bool>(lt, item.Selected);
      ISignalEx.Advise<bool>((ISignal<bool>) checkBoxListNodeProperties.ListNodeProperties.Signal, lt, (Action) (() => addOrEditValue((IList<BeSimpleOptionsPage.CheckedItemPresenter>) items, item)));
      if (valuePresenter == null)
        return new List<BeControl>()
        {
          (BeControl) item.Value.GetBeLabel()
        };
      (IconId, RichTextModel) valueTuple = valuePresenter(item.Value);
      return new List<BeControl>()
      {
        (BeControl) valueTuple.Item2.GetBeRichText(valueTuple.Item1.GetIcon(iconHost))
      };
    }), new TreeConfiguration(BeTreeSelection.Multi));
    RichTextModel text = new RichTextModel(new List<RichStringModel>()
    {
      new RichStringModel(addButtonText, fontStyle: FontStyle.Underline)
    });
    RichTextModel modelRichText = StringUtil.IsNullOrEmpty(secondaryEmptyText) ? (RichTextModel) null : new JetBrains.UI.RichText.RichText(secondaryEmptyText).ToModelRichText();
    BeUserAction beUserAction = new BeUserAction();
    ((ISource<Unit>) beUserAction.Click).Advise(this.Lifetime, (Action<Unit>) (_ => addOrEditValue((IList<BeSimpleOptionsPage.CheckedItemPresenter>) items, (BeSimpleOptionsPage.CheckedItemPresenter) null)));
    listWithCheckBoxes.EmptyText.Value = new BeEmptyText(text, modelRichText, new List<BeUserAction>()
    {
      beUserAction
    });
    return listWithCheckBoxes.WithMinSize(BeControlSizes.GetSize(BeControlSizeType.SMALL), this.Lifetime).InToolbar("StringListWithCheckBoxes.Toolbar", BeDock.RIGHT).AddItem(this.GetAddButton((IList<BeSimpleOptionsPage.CheckedItemPresenter>) items, addButtonText, addOrEditValue, iconHost)).AddItem(this.GetEditButton((IList<BeSimpleOptionsPage.CheckedItemPresenter>) items, (IReadonlyCollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter>) selectedItems, addOrEditValue, iconHost)).AddItem(this.GetRemoveButton((IList<BeSimpleOptionsPage.CheckedItemPresenter>) items, (IReadonlyCollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter>) selectedItems, getItemsRemovalConfirmationText, iconHost, dialogHost, windowBranding)).WithDescription(description, this.Lifetime, GridOrientation.Vertical);
  }

  protected BeControl GetStringListWithCheckBoxes<T>(
    Expression<Func<T, IIndexedEntry<string, bool>>> settingsExpression,
    string description,
    string addButtonText,
    string secondaryEmptyText,
    IIconHost iconHost,
    IDialogHost dialogHost,
    IWindowBranding windowBranding,
    Action<IList<BeSimpleOptionsPage.CheckedItemPresenter>, BeSimpleOptionsPage.CheckedItemPresenter> addOrEditValue,
    Func<IReadOnlyCollection<BeSimpleOptionsPage.CheckedItemPresenter>, string> getItemsRemovalConfirmationText,
    Func<string, (IconId, RichTextModel)> valuePresenter = null)
  {
    SettingsIndexedEntry settingsIndexedEntry = this.OptionsSettingsSmartContext.Schema.GetIndexedEntry<T, string, bool>(settingsExpression);
    return this.GetStringListWithCheckBoxes(new Func<IEnumerable<KeyValuePair<string, bool>>>(GetValues), new Action<string, bool>(SetValue), new Action<string>(RemoveValue), description, addButtonText, secondaryEmptyText, iconHost, dialogHost, windowBranding, addOrEditValue, getItemsRemovalConfirmationText, valuePresenter);

    IEnumerable<KeyValuePair<string, bool>> GetValues()
    {
      foreach (KeyValuePair<object, object> enumIndexedValue in (IEnumerable<KeyValuePair<object, object>>) ((IContextBoundSettingsStore) this.OptionsSettingsSmartContext).EnumIndexedValues(settingsIndexedEntry, (IDictionary<SettingsKey, object>) null))
        yield return new KeyValuePair<string, bool>((string) enumIndexedValue.Key, (bool) enumIndexedValue.Value);
    }

    void SetValue(string value, bool enabled)
    {
      this.OptionsSettingsSmartContext.SetIndexedValue(settingsIndexedEntry, (object) value, (IDictionary<SettingsKey, object>) null, (object) enabled);
    }

    void RemoveValue(string value)
    {
      this.OptionsSettingsSmartContext.RemoveIndexedValue(settingsIndexedEntry, (object) value, (IDictionary<SettingsKey, object>) null);
    }
  }

  private BeControl GetAddButton(
    IList<BeSimpleOptionsPage.CheckedItemPresenter> items,
    string text,
    Action<IList<BeSimpleOptionsPage.CheckedItemPresenter>, BeSimpleOptionsPage.CheckedItemPresenter> addOrEditValue,
    IIconHost iconHost)
  {
    return (BeControl) BeContainerExtensions.GetButton(this.Lifetime, (Enum) BeListAddAction.ADD, "StringListWithCheckBoxes.AddButton", BeButtonStyle.ICON, text ?? JetBrains.IDE.Resources.Strings.Add_Button_Text, (Action) (() => addOrEditValue(items, (BeSimpleOptionsPage.CheckedItemPresenter) null)), iconHost);
  }

  private BeControl GetEditButton(
    IList<BeSimpleOptionsPage.CheckedItemPresenter> items,
    IReadonlyCollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter> selectedItems,
    Action<IList<BeSimpleOptionsPage.CheckedItemPresenter>, BeSimpleOptionsPage.CheckedItemPresenter> addOrEditValue,
    IIconHost iconHost)
  {
    IProperty<bool> source = IPropertyEx.Select<int, bool>(ICollectionEventsEx.CreateCount<BeSimpleOptionsPage.CheckedItemPresenter>(selectedItems, this.Lifetime), this.Lifetime, "StringListWithCheckBoxes.EditButton.IsEnabled", (Func<int, bool>) (c => c == 1));
    BeAbstractButton button = BeContainerExtensions.GetButton(this.Lifetime, (Enum) BeListAction.EDIT, "StringListWithCheckBoxes.EditButton", BeButtonStyle.ICON, JetBrains.IDE.Resources.Strings.Edit_Button_Text, (Action) (() => addOrEditValue(items, ((IEnumerable<BeSimpleOptionsPage.CheckedItemPresenter>) selectedItems).FirstOrDefault<BeSimpleOptionsPage.CheckedItemPresenter>())), iconHost);
    Lifetime lifetime = this.Lifetime;
    IViewableProperty<bool> enabled = button.Enabled;
    source.FlowIntoRd<bool>(lifetime, enabled);
    return (BeControl) button;
  }

  private BeControl GetRemoveButton(
    IList<BeSimpleOptionsPage.CheckedItemPresenter> items,
    IReadonlyCollectionEvents<BeSimpleOptionsPage.CheckedItemPresenter> selectedItems,
    Func<IReadOnlyCollection<BeSimpleOptionsPage.CheckedItemPresenter>, string> getItemsRemovalConfirmationText,
    IIconHost iconHost,
    IDialogHost dialogHost,
    IWindowBranding windowBranding)
  {
    BeAbstractButton button = BeContainerExtensions.GetButton(this.Lifetime, (Enum) BeListAction.REMOVE, "StringListWithCheckBoxes.RemoveButton", BeButtonStyle.ICON, JetBrains.IDE.Resources.Strings.Remove_Button_Text, new Action(OnClick), iconHost);
    ICollectionEventsEx.CreateIsNotEmpty<BeSimpleOptionsPage.CheckedItemPresenter>(selectedItems, this.Lifetime).FlowIntoRd<bool>(this.Lifetime, button.Enabled);
    return (BeControl) button;

    void OnClick()
    {
      int[] indices = EnumerableExJet.OrderByDescending<int>(((IEnumerable<BeSimpleOptionsPage.CheckedItemPresenter>) selectedItems).Select<BeSimpleOptionsPage.CheckedItemPresenter, int>(new Func<BeSimpleOptionsPage.CheckedItemPresenter, int>(items.IndexOf)).Where<int>((Func<int, bool>) (i => i >= 0))).ToArray<int>();
      if (indices.Length == 0)
        return;
      Func<IReadOnlyCollection<BeSimpleOptionsPage.CheckedItemPresenter>, string> func = getItemsRemovalConfirmationText;
      string removalConfirmationText = func != null ? func((IReadOnlyCollection<BeSimpleOptionsPage.CheckedItemPresenter>) selectedItems) : (string) null;
      if (!string.IsNullOrEmpty(removalConfirmationText))
        dialogHost.Show((Func<Lifetime, BeDialog>) (lt => removalConfirmationText.GetBeLabel().WithMargin(BeMargins.Create(20, 20, 20, 20), new Lifetime()).InDialog(LocalizedStringExtensions.NON_LOCALIZABLE(windowBranding.ProductDisplayName), "StringListWithCheckBoxes.ConfirmRemoval", DialogModality.MODAL, controlBox: BeDialogControlBox.CLOSE).WithOkButton(lt, new Action(RemoveItems), text: JetBrains.IDE.Resources.Strings.Yes_Button_Text).WithCustomButton(JetBrains.IDE.Resources.Strings.No_Button_Text, lt, EmptyAction.Instance, BeCommonBehavior.DIALOG_CANCEL_BUTTON, resultAfterClick: DialogResult.CANCEL)), new Lifetime());
      else
        RemoveItems();

      void RemoveItems()
      {
        if (items.Count > indices.Length)
        {
          int num = ((IEnumerable<int>) indices).Last<int>();
          if (num > 0)
          {
            items[num - 1].Selected.Value = true;
          }
          else
          {
            JetHashSet<int> jetHashSet = EnumerableExJet.ToJetHashSet<int>((IEnumerable<int>) indices);
            for (int index = 0; index < items.Count; ++index)
            {
              if (!jetHashSet.Contains(index))
              {
                items[index].Selected.Value = true;
                break;
              }
            }
          }
        }
        foreach (int index in indices)
        {
          items[index].Dispose();
          items.RemoveAt(index);
        }
      }
    }
  }

  protected static BeDialog GetEditDialog<TData>(
    Lifetime lifetime,
    Func<Lifetime, string, TData> createDialogData,
    Func<Lifetime, TData, BeControl> getDialogContent,
    Action<TData> onOk,
    string title,
    string value)
  {
    TData dialogData = createDialogData(lifetime, value);
    return getDialogContent(lifetime, dialogData).GetBeOkCancelDialog(lifetime, "StringListWithCheckBoxes.EditDialog", (Action) (() => onOk(dialogData)), EmptyAction.Instance, DialogModality.MODAL, title, BeControlSizes.GetSize(BeControlSizeType.LARGE), controlBox: BeDialogControlBox.CLOSE);
  }

  protected void ApplyNewValue(
    IList<BeSimpleOptionsPage.CheckedItemPresenter> items,
    [CanBeNull] BeSimpleOptionsPage.CheckedItemPresenter selectedItem,
    string newValue)
  {
    int index = -1;
    if (selectedItem != null)
    {
      if (selectedItem.Value == newValue)
        return;
      index = CollectionUtil.IndexOf<BeSimpleOptionsPage.CheckedItemPresenter>(items, selectedItem, BeSimpleOptionsPage.CheckedItemPresenter.ValueComparer, 0, -1);
      if (index >= 0)
      {
        items[index].Dispose();
        items.RemoveAt(index);
      }
    }
    BeSimpleOptionsPage.CheckedItemPresenter checkedItemPresenter1 = items.FirstOrDefault<BeSimpleOptionsPage.CheckedItemPresenter>((Func<BeSimpleOptionsPage.CheckedItemPresenter, bool>) (item => item.Value == newValue));
    if (checkedItemPresenter1 != null)
    {
      checkedItemPresenter1.Enabled.Value = true;
      checkedItemPresenter1.Selected.Value = true;
    }
    else
    {
      BeSimpleOptionsPage.CheckedItemPresenter checkedItemPresenter2 = new BeSimpleOptionsPage.CheckedItemPresenter(this.Lifetime, newValue);
      items.Insert(index >= 0 ? index : items.Count, checkedItemPresenter2);
    }
  }

  protected static RichTextModel GetColoredRichTextModel(IEnumerable<(string, ColorId?)> parts)
  {
    List<RichStringModel> parts1 = new List<RichStringModel>();
    foreach ((string text, ColorId? nullable) in parts)
      parts1.Add(!nullable.HasValue ? new RichStringModel(text) : new RichStringModel(text, (AbstractColor) new ThemeColorId(nullable.Value)));
    return new RichTextModel(parts1);
  }

  protected class Colors
  {
    public static readonly AbstractColor NotificationColor = (AbstractColor) new DualColor(new RgbaColor(195, 226, 250, (int) byte.MaxValue), new RgbaColor(21, 45, 63 /*0x3F*/, (int) byte.MaxValue));
    public static readonly AbstractColor EditorconfigOverrideColor = (AbstractColor) new DualColor(new RgbaColor((int) byte.MaxValue, (int) byte.MaxValue, 224 /*0xE0*/, (int) byte.MaxValue), new RgbaColor(82, 65, 17, (int) byte.MaxValue));
    public static readonly AbstractColor AutodetectOverrideColor = (AbstractColor) new DualColor(new RgbaColor(250, 238, 213, (int) byte.MaxValue), new RgbaColor(82, 57, 17, (int) byte.MaxValue));
  }

  protected readonly struct IndentCookie : IDisposable
  {
    private readonly BeSimpleOptionsPage myPage;

    public IndentCookie(BeSimpleOptionsPage page)
    {
      this.myPage = page;
      ++this.myPage.myIndent;
    }

    public void Dispose() => --this.myPage.myIndent;
  }

  public class BeTextValidationData
  {
    public Func<string, bool> ValidationRule { get; private set; }

    public string ValidationErrorMessage { get; private set; }

    public BeTextValidationData(Func<string, bool> rule, string errorMessage)
    {
      this.ValidationRule = rule;
      this.ValidationErrorMessage = errorMessage;
    }
  }

  protected class CheckedItemPresenter : IDisposable
  {
    private readonly LifetimeDefinition myLifetimeDefinition;

    public string Value { get; }

    public IProperty<bool> Enabled { get; }

    public IProperty<bool> Selected { get; }

    public CheckedItemPresenter(Lifetime parentLifetime, string value)
    {
      this.myLifetimeDefinition = Lifetime.Define(parentLifetime, (string) null, (Action<LifetimeDefinition>) null);
      this.Value = value;
      this.Enabled = (IProperty<bool>) new Property<bool>(this.myLifetimeDefinition.Lifetime, "CheckedItemPresenter.Enabled", true);
      this.Selected = (IProperty<bool>) new Property<bool>(this.myLifetimeDefinition.Lifetime, "CheckedItemPresenter.Selected");
    }

    public void Dispose() => this.myLifetimeDefinition.Terminate();

    public static IEqualityComparer<BeSimpleOptionsPage.CheckedItemPresenter> ValueComparer { get; } = (IEqualityComparer<BeSimpleOptionsPage.CheckedItemPresenter>) new BeSimpleOptionsPage.CheckedItemPresenter.ValueEqualityComparer();

    private sealed class ValueEqualityComparer : 
      IEqualityComparer<BeSimpleOptionsPage.CheckedItemPresenter>
    {
      public bool Equals(
        BeSimpleOptionsPage.CheckedItemPresenter x,
        BeSimpleOptionsPage.CheckedItemPresenter y)
      {
        if (x == y)
          return true;
        return x != null && y != null && !(x.GetType() != y.GetType()) && x.Value == y.Value;
      }

      public int GetHashCode(BeSimpleOptionsPage.CheckedItemPresenter obj)
      {
        return obj.Value.GetHashCode();
      }
    }
  }
}
