// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.License.TestLicensesAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.License2.Sandbox;
using JetBrains.Application.Progress;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Application.UI.Progress;
using JetBrains.IDE.Resources;
using JetBrains.Util;
using JetBrains.Util.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.License;

[Action(typeof (Strings), "TestLicensesActionText")]
public class TestLicensesAction : IExecutableAction, IAction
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
    IThreading threading = ApplicationDataConstantsExtensions.GetComponent<IThreading>(context);
    LicenseTestRunnerArgs args = new LicenseTestRunnerArgs("http://licensing-auto-qa.labs.intellij.net:8081", (IList<string>) LicenseTestRunnerArgs.AllProductCodes, (IList<string>) LicenseTestRunnerArgs.AllLicenseCodes, new StringBuilder(), context, (Func<int, LicenceViewModelSandbox.LicenseTest, bool>) ((i, test) => true));
    ApplicationDataConstantsExtensions.GetComponent<UITaskExecutor>(context).FreeThreaded.ExecuteTask(Strings.TestLicenses_Text, (TaskCancelable) 1, (Action<IProgressIndicator>) (pi =>
    {
      IList<TestSet> result = LicenseTestRunner.RunTests(args, pi);
      threading.Dispatcher.BeginInvoke("License test results", (Action) (() => Dumper.DumpToNotepad((Action<StreamWriter>) (w =>
      {
        foreach (TestSet testSet in (IEnumerable<TestSet>) result)
        {
          w.WriteLine("{0}. Total: {1}, Failed: {2}", (object) testSet.Url, (object) testSet.Tests.Count, (object) testSet.FailedTests.Count);
          if (CollectionUtil.Any<LicenseTestRun>((ICollection<LicenseTestRun>) testSet.FailedTests))
          {
            w.WriteLine("Json:");
            w.WriteLine(testSet.Json);
            w.WriteLine();
          }
          for (int index = 0; index < testSet.Tests.Count; ++index)
          {
            LicenseTestRun test = testSet.Tests[index];
            w.WriteLine("  {0} {1}: {2}", (object) index, (object) test.Name, test.IsSuccessful ? (object) "OK" : (object) test.Exception.ToString());
          }
        }
      }), ".txt", "", (Encoding) null, (FileSystemPath) null)), (TaskPriority) 0, "Src\\Internal\\License\\TestLicensesAction.cs", nameof (Execute));
    }));
  }
}
