// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.CommonShortcutHelper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Rider.Model.UIAutomation;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class CommonShortcutHelper
{
  [CanBeNull]
  public static BeCommonBehavior Behavior(this Enum eValue)
  {
    if (eValue == null)
      return BeCommonBehavior.NONE;
    object[] customAttributes = eValue.GetType().GetField(eValue.ToString()).GetCustomAttributes(typeof (CommonBehaviorAttribute), false);
    return ((IEnumerable<object>) customAttributes).Any<object>() && ((IEnumerable<object>) customAttributes).FirstOrDefault<object>() is CommonBehaviorAttribute behaviorAttribute ? behaviorAttribute.Behavior : BeCommonBehavior.NONE;
  }
}
