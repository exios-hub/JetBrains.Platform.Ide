// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.IconAttribute
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.UI.Icons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public class IconAttribute : Attribute
{
  public IconId Icon { get; }

  public IconAttribute(Type iconType)
  {
    FieldInfo fieldInfo = ((IEnumerable<FieldInfo>) iconType.GetFields(BindingFlags.Static | BindingFlags.Public)).FirstOrDefault<FieldInfo>((Func<FieldInfo, bool>) (p => p.Name.Equals("Id")));
    if (fieldInfo == (FieldInfo) null)
      return;
    this.Icon = fieldInfo.GetValue((object) null) as IconId;
  }
}
