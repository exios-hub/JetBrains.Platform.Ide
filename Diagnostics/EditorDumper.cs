// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Diagnostics.EditorDumper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.ProjectModel;
using JetBrains.TextControl;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.IO;
using System.Text;

#nullable enable
namespace JetBrains.IDE.Diagnostics;

[SolutionComponent]
public class EditorDumper
{
  private readonly 
  #nullable disable
  ISolution mySolution;

  public EditorDumper(ISolution solution) => this.mySolution = solution;

  public async void Dump(
    [NotNull] Action<StreamWriter> writer,
    [NotNull] string prefix = "",
    [NotNull] string extensionWithDot = ".txt",
    [CanBeNull] Encoding encoding = null,
    [CanBeNull] VirtualFileSystemPath folder = null)
  {
    FileSystemPath fileSystemPath = FileSystemPathEx.IsNullOrEmpty((IPath) folder) ? ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) Logger.LogFolderPath).Combine("EditorDumps", (FileSystemPathInternStrategy) 0) : VirtualFileSystemPathExtensions.ToNativeFileSystemPath(folder);
    string str1 = extensionWithDot;
    string str2 = prefix;
    string str3 = str1;
    string str4 = str2;
    VirtualFileSystemPath virtualFileSystemPath = FileSystemPathExtensions.ToVirtualFileSystemPath(FileSystemDefinition.CreateTemporaryFile(fileSystemPath, str3, str4, (Action<FileStream>) null));
    FileSystemPathOpenEx.WriteTextStreamDenyWrite<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath, encoding ?? Encoding.UTF8, writer);
    IEditorManager component = this.mySolution.TryGetComponent<IEditorManager>();
    if (component == null)
      return;
    ITextControl itextControl = await component.OpenFileAsync(virtualFileSystemPath, OpenFileOptions.DefaultActivate);
  }
}
