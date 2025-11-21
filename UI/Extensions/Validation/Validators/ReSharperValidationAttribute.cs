// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.Validators.ReSharperValidationAttribute
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Util.DataStructures.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation.Validators;

public abstract class ReSharperValidationAttribute : ValidationAttribute
{
  protected override ValidationResult IsValid(object value, ValidationContext ctx)
  {
    if (this.IsValidCore(value, ctx))
      return ValidationResult.Success;
    IReadOnlyList<string> memberNames = ctx.MemberName == null ? (IReadOnlyList<string>) null : FixedList.Of<string>(ctx.MemberName);
    return new ValidationResult(this.FormatErrorMessage(ctx.DisplayName), (IEnumerable<string>) memberNames);
  }

  protected virtual bool IsValidCore(object value, ValidationContext ctx) => this.IsValid(value);
}
