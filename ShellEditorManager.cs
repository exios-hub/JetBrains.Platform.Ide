// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ShellEditorManager
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.Threading;
using JetBrains.Application.Threading.Tasks;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.TextControl;
using JetBrains.Util;
using JetBrains.Util.Logging;
using JetBrains.Util.Threading.Tasks;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

#nullable enable
namespace JetBrains.IDE;

[ShellComponent]
public class ShellEditorManager : IShellEditorManager
{
  private readonly Lifetime myLifetime;
  private readonly 
  #nullable disable
  IShellLocks myShellLocks;

  internal IProperty<IEditorManager> EditorManager { get; }

  public ShellEditorManager(Lifetime lifetime, IShellLocks shellLocks)
  {
    this.myLifetime = lifetime;
    this.myShellLocks = shellLocks;
    this.EditorManager = (IProperty<IEditorManager>) new Property<IEditorManager>(lifetime, this.GetType().Name + "::EditorManager");
  }

  public async Task OpenFileAsync(VirtualFileSystemPath filePath, OpenFileOptions openFileOptions)
  {
    if (!IShellLocksEx.IsOnMainThreadGuarded(this.myShellLocks))
      await SchedulerAwaiterEx.YieldTo(((IThreading) this.myShellLocks).Tasks, OuterLifetime.op_Implicit(this.myLifetime), (Scheduling) 2, new TaskPriority?(), "Src\\ShellEditorManager.cs", nameof (OpenFileAsync));
    IEditorManager editorManager = this.EditorManager.Value;
    if (editorManager != null)
    {
      ITextControl itextControl = await editorManager.OpenFileAsync(filePath, openFileOptions);
    }
    else
      await this.OpenFileAsyncInternal(filePath);
  }

  protected virtual Task OpenFileAsyncInternal(VirtualFileSystemPath filePath)
  {
    Logger.Catch<Process>((Func<Process>) (() => Process.Start(new ProcessStartInfo(((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) filePath).FullPath)
    {
      Verb = "Edit"
    })));
    return Task.CompletedTask;
  }
}
