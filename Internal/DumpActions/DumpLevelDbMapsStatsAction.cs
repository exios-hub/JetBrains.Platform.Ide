// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpLevelDbMapsStatsAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.PersistentMap;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.IDE.Resources;
using JetBrains.Util;
using System;
using System.IO;
using System.Text;

#nullable enable
namespace JetBrains.IDE.Internal.DumpActions;

[Action(typeof (Strings), "DumpLevelDbMapsStatsActionText")]
public class DumpLevelDbMapsStatsAction : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return ApplicationDataConstantsExtensions.TryGetComponent<IContextDumper>(context) != null;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    ApplicationDataConstantsExtensions.GetComponent<IContextDumper>(context).Dump(context, (Action<StreamWriter>) (writer => writer.WriteLine(LevelDbMapStats.DumpToString())), "", ".txt", (Encoding) null, (VirtualFileSystemPath) null);
  }
}
