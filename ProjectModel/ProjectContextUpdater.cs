// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ProjectModel.ProjectContextUpdater
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.DataFlow;
using JetBrains.DocumentManagers;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Interfaces;
using JetBrains.ProjectModel.Properties;
using JetBrains.TextControl;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.ProjectModel;

[SolutionComponent]
public class ProjectContextUpdater
{
  public ProjectContextUpdater(
    Lifetime lifetime,
    ITextControlManager textControlManager,
    ProjectContext projectContext,
    DocumentsOnProjectFiles documentsOnProjectFiles,
    IShellLocks locks)
  {
    IPropertySignalEx.Advise_HasNew<ITextControl>(textControlManager.FocusedTextControl.Change, lifetime, (Action<PropertyChangedEventArgs<ITextControl>>) (args => IShellLocksEx.ExecuteWithReadLock(locks, (Action) (() =>
    {
      ITextControl itextControl = args.New;
      IProjectFile projectFile;
      if (itextControl == null || !documentsOnProjectFiles.TryGetProjectFile(itextControl.Document, out projectFile))
        return;
      IProject project = projectFile.GetProject();
      if (project == null)
        return;
      bool isAutomatic;
      TargetFrameworkId targetFrameworkId = projectContext.GetCurrentTargetFrameworkId(project, out isAutomatic);
      if (!isAutomatic || projectFile.Properties.GetBuildAction(targetFrameworkId).IsCompile() || !projectFile.Properties.GetBuildActions().Any((Func<BuildAction, bool>) (x => x.IsCompile())))
        return;
      TargetFrameworkId first = ((IEnumerable<Pair<TargetFrameworkId, BuildAction>>) projectFile.Properties.GetBuildActions()).FirstOrDefault<Pair<TargetFrameworkId, BuildAction>>((Func<Pair<TargetFrameworkId, BuildAction>, bool>) (x => x.Second.IsCompile())).First;
      if (!TargetFrameworkId.op_Inequality(first, (TargetFrameworkId) null))
        return;
      projectContext.TrySetCurrentTargetFrameworkId(project, first);
    }), "Src\\ProjectModel\\ProjectContextUpdater.cs", ".ctor")));
  }
}
