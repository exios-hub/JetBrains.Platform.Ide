// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeToggleControlsExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.Lifetimes;
using JetBrains.Platform.RdFramework.Util;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.UI.Extensions;

public static class BeToggleControlsExtensions
{
  [CoveredInTest]
  public static 
  #nullable disable
  BeControl GetBeRadioGroupFromEnum<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    string description = null,
    Func<T, RadioButtonProperties, string> present = null,
    Func<T, bool> visible = null,
    bool reverse = false)
  {
    IEnumerable<T> source = Enum.GetValues(typeof (T)).Cast<T>().Where<T>((Func<T, bool>) (i =>
    {
      Func<T, bool> func = visible;
      return func == null || func(i);
    }));
    if (reverse)
      source = source.Reverse<T>();
    return property.GetBeRadioGroup<T>(lifetime, description, (IList<T>) CollectionUtil.AsList<T>(source), present);
  }

  [CoveredInTest]
  public static BeControl GetBeRadioGroupFromEnumWithDescriptionAttribute<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    string description = null,
    Action<T, RadioButtonProperties> process = null,
    Func<T, bool> visible = null,
    bool reverse = false)
  {
    return property.GetBeRadioGroupFromEnum<T>(lifetime, description, (Func<T, RadioButtonProperties, string>) ((i, rp) =>
    {
      Action<T, RadioButtonProperties> action = process;
      if (action != null)
        action(i, rp);
      return ((object) i as Enum).Description();
    }), visible, reverse);
  }

  [CoveredInTest]
  public static BeControl GetBeRadioGroup<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    string description,
    IList<T> values,
    Func<T, string> present = null)
  {
    return property.GetBeRadioGroup<T>(lifetime, description, values, (Func<T, RadioButtonProperties, string>) ((arg, properties) =>
    {
      Func<T, string> func = present;
      return (func != null ? func(arg) : (string) null) ?? LocalizedStringExtensions.TODO(arg.ToString());
    }));
  }

  public static BeControl GetBeRadioGroup<T, TTarget>(
    this IProperty<TTarget> property,
    Lifetime lifetime,
    string description,
    IList<T> values,
    Func<T, TTarget> convert,
    Func<T, string> present = null,
    bool horizontal = false)
  {
    T obj = values.FirstOrDefault<T>((Func<T, bool>) (v => convert(v).Equals((object) property.Value)));
    Property<T> property1 = new Property<T>(lifetime, "CustomCombo.InnerProperty", obj);
    IPropertyEx.FlowChangesInto<T, TTarget>((IProperty<T>) property1, lifetime, property, convert);
    return ((IProperty<T>) property1).GetBeRadioGroup<T>(lifetime, description, values, (Func<T, RadioButtonProperties, string>) ((arg, properties) =>
    {
      Func<T, string> func = present;
      return (func != null ? func(arg) : (string) null) ?? LocalizedStringExtensions.TODO(arg.ToString());
    }), horizontal);
  }

  public static BeControl GetBeRadioGroup<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    string description,
    IList<T> values,
    Func<T, RadioButtonProperties, string> present = null,
    bool horizontal = false)
  {
    int index = 0;
    Property<int> selectedIndex = new Property<int>("RadionGroup.SelectedIndex", -1);
    BeLocalCookie cookie = new BeLocalCookie();
    BeRadioButton[] radioValues = CollectionUtil.AsArray<BeRadioButton>(CollectionUtil.SelectNotNull<T, BeRadioButton>((IEnumerable<T>) values, (Func<T, BeRadioButton>) (l =>
    {
      RadioButtonProperties currentProperties = new RadioButtonProperties();
      Func<T, BeAbstractText> present1 = present == null ? (Func<T, BeAbstractText>) null : (Func<T, BeAbstractText>) (t => (BeAbstractText) present(t, currentProperties).GetBeLabelWithShortCut(lifetime: lifetime));
      if (!(BeComboBoxExtensions.GetControlFromValue<T>(l, (Func<T, BeControl>) present1) is BeAbstractText controlFromValue2))
        return (BeRadioButton) null;
      BeRadioButton beRadioButton = currentProperties.Checked.GetBeRadioButton(lifetime, controlFromValue2);
      currentProperties.Enabled.FlowInto<bool>(lifetime, beRadioButton.Enabled);
      IPropertyEx.WhenTrue(currentProperties.Checked, lifetime, (Action<Lifetime>) (lt => cookie.Execute((Action) (() => property.Value = l))));
      int currentPropertyIndex = index;
      IPropertySignalEx.Advise_HasNew<T>(property.Change, lifetime, (Action<PropertyChangedEventArgs<T>>) (v => cookie.Execute((Action) (() =>
      {
        if (!v.New.Equals((object) l))
          return;
        selectedIndex.Value = currentPropertyIndex;
        beRadioButton.Property.Value = true;
      }))));
      ++index;
      return beRadioButton;
    })));
    IPropertySignalEx.Advise_NoAcknowledgement<int>(selectedIndex.Change, lifetime, (Action<PropertyChangedEventArgs<int>>) (v => cookie.Execute((Action) (() =>
    {
      bool flag1 = v.New >= 0 && v.New < radioValues.Length;
      int num = flag1 ? 1 : 0;
      bool flag2;
      JetConditionalInterpolatedStringHandler interpolatedStringHandler = new JetConditionalInterpolatedStringHandler(40, 1, flag1, ref flag2);
      if (flag2)
      {
        ((JetConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("Radio button group doesn't have element ");
        ((JetConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<int>(v.New);
      }
      ref JetConditionalInterpolatedStringHandler local = ref interpolatedStringHandler;
      Assertion.Assert(num != 0, ref local);
      radioValues[v.New].Property.Value = true;
    }))));
    BeControl radioGroup = BeControls.GetRadioGroup(lifetime, JetBrains.UI.RichText.RichText.op_Implicit(description), radioValues, PropertyId<T>.op_Implicit(property.Id), horizontal);
    if (selectedIndex.Value >= 0)
      return radioGroup;
    selectedIndex.Value = CollectionUtil.IndexOf<BeRadioButton>((IReadOnlyList<BeRadioButton>) radioValues, ((IEnumerable<BeRadioButton>) radioValues).FirstOrDefault<BeRadioButton>((Func<BeRadioButton, bool>) (r => r.Enabled.Value)));
    return radioGroup;
  }

  public static BeControl GetBeRadioGroup<T, TTarget>(
    this IProperty<TTarget> storageProperty,
    Lifetime lifetime,
    BeControl description,
    IList<T> values,
    Func<T, TTarget> convert,
    Func<T, BeAbstractText> present = null,
    Func<T, BeControl> additionalOptionContent = null)
  {
    Property<T> uiProperty = new Property<T>("CustomCombo.InnerProperty", GetUIValue(storageProperty.Value));
    IPropertyEx.FlowChangesInto<T, TTarget>((IProperty<T>) uiProperty, lifetime, storageProperty, convert);
    IPropertySignalEx.Advise_HasNew<TTarget>(storageProperty.Change, lifetime, (Action<PropertyChangedEventArgs<TTarget>>) (args =>
    {
      if (!args.HasOld)
        return;
      T obj1 = uiProperty.Value;
      T uiValue = GetUIValue(args.New);
      ref T local1 = ref uiValue;
      int num;
      if ((object) default (T) == null)
      {
        T obj2 = local1;
        ref T local2 = ref obj2;
        if ((object) obj2 == null)
        {
          num = 0;
          goto label_6;
        }
        local1 = ref local2;
      }
      // ISSUE: variable of a boxed type
      __Boxed<T> local3 = (object) obj1;
      num = local1.Equals((object) local3) ? 1 : 0;
label_6:
      if (num != 0)
        return;
      uiProperty.SetValue(uiValue);
    }));
    return ((IProperty<T>) uiProperty).GetBeRadioGroup<T>(lifetime, description, values, (Func<T, RadioButtonProperties, BeAbstractText>) ((arg, properties) => BeToggleControlsExtensions.GetRadioButtonContent<T>(present, arg)), additionalOptionContent);

    T GetUIValue(TTarget targetValue)
    {
      return ((IEnumerable<T>) values).FirstOrDefault<T>((Func<T, bool>) (v => convert(v).Equals((object) targetValue)));
    }
  }

  private static BeAbstractText GetRadioButtonContent<T>(Func<T, BeAbstractText> present, T arg)
  {
    BeAbstractText radioButtonContent = present != null ? present(arg) : (BeAbstractText) null;
    if (radioButtonContent != null)
      return radioButtonContent;
    JetBrains.UI.RichText.RichText modelRichText = new JetBrains.UI.RichText.RichText(arg.ToString());
    return modelRichText == null ? (BeAbstractText) null : (BeAbstractText) modelRichText.GetBeRichTextWithShortCut(wrap: true);
  }

  public static BeControl GetBeRadioGroup<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    BeControl description,
    IList<T> values,
    Func<T, RadioButtonProperties, BeAbstractText> present = null,
    Func<T, BeControl> additionalOptionContent = null)
  {
    Property<int> selectedIndex = new Property<int>("RadionGroup.SelectedIndex", -1);
    (BeRadioButton, BeControl)[] radioValues = BeToggleControlsExtensions.GetRadioValues<T>(property, lifetime, values, present, additionalOptionContent, selectedIndex);
    BeGrid radioGroup = BeControls.GetRadioGroup<BeControl>(lifetime, description, (Action<BeControl, BeControl[]>) null, radioValues, PropertyId<T>.op_Implicit(property.Id));
    if (selectedIndex.Value >= 0)
      return (BeControl) radioGroup;
    selectedIndex.Value = CollectionUtil.IndexOf<(BeRadioButton, BeControl)>((IReadOnlyList<(BeRadioButton, BeControl)>) radioValues, ((IEnumerable<(BeRadioButton, BeControl)>) radioValues).FirstOrDefault<(BeRadioButton, BeControl)>((Func<(BeRadioButton, BeControl), bool>) (r => r.beRadioButton.Enabled.Value)));
    return (BeControl) radioGroup;
  }

  private static (BeRadioButton beRadioButton, BeControl)[] GetRadioValues<T>(
    IProperty<T> property,
    Lifetime lifetime,
    IList<T> values,
    Func<T, RadioButtonProperties, BeAbstractText> present,
    Func<T, BeControl> additionalOptionContent,
    Property<int> selectedIndex)
  {
    int index = 0;
    BeLocalCookie cookie = new BeLocalCookie();
    (BeRadioButton, BeControl)[] radioValues = CollectionUtil.AsArray<(BeRadioButton, BeControl)>(values.Select<T, (BeRadioButton, BeControl)>((Func<T, (BeRadioButton, BeControl)>) (l =>
    {
      RadioButtonProperties currentProperties = new RadioButtonProperties();
      Func<T, BeAbstractText> present1 = present == null ? (Func<T, BeAbstractText>) null : (Func<T, BeAbstractText>) (t => present(t, currentProperties));
      if (!(BeComboBoxExtensions.GetControlFromValue<T>(l, (Func<T, BeControl>) present1) is BeAbstractText controlFromValue2))
        return ((BeRadioButton) null, (BeControl) null);
      BeRadioButton beRadioButton = currentProperties.Checked.GetBeRadioButton(lifetime, controlFromValue2);
      currentProperties.Enabled.FlowInto<bool>(lifetime, beRadioButton.Enabled);
      IPropertyEx.WhenTrue(currentProperties.Checked, lifetime, (Action<Lifetime>) (lt => cookie.Execute((Action) (() => property.Value = l))));
      int currentPropertyIndex = index;
      IPropertySignalEx.Advise_HasNew<T>(property.Change, lifetime, (Action<PropertyChangedEventArgs<T>>) (v => cookie.Execute((Action) (() =>
      {
        T obj = v.New;
        ref T local = ref obj;
        if (((object) local != null ? (local.Equals((object) l) ? 1 : 0) : ((object) l == null ? 1 : 0)) == 0)
          return;
        selectedIndex.Value = currentPropertyIndex;
        beRadioButton.Property.Value = true;
      }))));
      ++index;
      Func<T, BeControl> func = additionalOptionContent;
      BeControl beControl = (func != null ? func(l) : (BeControl) null) ?? (BeControl) BeControls.GetSpacer();
      ((ISource<bool>) beRadioButton.Enabled).Advise(lifetime, (Action<bool>) (b => beControl.Enabled.Value = b ? beRadioButton.Property.Value : b));
      beRadioButton.Property.FlowIntoRd<bool>(lifetime, beControl.Enabled);
      beRadioButton.Property.WithDefaultValueWhenFalse<bool>(lifetime, beRadioButton.Enabled, false);
      return (beRadioButton, beControl);
    })).Where<(BeRadioButton, BeControl)>((Func<(BeRadioButton, BeControl), bool>) (r => r.beRadioButton != null)));
    IPropertySignalEx.Advise_NoAcknowledgement<int>(selectedIndex.Change, lifetime, (Action<PropertyChangedEventArgs<int>>) (v => cookie.Execute((Action) (() =>
    {
      bool flag1 = v.New >= 0 && v.New < radioValues.Length;
      int num = flag1 ? 1 : 0;
      bool flag2;
      JetConditionalInterpolatedStringHandler interpolatedStringHandler = new JetConditionalInterpolatedStringHandler(40, 1, flag1, ref flag2);
      if (flag2)
      {
        ((JetConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("Radio button group doesn't have element ");
        ((JetConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<int>(v.New);
      }
      ref JetConditionalInterpolatedStringHandler local = ref interpolatedStringHandler;
      Assertion.Assert(num != 0, ref local);
      radioValues[v.New].Item1.Property.Value = true;
    }))));
    return radioValues;
  }

  [CoveredInTest]
  public static BeControl GetBePropertyToRadio(
    this IProperty<bool> property,
    Lifetime lifetime,
    JetBrains.UI.RichText.RichText description,
    string selected,
    string notSelected,
    bool enabled = true)
  {
    BeRadioButton beRadioButton = property.GetBeRadioButton(lifetime, selected);
    BeRadioButton notSelectedRadio = BeControls.GetRadioButton(notSelected, !property.Value, controlId: $"{property.Id}.Not");
    BeLocalCookie cookie = new BeLocalCookie();
    IPropertySignalEx.Advise_HasNew<bool>(property.Change, lifetime, (Action<PropertyChangedEventArgs<bool>>) (e => cookie.Execute((Action) (() =>
    {
      if (!e.New)
        return;
      notSelectedRadio.Property.Value = false;
    }))));
    ((ISource<bool>) notSelectedRadio.Property).Advise(lifetime, (Action<bool>) (e => cookie.Execute((Action) (() =>
    {
      if (!e)
        return;
      property.Value = false;
    }))));
    return BeControls.GetRadioGroup(lifetime, description, new BeRadioButton[2]
    {
      beRadioButton,
      notSelectedRadio
    });
  }

  public static BeRadioButton GetBeRadioButton(
    this IProperty<bool> property,
    Lifetime lifetime,
    string description,
    bool enabled = true,
    bool wrapText = false)
  {
    BeRadioButton radioButton = BeControls.GetRadioButton(description, property.Value, enabled, PropertyId<bool>.op_Implicit(property.Id), wrapText);
    property.Bind<bool>(lifetime, radioButton.Property);
    return radioButton;
  }

  public static BeRadioButton GetBeRadioButton(
    this IProperty<bool> property,
    Lifetime lifetime,
    BeAbstractText content,
    bool enabled = true,
    bool wrapText = false)
  {
    BeRadioButton radioButton = BeControls.GetRadioButton(content, property.Value, enabled, PropertyId<bool>.op_Implicit(property.Id));
    property.Bind<bool>(lifetime, radioButton.Property);
    return radioButton;
  }

  [CoveredInTest]
  public static BeCheckbox GetBeCheckBox(
    this IProperty<bool> property,
    Lifetime lifetime,
    string description,
    bool enabled = true,
    bool wrapText = false)
  {
    return property.GetBeCheckBox(lifetime, description, enabled, wrapText, false);
  }

  [CoveredInTest]
  public static BeCheckbox GetBeCheckBox(
    this IProperty<bool> property,
    Lifetime lifetime,
    string description,
    bool enabled,
    bool wrapText,
    bool boldText)
  {
    BeLabel labelWithShortCut = description.GetBeLabelWithShortCut(lifetime: lifetime, wrapText: wrapText, boldText: boldText);
    BeCheckbox beCheckBox = property.GetBeCheckBox(lifetime, (BeAbstractText) labelWithShortCut, enabled);
    beCheckBox.Tooltip.FlowIntoRd<string>(lifetime, labelWithShortCut.Tooltip);
    return beCheckBox;
  }

  public static BeCheckbox GetBeCheckBox(
    this IProperty<bool> property,
    Lifetime lifetime,
    BeAbstractText text,
    bool enabled = true)
  {
    BeCheckbox checkBox = BeControls.GetCheckBox(text, property.Value, enabled, PropertyId<bool>.op_Implicit(property.Id));
    property.Bind<bool>(lifetime, checkBox.Property);
    return checkBox;
  }

  public static BeCheckbox GetBeCheckBox(
    this IProperty<bool?> property,
    Lifetime lifetime,
    string description,
    bool enabled = true,
    bool wrapText = false)
  {
    BeCheckbox checkBox = BeControls.GetCheckBox(description, PropertyId<bool?>.op_Implicit(property.Id), lifetime, enabled, wrapText: wrapText);
    property.Bind<bool?>(lifetime, checkBox.Property);
    checkBox.IsThreeState.Value = true;
    return checkBox;
  }

  public static BeToggleButton GetBeIconToggleButton(
    [NotNull] this IProperty<bool> isChecked,
    Lifetime lifetime,
    [NotNull] IProperty<IconModel> icon,
    [CanBeNull] IProperty<string> tooltip = null)
  {
    if (isChecked == null)
      throw new ArgumentNullException(nameof (isChecked));
    if (icon == null)
      throw new ArgumentNullException(nameof (icon));
    BeLabel beLabel = string.Empty.GetBeLabel(icon.Value);
    icon.Bind<IconModel>(lifetime, beLabel.Icon);
    BeToggleButton toggleButton = BeControls.GetToggleButton((BeAbstractText) beLabel, lifetime, tooltip, PropertyId<bool>.op_Implicit(isChecked.Id), style: BeButtonStyle.ICON);
    isChecked.Bind<bool>(lifetime, toggleButton.IsChecked);
    return toggleButton;
  }

  public static BeToggleButton GetBeIconToggleButton(
    [NotNull] this IProperty<bool> isChecked,
    Lifetime lifetime,
    [NotNull] IProperty<IconModel> icon,
    string tooltip)
  {
    if (isChecked == null)
      throw new ArgumentNullException(nameof (isChecked));
    if (icon == null)
      throw new ArgumentNullException(nameof (icon));
    BeLabel beLabel = string.Empty.GetBeLabel(icon.Value);
    icon.Bind<IconModel>(lifetime, beLabel.Icon);
    BeToggleButton toggleButton = BeControls.GetToggleButton((BeAbstractText) beLabel, lifetime, tooltip, PropertyId<bool>.op_Implicit(isChecked.Id), style: BeButtonStyle.ICON);
    isChecked.Bind<bool>(lifetime, toggleButton.IsChecked);
    return toggleButton;
  }

  [CoveredInTest]
  public static BeToggleButton GetBeIconToggleButton(
    [NotNull] this IProperty<bool> isChecked,
    Lifetime lifetime,
    IconModel uncheckedIcon,
    IconModel checkedIcon = null,
    [CanBeNull] IProperty<string> tooltip = null)
  {
    if (isChecked == null)
      throw new ArgumentNullException(nameof (isChecked));
    Property<IconModel> icon = new Property<IconModel>("icon");
    IPropertyEx.FlowInto<bool, IconModel>(isChecked, lifetime, (IProperty<IconModel>) icon, (Func<bool, IconModel>) (@checked => !@checked ? uncheckedIcon : checkedIcon ?? uncheckedIcon));
    return isChecked.GetBeIconToggleButton(lifetime, (IProperty<IconModel>) icon, tooltip);
  }

  public static BeToggleButton GetBeToggleButton(
    [NotNull] this IProperty<bool> isChecked,
    BeAbstractText beControl,
    Lifetime lifetime,
    [CanBeNull] IProperty<string> tooltip = null,
    BeButtonStyle style = BeButtonStyle.DEFAULT)
  {
    if (isChecked == null)
      throw new ArgumentNullException(nameof (isChecked));
    BeToggleButton toggleButton = BeControls.GetToggleButton(beControl, lifetime, tooltip, style: style);
    isChecked.Bind<bool>(lifetime, toggleButton.IsChecked);
    return toggleButton;
  }

  [CoveredInTest]
  public static BeToggleButton GetBeToggleButton(
    [NotNull] this IProperty<bool> isChecked,
    IconModel icon,
    Lifetime lifetime,
    [CanBeNull] IProperty<string> tooltip = null)
  {
    if (isChecked == null)
      throw new ArgumentNullException(nameof (isChecked));
    return isChecked.GetBeToggleButton((BeAbstractText) string.Empty.GetBeLabel(icon), lifetime, tooltip, BeButtonStyle.ICON);
  }

  public static BeToggleButton GetBeIconToggleButton(
    [NotNull] this IProperty<bool> isChecked,
    IconModel icon,
    Lifetime lifetime,
    string tooltip)
  {
    if (isChecked == null)
      throw new ArgumentNullException(nameof (isChecked));
    Property<string> tooltip1 = new Property<string>("BeToggleButton.TooltipProperty", tooltip);
    return isChecked.GetBeToggleButton((BeAbstractText) string.Empty.GetBeLabel(icon), lifetime, (IProperty<string>) tooltip1, BeButtonStyle.ICON);
  }
}
