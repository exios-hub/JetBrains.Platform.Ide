// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.IdeIntoInternalActionsMenu
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.JetBrainsShared;
using JetBrains.Application.UI.Actions.InternalMenu;
using JetBrains.Application.UI.ActionSystem.Actions;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.IDE.Internal.DumpActions;

#nullable disable
namespace JetBrains.IDE.Internal;

[ActionGroup]
public class IdeIntoInternalActionsMenu : IAction, IInsertFirst<InternalActionsMenu>
{
  public IdeIntoInternalActionsMenu(
    DumpPlatformsAction dumpPlatformsAction,
    DumpAppDomainAction dumpAppDomainAction,
    DumpFileSystemTrackerAction dumpFileSystemTrackerAction,
    DumpInstalledPackages dumpInstalledPackagesAction,
    DumpNonBlittableStructs dumpNonBlittableStructs,
    DumpSharedDocumentsAction dumpSharedDocumentsAction,
    DumpLevelDbMaps dumpLevelDb,
    DumpLevelDbMapsStatsAction dumpLevelDbMapsStats,
    DumpDataAccessAction dumpDataAccess,
    OpenLogAction openLog)
  {
  }
}
