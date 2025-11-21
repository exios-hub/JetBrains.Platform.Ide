// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.TreeBrowser.TreeModelBrowserPanelPersistenceSettings
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Settings;
using JetBrains.Application.Settings.WellKnownRootKeys;
using JetBrains.IDE.Resources;
using System.Windows.Forms;

#nullable disable
namespace JetBrains.IDE.TreeBrowser;

[SettingsKey(typeof (HousekeepingSettings), typeof (Strings), "TreeModelBrowserStateSettingsSettingDescription")]
public class TreeModelBrowserPanelPersistenceSettings
{
  [SettingsIndexedEntry(typeof (Strings), "WhetherPreviewPanelIsVisibleSettingDescription")]
  public IIndexedEntry<string, bool> IsPreviewVisible;
  [SettingsIndexedEntry(typeof (Strings), "PreviewPanelOrientationSettingDescription")]
  public IIndexedEntry<string, Orientation> PreviewOrientation;
  [SettingsIndexedEntry(typeof (Strings), "PreviewPanelSplitterHorizontalProportionSettingDescription")]
  public IIndexedEntry<string, double> PreviewSplitterHorizontalProportion;
  [SettingsIndexedEntry(typeof (Strings), "PreviewPanelSplitterVerticalProportionSettingDescription")]
  public IIndexedEntry<string, double> PreviewSplitterVerticalProportion;
  [SettingsIndexedEntry(typeof (Strings), "PreviewPanelSplitterHorizontalPositionSettingDescription")]
  public IIndexedEntry<string, int> PreviewSplitterHorizontalPosition;
  [SettingsIndexedEntry(typeof (Strings), "PreviewPanelSplitterVerticalPositionSettingDescription")]
  public IIndexedEntry<string, int> PreviewSplitterVerticalPosition;
}
