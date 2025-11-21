// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DocumentMarkupDiagnostics.DumpChangeManagerAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.changes;
using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.IDE.Resources;
using System;
using System.IO;

#nullable disable
namespace JetBrains.IDE.Internal.DocumentMarkupDiagnostics;

[Action(typeof (Strings), "DumpChangeManagerActionText", Id = 76)]
public class DumpChangeManagerAction : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return true;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    Dumper.DumpToFile(new Action<StreamWriter>(ApplicationDataConstantsExtensions.GetComponent<ChangeManager>(context).Dump), ApplicationDataConstantsExtensions.GetComponent<ICommonFileDialogs>(context));
  }
}
