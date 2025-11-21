// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.BeOptionsPageTableModel`4
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Settings;
using JetBrains.Application.Threading;
using JetBrains.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.IDE.UI.Extensions;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Threading;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable enable
namespace JetBrains.IDE.UI.Options;

public abstract class BeOptionsPageTableModel<T, TKeyClass, TEntryIndex, TEntryValue>
  where T : 
  #nullable disable
  TableModelEntry
  where TEntryIndex : class
  where TEntryValue : class
{
  protected readonly Lifetime myLifetime;
  private readonly IContextBoundSettingsStore myOptionsSettingsSmartContext;
  protected readonly IconHostBase myIconHost;
  public readonly IProperty<T> SelectedEntry;
  public IListEvents<T> Entries;
  protected readonly Expression<Func<TKeyClass, IIndexedEntry<TEntryIndex, TEntryValue>>> myExpression;
  private readonly GroupingEvent mySaveGroupingEvent;

  public Dictionary<SettingsKey, object> Mapping { get; }

  protected BeOptionsPageTableModel(
    Lifetime lifetime,
    IContextBoundSettingsStore optionsSettingsSmartContext,
    IconHostBase iconHost,
    Expression<Func<TKeyClass, IIndexedEntry<TEntryIndex, TEntryValue>>> expression,
    IThreading threading)
  {
    this.myLifetime = lifetime;
    this.myOptionsSettingsSmartContext = optionsSettingsSmartContext;
    this.myIconHost = iconHost;
    this.myExpression = expression;
    this.mySaveGroupingEvent = threading.GroupingEvents[(Rgc) -1].CreateEvent(lifetime, "OptionsPageTableModel.EntryChangedGrouped", TimeSpan.FromMilliseconds(100.0), new Action(this.OnChange));
    this.LoadEntries(lifetime);
    ICollectionSignalEx.Advise_NoAcknowledgement<T>(((IReadonlyListEvents<T>) this.Entries).AddRemove, lifetime, (Action<AddRemoveIndexEventArgs<T>>) (s =>
    {
      T result = ((EventArgs<T>) s).Value;
      AddRemove action = ((AddRemoveEventArgs<T>) s).Action;
      if (action != null)
      {
        if (action != 1)
          throw new ArgumentOutOfRangeException();
        this.RemoveEntry(this.GetSettingsEntry(result).key);
      }
      else
        this.AddEntry(this.GetSettingsEntry(result));
    }));
    this.SelectedEntry = (IProperty<T>) new Property<T>(lifetime, PropertyId<T>.op_Implicit("OptionsPageTableModel.SelectedEntry"), default (T), new bool?(true), (ILogger) null);
  }

  private void AddEntry((TEntryIndex key, TEntryValue value) settingsEntry)
  {
    SettingsStoreEx.SetIndexedValue<TKeyClass, TEntryIndex, TEntryValue>(this.myOptionsSettingsSmartContext, this.myExpression, settingsEntry.key, settingsEntry.value, (IDictionary<SettingsKey, object>) this.Mapping);
  }

  private void RemoveEntry(TEntryIndex key)
  {
    if (!this.GetCurrentValues().Any<KeyValuePair<object, object>>((Func<KeyValuePair<object, object>, bool>) (e => e.Key.Equals((object) key))))
      return;
    SettingsStoreEx.RemoveIndexedValue<TKeyClass, TEntryIndex, TEntryValue>(this.myOptionsSettingsSmartContext, this.myExpression, key, (IDictionary<SettingsKey, object>) this.Mapping);
  }

  protected abstract (TEntryIndex key, TEntryValue value) GetSettingsEntry(T result);

  private void LoadEntries(Lifetime lifetime)
  {
    List<T> list = this.GetCurrentValues().Select<KeyValuePair<object, object>, T>((Func<KeyValuePair<object, object>, T>) (v => this.GetEntryFromSettings(this.mySaveGroupingEvent, (v.Key, v.Value)))).ToList<T>();
    this.Entries = (IListEvents<T>) new ListEvents<T>(lifetime, "OptionsPageTableModel.Entries", (IList<T>) list, false);
  }

  private IDictionary<object, object> GetCurrentValues()
  {
    return this.myOptionsSettingsSmartContext.EnumIndexedValues(this.myOptionsSettingsSmartContext.Schema.GetIndexedEntry<TKeyClass, TEntryIndex, TEntryValue>(this.myExpression), (IDictionary<SettingsKey, object>) this.Mapping);
  }

  public virtual BeControl GetTableWithToolbar(BeDock dock = BeDock.RIGHT, string[] columnsAndSizes = null)
  {
    return this.CustomizeToolbar(this.SelectedEntry.GetBeSingleSelectionListWithToolbar<T>(this.Entries, this.myLifetime, (PresentListLine<T>) ((entryLt, entry, properties) => entry.GetPresentation((IIconHost) this.myIconHost, entryLt)), (IIconHost) this.myIconHost, columnsAndSizes, dock: dock));
  }

  protected virtual BeControl CustomizeToolbar(BeToolbar list)
  {
    return (BeControl) list.AddButtonWithListAction<T>(BeListAddAction.ADD, (Func<int, T>) (i => this.CreateNewEntry(this.mySaveGroupingEvent))).AddButtonWithListAction<T>(BeListAction.REMOVE, (Action<int>) (i => ((IList<T>) this.Entries).RemoveAt(i)));
  }

  protected virtual void OnChange()
  {
    IDictionary<object, object> currentValues = this.GetCurrentValues();
    List<(TEntryIndex, TEntryValue)> list = ((IEnumerable<T>) this.Entries).Select<T, (TEntryIndex, TEntryValue)>(new Func<T, (TEntryIndex, TEntryValue)>(this.GetSettingsEntry)).ToList<(TEntryIndex, TEntryValue)>();
    foreach (KeyValuePair<object, object> keyValuePair in (IEnumerable<KeyValuePair<object, object>>) currentValues)
    {
      object obj1;
      object obj2;
      JetKeyValuePair.Deconstruct<object, object>(keyValuePair, ref obj1, ref obj2);
      object obj3 = obj1;
      object obj4 = obj2;
      if (!list.Contains((obj3 as TEntryIndex, obj4 as TEntryValue)))
        SettingsStoreEx.RemoveIndexedValue<TKeyClass, TEntryIndex, TEntryValue>(this.myOptionsSettingsSmartContext, this.myExpression, (TEntryIndex) obj3, (IDictionary<SettingsKey, object>) this.Mapping);
    }
    foreach ((TEntryIndex, TEntryValue) tuple in list)
      SettingsStoreEx.SetIndexedValue<TKeyClass, TEntryIndex, TEntryValue>(this.myOptionsSettingsSmartContext, this.myExpression, tuple.Item1, tuple.Item2, (IDictionary<SettingsKey, object>) null);
  }

  public abstract T CreateNewEntry(GroupingEvent saveGroupingEvent);

  public abstract T GetEntryFromSettings(
    GroupingEvent saveGroupingEvent,
    (object key, object value) settingsEntry);
}
