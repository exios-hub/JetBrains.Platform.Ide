// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeUtil
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rd.Base;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util.dataStructures;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.UI.Extensions;

public static class BeUtil
{
  public static 
  #nullable disable
  IProperty<T> GetPropertyWithHandler<T>(
    Lifetime lifetime,
    string propertyId,
    Action<T> handler,
    T defaultValue = null,
    bool acknowledge = false)
  {
    Property<T> propertyWithHandler = new Property<T>(lifetime, propertyId, defaultValue);
    propertyWithHandler.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<T>>) (args =>
    {
      if (!acknowledge && (!args.HasNew || !args.HasOld) || !args.HasNew)
        return;
      Action<T> action = handler;
      if (action == null)
        return;
      action(args.New);
    }));
    return (IProperty<T>) propertyWithHandler;
  }

  public static IEnumerable<T> GetEnumValues<T>(bool reverse = false)
  {
    IEnumerable<T> source = Enum.GetValues(typeof (T)).Cast<T>();
    if (reverse)
      source = source.Reverse<T>();
    return source;
  }

  public static void DisableDescendantsWhenDisabled(this BeControl control, Lifetime lifetime)
  {
    IEnumerable<BeControl> beControls = control.Descendants().Where<BeControl>((Func<BeControl, bool>) (descendant => descendant != control));
    ((IReadonlyProperty<bool>) control.Enabled).Change.Advise(lifetime, (Action<bool>) (b =>
    {
      foreach (BeControl beControl in beControls)
        beControl.Enabled.Value = b;
    }));
  }

  public static void Extend<T>(this BeControl control, T value) where T : class
  {
    BeUtil.GetBoxed<T>((RdBindableBase) control, value);
  }

  public static void Extend<T>(this BeTreeConfiguration control, T value) where T : class
  {
    BeUtil.GetBoxed<T>((RdBindableBase) control, value);
  }

  [CanBeNull]
  public static T GetExtended<T>(this BeControl control) => control.GetSafeExtended<T>(default (T));

  public static T GetSafeExtended<T>(this BeControl control, T defaultValue)
  {
    return BeUtil.GetBoxed<T>((RdBindableBase) control, defaultValue);
  }

  private static T GetBoxed<T>(RdBindableBase control, T defaultValue)
  {
    return control.GetOrCreateExtension<Boxed<T>>("BeUtil." + typeof (T).Name, (Func<Boxed<T>>) (() => new Boxed<T>(defaultValue))).Value;
  }

  public static T GetSafeExtended<T>(this BeTreeConfiguration control, T defaultValue)
  {
    return control.GetOrCreateExtension<Boxed<T>>("BeUtil." + typeof (T).Name, (Func<Boxed<T>>) (() => new Boxed<T>(defaultValue))).Value;
  }

  public static IProperty<T> WrapWithCondition<T>(
    Lifetime lifetime,
    IProperty<T> initialProperty,
    Func<T, bool> acceptValue)
  {
    IProperty<T> iproperty = IPropertyEx.Select<T, T>(initialProperty, lifetime, "", (Func<Lifetime, T, T>) ((lt, b) => b));
    iproperty.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<T>>) (v =>
    {
      if (!v.HasNew || !acceptValue(v.New))
        return;
      initialProperty.Value = v.New;
    }));
    return iproperty;
  }

  public static IProperty<T> BindWithCondition<T>(
    Lifetime lifetime,
    IProperty<T> sourceProperty,
    Func<T, bool> acceptTargetValue = null,
    Func<T, bool> acceptSourceValue = null,
    BeInvalidValuePropagation propagation = BeInvalidValuePropagation.LAST_VALID)
  {
    T initialValue = sourceProperty.Value;
    BeLocalCookie localCookie = new BeLocalCookie();
    IProperty<T> targetProperty = IPropertyEx.Select<T, T>(sourceProperty, lifetime, "", (Func<Lifetime, T, T>) ((lt, b) => b));
    IPropertyEx.ForEachValue<T>(targetProperty, lifetime, (Action<Lifetime, T>) ((lt, v) => localCookie.Execute((Action) (() =>
    {
      T obj = WhenInvalid(targetProperty, sourceProperty, initialValue);
      sourceProperty.Value = acceptTargetValue == null || acceptTargetValue(v) ? targetProperty.Value : obj;
    }))));
    IPropertyEx.ForEachValue<T>(sourceProperty, lifetime, (Action<Lifetime, T>) ((lt, v) => localCookie.Execute((Action) (() =>
    {
      T obj = WhenInvalid(sourceProperty, targetProperty, initialValue);
      targetProperty.Value = acceptSourceValue == null || acceptSourceValue(v) ? sourceProperty.Value : obj;
    }))));
    return targetProperty;

    T WhenInvalid(IProperty<T> source, IProperty<T> target, T defaultValue)
    {
      T obj1 = target.Value;
      T obj2 = source.Value;
      switch (propagation)
      {
        case BeInvalidValuePropagation.SAVE_ANY:
          obj1 = obj2;
          break;
        case BeInvalidValuePropagation.INITIAL:
          obj1 = defaultValue;
          break;
      }
      return obj1;
    }
  }

  public static void FlowIntoWithCondition<T>(
    Lifetime lifetime,
    IProperty<T> initialProperty,
    Func<T, bool> acceptValue,
    IProperty<T> targetProperty)
  {
    BeUtil.FlowIntoWithCondition<T, T>(lifetime, initialProperty, acceptValue, targetProperty, (Func<T, T>) (v => v));
  }

  public static void FlowIntoWithCondition<T, TResult>(
    Lifetime lifetime,
    IProperty<T> initialProperty,
    Func<T, bool> acceptValue,
    IProperty<TResult> targetProperty,
    Func<T, TResult> convert)
  {
    IPropertySignalEx.Advise_NoAcknowledgement<T>(initialProperty.Change, lifetime, (Action<PropertyChangedEventArgs<T>>) (v =>
    {
      if (!v.HasNew || !acceptValue(v.New))
        return;
      targetProperty.Value = convert(v.New);
    }));
  }

  public static void FlowIntoRdWithCondition<T, TResult>(
    Lifetime lifetime,
    IProperty<T> initialProperty,
    Func<T, bool> acceptValue,
    IViewableProperty<TResult> targetProperty,
    Func<T, TResult> convert)
  {
    IPropertySignalEx.Advise_NoAcknowledgement<T>(initialProperty.Change, lifetime, (Action<PropertyChangedEventArgs<T>>) (v =>
    {
      if (!v.HasNew || !acceptValue(v.New))
        return;
      targetProperty.Value = convert(v.New);
    }));
  }

  public static IProperty<string> GetValidatedProperty<T>(
    IProperty<string> property,
    Lifetime lifetime,
    BeControlWithValidation comboBox,
    BeInvalidValuePropagation propagateValueWhenInvalid)
  {
    Property<string> realTextProperty = new Property<string>(lifetime, "BeCombobox.PropertyWithValidation", property.Value);
    BeLocalCookie localCookie1 = new BeLocalCookie();
    IPropertyEx.ForEachValue<string>(property, lifetime, (Action<Lifetime, string>) ((lt, s) => localCookie1.Execute((Action) (() => realTextProperty.Value = s))));
    IPropertyEx.ForEachValue<string>((IProperty<string>) realTextProperty, lifetime, (Action<Lifetime, string>) ((lt, s) => localCookie1.Execute((Action) (() => property.Value = s))));
    string initialValue = property.Value;
    string lastValue = initialValue;
    ((ISource<ValidationResult>) comboBox.ValidationResult).Advise(lifetime, (Action<ValidationResult>) (v => localCookie1.Execute((Action) (() =>
    {
      switch (v.State)
      {
        case ValidationStates.validationPassed:
        case ValidationStates.validationWarning:
          lastValue = property.Value = realTextProperty.Value;
          break;
        case ValidationStates.validationError:
          switch (propagateValueWhenInvalid)
          {
            case BeInvalidValuePropagation.SAVE_ANY:
              property.Value = realTextProperty.Value;
              return;
            case BeInvalidValuePropagation.LAST_VALID:
              property.Value = lastValue;
              return;
            case BeInvalidValuePropagation.INITIAL:
              property.Value = initialValue;
              return;
            default:
              return;
          }
      }
    }))));
    return (IProperty<string>) realTextProperty;
  }

  [NotNull]
  public static IProperty<T> BindPropertyWithModel<TModel, T>(
    Lifetime lifetime,
    [NotNull] string name,
    [NotNull] TModel model,
    [NotNull] Func<TModel, T> get,
    [NotNull] Action<TModel, T> set)
  {
    Property<T> property = new Property<T>(lifetime, name, get(model));
    IPropertySignalEx.Advise_NoAcknowledgement<T>(property.Change, lifetime, (Action<PropertyChangedEventArgs<T>>) (v => set(model, v.New)));
    return (IProperty<T>) property;
  }
}
