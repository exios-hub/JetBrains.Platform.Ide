// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.TreeBrowser.TreeModelBrowserPanelPersistenceSettingsUpgrader
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Configuration;
using JetBrains.Application.Configuration.Upgrade;
using JetBrains.Application.Environment;
using JetBrains.Application.Settings;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Windows.Forms;

#nullable disable
namespace JetBrains.IDE.TreeBrowser;

[GlobalSettingsUpgrader]
public class TreeModelBrowserPanelPersistenceSettingsUpgrader(
  RunsProducts.ProductConfigurations productConfigurations) : SettingTablesUpgrader(productConfigurations)
{
  public static string ParseIndexerName(string fullSettingName, string tail)
  {
    if (!fullSettingName.StartsWith("jetbrains.resharper."))
      return (string) null;
    string str = fullSettingName.Substring("jetbrains.resharper.".Length);
    int length = str.IndexOf(".", StringComparison.Ordinal);
    if (length <= 0)
      return (string) null;
    return !tail.Equals(str.Substring(length + 1)) ? (string) null : str.Substring(0, length);
  }

  protected virtual void DoUpgrade(
    IComponentSettingsProvider legacySettingsProvider,
    IContextBoundSettingsStore boundSettingsStore,
    Lifetime upgradeLifetime,
    SettingsTableBase workspaceSettingsTable,
    SettingsTableBase globalSettingsTable)
  {
    foreach (KeyValuePair<string, IProperty<bool>> boolProperty in (IEnumerable<KeyValuePair<string, IProperty<bool>>>) workspaceSettingsTable.BoolProperties)
    {
      string indexerName = TreeModelBrowserPanelPersistenceSettingsUpgrader.ParseIndexerName(boolProperty.Key, "PreviewVisible");
      if (!string.IsNullOrEmpty(indexerName))
        SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, bool>(boundSettingsStore, (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, bool>>>) (s => s.IsPreviewVisible), indexerName, (boolProperty.Value.Value ? 1 : 0) != 0, (IDictionary<SettingsKey, object>) null);
    }
    foreach (KeyValuePair<string, IProperty<int>> intProperty in (IEnumerable<KeyValuePair<string, IProperty<int>>>) workspaceSettingsTable.IntProperties)
    {
      string indexerName1 = TreeModelBrowserPanelPersistenceSettingsUpgrader.ParseIndexerName(intProperty.Key, "Orientation");
      if (!string.IsNullOrEmpty(indexerName1))
      {
        Orientation orientation = EnumEx.CoerceEnumValueSlow<Orientation>(EnumEx.ToEnum<Orientation>(intProperty.Value.Value));
        SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, Orientation>(boundSettingsStore, (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, Orientation>>>) (s => s.PreviewOrientation), indexerName1, orientation, (IDictionary<SettingsKey, object>) null);
      }
      string indexerName2 = TreeModelBrowserPanelPersistenceSettingsUpgrader.ParseIndexerName(intProperty.Key, $"SplitPosition.{(Enum) Orientation.Horizontal}");
      if (!string.IsNullOrEmpty(indexerName2))
        SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, int>(boundSettingsStore, (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, int>>>) (s => s.PreviewSplitterHorizontalPosition), indexerName2, intProperty.Value.Value, (IDictionary<SettingsKey, object>) null);
      string indexerName3 = TreeModelBrowserPanelPersistenceSettingsUpgrader.ParseIndexerName(intProperty.Key, $"SplitPosition.{(Enum) Orientation.Vertical}");
      if (!string.IsNullOrEmpty(indexerName3))
        SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, int>(boundSettingsStore, (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, int>>>) (s => s.PreviewSplitterVerticalPosition), indexerName3, intProperty.Value.Value, (IDictionary<SettingsKey, object>) null);
    }
  }
}
