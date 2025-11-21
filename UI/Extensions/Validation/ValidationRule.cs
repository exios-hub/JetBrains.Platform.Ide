// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.ValidationRule
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.DataFlow;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util.Threading.Tasks;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation;

/// <summary>Class for validation rule to be added inside control</summary>
public class ValidationRule
{
  private bool myFirstValueCheck = true;
  protected Action myValidate;
  protected readonly JetBrains.Rider.Model.UIAutomation.ValidationResult myPassedValidationResult;

  public IProperty<JetBrains.Rider.Model.UIAutomation.ValidationResult> ValidationResult { get; }

  public IProperty<bool> Validated { get; }

  public ValidationRule(
    Func<(string errorText, IconModel icon, ValidationStates state)> validate,
    IShellLocks locks = null,
    bool checkFirstValue = true)
    : this(locks)
  {
    this.myFirstValueCheck = checkFirstValue;
    this.InitValidate(validate, locks);
  }

  protected ValidationRule(IShellLocks locks)
  {
    this.myPassedValidationResult = new JetBrains.Rider.Model.UIAutomation.ValidationResult()
    {
      Icon = {
        Value = (IconModel) null
      }
    };
    this.ValidationResult = (IProperty<JetBrains.Rider.Model.UIAutomation.ValidationResult>) new Property<JetBrains.Rider.Model.UIAutomation.ValidationResult>("ValidationRule.Result", this.myPassedValidationResult);
    this.Validated = (IProperty<bool>) new Property<bool>("ValidationRule.Result", false);
    this.IsGuarded = locks != null;
  }

  public bool IsGuarded { get; protected set; }

  public void Validate()
  {
    this.Validated.Value = false;
    Action validate = this.myValidate;
    if (validate == null)
      return;
    validate();
  }

  protected void InitValidate(
    Func<(string text, IconModel icon, ValidationStates state)> validate,
    IShellLocks locks)
  {
    if (locks == null)
      this.myValidate = (Action) (() => this.GetResult(validate));
    else
      this.myValidate = (Action) (() =>
      {
        if (!((IThreading) locks).ReentrancyGuard.CanExecuteNow || ((IThreading) locks).ReentrancyGuard.IsExecuting)
        {
          IShellLocksEx.UndoUsingReadLock undoUsingReadLock = IShellLocksEx.UsingReadLock(locks, "Src\\UI\\Extensions\\Validation\\ValidationRule.cs", nameof (InitValidate));
          try
          {
            this.GetResult(validate);
          }
          finally
          {
            ((IShellLocksEx.UndoUsingReadLock) ref undoUsingReadLock).Dispose();
          }
        }
        else
          ((IThreading) locks).ReentrancyGuard.ExecuteOrQueue("TextDataModel.Validate", (Action) (() =>
          {
            IShellLocksEx.UndoUsingReadLock undoUsingReadLock = IShellLocksEx.UsingReadLock(locks, "Src\\UI\\Extensions\\Validation\\ValidationRule.cs", nameof (InitValidate));
            try
            {
              this.GetResult(validate);
            }
            finally
            {
              ((IShellLocksEx.UndoUsingReadLock) ref undoUsingReadLock).Dispose();
            }
          }), (TaskPriority) 0, "Src\\UI\\Extensions\\Validation\\ValidationRule.cs", nameof (InitValidate));
      });
  }

  protected void GetResult(
    Func<(string text, IconModel icon, ValidationStates state)> validate)
  {
    if (this.myFirstValueCheck)
    {
      (string resultMessage, IconModel iconModel, ValidationStates state) = validate();
      bool flag = string.IsNullOrEmpty(resultMessage);
      IProperty<JetBrains.Rider.Model.UIAutomation.ValidationResult> validationResult1 = this.ValidationResult;
      JetBrains.Rider.Model.UIAutomation.ValidationResult validationResult2;
      if (!flag)
        validationResult2 = new JetBrains.Rider.Model.UIAutomation.ValidationResult(state, resultMessage)
        {
          Icon = {
            Value = iconModel
          }
        };
      else
        validationResult2 = this.myPassedValidationResult;
      validationResult1.Value = validationResult2;
    }
    else
    {
      this.ValidationResult.Value = this.myPassedValidationResult;
      this.myFirstValueCheck = true;
    }
    this.Validated.Value = true;
  }
}
