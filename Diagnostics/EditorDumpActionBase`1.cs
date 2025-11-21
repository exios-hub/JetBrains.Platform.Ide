// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Diagnostics.EditorDumpActionBase`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Application.UI.TreeModels.New;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.Util;
using System;
using System.IO;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Diagnostics;

public class EditorDumpActionBase<T> : IExecutableAction, IAction where T : class, IDumpable
{
  private readonly string myName;

  protected EditorDumpActionBase(string name) => this.myName = name;

  private static ISolution GetSolution(IDataContext context)
  {
    return context.GetData<ISolution>(ProjectModelDataConstants.SOLUTION);
  }

  private static T GetComponent(IDataContext context)
  {
    ISolution solution = EditorDumpActionBase<T>.GetSolution(context);
    return solution == null ? default (T) : solution.TryGetComponent<T>();
  }

  private static IContextDumper GetDumper(IDataContext context)
  {
    ISolution solution = EditorDumpActionBase<T>.GetSolution(context);
    return solution == null ? (IContextDumper) null : solution.TryGetComponent<IContextDumper>();
  }

  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return (object) EditorDumpActionBase<T>.GetComponent(context) != null;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    T component = EditorDumpActionBase<T>.GetComponent(context);
    if ((object) component == null)
      return;
    IContextDumper dumper = EditorDumpActionBase<T>.GetDumper(context);
    if (dumper != null)
      dumper.Dump(context, new Action<StreamWriter>(((IDumpable) component).Dump), this.myName, ".txt", (Encoding) null, (VirtualFileSystemPath) null);
    else
      Dumper.DumpToNotepad(new Action<StreamWriter>(((IDumpable) component).Dump), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
