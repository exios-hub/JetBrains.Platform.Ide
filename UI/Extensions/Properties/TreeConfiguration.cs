// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.TreeConfiguration
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Threading;
using JetBrains.Util;
using JetBrains.Util.Extension;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public class TreeConfiguration
{
  private int myVisibleRowCount = 7;
  private (string, BeUnitSize, BeAlignment)[] myColumnElements;

  public BeAlignment DefaultBeAlignment { get; set; } = BeAlignment.Stretch;

  public (string, BeUnitSize, BeAlignment)[] ColumnElements
  {
    get
    {
      (string, BeUnitSize, BeAlignment)[] columnElements = this.myColumnElements;
      if (columnElements != null)
        return columnElements;
      return this.myColumnElements = new (string, BeUnitSize, BeAlignment)[1]
      {
        (LocalizedStringExtensions.NON_LOCALIZABLE(" "), BeControls.GetUnitSize(BeSizingType.Fill), this.DefaultBeAlignment)
      };
    }
  }

  public bool HasHeader { get; }

  public DoubleClickBehavior DoubleClickBehaviour { get; set; }

  public ChildOffsetSize ChildOffsetSize { get; }

  public bool AutoScrollToEnd { get; }

  public BeShowBorders ShowBorders { get; }

  public bool AutoStartEditing { get; }

  public BeScrollSettings AutoScroll { get; set; }

  public BeSpeedSearch SpeedSearch { get; set; }

  public BeBackendContextMenu BackendContextMenu { get; set; }

  [CanBeNull]
  public Func<Lifetime, GroupingEvent> CreateGroupingEvent { get; private set; }

  [CanBeNull]
  private object[] ColumnComparers { get; set; }

  [CanBeNull]
  public SortKey DefaultSortKey { get; private set; }

  public TreeConfiguration EnableThrottling(Func<Lifetime, GroupingEvent> groupingEventCreator)
  {
    this.CreateGroupingEvent = groupingEventCreator;
    return this;
  }

  public TreeConfiguration EnableThrottlingAndSorting<T>(
    Func<Lifetime, GroupingEvent> groupingEventCreator,
    Comparer<T>[] comparers,
    [NotNull] SortKey defaultSortKey)
  {
    this.EnableThrottling(groupingEventCreator);
    this.ColumnComparers = ((IEnumerable<Comparer<T>>) comparers).Select<Comparer<T>, object>((Func<Comparer<T>, object>) (c => (object) c)).ToArray<object>();
    this.DefaultSortKey = defaultSortKey;
    return this;
  }

  [CanBeNull]
  internal Comparer<T>[] GetColumnComparers<T>()
  {
    object[] columnComparers = this.ColumnComparers;
    return columnComparers == null ? (Comparer<T>[]) null : ((IEnumerable<object>) columnComparers).Select<object, Comparer<T>>((Func<object, Comparer<T>>) (c => (Comparer<T>) c)).ToArray<Comparer<T>>();
  }

  public TreeConfiguration(
    BeTreeSelection selection = BeTreeSelection.Single,
    ChildOffsetSize childOffsetSize = ChildOffsetSize.DEFAULT,
    bool autoScrollToEnd = false,
    BeShowBorders showBorders = BeShowBorders.All,
    bool autoStartEditing = false,
    bool hasHeader = false,
    BeBackendContextMenu backendContextMenu = null)
  {
    this.Selection = selection;
    this.ChildOffsetSize = childOffsetSize;
    this.AutoScrollToEnd = autoScrollToEnd;
    this.ShowBorders = showBorders;
    this.AutoStartEditing = autoStartEditing;
    this.HasHeader = hasHeader;
    this.BackendContextMenu = backendContextMenu;
  }

  public TreeConfiguration(
    (string name, BeUnitSize size)[] columns,
    BeTreeSelection selection = BeTreeSelection.Single,
    ChildOffsetSize childOffsetSize = ChildOffsetSize.DEFAULT,
    bool autoScrollToEnd = false,
    BeShowBorders showBorders = BeShowBorders.All,
    bool autoStartEditing = false,
    bool hasHeader = true)
    : this(selection, childOffsetSize, autoScrollToEnd, showBorders, autoStartEditing, hasHeader)
  {
    this.myColumnElements = columns != null ? ((IEnumerable<(string, BeUnitSize)>) columns).Select<(string, BeUnitSize), (string, BeUnitSize, BeAlignment)>((Func<(string, BeUnitSize), (string, BeUnitSize, BeAlignment)>) (c => (c.name, c.size, this.DefaultBeAlignment))).ToArray<(string, BeUnitSize, BeAlignment)>() : ((string, BeUnitSize, BeAlignment)[]) null;
    this.HasHeader = columns != null & hasHeader;
  }

  public TreeConfiguration(
    (string, BeUnitSize, BeAlignment)[] columns,
    BeTreeSelection selection = BeTreeSelection.Single,
    ChildOffsetSize childOffsetSize = ChildOffsetSize.DEFAULT,
    bool autoScrollToEnd = false,
    BeShowBorders showBorders = BeShowBorders.All,
    bool autoStartEditing = false,
    bool hasHeader = true)
    : this(selection, childOffsetSize, autoScrollToEnd, showBorders, autoStartEditing, hasHeader)
  {
    this.myColumnElements = columns;
    this.HasHeader = columns != null & hasHeader;
  }

  public TreeConfiguration(
    string[] headersAndSizes,
    BeTreeSelection selection = BeTreeSelection.Single,
    ChildOffsetSize childOffsetSize = ChildOffsetSize.DEFAULT,
    bool autoScrollToEnd = false,
    BeShowBorders showBorders = BeShowBorders.All,
    bool autoStartEditing = false,
    bool hasHeader = true,
    BeBackendContextMenu backendContextMenu = null)
    : this(selection, childOffsetSize, autoScrollToEnd, showBorders, autoStartEditing, hasHeader, backendContextMenu)
  {
    this.HasHeader = headersAndSizes != null & hasHeader;
    if (CollectionUtil.IsNullOrEmpty<string>((ICollection<string>) headersAndSizes))
      return;
    this.myColumnElements = CollectionUtil.AsArray<(string, BeUnitSize, BeAlignment)>(((IEnumerable<string>) headersAndSizes).Select<string, (string, BeUnitSize, BeAlignment)>((Func<string, (string, BeUnitSize, BeAlignment)>) (pair =>
    {
      string[] strArray1 = pair.Split(',');
      string str1;
      if (strArray1.Length <= 1)
      {
        str1 = "auto";
      }
      else
      {
        string[] strArray2 = strArray1;
        str1 = strArray2[strArray2.Length - 1];
      }
      string str2 = str1;
      int result;
      BeUnitSize beUnitSize = str2.EndsWith("*") ? BeControls.GetUnitSize(BeSizingType.Fill, int.TryParse(StringExtensions.SubstringBefore(str2, "*"), out result) ? result : 1) : BeControls.GetUnitSize(BeSizingType.Fit);
      string str3 = pair;
      string[] strArray3 = strArray1;
      string str4 = strArray3[strArray3.Length - 1];
      return (StringUtil.TrimFromEnd(StringUtil.TrimFromEnd(str3, str4), ","), beUnitSize, this.DefaultBeAlignment);
    })));
  }

  public virtual BeTreeConfiguration GetBeTreeConfiguration(bool showAsList)
  {
    int num1 = this.BackendContextMenu != null ? 1 : 0;
    List<BeColumnDefinition> columnDefinitions = this.BuildColumnDefinitions(this.ColumnElements, this.ColumnComparers);
    int selection = (int) this.Selection;
    int num2 = this.HasHeader ? 1 : 0;
    int childOffsetSize = (int) this.ChildOffsetSize;
    int num3 = showAsList ? 1 : 0;
    int num4 = this.AutoScrollToEnd ? 1 : 0;
    int showBorders = (int) this.ShowBorders;
    int num5 = this.AutoStartEditing ? 1 : 0;
    BeBackendContextMenu backendContextMenu = this.BackendContextMenu;
    int visibleRowCount = this.myVisibleRowCount;
    int doubleClickBehaviour = (int) this.DoubleClickBehaviour;
    int visibleRowsCount = visibleRowCount;
    BeTreeConfiguration control = new BeTreeConfiguration(columnDefinitions, (BeTreeSelection) selection, num2 != 0, (ChildOffsetSize) childOffsetSize, num3 != 0, num4 != 0, (BeShowBorders) showBorders, num5 != 0, backendContextMenu, false, (DoubleClickBehavior) doubleClickBehaviour, visibleRowsCount)
    {
      AutoScroll = {
        Value = BeScrollSettings.AUTOSCROLL_TO_SELECTION
      },
      SpeedSearch = {
        Value = BeSpeedSearch.DISABLED
      }
    };
    if (num1 != 0)
      control.Extend<Func<object, object>>(this.NodeConverter);
    return control;
  }

  public BeTreeSelection Selection { get; }

  public Func<object, object> NodeConverter { get; set; } = JetFunc<object>.Identity;

  public List<BeColumnDefinition> BuildColumnDefinitions(
    (string title, BeUnitSize size, BeAlignment alignment)[] headersAndSizes,
    object[] columnComparers)
  {
    if (!CollectionUtil.IsNullOrEmpty<(string, BeUnitSize, BeAlignment)>((ICollection<(string, BeUnitSize, BeAlignment)>) headersAndSizes))
      return CollectionUtil.AsList<BeColumnDefinition>(((IEnumerable<(string, BeUnitSize, BeAlignment)>) headersAndSizes).Select<(string, BeUnitSize, BeAlignment), BeColumnDefinition>((Func<(string, BeUnitSize, BeAlignment), int, BeColumnDefinition>) ((pair, idx) => new BeColumnDefinition(pair.title, pair.size, pair.alignment, TreeConfiguration.IsSortable(idx, columnComparers)))));
    return new List<BeColumnDefinition>()
    {
      new BeColumnDefinition(LocalizedStringExtensions.NON_LOCALIZABLE(" "), BeControls.GetUnitSize(BeSizingType.Fill), this.DefaultBeAlignment, TreeConfiguration.IsSortable(0, columnComparers))
    };
  }

  private static bool IsSortable(int index, object[] columnComparers)
  {
    return columnComparers != null && index >= 0 && index <= columnComparers.Length - 1 && columnComparers[index] != null;
  }
}
