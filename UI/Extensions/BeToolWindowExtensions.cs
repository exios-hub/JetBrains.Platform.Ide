// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeToolWindowExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeToolWindowExtensions
{
  [NotNull]
  public static BeToolWindow AddToolWindowTab(
    [NotNull] this BeToolWindow toolWindow,
    [NotNull] BeControl content,
    string name,
    string sessionId,
    Lifetime lifetime)
  {
    toolWindow.Content.AddTab(content, name, lifetime, sessionId);
    toolWindow.Content.SelectedIndex.Value = ((ICollection<BeTab>) toolWindow.Content.Tabs).Count - 1;
    return toolWindow;
  }
}
