// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.BeValidationExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using System;

#nullable enable
namespace JetBrains.IDE.UI.Extensions.Validation;

public static class BeValidationExtensions
{
  /// <summary>Adds validation rule to given control</summary>
  /// <param name="control">Control to apply rule to</param>
  /// <param name="lifetime" />
  /// <param name="validate">Function to validate value: Should return false when value is invalid</param>
  /// <param name="errorMessage">Error to display in tooltip when value is invalid</param>
  /// <param name="icon">Icon which will be displayed in ui in case value is invalid</param>
  /// <param name="locks">Can be null, in other case validation function will be executed under guard </param>
  /// <param name="validationState">State in case value is invalid.</param>
  /// <param name="checkFirstValue">True by default. Indicates whether the initial value should be checked</param>
  /// <returns>same textbox for fluid api</returns>
  [CoveredInTest]
  public static 
  #nullable disable
  TControlType WithValidationRule<TControlType>(
    this TControlType control,
    Lifetime lifetime,
    Func<bool> validate,
    string errorMessage,
    ValidationStates validationState = ValidationStates.validationError,
    IShellLocks locks = null,
    bool checkFirstValue = true)
    where TControlType : BeControlWithValidation
  {
    return control.WithValidationRule<TControlType>(lifetime, (Func<(string, IconModel, ValidationStates)>) (() => (!validate() ? errorMessage : (string) null, (IconModel) null, validationState)), locks, checkFirstValue);
  }

  /// <summary>Adds validation rule to given control</summary>
  /// <param name="control">Control to apply rule to</param>
  /// <param name="lifetime" />
  /// <param name="validateWithErrorText">Function to validate value. Returns null if value is valid, error text otherwise</param>
  /// <param name="locks">Can be null, in other case validation function will be executed under guard </param>
  /// <param name="validationState">State in case value is invalid.</param>
  /// <param name="checkFirstValue">True by default. Indicates whether the initial value should be checked</param>
  /// <returns>same control for fluid api</returns>
  public static TControlType WithValidationRule<TControlType>(
    this TControlType control,
    Lifetime lifetime,
    Func<string> validateWithErrorText,
    IShellLocks locks = null,
    ValidationStates validationState = ValidationStates.validationError,
    bool checkFirstValue = true)
    where TControlType : BeControlWithValidation
  {
    return control.WithValidationRule<TControlType>(lifetime, (Func<(string, IconModel, ValidationStates)>) (() => (validateWithErrorText(), (IconModel) null, validationState)), locks, checkFirstValue);
  }

  /// <summary>
  /// Adds validation rule to given control if is's possible
  /// </summary>
  /// <param name="control">Control to apply rule to</param>
  /// <param name="lifetime" />
  /// <param name="validate">Function to validate value. Returns null if value is valid, error text otherwise</param>
  /// <param name="locks">Can be null, in other case validation function will be executed under guard </param>
  /// <param name="checkFirstValue">True by default. Indicates whether the initial value should be checked</param>
  /// <returns>same control for fluid api</returns>
  public static TControlType WithValidationRule<TControlType>(
    this TControlType control,
    Lifetime lifetime,
    Func<(string text, ValidationStates state)> validate,
    IShellLocks locks = null,
    bool checkFirstValue = true)
    where TControlType : BeControlWithValidation
  {
    return control.WithValidationRule<TControlType>(lifetime, new ValidationRule((Func<(string, IconModel, ValidationStates)>) (() =>
    {
      (string, ValidationStates) valueTuple = validate();
      return (valueTuple.Item1, (IconModel) null, valueTuple.Item2);
    }), locks, checkFirstValue));
  }

  /// <summary>
  /// Adds validation rule to given control if is's possible
  /// </summary>
  /// <param name="control">Control to apply rule to</param>
  /// <param name="lifetime" />
  /// <param name="validate">Function to validate value. Returns null if value is valid, error text otherwise</param>
  /// <param name="locks">Can be null, in other case validation function will be executed under guard </param>
  /// <param name="checkFirstValue">True by default. Indicates whether the initial value should be checked</param>
  /// <returns>same control for fluid api</returns>
  public static TControlType WithValidationRule<TControlType>(
    this TControlType control,
    Lifetime lifetime,
    Func<(string text, IconModel icon, ValidationStates state)> validate,
    IShellLocks locks = null,
    bool checkFirstValue = true)
    where TControlType : BeControlWithValidation
  {
    return control.WithValidationRule<TControlType>(lifetime, new ValidationRule(validate, locks, checkFirstValue));
  }

  /// <summary>Adds validation rule to given control if possible</summary>
  /// <param name="control">Control to apply rule to</param>
  /// <param name="lifetime" />
  /// <param name="rule">Rule to add</param>
  /// <returns>same control for fluid api</returns>
  public static TControlType WithValidationRule<TControlType>(
    this TControlType control,
    Lifetime lifetime,
    ValidationRule rule)
    where TControlType : BeControlWithValidation
  {
    BeValidationExtensions.TryAddRule<TControlType>(control, lifetime, rule);
    return control;
  }

