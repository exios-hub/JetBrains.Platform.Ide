// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.OptionsTableColumn`2
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Options;

public class OptionsTableColumn<TEntryClass, TEntryValue>
{
  private readonly Func<TableEntry<TEntryClass, TEntryValue>, Lifetime, BeControl> myPresentation;

  public OptionsTableColumn(
    string columnName,
    BeSizingType size,
    Func<TableEntry<TEntryClass, TEntryValue>, Lifetime, BeControl> getControl)
  {
    this.Name = columnName;
    this.Size = size;
    this.myPresentation = getControl;
  }

  public string Name { get; }

  public BeSizingType Size { get; }

  public BeControl GetPresentation(
    TableEntry<TEntryClass, TEntryValue> settingsEntry,
    Lifetime lifetime)
  {
    return this.myPresentation(settingsEntry, lifetime);
  }
}
