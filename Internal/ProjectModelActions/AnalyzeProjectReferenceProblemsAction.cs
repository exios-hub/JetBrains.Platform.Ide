// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.ProjectModelActions.AnalyzeProjectReferenceProblemsAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Diagnostics;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.ProjectModel.Model2.Assemblies.Interfaces;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.ProjectModelActions;

[Action(typeof (JetBrains.IDE.Resources.Strings), "AnalyzeProjectReferenceProblemsActionText")]
public class AnalyzeProjectReferenceProblemsAction : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return context.GetData<ISolution>(ProjectModelDataConstants.SOLUTION) != null;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    ISolution solution = context.GetData<ISolution>(ProjectModelDataConstants.SOLUTION);
    Assertion.AssertNotNull((object) solution, "solution");
    StringBuilder conflicts = new StringBuilder();
    IShellLocksEx.ExecuteWithReadLock(ApplicationDataConstantsExtensions.GetComponent<IShellLocks>(context), (Action) (() =>
    {
      foreach (IProject allProject in (IEnumerable<IProject>) solution.GetAllProjects())
      {
        if (allProject.IsProjectFromUserView())
        {
          foreach (IProjectToModuleReference allModuleReference in allProject.GetAllModuleReferences())
          {
            IProject referencedProject = allModuleReference.ResolveResult() as IProject;
            if (referencedProject != null && allProject.TargetFrameworkIds.All<TargetFrameworkId>((Func<TargetFrameworkId, bool>) (sourceTargetFramework => referencedProject.TargetFrameworkIds.All<TargetFrameworkId>((Func<TargetFrameworkId, bool>) (destTargetFrameworkId => !TargetFrameworkIdEx.IsReferenceAllowed(sourceTargetFramework, destTargetFrameworkId))))))
              StringUtil.AppendLine(conflicts, "{0} -> {1}: no matching pair [{2}] -> [{3}]", new object[4]
              {
                (object) allProject.Name,
                (object) referencedProject.Name,
                (object) string.Join(", ", allProject.TargetFrameworkIds.Select<TargetFrameworkId, string>((Func<TargetFrameworkId, string>) (id => id.UniqueString))),
                (object) string.Join(", ", referencedProject.TargetFrameworkIds.Select<TargetFrameworkId, string>((Func<TargetFrameworkId, string>) (id => id.UniqueString)))
              });
          }
        }
      }
    }), "Src\\Internal\\ProjectModelActions\\AnalyzeProjectReferenceProblemsAction.cs", nameof (Execute));
    if (StringUtil.IsEmpty(conflicts))
      MessageBox.ShowInfo(JetBrains.IDE.Resources.Strings.NoTargetFrameworkIdProblemInReferences_Text, (string) null);
    else
      Dumper.DumpToNotepad((Action<StreamWriter>) (writer => writer.Write(conflicts.ToString())), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
