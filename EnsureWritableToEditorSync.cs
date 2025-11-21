// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.EnsureWritableToEditorSync
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Changes;
using JetBrains.Application.ContentModel;
using JetBrains.Application.Settings;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.WindowManagement;
using JetBrains.DocumentModel;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Model2.Transaction;
using JetBrains.TextControl.Transport;
using JetBrains.Threading;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE;

[SolutionComponent]
public class EnsureWritableToEditorSync
{
  [NotNull]
  private readonly IEditorManager myEditorManager;
  [NotNull]
  private readonly IShellLocks myLocks;
  private readonly IFrameFocusHelper myFrameFocusHelper;

  [NotNull]
  protected DocumentSettings DocumentSettings { get; }

  [NotNull]
  protected ISolution Solution { get; }

  public EnsureWritableToEditorSync(
    Lifetime lifetime,
    [NotNull] IEnsureWritableHandler handler,
    [NotNull] DocumentSettings documentSettings,
    [NotNull] IEditorManager editorManager,
    [NotNull] IShellLocks locks,
    [NotNull] ISolution solution,
    IFrameFocusHelper frameFocusHelper)
  {
    EnsureWritableToEditorSync writableToEditorSync = this;
    this.DocumentSettings = documentSettings;
    this.myEditorManager = editorManager;
    this.myLocks = locks;
    this.myFrameFocusHelper = frameFocusHelper;
    this.Solution = solution;
    ((Lifetime) ref lifetime).Bracket((Action) (() => handler.BeforeMadeWritable += new BeforeMadeWritableEventHandler(writableToEditorSync.BeforeMadeWritable_Fired)), (Action) (() => handler.BeforeMadeWritable -= new BeforeMadeWritableEventHandler(writableToEditorSync.BeforeMadeWritable_Fired)));
  }

  private void BeforeMadeWritable_Fired(object sender, [NotNull] BeforeMadeWritableEventArgs args)
  {
    if (ContentModelFork.IsCurrentlyForked)
      return;
    IShellLocksEx.AssertReadAccessAllowed(this.myLocks);
    if (this.DocumentSettings.GetOpenDocumentAfterModification(this.Solution.GetSettingsStore((ISettingsStore) null)))
      this.OpenFiles(args.FilesToMakeWritable, (ICollection<IProjectFile>) new HashSet<IProjectFile>((IEnumerable<IProjectFile>) args.SkipOpen));
    this.SetIsInMemoryEditsAllowed(args);
  }

  private void OpenFiles(
    [NotNull] ICollection<IProjectFile> filesToMakeWritable,
    ICollection<IProjectFile> filesToSkip)
  {
    ContentModelFork.HardAssertNotForked("Can't open files in forks");
    List<IProjectFile> projectFiles = new List<IProjectFile>();
    foreach (IProjectFile projectFile in (IEnumerable<IProjectFile>) filesToMakeWritable)
    {
      IProjectFile file = projectFile;
      if (!filesToSkip.Contains(file))
      {
        IProject project = file.GetProject();
        if (project != null && file != project.ProjectFile && !this.ShouldSkip(file) && !this.myEditorManager.IsOpenedInTextControl(file) && !file.GetSharedProjectFiles().Where<IProjectFile>((Func<IProjectFile, bool>) (sharedFile => sharedFile != file)).Any<IProjectFile>((Func<IProjectFile, bool>) (sharedFile => this.myEditorManager.IsOpenedInTextControl(sharedFile))))
          projectFiles.Add(file);
      }
    }
    if (projectFiles.Count <= 0)
      return;
    this.OpenFiles((IList<IProjectFile>) projectFiles);
  }

  private void SetIsInMemoryEditsAllowed([NotNull] BeforeMadeWritableEventArgs args)
  {
    foreach (IProjectFile file in (IEnumerable<IProjectFile>) args.FilesToMakeWritable)
    {
      IProject project = file.GetProject();
      if (project == null || file == project.ProjectFile || this.ShouldSkip(file) || !this.myEditorManager.IsOpenedInTextControl(file))
        return;
    }
    args.IsInMemoryEditsAllowed = true;
  }

  protected virtual void OpenFiles([NotNull] IList<IProjectFile> projectFiles)
  {
    ContentModelFork.HardAssertNotForked("Can't open files in forks");
    this.myFrameFocusHelper.KeepCurrentFrame((Action) (() =>
    {
      foreach (IGrouping<VirtualFileSystemPath, IProjectFile> grouping in projectFiles.GroupBy<IProjectFile, VirtualFileSystemPath>((Func<IProjectFile, VirtualFileSystemPath>) (projectFile => projectFile.Location)))
      {
        VirtualFileSystemPath virtualFileSystemPath;
        IEnumerable<IProjectFile> projectFiles1;
        CollectionUtil.Deconstruct<VirtualFileSystemPath, IProjectFile>(grouping, ref virtualFileSystemPath, ref projectFiles1);
        IEnumerable<IProjectFile> source = projectFiles1;
        IProjectFile projectFile = (IProjectFile) ((IEnumerable<IProjectItem>) source).SelectBestProjectItem() ?? source.First<IProjectFile>();
        OpenFileOptions options;
        // ISSUE: explicit constructor call
        ((OpenFileOptions) ref options).\u002Ector((TabActivation) -1, (TargetFrameworkId) null, (TabOptions) 2, (FileView) 4, new (ImmutableArray<DocOffsetAndVirtualRange>, ModificationStamp)?(), false);
        TaskEx.NoAwait((Task) this.myEditorManager.OpenProjectFileAsync(projectFile, options));
      }
    }));
  }

  protected virtual bool ShouldSkip([NotNull] IProjectFile file) => false;
}
