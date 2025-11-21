// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.TreeConfigurationExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Rider.Model.UIAutomation;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public static class TreeConfigurationExtensions
{
  public static TreeConfiguration WithContextMenu(
    this TreeConfiguration configuration,
    ActionGroupHost host,
    string contextMenuActionGroupId,
    [CanBeNull] string doubleClickActionId = null,
    [CanBeNull] ActionModelTransformer transformer = null)
  {
    configuration.BackendContextMenu = new BeBackendContextMenu(contextMenuActionGroupId, doubleClickActionId);
    if (transformer == null)
      host.SendGroupId(contextMenuActionGroupId);
    else
      host.SendGroupId(contextMenuActionGroupId, transformer);
    return configuration;
  }

  public static TreeConfiguration WithSpeedSearch(
    this TreeConfiguration configuration,
    BeSpeedSearch speedSearch)
  {
    configuration.SpeedSearch = speedSearch;
    return configuration;
  }

  public static TreeConfiguration WithAutoScroll(
    this TreeConfiguration configuration,
    BeScrollSettings scrollSettings)
  {
    configuration.AutoScroll = scrollSettings;
    return configuration;
  }
}
