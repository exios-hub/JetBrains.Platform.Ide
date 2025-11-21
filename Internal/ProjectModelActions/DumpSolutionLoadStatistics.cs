// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.ProjectModelActions.DumpSolutionLoadStatistics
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
using JetBrains.ProjectModel.Tasks;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.ProjectModelActions;

[Action(typeof (Strings), "DumpSolutionLoadStatisticsActionText")]
public class DumpSolutionLoadStatistics : IExecutableAction, IAction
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
      SolutionLoadTasksStatistics statistics = solution.GetComponent<SolutionManagerBase>().TaskScheduler.GetStatistics();
      LogLoadData(statistics.Total, "Solution load");
      List<KeyValuePair<SolutionLoadTaskKinds, SolutionLoadTasksStatistics.Data>> keyValuePairList = CollectionUtil.AsList<KeyValuePair<SolutionLoadTaskKinds, SolutionLoadTasksStatistics.Data>>((IEnumerable<KeyValuePair<SolutionLoadTaskKinds, SolutionLoadTasksStatistics.Data>>) statistics.Tasks);
      keyValuePairList.Sort((Comparison<KeyValuePair<SolutionLoadTaskKinds, SolutionLoadTasksStatistics.Data>>) ((left, right) => left.Key - right.Key));
      foreach (KeyValuePair<SolutionLoadTaskKinds, SolutionLoadTasksStatistics.Data> keyValuePair in keyValuePairList)
        LogLoadData(keyValuePair.Value, $"  {keyValuePair.Key}");

      void LogLoadData(SolutionLoadTasksStatistics.Data data, string title)
      {
        writer.WriteLine("{0}: {1} ms. {2} tasks. Max time: {3} ms \"{4}\"", (object) title, (object) (uint) data.TotalMilliseconds, (object) data.TaskCount, (object) (uint) data.MaxMilliseconds, (object) data.MaxTaskName);
      }
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
