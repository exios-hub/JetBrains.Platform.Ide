// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeComboBoxExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.UI.RichText;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeComboBoxExtensions
{
  [CoveredInTest]
  public static BeComboBox GetBeComboBox<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    IEnumerable<T> values,
    [CanBeNull] PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation)
  {
    return property.GetBeComboBox<T>(lifetime, values, new PresentComboItem<T, BeControl>(FillItem));

    BeControl FillItem(Lifetime lt, T e, ComboItemProperties p)
    {
      PresentComboItem<T, JetBrains.UI.RichText.RichText> presentComboItem = presentation;
      return (presentComboItem != null ? (BeControl) presentComboItem(lt, e, p).GetBeRichText() : (BeControl) null) ?? BeComboBoxExtensions.GetControlFromValue<T>(e);
    }
  }

  public static BeComboBox GetBeComboBox<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    IEnumerable<T> values,
    [CanBeNull] PresentComboItem<T, string> presentation)
  {
    return property.GetBeComboBox<T>(lifetime, values, new PresentComboItem<T, BeControl>(FillItem));

    BeControl FillItem(Lifetime lt, T e, ComboItemProperties p)
    {
      PresentComboItem<T, string> presentComboItem = presentation;
      return (presentComboItem != null ? (BeControl) presentComboItem(lt, e, p).GetBeLabel() : (BeControl) null) ?? BeComboBoxExtensions.GetControlFromValue<T>(e);
    }
  }

  public static BeComboBox GetBeComboBox<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    IListEvents<T> values,
    [CanBeNull] PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation)
  {
    return property.GetBeComboBox<T>(lifetime, values, new PresentComboItem<T, BeControl>(FillItem));

    BeControl FillItem(Lifetime lt, T e, ComboItemProperties p)
    {
      PresentComboItem<T, JetBrains.UI.RichText.RichText> presentComboItem = presentation;
      return (presentComboItem != null ? (BeControl) presentComboItem(lt, e, p).GetBeRichText() : (BeControl) null) ?? BeComboBoxExtensions.GetControlFromValue<T>(e);
    }
  }

  public static BeComboBox GetBeComboBox<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    IListEvents<T> values,
    [CanBeNull] PresentComboItem<T, string> presentation)
  {
    return property.GetBeComboBox<T>(lifetime, values, new PresentComboItem<T, BeControl>(FillItem));

    BeControl FillItem(Lifetime lt, T e, ComboItemProperties p)
    {
      PresentComboItem<T, string> presentComboItem = presentation;
      return (presentComboItem != null ? (BeControl) presentComboItem(lt, e, p).GetBeLabel() : (BeControl) null) ?? BeComboBoxExtensions.GetControlFromValue<T>(e);
    }
  }

  [CoveredInTest]
  public static BeComboBox GetBeComboBox<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    IEnumerable<T> values,
    [CanBeNull] PresentComboItem<T, BeControl> presentation = null)
  {
    BeComboBox combobox = BeComboBoxExtensions.CreateCombobox(id: PropertyId<T>.op_Implicit(property.Id));
    ListEvents<T> listEvents = new ListEvents<T>(lifetime, "ComboBox.ListEvents");
    BeComboBoxExtensions.AddControls<T>(presentation, (IListEvents<T>) listEvents, combobox, lifetime);
    foreach (T obj in values)
      ((CollectionEvents<T>) listEvents).Add(obj);
    BeComboBoxExtensions.BindToProperty<T>(property, lifetime, combobox, (IListEvents<T>) listEvents);
    return combobox;
  }

  [CoveredInTest]
  public static BeComboBox GetBeComboBox<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    IListEvents<T> values,
    [CanBeNull] PresentComboItem<T, BeControl> presentation = null)
  {
    BeComboBox combobox = BeComboBoxExtensions.CreateCombobox(id: PropertyId<T>.op_Implicit(property.Id));
    BeComboBoxExtensions.AddControls<T>(presentation, values, combobox, lifetime);
    BeComboBoxExtensions.BindToProperty<T>(property, lifetime, combobox, values);
    return combobox;
  }

  private static void BindToProperty<T>(
    IProperty<T> property,
    Lifetime lifetime,
    BeComboBox comboBox,
    IListEvents<T> valueList)
  {
    T value = property.Value;
    comboBox.SelectedIndex.Value = ((ICollection<T>) valueList).Contains(value) ? ((IList<T>) valueList).IndexOf(value) : 0;
    bool localCookie = false;
    ((ISource<int>) comboBox.SelectedIndex).Advise(lifetime, (Action<int>) (v =>
    {
      bool flag = ((ICollectionEvents<T>) valueList).Count <= v || v < 0;
      if (flag && !property.IsNullValueAllowed || localCookie)
        return;
      localCookie = true;
      property.Value = flag ? value : valueList[v];
      localCookie = false;
    }));
    IPropertySignalEx.Advise_NoAcknowledgement<T>(property.Change, lifetime, (Action<PropertyChangedEventArgs<T>>) (v =>
    {
      if (localCookie)
        return;
      localCookie = true;
      comboBox.SelectedIndex.Value = ((ICollection<T>) valueList).Contains(v.New) ? ((IList<T>) valueList).IndexOf(v.New) : (comboBox.IsEditable.Value ? -1 : 0);
      localCookie = false;
    }));
  }

  [CoveredInTest]
  public static BeComboBox GetBeComboBox<TTarget, TValue>(
    this IProperty<TTarget> property,
    Lifetime lifetime,
    IEnumerable<TValue> values,
    Func<TValue, TTarget> convert,
    PresentComboItem<TValue, BeControl> presentation = null)
  {
    ListEvents<TValue> values1 = new ListEvents<TValue>(lifetime, "ComboBox.InnerListEvents");
    ((CollectionEvents<TValue>) values1).AddRange(values);
    return property.GetBeComboBox<TTarget, TValue>(lifetime, (IListEvents<TValue>) values1, convert, presentation);
  }

  [CoveredInTest]
  public static BeComboBox GetBeComboBox<TTarget, TValue>(
    this IProperty<TTarget> property,
    Lifetime lifetime,
    IListEvents<TValue> values,
    Func<TValue, TTarget> convert,
    PresentComboItem<TValue, BeControl> presentation = null)
  {
    Property<TValue> property1 = new Property<TValue>(lifetime, "CustomCombo.InnerProperty", GetTValue(property.Value));
    ((IProperty<TValue>) property1).Bind<TValue, TTarget>(lifetime, property, convert, new Func<TTarget, TValue>(GetTValue));
    return ((IProperty<TValue>) property1).GetBeComboBox<TValue>(lifetime, values, presentation);

    TValue GetTValue(TTarget propertyValue)
    {
      return ((IEnumerable<TValue>) values).FirstOrDefault<TValue>((Func<TValue, bool>) (v => convert(v).Equals((object) propertyValue)));
    }
  }

  private static BeComboBox CreateCombobox(
    bool isEditable = false,
    string id = "",
    UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.TextChanged)
  {
    BeComboBox control = new BeComboBox(new BeTextBoxSettings(updateSourceTrigger));
    control.Init(id);
    control.IsEditable.Value = isEditable;
    control.Text.Value = "";
    control.SelectedIndex.Value = 0;
    control.ValidationResult.Value = new ValidationResult()
    {
      Icon = {
        Value = (IconModel) null
      }
    };
    control.ValidationStyle.Value = ValidationStyle.Border;
    control.Settings.TextSettings.FontStyle.Value = BeFontStyle.DEFAULT;
    control.Settings.TextSettings.FontSize.Value = BeFontSize.DEFAULT;
    control.Settings.Readonly.Value = false;
    control.Settings.UseCamelHumps.Value = false;
    return control;
  }

  private static void AddControls<T>(
    [CanBeNull] PresentComboItem<T, BeControl> presentation,
    IListEvents<T> comboValues,
    BeComboBox comboBox,
    Lifetime lifetime)
  {
    List<LifetimeDefinition> itemLifetimes = new List<LifetimeDefinition>();
    ((IReadonlyListEvents<T>) comboValues).AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (e =>
    {
      int index = e.Index;
      IViewableList<BeControl> values = comboBox.Values;
      int num = comboBox.SelectedIndex.Value;
      if (((AddRemoveEventArgs<T>) e).IsAdding)
      {
        LifetimeDefinition lifetimeDefinition = Lifetime.Define(lifetime, (string) null, (Action<LifetimeDefinition>) null);
        itemLifetimes.Insert(index, lifetimeDefinition);
        BeControl beControl = BuildItem(lifetimeDefinition.Lifetime, ((EventArgs<T>) e).Value);
        if (beControl == null)
          return;
        ((IList<BeControl>) values).Insert(index, beControl);
        if (num <= 0 || ((ICollection<BeControl>) values).Count == 1)
        {
          if (comboBox.IsEditable.Value)
            return;
          comboBox.SelectedIndex.Value = -1;
          comboBox.SelectedIndex.Value = 0;
        }
        else
        {
          if (num < index)
            return;
          ++comboBox.SelectedIndex.Value;
        }
      }
      else
      {
        if (((ICollection<BeControl>) values).Count <= index)
          return;
        ((IList<BeControl>) values).RemoveAt(index);
        itemLifetimes[index].Terminate();
        itemLifetimes.RemoveAt(index);
        if (!((Lifetime) ref lifetime).IsAlive)
          return;
        int count = ((ICollection<BeControl>) values).Count;
        if (num < index || count < 0)
          return;
        if (num == index)
        {
          comboBox.SelectedIndex.Value = -1;
          comboBox.SelectedIndex.Value = index + (index == count - 1 ? -1 : 0);
        }
        else
          comboBox.SelectedIndex.Value += num == 0 ? 1 : -1;
      }
    }));

    static BeControl Default(T e) => BeComboBoxExtensions.GetControlFromValue<T>(e);

    BeControl BuildItem(Lifetime itemLifetime, T value)
    {
      ComboItemProperties nodeProperties = new ComboItemProperties();
      BeControl beControl;
      if (presentation != null)
      {
        beControl = presentation(itemLifetime, value, nodeProperties);
        if (beControl == null)
          return (BeControl) null;
      }
      else
        beControl = Default(value);
      Assertion.AssertNotNull((object) beControl, "Value shouldn't be null");
      nodeProperties.Enabled.Bind<bool>(itemLifetime, beControl.Enabled);
      return beControl;
    }
  }

  [CoveredInTest]
  public static BeComboBox GetEditableBeComboBox<T>(
    this IProperty<string> property,
    Lifetime lifetime,
    IList<T> values,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation = null,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY,
    UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.TextChanged)
  {
    ListEvents<JetBrains.UI.RichText.RichText> valueList = new ListEvents<JetBrains.UI.RichText.RichText>(lifetime, "ComboBox.ListEvents");
    foreach (T element in (IEnumerable<T>) values)
    {
      JetBrains.UI.RichText.RichText richText = (presentation != null ? presentation(lifetime, element, new ComboItemProperties()) : (JetBrains.UI.RichText.RichText) null) ?? JetBrains.UI.RichText.RichText.op_Implicit(element.ToString());
      if (!((CollectionEvents<JetBrains.UI.RichText.RichText>) valueList).Contains(richText))
        ((CollectionEvents<JetBrains.UI.RichText.RichText>) valueList).Add(richText);
    }
    return BeComboBoxExtensions.GetEditableComboBox<JetBrains.UI.RichText.RichText>(property, lifetime, (IListEvents<JetBrains.UI.RichText.RichText>) valueList, new PresentComboItem<JetBrains.UI.RichText.RichText, BeControl>(FillItem), (Func<string, JetBrains.UI.RichText.RichText>) (s => ((IEnumerable<JetBrains.UI.RichText.RichText>) valueList).FirstOrDefault<JetBrains.UI.RichText.RichText>((Func<JetBrains.UI.RichText.RichText, bool>) (rt => rt.Text == s))), propagateValueWhenInvalid, updateSourceTrigger);

    static BeControl FillItem(Lifetime lt, JetBrains.UI.RichText.RichText e, ComboItemProperties p)
    {
      return (e != null ? (BeControl) LocalizedRichTextExtension.NON_LOCALIZABLE(e).GetBeRichText() : (BeControl) null) ?? BeComboBoxExtensions.GetControlFromValue<JetBrains.UI.RichText.RichText>(e);
    }
  }

  [CoveredInTest]
  public static BeComboBox GetEditableBeComboBox<T>(
    this IProperty<string> property,
    Lifetime lifetime,
    IListEvents<T> values,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation = null,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY,
    UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.TextChanged)
  {
    ListEvents<JetBrains.UI.RichText.RichText> valueList = new ListEvents<JetBrains.UI.RichText.RichText>(lifetime, "ComboBox.ListEvents");
    ListBridge.BridgeInto<T, JetBrains.UI.RichText.RichText>(values, lifetime, (IListEvents<JetBrains.UI.RichText.RichText>) valueList, (Func<T, JetBrains.UI.RichText.RichText>) (v =>
    {
      PresentComboItem<T, JetBrains.UI.RichText.RichText> presentComboItem = presentation;
      return (presentComboItem != null ? presentComboItem(lifetime, v, new ComboItemProperties()) : (JetBrains.UI.RichText.RichText) null) ?? JetBrains.UI.RichText.RichText.op_Implicit(v.ToString());
    }), (Func<T, bool>) null, (ListBridge.MappingInfo) 0, (object) null);
    return BeComboBoxExtensions.GetEditableComboBox<JetBrains.UI.RichText.RichText>(property, lifetime, (IListEvents<JetBrains.UI.RichText.RichText>) valueList, new PresentComboItem<JetBrains.UI.RichText.RichText, BeControl>(FillItem), (Func<string, JetBrains.UI.RichText.RichText>) (s => ((IEnumerable<JetBrains.UI.RichText.RichText>) valueList).FirstOrDefault<JetBrains.UI.RichText.RichText>((Func<JetBrains.UI.RichText.RichText, bool>) (rt => rt.ToString() == s))), propagateValueWhenInvalid, updateSourceTrigger);

    static BeControl FillItem(Lifetime lt, JetBrains.UI.RichText.RichText e, ComboItemProperties p)
    {
      return (e != null ? (BeControl) LocalizedRichTextExtension.NON_LOCALIZABLE(e).GetBeRichText() : (BeControl) null) ?? BeComboBoxExtensions.GetControlFromValue<JetBrains.UI.RichText.RichText>(e);
    }
  }

  public static BeComboBox GetEditableBeComboBox<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    IListEvents<T> values,
    Func<string, T> convertBack,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation = null,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY)
  {
    Property<string> property1 = new Property<string>(lifetime, "CustomCombo.InnerProperty", presentation != null ? presentation(lifetime, property.Value, new ComboItemProperties())?.Text : (string) null);
    IPropertyEx.FlowChangesInto<string, T>((IProperty<string>) property1, lifetime, property, convertBack);
    return ((IProperty<string>) property1).GetEditableBeComboBox<T>(lifetime, values, presentation, propagateValueWhenInvalid);
  }

  [NotReadyForTest]
  public static BeComboBox GetEditableBeComboBoxWithChangingValues<T>(
    this IProperty<string> property,
    Lifetime lifetime,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation = null,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY)
  {
    ListEvents<T> values = new ListEvents<T>(lifetime, "EditableCombo.Sections");
    BeComboBox editableBeComboBox = property.GetEditableBeComboBox<T>(lifetime, (IListEvents<T>) values, presentation, propagateValueWhenInvalid);
    editableBeComboBox.Extend<ListEvents<T>>(values);
    return editableBeComboBox;
  }

  [CoveredInTest]
  public static BeComboBox GetEditableBeComboBoxWithHistory<T>(
    this IProperty<string> property,
    Lifetime lifetime,
    IListEvents<T> values,
    Func<string, T> convertBack,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation = null)
  {
    ListEvents<JetBrains.UI.RichText.RichText> valueList = new ListEvents<JetBrains.UI.RichText.RichText>(lifetime, "ComboBox.ListEvents");
    ListBridge.BridgeInto<T, JetBrains.UI.RichText.RichText>(values, lifetime, (IListEvents<JetBrains.UI.RichText.RichText>) valueList, (Func<T, JetBrains.UI.RichText.RichText>) (v =>
    {
      PresentComboItem<T, JetBrains.UI.RichText.RichText> presentComboItem = presentation;
      return (presentComboItem != null ? presentComboItem(lifetime, v, new ComboItemProperties()) : (JetBrains.UI.RichText.RichText) null) ?? JetBrains.UI.RichText.RichText.op_Implicit(v.ToString());
    }), (Func<T, bool>) null, (ListBridge.MappingInfo) 0, (object) null);
    BeLocalCookie localCookie = new BeLocalCookie();
    BeComboBox editableBeComboBox = property.GetEditableBeComboBox<T>(lifetime, values, presentation, updateSourceTrigger: UpdateSourceTrigger.LostFocus);
    ((IReadonlyProperty<string>) editableBeComboBox.Text).Change.Advise(lifetime, (Action<string>) (v => localCookie.Execute((Action) (() =>
    {
      if (((IEnumerable<JetBrains.UI.RichText.RichText>) valueList).FirstOrDefault<JetBrains.UI.RichText.RichText>((Func<JetBrains.UI.RichText.RichText, bool>) (e => e.ToString().Equals(v))) != null)
        return;
      ((ICollection<T>) values).Add(convertBack(v));
    }))));
    return editableBeComboBox;
  }

  public static BeComboBox GetEditableBeComboBox(
    this IProperty<string> property,
    Lifetime lifetime,
    IList<BeControl> values)
  {
    ListEvents<BeControl> valueList = new ListEvents<BeControl>(lifetime, "ComboBox.ListEvents");
    ((CollectionEvents<BeControl>) valueList).AddRange((IEnumerable<BeControl>) values);
    return BeComboBoxExtensions.GetEditableComboBox<BeControl>(property, lifetime, (IListEvents<BeControl>) valueList, (PresentComboItem<BeControl, BeControl>) ((lt, e, p) => e), (Func<string, BeControl>) (s => ((IEnumerable<BeControl>) valueList).FirstOrDefault<BeControl>((Func<BeControl, bool>) (v =>
    {
      string text = v.TryGetText();
      return text != null && text.Equals(s);
    }))));
  }

  public static BeComboBox GetEditableBeComboBox<T>(
    this IProperty<string> property,
    Lifetime lifetime,
    IList<T> values,
    PresentComboItem<T, BeControl> presentation,
    Func<string, T> getElementFromString,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY)
  {
    ListEvents<T> valueList = new ListEvents<T>(lifetime, "ComboBox.ListEvents");
    ((CollectionEvents<T>) valueList).AddRange((IEnumerable<T>) values);
    return BeComboBoxExtensions.GetEditableComboBox<T>(property, lifetime, (IListEvents<T>) valueList, presentation, getElementFromString, propagateValueWhenInvalid);
  }

  public static BeComboBox GetEditableComboBox<T>(
    IProperty<string> property,
    Lifetime lifetime,
    IListEvents<T> valueList,
    PresentComboItem<T, BeControl> fillItem,
    Func<string, T> getElementFromString,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY,
    UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.TextChanged)
  {
    BeComboBox combobox = BeComboBoxExtensions.CreateCombobox(true, PropertyId<string>.op_Implicit(property.Id), updateSourceTrigger);
    BeComboBoxExtensions.AddControls<T>(fillItem, valueList, combobox, lifetime);
    BeComboBoxExtensions.BindToPropertyForEdit<T>(property, lifetime, combobox, valueList, getElementFromString, propagateValueWhenInvalid);
    return combobox;
  }

  private static void BindToPropertyForEdit<T>(
    IProperty<string> property,
    Lifetime lifetime,
    BeComboBox comboBox,
    IListEvents<T> valueList,
    Func<string, T> getText,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY)
  {
    string str1 = property.Value;
    T obj1 = getText(str1);
    int num = ((ICollection<T>) valueList).Contains(obj1) ? ((IList<T>) valueList).IndexOf(obj1) : -1;
    comboBox.SelectedIndex.Value = num;
    comboBox.Text.Value = str1;
    BeLocalCookie localCookie = new BeLocalCookie();
    IProperty<string> realTextProperty = property;
    if (propagateValueWhenInvalid != BeInvalidValuePropagation.SAVE_ANY)
      realTextProperty = BeUtil.GetValidatedProperty<T>(property, lifetime, (BeControlWithValidation) comboBox, propagateValueWhenInvalid);
    realTextProperty.Bind<string>(lifetime, comboBox.Text);
    ((IReadonlyProperty<string>) comboBox.Text).Change.Advise(lifetime, (Action<string>) (args => localCookie.Execute((Action) (() =>
    {
      T obj2 = getText(args);
      comboBox.SelectedIndex.Value = ((ICollection<T>) valueList).Contains(obj2) ? ((IList<T>) valueList).IndexOf(obj2) : (comboBox.IsEditable.Value ? -1 : 0);
      if (comboBox.Settings.UpdateSourceTrigger != UpdateSourceTrigger.TextChanged || !comboBox.IsBound)
        return;
      comboBox.Revalidate.Fire(ValidationTrigger.ValueChanged);
    }))));
    ((IReadonlyProperty<int>) comboBox.SelectedIndex).Change.Advise(lifetime, (Action<int>) (index => localCookie.Execute((Action) (() =>
    {
      string str2 = realTextProperty.Value;
      comboBox.Text.Value = index < 0 || index >= ((ICollection<BeControl>) comboBox.Values).Count ? str2 : ((IList<BeControl>) comboBox.Values)[index].TryGetText() ?? str2;
      if (comboBox.Settings.UpdateSourceTrigger != UpdateSourceTrigger.TextChanged || !comboBox.IsBound)
        return;
      comboBox.Revalidate.Fire(ValidationTrigger.ValueChanged);
    }))));
  }

  public static void ReloadValues(
    this BeComboBox comboBox,
    List<string> values,
    string currentValue,
    OnResetValue selectedItemReset = OnResetValue.USE_LAST_VALUE,
    string defaultValue = "")
  {
    ListEvents<string> comboListEvents = Assertion.NotNull<ListEvents<string>>(comboBox.GetExtended<ListEvents<string>>(), "comboBox.GetExtended<ListEvents<string>>()");
    bool flag = comboBox.SelectedIndex.Value < 0;
    if (values.Count == ((CollectionEvents<string>) comboListEvents).Count && !values.Any<string>((Func<string, bool>) (n => !((CollectionEvents<string>) comboListEvents).Contains(n))))
      return;
    List<string> list = ((IEnumerable<string>) comboListEvents).Except<string>((IEnumerable<string>) values).ToList<string>();
    CollectionUtil.RemoveRange<string, string>((ICollection<string>) comboListEvents, (IEnumerable<string>) list);
    IEnumerable<string> strings = values.Except<string>((IEnumerable<string>) comboListEvents);
    ((CollectionEvents<string>) comboListEvents).AddRange(strings);
    comboBox.SelectedIndex.Value = ((CollectionEvents<string>) comboListEvents).Contains(currentValue) ? comboListEvents.IndexOf(currentValue) : -1;
    switch (selectedItemReset)
    {
      case OnResetValue.USE_LAST_VALUE:
        comboBox.Text.Value = currentValue;
        break;
      case OnResetValue.USE_FIRST_OR_DEFAULT:
        comboBox.Text.Value = CollectionUtil.FirstOrDefault<string>((IEnumerable<string>) comboListEvents, defaultValue);
        break;
      case OnResetValue.USE_USER_OR_FIRST_OR_DEFAULT:
        comboBox.Text.Value = flag ? currentValue : CollectionUtil.FirstOrDefault<string>((IEnumerable<string>) comboListEvents, defaultValue);
        break;
      case OnResetValue.USE_USER_OR_DEFAULT:
        comboBox.Text.Value = flag ? currentValue : defaultValue;
        break;
      case OnResetValue.USE_DEFAULT:
        comboBox.Text.Value = defaultValue;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (selectedItemReset), (object) selectedItemReset, (string) null);
    }
  }

  public static BeComboBox GetBeComboBoxFromEnum<TTarget, TValue>(
    this IProperty<TTarget> property,
    Lifetime lifetime,
    Func<TValue, TTarget> convert,
    PresentComboItem<TValue, JetBrains.UI.RichText.RichText> presentation = null)
  {
    Property<TValue> property1 = new Property<TValue>(lifetime, "CustomCombo.InnerProperty", default (TValue));
    IPropertyEx.FlowChangesInto<TValue, TTarget>((IProperty<TValue>) property1, lifetime, property, convert);
    return ((IProperty<TValue>) property1).GetBeComboBoxFromEnum<TValue>(lifetime, presentation);
  }

  [CoveredInTest]
  public static BeComboBox GetBeComboBoxFromEnum<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    PresentComboItem<T, JetBrains.UI.RichText.RichText> presentation,
    IEnumerable<T> except = null,
    bool reverse = false)
  {
    IEnumerable<T> second = (IEnumerable<T>) ((object) except ?? (object) EmptyList<T>.Instance);
    IEnumerable<T> source = BeUtil.GetEnumValues<T>(reverse).Except<T>(second);
    return property.GetBeComboBox<T>(lifetime, (IEnumerable<T>) source.ToList<T>(), presentation);
  }

  public static BeComboBox GetBeComboBoxFromEnum<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    PresentComboItem<T, string> presentation,
    IEnumerable<T> except = null,
    bool reverse = false)
  {
    IEnumerable<T> second = (IEnumerable<T>) ((object) except ?? (object) EmptyList<T>.Instance);
    IEnumerable<T> source = BeUtil.GetEnumValues<T>(reverse).Except<T>(second);
    return property.GetBeComboBox<T>(lifetime, (IEnumerable<T>) source.ToList<T>(), presentation);
  }

  public static BeComboBox GetBeComboBoxFromEnum<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    OnCreateComboItem<T> presentation,
    bool reverse = false)
  {
    IEnumerable<T> enumValues = BeUtil.GetEnumValues<T>(reverse);
    return property.GetBeComboBox<T>(lifetime, (IEnumerable<T>) enumValues.ToList<T>(), (PresentComboItem<T, BeControl>) ((lt, e, p) =>
    {
      presentation(lt, e, p);
      return BeComboBoxExtensions.GetControlFromValue<T>(e);
    }));
  }

  [CoveredInTest]
  public static BeComboBox GetBeComboBoxFromEnum<T>(
    this IProperty<T> property,
    Lifetime lifetime,
    PresentComboItem<T, BeControl> presentation = null,
    IEnumerable<T> except = null,
    bool reverse = false)
  {
    IEnumerable<T> second = (IEnumerable<T>) ((object) except ?? (object) EmptyList<T>.Instance);
    return property.GetBeComboBox<T>(lifetime, BeUtil.GetEnumValues<T>(reverse).Except<T>(second), presentation);
  }

  [NotNull]
  internal static BeControl GetControlFromValue<T>(T t, Func<T, BeControl> present = null)
  {
    BeLabel beLabel = JetBrains.IDE.Resources.Strings.Invalid_ComboBoxElement_Text.GetBeLabel();
    BeControl beControl;
    if (present != null)
    {
      beControl = present(t);
    }
    else
    {
      string description = string.Empty;
      if (t is Enum eValue)
        description = eValue.Description();
      if (StringUtil.IsNullOrEmpty(description))
        description = t.ToString();
      if (StringUtil.IsNullOrEmpty(description))
        return (BeControl) beLabel;
      beControl = (BeControl) description.GetBeLabel();
      beControl.ControlId.Value = t.ToString();
    }
    return beControl ?? (BeControl) beLabel;
  }
}
