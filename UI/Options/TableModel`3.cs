// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.TableModel`3
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Settings;
using JetBrains.Application.Threading.Tasks;
using JetBrains.Application.UI.Options;
using JetBrains.Collections;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
namespace JetBrains.IDE.UI.Options;

public class TableModel<TKeyClass, TEntryClass, TEntryValue>
{
  private readonly Lifetime myLifetime;
  [NotNull]
  private readonly OptionsSettingsSmartContext mySmartContext;
  [NotNull]
  private readonly FreeThreadedGroupingEvent mySaveRequested;
  [NotNull]
  private readonly Expression<Func<TKeyClass, IIndexedEntry<TEntryClass, TEntryValue>>> myLambdaExpression;

  public ListEvents<TableEntry<TEntryClass, TEntryValue>> Entries { get; }

  public IProperty<TableEntry<TEntryClass, TEntryValue>> SelectedEntry { get; }

  public TableModel(
    Lifetime lifetime,
    [NotNull] OptionsSettingsSmartContext smartContext,
    Expression<Func<TKeyClass, IIndexedEntry<TEntryClass, TEntryValue>>> lambdaExpression,
    string eventId = "SettingsPage.Event",
    Predicate<TableEntry<TEntryClass, TEntryValue>> filter = null)
  {
    this.myLifetime = lifetime;
    this.mySmartContext = smartContext;
    this.mySaveRequested = FreeThreadedGroupingEvent.FromCurrentDispatcher(lifetime, eventId, TimeSpan.FromMilliseconds(100.0), new Action(this.Save), (GroupingEventProlongation) 0);
    this.myLambdaExpression = lambdaExpression;
    IDictionary<object, object> dictionary = ((IContextBoundSettingsStore) this.mySmartContext).EnumIndexedValues(this.mySmartContext.Schema.GetIndexedEntry<TKeyClass, TEntryClass, TEntryValue>(this.myLambdaExpression), (IDictionary<SettingsKey, object>) null);
    List<TableEntry<TEntryClass, TEntryValue>> tableEntryList = new List<TableEntry<TEntryClass, TEntryValue>>(dictionary.Count);
    foreach (KeyValuePair<object, object> keyValuePair in (IEnumerable<KeyValuePair<object, object>>) dictionary)
    {
      object obj1;
      object obj2;
      JetKeyValuePair.Deconstruct<object, object>(keyValuePair, ref obj1, ref obj2);
      object obj3 = obj1;
      object obj4 = obj2;
      TableEntry<TEntryClass, TEntryValue> tableEntry = new TableEntry<TEntryClass, TEntryValue>(lifetime, this.mySaveRequested.Incoming, !(obj3 is TEntryClass entryClass) ? default (TEntryClass) : entryClass, !(obj4 is TEntryValue entryValue) ? default (TEntryValue) : entryValue);
      if (filter == null || filter(tableEntry))
        tableEntryList.Add(tableEntry);
    }
    this.Entries = new ListEvents<TableEntry<TEntryClass, TEntryValue>>("TableModel.Entries", (IList<TableEntry<TEntryClass, TEntryValue>>) tableEntryList, false);
    this.SelectedEntry = (IProperty<TableEntry<TEntryClass, TEntryValue>>) new Property<TableEntry<TEntryClass, TEntryValue>>("TableModel.SelectedEntry");
  }

  public TableEntry<TEntryClass, TEntryValue> GetNewEntry(
    TEntryClass defaultKey,
    TEntryValue defaultValue)
  {
    return new TableEntry<TEntryClass, TEntryValue>(this.myLifetime, this.mySaveRequested.Incoming, defaultKey, defaultValue);
  }

  public TableEntry<TEntryClass, TEntryValue> GetNewEntryWithAcknowledgement(
    TEntryClass defaultKey,
    TEntryValue defaultValue)
  {
    return new TableEntry<TEntryClass, TEntryValue>(this.myLifetime, this.mySaveRequested.Incoming, defaultKey, defaultValue, true);
  }

  public void RemoveSelectedEntry(int i)
  {
    this.Entries[i].Terminate();
    this.mySaveRequested.Incoming.Fire();
  }

  private void Save()
  {
    List<TableEntry<TEntryClass, TEntryValue>> list = EnumerableExJet.Distinct<TableEntry<TEntryClass, TEntryValue>, TEntryClass>((IEnumerable<TableEntry<TEntryClass, TEntryValue>>) this.Entries, (Func<TableEntry<TEntryClass, TEntryValue>, TEntryClass>) (v => v.Key.Value)).ToList<TableEntry<TEntryClass, TEntryValue>>();
    foreach (KeyValuePair<TEntryClass, TEntryValue> valuesFromSetting in this.GetValuesFromSettings())
    {
      TEntryClass entryClass;
      TEntryValue entryValue;
      JetKeyValuePair.Deconstruct<TEntryClass, TEntryValue>(valuesFromSetting, ref entryClass, ref entryValue);
      TEntryClass key = entryClass;
      if (list.FirstOrDefault<TableEntry<TEntryClass, TEntryValue>>((Func<TableEntry<TEntryClass, TEntryValue>, bool>) (e => e.Key.Value.Equals((object) key))) == null)
        SettingsStoreEx.RemoveIndexedValue<TKeyClass, TEntryClass, TEntryValue>((IContextBoundSettingsStore) this.mySmartContext, this.myLambdaExpression, key, (IDictionary<SettingsKey, object>) null);
    }
    foreach (TableEntry<TEntryClass, TEntryValue> tableEntry in list)
      SettingsStoreEx.SetIndexedValue<TKeyClass, TEntryClass, TEntryValue>((IContextBoundSettingsStore) this.mySmartContext, this.myLambdaExpression, tableEntry.Key.Value, tableEntry.Value.Value, (IDictionary<SettingsKey, object>) null);
  }

  private Dictionary<TEntryClass, TEntryValue> GetValuesFromSettings()
  {
    return ((IContextBoundSettingsStore) this.mySmartContext).EnumIndexedValues(this.mySmartContext.Schema.GetIndexedEntry<TKeyClass, TEntryClass, TEntryValue>(this.myLambdaExpression), (IDictionary<SettingsKey, object>) null).ToDictionary<KeyValuePair<object, object>, TEntryClass, TEntryValue>((Func<KeyValuePair<object, object>, TEntryClass>) (k => !(k.Key is TEntryClass) ? default (TEntryClass) : (TEntryClass) k.Key), (Func<KeyValuePair<object, object>, TEntryValue>) (v => !(v.Value is TEntryValue) ? default (TEntryValue) : (TEntryValue) v.Value));
  }
}
