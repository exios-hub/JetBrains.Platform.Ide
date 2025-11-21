// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.StackTrace.StackTracePathResolveHelper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.ProjectModel;
using JetBrains.Util;
using JetBrains.Util.StackTraceParser;
using System;
using System.Collections.Generic;
using System.Globalization;

#nullable disable
namespace JetBrains.IDE.StackTrace;

public static class StackTracePathResolveHelper
{
  [CanBeNull]
  public static IProjectFile Resolve(this PathNode node, StackTracePathResolverCache resolverCache)
  {
    return StackTracePathResolveHelper.Resolve(node.Path, resolverCache);
  }

  public static IProjectFile Resolve([NotNull] string path, StackTracePathResolverCache resolverCache)
  {
    if (path.IndexOfAny(FileSystemDefinition.InvalidPathChars) != -1)
      return (IProjectFile) null;
    FileSystemPath fileSystemPath = FileSystemPath.TryParse(path, (FileSystemPathInternStrategy) 0);
    if (((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath).IsEmpty)
      return (IProjectFile) null;
    IList<IProjectFile> projectFiles = resolverCache.GetProjectFiles(((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath).Name);
    IProjectFile projectFile1 = (IProjectFile) null;
    int num1 = -1;
    foreach (IProjectFile projectFile2 in (IEnumerable<IProjectFile>) projectFiles)
    {
      string fullPath = ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) projectFile2.Location).FullPath;
      int num2 = Math.Min(path.Length, fullPath.Length);
      int num3 = 0;
      while (num3 < num2 && (int) char.ToLower(path[path.Length - num3 - 1], CultureInfo.InvariantCulture) == (int) char.ToLower(fullPath[fullPath.Length - num3 - 1], CultureInfo.InvariantCulture))
        ++num3;
      if (num1 < num3)
      {
        num1 = num3;
        projectFile1 = projectFile2;
      }
    }
    return projectFile1;
  }
}
