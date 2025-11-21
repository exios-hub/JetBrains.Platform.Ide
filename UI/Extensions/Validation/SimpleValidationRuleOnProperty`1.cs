// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.SimpleValidationRuleOnProperty`1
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

public abstract class SimpleValidationRuleOnProperty<T> : ValidationRuleWithProperty<T>
{
  protected string Message;
  protected Func<T, bool> ValidateAction;

  protected SimpleValidationRuleOnProperty(
    IViewableProperty<T> propertyToValidate,
    IShellLocks locks = null,
    ValidationStates states = ValidationStates.validationError)
    : base(locks)
  {
    SimpleValidationRuleOnProperty<T> validationRuleOnProperty = this;
    this.InitValidate((Func<(string, IconModel, ValidationStates)>) (() => !validationRuleOnProperty.ValidateAction(propertyToValidate.Value) ? (validationRuleOnProperty.Message, (IconModel) null, states) : ((string) null, (IconModel) null, ValidationStates.validationPassed)), locks);
  }
}
