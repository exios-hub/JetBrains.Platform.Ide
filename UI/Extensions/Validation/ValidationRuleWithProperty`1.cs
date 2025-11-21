// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.ValidationRuleWithProperty`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.Collections.Viewable;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation;

/// <inheritdoc />
/// <summary>
/// Custom implementation of validation rule which takes function for validation and applies it when value in control has changed.
/// If locks are non null - rule is considered as guarded and will be executed under guard.
/// </summary>
/// <typeparam name="T">Type of incoming value</typeparam>
public class ValidationRuleWithProperty<T> : ValidationRule
{
  public ValidationRuleWithProperty(
    IViewableProperty<T> propertyToValidate,
    Func<T, (string text, IconModel icon, ValidationStates state)> validate,
    IShellLocks locks = null,
    bool checkFirstValue = true)
    : base((Func<(string, IconModel, ValidationStates)>) (() => validate(propertyToValidate.Value)), locks, checkFirstValue)
  {
  }

  public ValidationRuleWithProperty(IShellLocks locks = null)
    : base(locks)
  {
  }
}
