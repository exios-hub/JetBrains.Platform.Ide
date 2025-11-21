// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Diagnostics.ComponentContainersCtorOwnTimeDumper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Components.Diagnostics;
using JetBrains.Application.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Tasks;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.Diagnostics;

[SolutionComponent]
public class ComponentContainersCtorOwnTimeDumper(ILogger logger) : 
  ISolutionLoadTasksAsLateAsPossibleListener,
  ISolutionLoadTasksListenerBase
{
  public Task OnSolutionLoadAsLateAsPossibleAsync(
    OuterLifetime lifetime,
    ISolutionLoadTasksSchedulerThreading threading)
  {
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    ILoggerEx.Verbose(logger, Dumper.GetText(ComponentContainersCtorOwnTimeDumper.\u003C\u003EO.\u003C0\u003E__DumpTopComponentsCtorOwnTime ?? (ComponentContainersCtorOwnTimeDumper.\u003C\u003EO.\u003C0\u003E__DumpTopComponentsCtorOwnTime = new Action<StreamWriter>(ComponentContainersStatistics.DumpTopComponentsCtorOwnTime))));
    string[] containerIds = new string[4]
    {
      "JetEnvironment",
      "Shell",
      "SolutionInstanceContainer",
      "SolutionContainer"
    };
    ILoggerEx.Verbose(logger, Dumper.GetText((Action<StreamWriter>) (writer => ComponentContainersStatistics.DumpTopComponentsCtorOwnTimeForCertainContainers((TextWriter) writer, (Func<ComponentContainersStatistics.IContainerInfo, bool>) (c => CollectionUtil.Contains<string>((IReadOnlyCollection<string>) containerIds, c.ContainerId))))));
    return Task.CompletedTask;
  }
}
