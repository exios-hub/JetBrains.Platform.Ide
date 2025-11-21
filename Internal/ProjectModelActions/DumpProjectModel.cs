// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.ProjectModelActions.DumpProjectModel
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

[Action("DumpProjectModel", typeof (Strings), "DumpProjectModelActionText", Id = 1030)]
public class DumpProjectModel : IExecutableAction, IAction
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
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer =>
    {
      solution.Dump((TextWriter) writer, DumpFlags.FULL);
      solution.GetComponent<IAssemblyCollection>().Dump((TextWriter) writer);
      solution.GetComponent<SdkReferencesManager>().Dump((TextWriter) writer);
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
