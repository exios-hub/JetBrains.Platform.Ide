// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.NuGet.IdeNuGetCommonOperations
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Threading;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.NuGet.Logging;
using JetBrains.ProjectModel.NuGet.Shell;
using JetBrains.ProjectModel.NuGet.Util;
using JetBrains.TextControl;
using JetBrains.Util;
using System;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.NuGet;

[SolutionComponent]
public class IdeNuGetCommonOperations : NuGetCommonOperations
{
  private readonly Lifetime myLifetime;
  private readonly IShellLocks myLocks;
  private readonly NuGetHost myHost;
  private readonly ISolution mySolution;

  public IdeNuGetCommonOperations(
    Lifetime lifetime,
    IShellLocks locks,
    NuGetHost host,
    ISolution solution)
  {
    this.myLifetime = lifetime;
    this.myLocks = locks;
    this.mySolution = solution;
    this.myHost = host;
  }

  private void LogOpenFile([CanBeNull] string fullPath, [NotNull] string message)
  {
    this.myHost.Log.Fire(NuGetLogMessage.IdeProjectSystem($"OpenFile({fullPath ?? "<null>"}): {message}"));
  }

  public override Task OpenFile(string fullPath)
  {
    if (fullPath == null)
    {
      this.LogOpenFile((string) null, "path is null");
      return (Task) Task.FromResult<int>(0);
    }
    IEditorManager editorManager = this.mySolution.TryGetComponent<IEditorManager>();
    if (editorManager == null)
    {
      this.LogOpenFile(fullPath, "EditorManager is not available");
      return (Task) Task.FromResult<int>(0);
    }
    VirtualFileSystemPath fileSystemPath = VirtualFileSystemPathExtensions.ParseVirtualPathSafe(fullPath, InteractionContext.Local, (FileSystemPathInternStrategy) 0);
    if (!((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) fileSystemPath).ExistsFile)
    {
      this.LogOpenFile(fullPath, "File doesn't exist");
      return (Task) Task.FromResult<int>(0);
    }
    this.LogOpenFile(fullPath, "Opening the file in an editor");
    return (Task) ((Lifetime) ref this.myLifetime).Start<Task<ITextControl>>((TaskScheduler) ((IThreading) this.myLocks).Tasks.GuardedMainThreadScheduler, (Func<Task<ITextControl>>) (() => editorManager.OpenFileAsync(fileSystemPath, OpenFileOptions.DefaultActivate)), TaskCreationOptions.None);
  }
}
