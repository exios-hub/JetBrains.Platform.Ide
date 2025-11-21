// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.ValidationRules`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using System;

#nullable enable
namespace JetBrains.IDE.UI.Extensions.Validation;

/// <summary>
/// Class for storing validation rules inside ext for custom control
/// </summary>
/// <typeparam name="TControlType" />
internal class ValidationRules<TControlType> where TControlType : 
#nullable disable
BeControlWithValidation
{
  private readonly JetBrains.Rider.Model.UIAutomation.ValidationResult myPassedResult = new JetBrains.Rider.Model.UIAutomation.ValidationResult()
  {
    Icon = {
      Value = (IconModel) null
    }
  };

  public ListEvents<ValidationRule> Rules { get; }

  public IProperty<JetBrains.Rider.Model.UIAutomation.ValidationResult> ValidationResult { get; }

  public IProperty<int> ValidatedRulesNumber { get; } = (IProperty<int>) new Property<int>("ValidationRule.Validated", 0);

  public ValidationRules(Lifetime lifetime, TControlType controlWithValidation)
  {
    ValidationRules<TControlType> validationRules = this;
    this.Rules = new ListEvents<ValidationRule>(lifetime, "ValidationRules.Rules");
    this.ValidationResult = (IProperty<JetBrains.Rider.Model.UIAutomation.ValidationResult>) new Property<JetBrains.Rider.Model.UIAutomation.ValidationResult>("ValidationRule.Result", this.myPassedResult);
    ICollectionSignalEx.Advise_Add<ValidationRule>(this.Rules.AddRemove, lifetime, (Action<AddRemoveIndexEventArgs<ValidationRule>>) (args => validationRules.GetValidationResult(lifetime, ((EventArgs<ValidationRule>) args).Value, controlWithValidation)));
    ((ISource<ValidationTrigger>) controlWithValidation.Revalidate).Advise(lifetime, (Action<ValidationTrigger>) (v =>
    {
      if (!controlWithValidation.Enabled.Value)
        return;
      validationRules.Validate();
    }));
    ((ISource<bool>) controlWithValidation.Enabled).Advise(lifetime, (Action<bool>) (v =>
    {
      if (v && controlWithValidation.IsBound)
      {
        controlWithValidation.Revalidate.Fire(ValidationTrigger.ValueChanged);
      }
      else
      {
        validationRules.Clear();
        controlWithValidation.ValidationResult.Value = validationRules.ValidationResult.Value;
      }
    }));
    ((Lifetime) ref lifetime).OnTermination((Action) (() => ((CollectionEvents<ValidationRule>) validationRules.Rules).Clear()));
  }

  private void GetValidationResult(
    Lifetime lifetime,
    ValidationRule validationRule,
    TControlType controlWithValidation)
  {
    IPropertyEx.WhenTrue(validationRule.Validated, lifetime, (Action<Lifetime>) (v =>
    {
      JetBrains.Rider.Model.UIAutomation.ValidationResult validationResult1 = validationRule.ValidationResult.Value;
      JetBrains.Rider.Model.UIAutomation.ValidationResult validationResult2 = this.ValidationResult.Value;
      switch (validationResult1.State)
      {
        case ValidationStates.validationPassed:
          this.ValidationResult.Value = this.ValidationResult.Value != null ? validationResult2 : validationResult1;
          ++this.ValidatedRulesNumber.Value;
          if (!this.ValidatedRulesNumber.Value.Equals(((CollectionEvents<ValidationRule>) this.Rules).Count) || !controlWithValidation.Enabled.Value)
            break;
          controlWithValidation.ValidationResult.Value = this.ValidationResult.Value;
          break;
        case ValidationStates.validationWarning:
          if (validationResult2.State == ValidationStates.validationPassed)
          {
            validationResult2 = validationResult1;
            goto case ValidationStates.validationPassed;
          }
          goto case ValidationStates.validationPassed;
        case ValidationStates.validationError:
          validationResult2 = validationResult1;
          goto case ValidationStates.validationPassed;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }));
  }

  private void Validate()
  {
    this.Clear();
    foreach (ValidationRule rule in (CollectionEvents<ValidationRule>) this.Rules)
      rule.Validate();
  }

  private void Clear()
  {
    this.ValidatedRulesNumber.Value = 0;
    this.ValidationResult.Value = this.myPassedResult;
  }
}
