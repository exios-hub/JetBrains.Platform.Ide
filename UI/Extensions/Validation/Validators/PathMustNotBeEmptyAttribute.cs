// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.Validators.PathMustNotBeEmptyAttribute
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Util;
using System;
using System.ComponentModel.DataAnnotations;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation.Validators;

public class PathMustNotBeEmptyAttribute : RequiredAttribute
{
  public override bool IsValid(object value)
  {
    switch (value)
    {
      case string str:
        return !string.IsNullOrWhiteSpace(str);
      case RelativePath relativePath:
        return !relativePath.IsEmpty;
      case FileSystemPath fileSystemPath:
        return !((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath).IsEmpty;
      case VirtualFileSystemPath virtualFileSystemPath:
        return !((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).IsEmpty;
      default:
        throw new NotSupportedException($"Values of type '{value.GetType()}' are not supported");
    }
  }
}
