// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.TableEntry`2
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Options;

public class TableEntry<TEntryClass, TEntryValue>
{
  private readonly LifetimeDefinition myLifetime;

  public IProperty<TEntryClass> Key { get; }

  public IProperty<TEntryValue> Value { get; }

  /// <param name="acknowledgeChangeOnAdd">
  /// Whether to acknowledge the settings change as soon as an element is added to the table
  /// </param>
  public TableEntry(
    Lifetime lifetime,
    ISimpleSignal saveRequested,
    TEntryClass initialKey,
    TEntryValue initialValue,
    bool acknowledgeChangeOnAdd = false)
  {
    this.myLifetime = ((Lifetime) ref lifetime).CreateNested();
    this.Key = (IProperty<TEntryClass>) new Property<TEntryClass>(PropertyId<TEntryClass>.op_Implicit("OptionTable.Key"), initialKey, new bool?(true), (ILogger) null);
    if (acknowledgeChangeOnAdd)
      ISignalEx.Advise<PropertyChangedEventArgs<TEntryClass>>(this.Key.Change, lifetime, new Action(saveRequested.Fire));
    else
      IPropertySignalEx.Advise_NoAcknowledgement<TEntryClass>(this.Key.Change, lifetime, new Action(saveRequested.Fire));
    this.Value = (IProperty<TEntryValue>) new Property<TEntryValue>(PropertyId<TEntryValue>.op_Implicit("OptionTable.Value"), initialValue, new bool?(true), (ILogger) null);
    if (acknowledgeChangeOnAdd)
      ISignalEx.Advise<PropertyChangedEventArgs<TEntryValue>>(this.Value.Change, lifetime, new Action(saveRequested.Fire));
    else
      IPropertySignalEx.Advise_NoAcknowledgement<TEntryValue>(this.Value.Change, lifetime, new Action(saveRequested.Fire));
  }

  public void Terminate() => this.myLifetime.Terminate();
}
