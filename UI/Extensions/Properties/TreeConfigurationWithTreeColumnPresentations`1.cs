// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.TreeConfigurationWithTreeColumnPresentations`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.I18n;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public class TreeConfigurationWithTreeColumnPresentations<T> : 
  TreeConfigurationWithColumnPresentations<T>
{
  public IList<(BeColumnDefinition definition, BeTreeGridExtensions.TreeColumnPresentation<T> presentColumn)> ColumnPresentations { get; } = EmptyList<(BeColumnDefinition, BeTreeGridExtensions.TreeColumnPresentation<T>)>.InstanceList;

  public void AddColumn(
    (string title, BeUnitSize size) column,
    BeTreeGridExtensions.TreeColumnPresentation<T> columnPresentation)
  {
    this.ColumnPresentations.Add((new BeColumnDefinition(column.title, column.size, this.DefaultBeAlignment), columnPresentation));
  }

  public void AddColumn(
    BeUnitSize columnSize,
    BeTreeGridExtensions.TreeColumnPresentation<T> columnPresentation)
  {
    this.ColumnPresentations.Add((new BeColumnDefinition(LocalizedStringExtensions.NON_LOCALIZABLE(" "), columnSize, this.DefaultBeAlignment), columnPresentation));
  }

  public override BeTreeConfiguration GetBeTreeConfiguration(bool showAsList)
  {
    return new BeTreeConfiguration(CollectionUtil.AsList<BeColumnDefinition>(this.ColumnPresentations.Select<(BeColumnDefinition, BeTreeGridExtensions.TreeColumnPresentation<T>), BeColumnDefinition>((Func<(BeColumnDefinition, BeTreeGridExtensions.TreeColumnPresentation<T>), BeColumnDefinition>) (pair => pair.definition))), this.Selection, this.HasHeader, this.ChildOffsetSize, showAsList, this.AutoScrollToEnd, this.ShowBorders, this.AutoStartEditing);
  }
}
