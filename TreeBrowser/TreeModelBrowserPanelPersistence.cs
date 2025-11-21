// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.TreeBrowser.TreeModelBrowserPanelPersistence
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Settings;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Windows.Forms;

#nullable enable
namespace JetBrains.IDE.TreeBrowser;

public class TreeModelBrowserPanelPersistence
{
  private readonly 
  #nullable disable
  string myIndex;
  private readonly ISettingsStore mySettingsStore;
  private readonly Func<Lifetime, DataContexts, IDataContext> myContext;

  public TreeModelBrowserPanelPersistence(
    string index,
    ISettingsStore settingsStore,
    ISolution solution)
  {
    this.myIndex = index;
    this.mySettingsStore = settingsStore;
    this.myContext = solution != null ? solution.ToDataContext() : (Func<Lifetime, DataContexts, IDataContext>) ((lifetime, contexts) => contexts.Empty);
  }

  public bool LoadPreviewVisible(bool def)
  {
    bool flag;
    return SettingsStoreEx.GetKey<TreeModelBrowserPanelPersistenceSettings>(this.mySettingsStore, this.myContext, SettingsOptimization.OptimizeDefault, (IDictionary<SettingsKey, object>) null).IsPreviewVisible.TryGet(this.myIndex, ref flag) ? flag : def;
  }

  public void SavePreviewVisible(bool value)
  {
    SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, bool>(SettingsStoreEx.BindToContexts(this.mySettingsStore, this.myContext, (Func<Lifetime, DataContexts, IDataContext>) ((lifetime, contexts) => contexts.Empty)), (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, bool>>>) (s => s.IsPreviewVisible), this.myIndex, (value ? 1 : 0) != 0, (IDictionary<SettingsKey, object>) null);
  }

  public Orientation LoadPreviewOrientation(Orientation def)
  {
    Orientation orientation;
    return SettingsStoreEx.GetKey<TreeModelBrowserPanelPersistenceSettings>(this.mySettingsStore, this.myContext, SettingsOptimization.OptimizeDefault, (IDictionary<SettingsKey, object>) null).PreviewOrientation.TryGet(this.myIndex, ref orientation) ? orientation : def;
  }

  public void SavePreviewOrientation(Orientation value)
  {
    SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, Orientation>(SettingsStoreEx.BindToContexts(this.mySettingsStore, this.myContext, (Func<Lifetime, DataContexts, IDataContext>) ((lifetime, contexts) => contexts.Empty)), (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, Orientation>>>) (s => s.PreviewOrientation), this.myIndex, value, (IDictionary<SettingsKey, object>) null);
  }

  public double LoadPreviewSplitterProportion(Orientation orientation, double def)
  {
    TreeModelBrowserPanelPersistenceSettings key = SettingsStoreEx.GetKey<TreeModelBrowserPanelPersistenceSettings>(this.mySettingsStore, this.myContext, SettingsOptimization.OptimizeDefault, (IDictionary<SettingsKey, object>) null);
    double num;
    return !(orientation == Orientation.Horizontal ? key.PreviewSplitterHorizontalProportion : key.PreviewSplitterVerticalProportion).TryGet(this.myIndex, ref num) || Math.Abs(num) < 1E-05 ? def : num;
  }

  public void SavePreviewSplitterProportion(Orientation orientation, double value)
  {
    IContextBoundSettingsStore contexts1 = SettingsStoreEx.BindToContexts(this.mySettingsStore, this.myContext, (Func<Lifetime, DataContexts, IDataContext>) ((lifetime, contexts) => contexts.Empty));
    Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, double>>> expression;
    if (orientation == Orientation.Horizontal)
      expression = (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, double>>>) (s => s.PreviewSplitterHorizontalProportion);
    else
      expression = (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, double>>>) (s => s.PreviewSplitterVerticalProportion);
    SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, double>(contexts1, expression, this.myIndex, value, (IDictionary<SettingsKey, object>) null);
  }

  public int LoadPreviewSplitterPosition(Orientation orientation, int def)
  {
    TreeModelBrowserPanelPersistenceSettings key = SettingsStoreEx.GetKey<TreeModelBrowserPanelPersistenceSettings>(this.mySettingsStore, this.myContext, SettingsOptimization.OptimizeDefault, (IDictionary<SettingsKey, object>) null);
    int num;
    return (orientation == Orientation.Horizontal ? key.PreviewSplitterHorizontalPosition : key.PreviewSplitterVerticalPosition).TryGet(this.myIndex, ref num) ? num : def;
  }

  public void SavePreviewSplitterPosition(Orientation orientation, int value)
  {
    IContextBoundSettingsStore contexts1 = SettingsStoreEx.BindToContexts(this.mySettingsStore, this.myContext, (Func<Lifetime, DataContexts, IDataContext>) ((lifetime, contexts) => contexts.Empty));
    Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, int>>> expression;
    if (orientation == Orientation.Horizontal)
      expression = (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, int>>>) (s => s.PreviewSplitterHorizontalPosition);
    else
      expression = (Expression<Func<TreeModelBrowserPanelPersistenceSettings, IIndexedEntry<string, int>>>) (s => s.PreviewSplitterVerticalPosition);
    SettingsStoreEx.SetIndexedValue<TreeModelBrowserPanelPersistenceSettings, string, int>(contexts1, expression, this.myIndex, value, (IDictionary<SettingsKey, object>) null);
  }
}
