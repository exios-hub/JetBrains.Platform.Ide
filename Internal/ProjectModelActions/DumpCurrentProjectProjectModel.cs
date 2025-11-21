// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.ProjectModelActions.DumpCurrentProjectProjectModel
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Diagnostics;
using JetBrains.IDE.Resources;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.ProjectModel.Model2.Assemblies.Interfaces;
using JetBrains.ProjectModel.References;
using JetBrains.Util;
using System;
using System.IO;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.ProjectModelActions;

[Action("DumpCurrentProjectProjectModel", typeof (Strings), "DumpCurrentProjectsProjectModelActionText")]
public class DumpCurrentProjectProjectModel : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return context.GetData<IProject>(ProjectModelDataConstants.PROJECT) != null;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    IProject project = context.GetData<IProject>(ProjectModelDataConstants.PROJECT);
    Assertion.AssertNotNull((object) project, "project");
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer =>
    {
      project.Dump((TextWriter) writer, DumpFlags.FULL);
      project.GetComponent<IAssemblyCollection>().Dump((TextWriter) writer);
      project.GetComponent<SdkReferencesManager>().Dump((TextWriter) writer);
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
