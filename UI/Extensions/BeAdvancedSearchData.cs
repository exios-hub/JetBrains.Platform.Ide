// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeAdvancedSearchData
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public class BeAdvancedSearchData
{
  private LifetimeDefinition myLifetimeDefinition;

  public Property<string> SearchTextProperty { get; set; }

  public Property<int> AllItemsCounter { get; set; }

  public Property<string> OccurrencesCounters { get; set; }

  public Signal<int> PrevSignal { get; set; }

  public Property<bool> PrevAvailability { get; set; }

  public Signal<int> NextSignal { get; set; }

  public Property<bool> NextAvailability { get; set; }

  public int HighlightedIndex { get; set; }

  public int HighlightedIndexIndex { get; set; }

  public ListEvents<int> HighlightedIndices { get; set; }

  public BeAdvancedSearchData(Lifetime assemblyLifetime)
  {
    this.myLifetimeDefinition = ((Lifetime) ref assemblyLifetime).CreateNested();
    Lifetime lifetime = this.myLifetimeDefinition.Lifetime;
    this.SearchTextProperty = new Property<string>(lifetime, "BeControlsSearchProperty", "");
    this.AllItemsCounter = new Property<int>(lifetime, "BeControls.AllTreeGridItemsCounter", 0);
    this.OccurrencesCounters = new Property<string>("BeControls.OccurrencesCounters", "-/-");
    this.PrevSignal = new Signal<int>("BeControls.PrevSignal");
    this.PrevAvailability = new Property<bool>("BeControls.PrevAvailable");
    this.NextSignal = new Signal<int>("BeControls.NextSignal");
    this.NextAvailability = new Property<bool>("BeControls.NextAvailable");
    this.HighlightedIndex = -1;
    this.HighlightedIndexIndex = 0;
    this.HighlightedIndices = new ListEvents<int>(lifetime, "BeControls.HighlightedIndices");
    this.HighlightedIndices.AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<int>>) (args =>
    {
      this.OccurrencesCounters.Value = $"{((AddRemoveEventArgs<int>) args).Collection.Count}/{this.AllItemsCounter.Value}";
      this.PrevAvailability.Value = this.NextAvailability.Value = ((CollectionEvents<int>) this.HighlightedIndices).Count > 1;
    }));
  }

  public void LoadSearch(Lifetime lt, ListNodeProperties p, BeRichText textToHighlight)
  {
    int index = this.AllItemsCounter.Value++;
    string initialText = textToHighlight.GetText();
    Lifetime lifetime = ((Lifetime) ref lt).Intersect(this.myLifetimeDefinition.Lifetime);
    IPropertySignalEx.Advise_NoAcknowledgement<string>(this.SearchTextProperty.Change, lifetime, (Action<PropertyChangedEventArgs<string>>) (v =>
    {
      RichTextModel modelRichText = initialText.ToModelRichText();
      string searchText = v.New;
      textToHighlight.Text.Value = modelRichText.Highlight(searchText);
      if (StringUtil.IsNullOrEmpty(searchText) || !initialText.ToLower().Contains(searchText.ToLower()))
      {
        if (((CollectionEvents<int>) this.HighlightedIndices).Contains(index))
          ((CollectionEvents<int>) this.HighlightedIndices).Remove(index);
        p.Highlighted.Value = false;
      }
      else
      {
        if (p.Highlighted.Value)
          return;
        p.Highlighted.Value = true;
        ((CollectionEvents<int>) this.HighlightedIndices).Add(index);
      }
    }));
    this.PrevSignal.Advise(lifetime, (Action<int>) (i => p.Selected.Value = i == index));
    this.NextSignal.Advise(lifetime, (Action<int>) (i => p.Selected.Value = i == index));
    IPropertySignalEx.Advise_HasNew<bool>(p.Selected.Change, lifetime, (Action<PropertyChangedEventArgs<bool>>) (v =>
    {
      if (!v.New || !p.Highlighted.Value)
        return;
      this.HighlightedIndex = this.HighlightedIndices.IndexOf(index);
      this.PrevAvailability.Value = this.HighlightedIndex > 0;
      this.NextAvailability.Value = this.HighlightedIndex < ((CollectionEvents<int>) this.HighlightedIndices).Count - 1;
    }));
    ((Lifetime) ref lt).OnTermination((Action) (() =>
    {
      if (!((CollectionEvents<int>) this.HighlightedIndices).Contains(index))
        return;
      ((CollectionEvents<int>) this.HighlightedIndices).Remove(index);
    }));
  }
}
