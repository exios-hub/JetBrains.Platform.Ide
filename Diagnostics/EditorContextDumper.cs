// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Diagnostics.EditorContextDumper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.ProjectModel;
using JetBrains.Util;
using System;
using System.IO;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Diagnostics;

[SolutionComponent]
public class EditorContextDumper : NotepadContextDumper
{
  public virtual void Dump(
    IDataContext context,
    Action<StreamWriter> dump,
    string prefix = "",
    string extensionWithDot = ".txt",
    Encoding encoding = null,
    VirtualFileSystemPath folder = null)
  {
    EditorDumper component = ApplicationDataConstantsExtensions.TryGetComponent<EditorDumper>(context);
    if (component != null)
      component.Dump(dump, prefix, extensionWithDot, encoding, folder);
    else
      base.Dump(context, dump, prefix, extensionWithDot, encoding, folder);
  }
}
