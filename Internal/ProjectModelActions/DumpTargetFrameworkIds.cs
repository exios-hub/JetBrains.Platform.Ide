// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.ProjectModelActions.DumpTargetFrameworkIds
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.IDE.Resources;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.IO;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.ProjectModelActions;

[Action("DumpTargetFrameworkIds", typeof (Strings), "DumpTargetFrameworkIdsActionText")]
public class DumpTargetFrameworkIds : IExecutableAction, IAction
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
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer => TargetFrameworkIdEx.Dump(TargetFrameworkId.AllKnownIds, (TextWriter) writer)), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
