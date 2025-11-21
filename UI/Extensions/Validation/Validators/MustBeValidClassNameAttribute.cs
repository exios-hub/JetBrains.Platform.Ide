// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.Validators.MustBeValidClassNameAttribute
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.IDE.Resources;
using System.ComponentModel.DataAnnotations;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation.Validators;

public class MustBeValidClassNameAttribute : RegularExpressionAttribute
{
  public MustBeValidClassNameAttribute()
    : this("^(?:((?!\\d)\\w+(?:\\.(?!\\d)\\w+)*)\\.)?((?!\\d)\\w+)$")
  {
  }

  public MustBeValidClassNameAttribute([NotNull] string pattern)
    : base(pattern)
  {
    this.ErrorMessageResourceType = typeof (Strings);
    this.ErrorMessageResourceName = "Validation_Validators_MustBeValidClassName_Text";
  }
}
