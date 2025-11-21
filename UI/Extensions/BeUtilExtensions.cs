// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeUtilExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.Lifetimes;
using JetBrains.Platform.RdFramework.Util;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeUtilExtensions
{
  public static void FlowChangesIntoRd<TValue>(
    [NotNull] this IViewableProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TValue> target)
  {
    ((IReadonlyProperty<TValue>) source).Change.Advise(lifetime, (Action<TValue>) (args => target.Value = source.Value));
  }

  public static void FlowChangesIntoRd<TValue>(
    [NotNull] this IProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TValue> target)
  {
    IPropertySignalEx.Advise_NoAcknowledgement<TValue>(source.Change, lifetime, (Action<PropertyChangedEventArgs<TValue>>) (args => target.Value = source.Value));
  }

  public static void FlowIntoRd<TValue>(
    [NotNull] this IViewableProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TValue> target)
  {
    target.Value = source.Value;
    ((IReadonlyProperty<TValue>) source).Change.Advise(lifetime, (Action<TValue>) (args => target.Value = source.Value));
  }

  public static void FlowIntoRd(
    [NotNull] this IViewableProperty<bool?> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<bool> target)
  {
    source.FlowIntoRd<bool?, bool>(lifetime, (Func<bool?, bool>) (v => v.GetValueOrDefault()), target);
  }

  public static void FlowIntoRd<TValue, TResult>(
    [NotNull] this IViewableProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    Func<TValue, TResult> convert,
    [NotNull] IViewableProperty<TResult> target)
  {
    target.Value = convert(source.Value);
    ((IReadonlyProperty<TValue>) source).Change.Advise(lifetime, (Action<TValue>) (args => target.Value = convert(source.Value)));
  }

  public static void FlowIntoRd<TValue>(
    [NotNull] this IProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TValue> target)
  {
    target.Value = (object) source.Value != null ? source.Value : default (TValue);
    source.FlowInto<TValue>(lifetime, target);
  }

  public static void FlowIntoRd<TValue, TResult>(
    [NotNull] this IProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TResult> target,
    Func<TValue, TResult> convert)
  {
    target.Value = convert(source.Value);
    source.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<TValue>>) (args => target.Value = convert(source.Value)));
  }

  public static IProperty<TTarget> SelectWithInit<TSource, TTarget>(
    this IViewableProperty<TSource> source,
    Lifetime lifetime,
    string comment,
    Func<TSource, TTarget> convert)
  {
    if (source == null)
      throw new ArgumentNullException(nameof (source));
    if (convert == null)
      throw new ArgumentNullException(nameof (convert));
    Property<TTarget> target = new Property<TTarget>(lifetime, $"Select({comment})", convert(source.Value));
    ((IReadonlyProperty<TSource>) source).FlowInto<TSource, TTarget>(lifetime, (IProperty<TTarget>) target, convert);
    return (IProperty<TTarget>) target;
  }

  public static IProperty<TResult> SelectTwoWay<TValue, TResult>(
    [NotNull] this IProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    Func<TValue, TResult> convert,
    Func<TResult, TValue> convertBack)
  {
    IProperty<TResult> iproperty = IPropertyEx.Select<TValue, TResult>(source, lifetime, $"{source.Id}.SelectTwoWay", convert);
    IPropertyEx.FlowInto<TResult, TValue>(iproperty, lifetime, source, convertBack);
    return iproperty;
  }

  public static void Bind<TValue>(
    [NotNull] this IProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IProperty<TValue> target)
  {
    PropertyBinding.CreateBidirectional<TValue, TValue>(lifetime, source, target);
  }

  public static void Bind<TValue, TTarget>(
    [NotNull] this IProperty<TValue> source,
    [NotNull] Lifetime lifetime,
    [NotNull] IProperty<TTarget> target,
    Func<TValue, TTarget> convert,
    Func<TTarget, TValue> convertBack)
  {
    PropertyBinding.CreateBidirectional<TValue, TTarget>(lifetime, source, target, convert, convertBack);
  }

  [NotNull]
  public static IProperty<bool> CreateOr(
    [NotNull] this IProperty<bool> source,
    [NotNull] Lifetime lifetime,
    bool value,
    [CanBeNull] string name = null)
  {
    return IPropertyEx.Select<bool, bool>(source, lifetime, name + ".Or", (Func<bool, bool>) (b => b | value));
  }

  [NotNull]
  public static IProperty<bool> WithCondition<T>(
    [NotNull] this IProperty<T> source,
    [NotNull] Lifetime lifetime,
    Func<T, bool> value,
    [CanBeNull] string name = null)
  {
    return IPropertyEx.Select<T, bool>(source, lifetime, name + ".Condition", value);
  }

  [NotNull]
  public static IProperty<bool> CreateAnd(
    [NotNull] this IProperty<bool> source,
    [NotNull] Lifetime lifetime,
    bool value,
    [CanBeNull] string name = null)
  {
    return IPropertyEx.Select<bool, bool>(source, lifetime, name + ".And", (Func<bool, bool>) (b => b & value));
  }

  [NotNull]
  public static IProperty<bool> Or(
    [NotNull] this IProperty<bool> property,
    [NotNull] Lifetime lifetime,
    IProperty<bool> otherProperty)
  {
    return PropertyBinding.CreateOr(lifetime, property, otherProperty);
  }

  [NotNull]
  public static IProperty<bool> And(
    [NotNull] this IProperty<bool> property,
    [NotNull] Lifetime lifetime,
    IProperty<bool> otherProperty)
  {
    return PropertyBinding.CreateAnd(lifetime, property, otherProperty, (string) null);
  }

  public static IReadonlyProperty<T> Compose<T1, T>(
    this IEnumerable<IReadonlyProperty<T1>> all,
    Lifetime lifetime,
    Func<IEnumerable<T1>, T> composer)
  {
    ViewableProperty<T> res = new ViewableProperty<T>();
    IList<IReadonlyProperty<T1>> readonlyProperties = CollectionUtil.AsIList<IReadonlyProperty<T1>>(all);
    foreach (ISource<T1> isource in (IEnumerable<IReadonlyProperty<T1>>) readonlyProperties)
      isource.Advise(lifetime, (Action<T1>) (v => res.Value = composer(readonlyProperties.Select<IReadonlyProperty<T1>, T1>((Func<IReadonlyProperty<T1>, T1>) (a => a.Maybe.ValueOrDefault)))));
    return (IReadonlyProperty<T>) res;
  }

  public static IProperty<T> Compose<T1, T>(
    this IEnumerable<IProperty<T1>> all,
    Lifetime lifetime,
    Func<IEnumerable<T1>, T> composer)
  {
    Property<T> res = new Property<T>(lifetime, "ComposedProperty");
    IList<IProperty<T1>> properties = CollectionUtil.AsIList<IProperty<T1>>(all);
    foreach (IProperty<T1> iproperty in (IEnumerable<IProperty<T1>>) properties)
      IPropertySignalEx.Advise_HasNew<T1>(iproperty.Change, lifetime, (Action<PropertyChangedEventArgs<T1>>) (v => res.Value = composer(properties.Select<IProperty<T1>, T1>((Func<IProperty<T1>, T1>) (a => a.Value)))));
    return (IProperty<T>) res;
  }

  public static void BindValidation(
    this IViewableProperty<ValidationResult>[] all,
    Lifetime lifetime,
    IProperty<bool> continueEnabled,
    [CanBeNull] IViewableProperty<bool> rdContinueEnabled)
  {
    if (rdContinueEnabled == null && continueEnabled == null)
      return;
    ReactiveEx.View<bool>(((IEnumerable<IReadonlyProperty<ValidationResult>>) all).Compose<ValidationResult, bool>(lifetime, (Func<IEnumerable<ValidationResult>, bool>) (t => CollectionUtil.WhereNotNull<ValidationResult>(t).Any<ValidationResult>((Func<ValidationResult, bool>) (i => i.State == ValidationStates.validationError)))), lifetime, (Action<Lifetime, bool>) ((lt, val) =>
    {
      if (continueEnabled != null)
        continueEnabled.Value = !val;
      if (rdContinueEnabled == null)
        return;
      rdContinueEnabled.Value = !val;
    }));
  }

  public static void Bind<TValue>(
    [NotNull] this IProperty<TValue> point1,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TValue?> point2)
    where TValue : struct
  {
    IPropertySignalEx.Advise_NoAcknowledgement<TValue>(point1.Change, lifetime, (Action<PropertyChangedEventArgs<TValue>>) (args =>
    {
      if (!((Lifetime) ref lifetime).IsAlive || !args.HasNew || point2.Value.GetValueOrDefault().Equals((object) args.New))
        return;
      point2.Value = new TValue?(args.New);
    }));
    ((IReadonlyProperty<TValue?>) point2).Change.Advise(lifetime, (Action<TValue?>) (val =>
    {
      if (!((Lifetime) ref lifetime).IsAlive)
        return;
      TValue valueOrDefault = val.GetValueOrDefault();
      if (object.Equals((object) point1.Value, (object) valueOrDefault))
        return;
      point1.Value = valueOrDefault;
    }));
    point2.Value = new TValue?(point1.Value);
  }

  public static void BindRd<TValue>(
    [NotNull] this IViewableProperty<TValue> point1,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TValue> point2)
  {
    ((IReadonlyProperty<TValue>) point1).Change.Advise(lifetime, (Action<TValue>) (args =>
    {
      if (!((Lifetime) ref lifetime).IsAlive || point2.Value.Equals((object) args))
        return;
      point2.Value = args;
    }));
    ((IReadonlyProperty<TValue>) point2).Change.Advise(lifetime, (Action<TValue>) (val =>
    {
      if (!((Lifetime) ref lifetime).IsAlive)
        return;
      TValue objB = val;
      if (object.Equals((object) point1.Value, (object) objB))
        return;
      point1.Value = objB;
    }));
    point2.Value = point1.Value;
  }

  /// <summary>
  ///   Sets default value to property when enabled is false
  /// </summary>
  public static BeCheckbox WithDefaultValueWhenDisabled(
    [NotNull] this BeCheckbox beCheckbox,
    [NotNull] Lifetime lifetime,
    bool defaultValue = false)
  {
    beCheckbox.Property.WithDefaultValueWhenFalse<bool?>(lifetime, beCheckbox.Enabled, new bool?(defaultValue));
    return beCheckbox;
  }

  /// <summary>
  ///   Sets default value to property when enabled is false
  /// </summary>
  public static BeTextBox WithDefaultValueWhenDisabled(
    [NotNull] this BeTextBox textBox,
    [NotNull] Lifetime lifetime,
    string defaultValue = "")
  {
    textBox.Text.WithDefaultValueWhenFalse<string>(lifetime, textBox.Enabled, defaultValue);
    return textBox;
  }

  public static void WithDefaultValueWhenFalse<T>(
    [NotNull] this IViewableProperty<T> property,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<bool> enabled,
    T defaultValue)
  {
    T local = property.Value;
    if (!((IReadonlyProperty<bool>) enabled).Maybe.ValueOrDefault)
      property.Value = defaultValue;
    ((IReadonlyProperty<bool>) enabled).Change.Advise(lifetime, (Action<bool>) (v =>
    {
      if (!v)
      {
        local = property.Value;
        property.Value = defaultValue;
      }
      else
        property.Value = local;
    }));
  }

  public static void WithDefaultValueWhenFalse<T>(
    [NotNull] this IProperty<T> property,
    [NotNull] Lifetime lifetime,
    [NotNull] IProperty<bool> enabled,
    T defaultValue)
  {
    T local = property.Value;
    IPropertySignalEx.Advise_HasNew<bool>(enabled.Change, lifetime, (Action<PropertyChangedEventArgs<bool>>) (v =>
    {
      if (!v.New)
      {
        local = property.Value;
        property.Value = defaultValue;
      }
      else
        property.Value = local;
    }));
  }

  public static void Bind<TValue>(
    [NotNull] this IProperty<TValue> point1,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TValue> point2)
  {
    point1.Bind<TValue, TValue>(lifetime, point2, JetFunc<TValue>.Identity, JetFunc<TValue>.Identity);
  }

  public static void Bind<TValue, TTarget>(
    [NotNull] this IProperty<TValue> point1,
    [NotNull] Lifetime lifetime,
    [NotNull] IViewableProperty<TTarget> point2,
    [NotNull] Func<TValue, TTarget> convert,
    [NotNull] Func<TTarget, TValue> convertBack)
  {
    bool localCookie = false;
    point2.Value = convert(point1.Value);
    IPropertySignalEx.Advise_NoAcknowledgement<TValue>(point1.Change, lifetime, (Action<PropertyChangedEventArgs<TValue>>) (args =>
    {
      if (!((Lifetime) ref lifetime).IsAlive | localCookie)
        return;
      localCookie = true;
      if (args.HasNew)
      {
        TTarget target = convert(args.New);
        if (!point2.Value.Equals((object) target))
          point2.Value = target;
      }
      localCookie = false;
    }));
    ((IReadonlyProperty<TTarget>) point2).Change.Advise(lifetime, (Action<TTarget>) (val =>
    {
      if (!((Lifetime) ref lifetime).IsAlive | localCookie)
        return;
      localCookie = true;
      TValue objB = convertBack(val);
      if (!object.Equals((object) point1.Value, (object) objB))
        point1.Value = objB;
      localCookie = false;
    }));
  }

  /// <summary>
  /// Wraps element with grid along with label in desired position
  /// </summary>
  /// <param name="control" />
  /// <param name="description">Text in label. Can contain '_' before shortcut</param>
  /// <param name="lifetime" />
  /// <param name="orientation">Label is added on the left if horizontal, and top if vertical</param>
  /// <param name="size">Specifies if element inside grid should fill available space or not</param>
  /// <param name="customTargetId">If target for shortcut is not  <paramref name="control" /> this parameter should be set</param>
  /// <returns>Grid</returns>
  public static BeControl WithDescription(
    this BeControl control,
    string description,
    Lifetime lifetime,
    GridOrientation orientation = GridOrientation.Horizontal,
    BeSizingType size = BeSizingType.Fill,
    string customTargetId = null)
  {
    if (StringUtil.IsNullOrEmpty(description))
      return control;
    BeLabel descriptionLabel = control.GetDescriptionLabel(description, lifetime, customTargetId);
    BeGrid emptyGrid = BeControls.GetEmptyGrid(orientation);
    BeControl control1 = (control is BeGrid beGrid && beGrid.Orientation == GridOrientation.Vertical || control is BeSpanGrid ? 1 : (control is BeTreeGrid ? 1 : 0)) != 0 ? (BeControl) descriptionLabel.InAutoGrid() : (BeControl) descriptionLabel;
    emptyGrid.AddElement(control1).AddElement(control, size);
    foreach (BeControl descendant in emptyGrid.Descendants())
    {
      if (!((object) descendant).Equals((object) emptyGrid))
        emptyGrid.Enabled.FlowChangesIntoRd<bool>(lifetime, descendant.Enabled);
    }
    return (BeControl) emptyGrid;
  }

  public static BeLabel GetDescriptionLabel(
    this BeControl control,
    string description,
    Lifetime lifetime,
    string customTargetId = null)
  {
    BeLabel labelWithShortCut = description.GetBeLabelWithShortCut(lifetime: lifetime);
    if (ReactiveEx.HasValue<string>((IReadonlyProperty<string>) control.ControlId))
      labelWithShortCut.Target.Value = customTargetId ?? control.ControlId.Value;
    return labelWithShortCut;
  }

  /// <summary>
  ///   Only one property can be set tor true from given list at a time
  /// </summary>
  public static void SetSingleSelection(
    this IEnumerable<BeRadioButton> radioButtons,
    Lifetime lifetime)
  {
    radioButtons.Select<BeRadioButton, IViewableProperty<bool>>((Func<BeRadioButton, IViewableProperty<bool>>) (p => p.Property)).SetSingleSelection(lifetime);
  }

  public static void SetSingleSelection(
    this IEnumerable<IViewableProperty<bool>> properties,
    Lifetime lifetime,
    bool trustInitialValues = false)
  {
    IList<IViewableProperty<bool>> rdProperties = CollectionUtil.AsIList<IViewableProperty<bool>>(properties);
    int selectedIndex = 0;
    if (Lifetime.op_Inequality(lifetime, new Lifetime()))
    {
      for (int index = 0; index < rdProperties.Count; ++index)
      {
        IViewableProperty<bool> element = rdProperties[index];
        int index1 = index;
        ReactiveEx.View<bool>((IReadonlyProperty<bool>) element, lifetime, (Action<Lifetime, bool>) ((_, e) =>
        {
          if (!e || selectedIndex == index1)
            return;
          foreach (IViewableProperty<bool> iviewableProperty in CollectionUtil.Except<IViewableProperty<bool>>((IEnumerable<IViewableProperty<bool>>) rdProperties, element))
            iviewableProperty.Value = false;
          selectedIndex = index1;
        }));
      }
    }
    if (!CollectionUtil.Any<IViewableProperty<bool>>((ICollection<IViewableProperty<bool>>) rdProperties) || rdProperties.Any<IViewableProperty<bool>>((Func<IViewableProperty<bool>, bool>) (e => e.Value)))
      return;
    rdProperties.First<IViewableProperty<bool>>().Value = true;
  }

  public static void BindOneWay<T, TBase>(
    this IReadonlyListEvents<T> source,
    Lifetime lifetime,
    IList<TBase> destination)
    where T : TBase
  {
    source.AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (args =>
    {
      if (((AddRemoveEventArgs<T>) args).IsAdding)
      {
        if (((ICollection<TBase>) destination).Contains((TBase) ((EventArgs<T>) args).Value))
        {
          ILogger ilogger1 = Logger.Interface;
          ILogger ilogger2 = ilogger1;
          bool flag;
          JetLogErrorInterpolatedStringHandler interpolatedStringHandler = new JetLogErrorInterpolatedStringHandler(60, 4, (ILog) ilogger1, ref flag);
          if (flag)
          {
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("Element '");
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<T>(((EventArgs<T>) args).Value);
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("' of type '");
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted(((EventArgs<T>) args).Value.GetType().FullName);
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("' is already added to list '");
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<IList<TBase>>(destination);
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("' of type '");
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted(destination.GetType().FullName);
            ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("'");
          }
          ref JetLogErrorInterpolatedStringHandler local = ref interpolatedStringHandler;
          ILoggerEx.Error(ilogger2, ref local);
        }
        destination.Insert(args.Index, (TBase) ((EventArgs<T>) args).Value);
      }
      if (!((AddRemoveEventArgs<T>) args).IsRemoving)
        return;
      destination.RemoveAt(args.Index);
    }));
  }

  public static RichTextModel Highlight(this RichTextModel source, string searchText)
  {
    int start = source.ToRichText().Text.ToLower().IndexOf(searchText.ToLower(), StringComparison.Ordinal);
    return start >= 0 ? source.Highlight(start, start + searchText.Length) : source;
  }

  public static RichTextModel Highlight(this RichTextModel source, int start, int end)
  {
    int num1 = 0;
    List<RichStringModel> list1 = source.Parts.ToList<RichStringModel>();
    List<RichStringModel> list2 = list1.ToList<RichStringModel>();
    for (int index1 = 0; index1 < list2.Count; ++index1)
    {
      RichStringModel richStringModel1 = list2[index1];
      if (num1 < end)
      {
        int length = richStringModel1.Text.Length;
        int num2 = num1 > start ? 0 : start - num1;
        num1 += length;
        int startIndex = num1 > end ? length - (num1 - end) : length;
        list1.Remove(richStringModel1);
        int num3 = 0;
        if (num2 != 0)
        {
          list1.Insert(index1, new RichStringModel(richStringModel1.Text.Substring(0, num2), richStringModel1.ForegroundColor, richStringModel1.BackgroundColor, richStringModel1.EffectColor, richStringModel1.EffectStyle, richStringModel1.FontStyle));
          num3 = 1;
        }
        List<RichStringModel> richStringModelList = list1;
        int num4 = index1;
        int num5 = num3;
        int num6 = num5 + 1;
        int index2 = num4 + num5;
        RichStringModel richStringModel2 = new RichStringModel(richStringModel1.Text.Substring(num2, startIndex - num2), richStringModel1.ForegroundColor, richStringModel1.BackgroundColor, richStringModel1.EffectColor, EffectStyle.SearchMatch_IDEA, richStringModel1.FontStyle);
        richStringModelList.Insert(index2, richStringModel2);
        if (startIndex != length)
          list1.Insert(index1 + num6, new RichStringModel(richStringModel1.Text.Substring(startIndex, length - startIndex), richStringModel1.ForegroundColor, richStringModel1.BackgroundColor, richStringModel1.EffectColor, richStringModel1.EffectStyle, richStringModel1.FontStyle));
      }
    }
    return new RichTextModel(list1);
  }
}
