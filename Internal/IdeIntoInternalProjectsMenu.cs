// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.IdeIntoInternalProjectsMenu
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.UI.Actions.InternalMenu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.IDE.Internal.ProjectModelActions;

#nullable disable
namespace JetBrains.IDE.Internal;

[ActionGroup]
public class IdeIntoInternalProjectsMenu : IAction, IInsertFirst<InternalProjectsMenu>
{
  public IdeIntoInternalProjectsMenu(
    DumpProjectModel dumpProjectModel,
    DumpCurrentProjectProjectModel dumpCurrentProjectProjectModel,
    DumpProjectResolveContexts dumpProjectResolveContexts,
    DumpOutputAssembliesCache dumpOutputAssembliesCache,
    DumpTargetFrameworkScopes dumpTargetFrameworkScopes,
    DumpAllTargetFrameworkScopes dumpAllTargetFrameworkScopes,
    DumpMsbuildData dumpMsbuildData,
    DumpTargetFrameworkIds dumpTargetFrameworkIds,
    DumpProjectFileDataCache dumpProjectFileDataCache,
    DumpSolutionLoadStatistics dumpSolutionLoadStatistics)
  {
  }
}
