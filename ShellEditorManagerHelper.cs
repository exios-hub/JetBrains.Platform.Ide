// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ShellEditorManagerHelper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;

#nullable disable
namespace JetBrains.IDE;

[SolutionComponent]
public class ShellEditorManagerHelper
{
  public ShellEditorManagerHelper(
    Lifetime lifetime,
    ShellEditorManager shellEditorManager,
    IEditorManager editorManager)
  {
    IPropertyEx.SetValue<IEditorManager>(shellEditorManager.EditorManager, lifetime, editorManager, (object) null);
  }
}
