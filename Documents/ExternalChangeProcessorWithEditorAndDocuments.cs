// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Documents.ExternalChangeProcessorWithEditorAndDocuments
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.changes;
using JetBrains.Application.FileSystemTracker;
using JetBrains.Application.StdApplicationUI.StatusBars;
using JetBrains.Application.Threading;
using JetBrains.DocumentManagers;
using JetBrains.DocumentManagers.impl;
using JetBrains.DocumentModel;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Assemblies.Impl;
using JetBrains.ProjectModel.Impl;
using JetBrains.ProjectModel.Model2.Assemblies.Interfaces;
using JetBrains.ProjectModel.Tasks;
using JetBrains.ProjectModel.Transaction;
using JetBrains.Util;
using JetBrains.Util.DataStructures.Collections;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Documents;

[SolutionComponent]
public class ExternalChangeProcessorWithEditorAndDocuments : ExternalChangeProcessor
{
  private readonly DocumentManager myDocumentManager;
  private readonly DocumentOperationsImpl myDocumentOperationsImpl;
  private readonly IEditorManager myEditorManager;

  public ExternalChangeProcessorWithEditorAndDocuments(
    Lifetime lifetime,
    ISolution solution,
    IShellLocks shellLocks,
    IProjectModelBatchChangeManager projectModelBatchChangeManager,
    IModuleReferencesResolveStore moduleReferencesResolveStore,
    ModuleReferenceResolveSync moduleReferenceResolveSync,
    ChangeManager changeManager,
    IFileSystemTracker fileSystemTracker,
    ILogger logger,
    ISolutionLoadTasksScheduler solutionLoadTasksScheduler,
    DocumentManager documentManager,
    DocumentOperationsImpl documentOperationsImpl,
    IEditorManager editorManager,
    [CanBeNull] IStatusBar statusBar = null)
    : base(lifetime, solution, shellLocks, projectModelBatchChangeManager, moduleReferencesResolveStore, moduleReferenceResolveSync, changeManager, fileSystemTracker, logger, solutionLoadTasksScheduler, statusBar)
  {
    this.myDocumentManager = documentManager;
    this.myDocumentOperationsImpl = documentOperationsImpl;
    this.myEditorManager = editorManager;
  }

  protected override HashSet<IProjectFile> CalculateFilesNotToFireChangeIfNothingSeriousHappened(
    IReadOnlyCollection<IProjectModelElement> affectedFilesKeys)
  {
    using (PooledHashSet<VirtualFileSystemPath> instance = PooledHashSet<VirtualFileSystemPath>.GetInstance())
    {
      foreach (IProjectModelElement affectedFilesKey in (IEnumerable<IProjectModelElement>) affectedFilesKeys)
      {
        Interruption.Current.CheckAndThrow();
        if (affectedFilesKey is IProjectFile projectFile && !((HashSet<VirtualFileSystemPath>) instance).Contains(projectFile.Location))
        {
          IDocument document = this.myDocumentManager.TryGetDocument(projectFile);
          if (document != null && this.myEditorManager.IsOpenedInTextControl(projectFile))
          {
            string documentTextFromFile = this.myDocumentOperationsImpl.GetDocumentTextFromFile(projectFile.Location, out Encoding _);
            if (documentTextFromFile != null && document.GetText() == documentTextFromFile)
              ((HashSet<VirtualFileSystemPath>) instance).Add(projectFile.Location);
          }
        }
      }
      HashSet<IProjectFile> nothingSeriousHappened = new HashSet<IProjectFile>();
      foreach (IProjectModelElement affectedFilesKey in (IEnumerable<IProjectModelElement>) affectedFilesKeys)
      {
        if (affectedFilesKey is IProjectFile projectFile && ((HashSet<VirtualFileSystemPath>) instance).Contains(projectFile.Location))
          nothingSeriousHappened.Add(projectFile);
      }
      return nothingSeriousHappened;
    }
  }
}