  /// <summary>
  /// Currently all types of controls with validation should be added to this method
  /// </summary>
  /// <typeparam name="TControlType">Type of control from which property will be extracted</typeparam>
  private static void TryAddRule<TControlType>(
    TControlType control,
    Lifetime lifetime,
    ValidationRule rule)
    where TControlType : BeControlWithValidation
  {
    ((CollectionEvents<ValidationRule>) control.GetOrCreateExtension<ValidationRules<BeControlWithValidation>>("BeValidation", (Func<ValidationRules<BeControlWithValidation>>) (() => new ValidationRules<BeControlWithValidation>(lifetime, (BeControlWithValidation) control))).Rules).Add(rule);
  }

  [CoveredInTest]
  public static TControlType WithValidationRule<TControlType, T>(
    this TControlType control,
    Lifetime lifetime,
    Func<T, bool> validate,
    string errorMessage,
    ValidationStates validationState = ValidationStates.validationError,
    IShellLocks locks = null,
    Func<TControlType, IViewableProperty<T>> getPropertyForRule = null,
    bool checkFirstValue = true)
    where TControlType : BeControlWithValidationOnProperty
  {
    return control.WithValidationRule<TControlType, T>(lifetime, (Func<T, (string, IconModel, ValidationStates)>) (value => (!validate(value) ? errorMessage : (string) null, (IconModel) null, validationState)), locks, getPropertyForRule, checkFirstValue);
  }

  public static TControlType WithValidationRule<TControlType, T>(
    this TControlType control,
    Lifetime lifetime,
    Func<T, string> validateWithErrorText,
    IShellLocks locks = null,
    ValidationStates validationState = ValidationStates.validationError,
    Func<TControlType, IViewableProperty<T>> getPropertyForRule = null,
    bool checkFirstValue = true)
    where TControlType : BeControlWithValidationOnProperty
  {
    return control.WithValidationRule<TControlType, T>(lifetime, (Func<T, (string, IconModel, ValidationStates)>) (s => (validateWithErrorText(s), (IconModel) null, validationState)), locks, getPropertyForRule, checkFirstValue);
  }

  public static TControlType WithValidationRule<TControlType, T>(
    this TControlType control,
    Lifetime lifetime,
    Func<T, (string text, IconModel icon, ValidationStates state)> validate,
    IShellLocks locks = null,
    Func<TControlType, IViewableProperty<T>> getPropertyForRule = null,
    bool checkFirstValue = true)
    where TControlType : BeControlWithValidationOnProperty
  {
    return control.WithValidationRule<TControlType, T>(lifetime, (Func<IViewableProperty<T>, ValidationRuleWithProperty<T>>) (propertyForRule => new ValidationRuleWithProperty<T>(propertyForRule, validate, locks, checkFirstValue)), getPropertyForRule);
  }

  public static TControlType WithValidationRule<TControlType, TValue>(
    this TControlType control,
    Lifetime lifetime,
    Func<IViewableProperty<TValue>, ValidationRuleWithProperty<TValue>> getRule,
    Func<TControlType, IViewableProperty<TValue>> getPropertyForRule)
    where TControlType : BeControlWithValidationOnProperty
  {
    IViewableProperty<TValue> propertyForRule = getPropertyForRule != null ? getPropertyForRule(control) : (IViewableProperty<TValue>) null;
    BeControlWithEditableText beControlWithEditableText = (object) control as BeControlWithEditableText;
    if (beControlWithEditableText != null)
      return beControlWithEditableText.WithValidationRule<BeControlWithEditableText>(lifetime, (Func<IViewableProperty<string>, ValidationRuleWithProperty<string>>) (property => getRule(propertyForRule ?? (IViewableProperty<TValue>) beControlWithEditableText.Text) as ValidationRuleWithProperty<string>)) as TControlType;
    ((ISource<TValue>) Assertion.NotNull<IViewableProperty<TValue>>(propertyForRule, "propertyForRule")).Advise(lifetime, (Action<TValue>) (type =>
    {
      if (!((TControlType) control).IsBound)
        return;
      ((TControlType) control).Revalidate.Fire(ValidationTrigger.ValueChanged);
    }));
    BeValidationExtensions.TryAddRule<TControlType>(control, lifetime, (ValidationRule) getRule(propertyForRule));
    return control;
  }

  public static TControlType WithValidationRule<TControlType>(
    this TControlType control,
    Lifetime lifetime,
    Func<IViewableProperty<string>, ValidationRuleWithProperty<string>> getRule)
    where TControlType : BeControlWithEditableText
  {
    return control.WithValidationRule<TControlType>(lifetime, (ValidationRule) getRule(control.Text));
  }
}
