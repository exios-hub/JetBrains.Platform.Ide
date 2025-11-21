// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.CurrentFileTypeExceptionReportDataProviderWithSolution
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Threading;
using JetBrains.DocumentManagers;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.TextControl;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE;

[SolutionComponent]
public class CurrentFileTypeExceptionReportDataProviderWithSolution : 
  CurrentFileTypeExceptionReportDataProvider.IHandler
{
  private readonly CurrentFileTypeExceptionReportDataProvider myCurrentFileTypeExceptionReportDataProvider;
  private readonly IShellLocks myShellLocks;
  private readonly DocumentManager myDocumentManager;

  public CurrentFileTypeExceptionReportDataProviderWithSolution(
    Lifetime lifetime,
    DocumentManager documentManager,
    CurrentFileTypeExceptionReportDataProvider currentFileTypeExceptionReportDataProvider,
    IShellLocks shellLocks)
  {
    this.myDocumentManager = documentManager;
    this.myShellLocks = shellLocks;
    this.myCurrentFileTypeExceptionReportDataProvider = currentFileTypeExceptionReportDataProvider;
    this.myCurrentFileTypeExceptionReportDataProvider.Handlers.Add(lifetime, (CurrentFileTypeExceptionReportDataProvider.IHandler) this);
  }

  public ICollection<string> Handle(IShellLocks shellLocks, ITextControl focusedTextControl)
  {
    try
    {
      IProjectFile projectFile = (IProjectFile) null;
      if (((IThreading) shellLocks).ReentrancyGuard.IsExecuting)
        projectFile = this.GetProjectFile(focusedTextControl);
      else
        ((IThreading) shellLocks).ReentrancyGuard.TryExecute("get_project_file", (Action) (() => this.GetProjectFile(focusedTextControl)), "Src\\CurrentFileTypeExceptionReportDataProvider.cs", nameof (Handle));
      if (projectFile == null)
        return (ICollection<string>) EmptyList<string>.InstanceList;
      string extensionNoDot = ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) projectFile.Location).ExtensionNoDot;
      return (ICollection<string>) new string[1]
      {
        StringUtil.IsEmpty(extensionNoDot) ? "<No Extension>" : extensionNoDot
      };
    }
    catch (Exception ex)
    {
      Logger.LogExceptionSilently(ex);
    }
    return (ICollection<string>) EmptyList<string>.InstanceList;
  }

  [CanBeNull]
  private IProjectFile GetProjectFile(ITextControl focusedTextControl)
  {
    IProjectFile projectFile = (IProjectFile) null;
    IShellLocksEx.ExecuteWithReadLock(this.myShellLocks, (Action) (() => projectFile = this.myDocumentManager.TryGetProjectFile(focusedTextControl.Document)), "Src\\CurrentFileTypeExceptionReportDataProvider.cs", nameof (GetProjectFile));
    return projectFile;
  }
}
