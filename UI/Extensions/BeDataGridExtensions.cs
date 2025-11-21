// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeDataGridExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Rider.Model.ResxEditor;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeDataGridExtensions
{
  public static BeDataGridColumnDefinition GetBeDataGridColumnDefinition(
    this string columnName,
    bool editable = true,
    bool rtl = false)
  {
    return new BeDataGridColumnDefinition(columnName, rtl, editable, new BeDataGridUnitSize(BeDataGridSizingType.Fit));
  }

  public static BeDataGridColumnDefinition GetBeDataGridColumnDefinition(
    this string columnName,
    BeDataGridUnitSize unitSize,
    bool editable = true,
    bool rtl = false)
  {
    return new BeDataGridColumnDefinition(columnName, rtl, editable, unitSize);
  }
}
