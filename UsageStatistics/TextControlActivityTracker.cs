// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.TextControlActivityTracker
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.DataFlow;
using JetBrains.DocumentManagers;
using JetBrains.DocumentModel;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.TextControl;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[SolutionComponent]
public class TextControlActivityTracker
{
  private readonly ITextControlManager myTextControlManager;

  public TextControlActivityTracker(
    Lifetime lifetime,
    ITextControlManager textControlManager,
    DocumentManager documentManager,
    IShellLocks locks,
    FileTypesUsagesCollector usagesCollector,
    ISolution solution)
  {
    this.myTextControlManager = textControlManager;
    ((IReadonlyCollectionEvents<ITextControl>) this.myTextControlManager.TextControls).AddRemove.Advise(lifetime, (Action<AddRemoveEventArgs<ITextControl>>) (args =>
    {
      IDocument doc = ((EventArgs<ITextControl>) args).Value.Document;
      IShellLocksEx.ExecuteOrQueueReadLockEx(locks, OuterLifetime.op_Implicit(lifetime), "Doc to project file", (Action) (() =>
      {
        IProjectFile projectFile = documentManager.TryGetProjectFile(doc);
        if (projectFile == null || projectFile.Kind != ProjectItemKind.PHYSICAL_FILE || FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>.op_Equality((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) VirtualFileSystemPathExtensions.ToNativeFileSystemPath(((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) projectFile.Location).Directory), (FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) CompanySpecificFolderLocations.TempFolder))
          return;
        string ext = ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) projectFile.Location).ExtensionNoDot.ToLowerInvariant();
        if (args.IsAdding)
        {
          usagesCollector.LogOpened(solution, ext);
          Lifetime lifetime2 = ((EventArgs<ITextControl>) args).Value.Lifetime;
          ((Lifetime) ref lifetime2).TryBracket((Action) (() => doc.DocumentChanged += new DocumentChangedEventHandler(Handler)), (Action) (() => doc.DocumentChanged -= new DocumentChangedEventHandler(Handler)), false);
        }
        if (!args.IsRemoving)
          return;
        usagesCollector.LogClosed(solution, ext);

        void Handler(object sender, EventArgs<DocumentChange> changeArgs)
        {
          usagesCollector.LogEdited(solution, ext);
        }
      }), "Src\\UsageStatistics\\TextControlActivityTracker.cs", ".ctor");
    }));
  }
}
