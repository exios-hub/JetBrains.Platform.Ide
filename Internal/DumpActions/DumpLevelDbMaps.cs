// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpLevelDbMaps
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
using JetBrains.ProjectModel.Caches;
using JetBrains.UsageStatistics;
using JetBrains.Util;
using System;
using System.IO;
using System.Text;

#nullable enable
namespace JetBrains.IDE.Internal.DumpActions;

[Action(typeof (Strings), "DumpLevelDbMapsActionText")]
public class DumpLevelDbMaps : IExecutableAction, IAction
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
    ApplicationDataConstantsExtensions.GetComponent<IContextDumper>(context).Dump(context, (Action<StreamWriter>) (writer =>
    {
      DumpLevelDbMaps.DumpCache<ISolutionCaches>(context, writer, (Action<ISolutionCaches, StreamWriter>) ((c, w) => c.Db.Dump((TextWriter) w)));
      writer.WriteLine();
      DumpLevelDbMaps.DumpCache<ShellCaches>(context, writer, (Action<ShellCaches, StreamWriter>) ((s, w) => s.Db.Dump((TextWriter) w)));
      writer.WriteLine();
      DumpLevelDbMaps.DumpCache<UsageDbManager>(context, writer, (Action<UsageDbManager, StreamWriter>) ((d, _) => d.WithDb((Action<UsageDb>) (db => db.Dump(writer)), true)));
    }), "", ".txt", (Encoding) null, (VirtualFileSystemPath) null);
  }

  private static void DumpCache<TCache>(
    IDataContext context,
    StreamWriter writer,
    Action<TCache, StreamWriter> dumpDb)
    where TCache : class
  {
    TCache component = ApplicationDataConstantsExtensions.TryGetComponent<TCache>(context);
    writer.WriteLine("# " + typeof (TCache).Name);
    writer.WriteLine();
    if ((object) component != null)
      dumpDb(component, writer);
    else
      writer.WriteLine("Not available");
  }
}
