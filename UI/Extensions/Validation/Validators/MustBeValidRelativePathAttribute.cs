// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.Validators.MustBeValidRelativePathAttribute
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.Resources;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation.Validators;

public class MustBeValidRelativePathAttribute : ReSharperValidationAttribute
{
  public MustBeValidRelativePathAttribute()
  {
    this.ErrorMessageResourceType = typeof (Strings);
    this.ErrorMessageResourceName = "Validation_Validators_MustBeValidRelativePath_Text";
  }

  public override bool IsValid(object value)
  {
    if (!(value is string str))
      return false;
    try
    {
      RelativePath.Parse(str);
      return true;
    }
    catch (Exception ex)
    {
      return false;
    }
  }
}
