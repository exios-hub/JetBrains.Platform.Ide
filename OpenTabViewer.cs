// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.OpenTabViewer
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Parts;
using JetBrains.ProjectModel;
using JetBrains.Util;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE;

[SolutionComponent]
[DerivedComponentsInstantiationRequirement]
public class OpenTabViewer
{
  public virtual IEnumerable<FileSystemPath> GetFilePathsForOpenTabs()
  {
    return (IEnumerable<FileSystemPath>) EmptyList<FileSystemPath>.Instance;
  }
}
