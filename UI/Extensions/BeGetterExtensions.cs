// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeGetterExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.UI.Extensions;

public static class BeGetterExtensions
{
  /// <summary>
  /// Get control of given type with given name. If no element found - exception is thrown
  /// If element is inside list - may work inconsistent.
  /// </summary>
  /// <param name="parent" />
  /// <param name="name">Id of element</param>
  /// <typeparam name="T">Type of element</typeparam>
  /// <returns>Element</returns>
  [NotNull]
  public static 
  #nullable disable
  T GetBeControlById<T>(this BeControl parent, string name) where T : BeControl
  {
    T beControlById = parent.TryGetBeControlById<T>(name);
    if ((object) beControlById != null)
      return beControlById;
    Type type = ((object) parent).GetType();
    throw new Assertion.AssertionException($"Control of type {typeof (T).Name} with name {name} doesnt exist in {type.Name}");
  }

  /// <summary>
  /// Get control of given type with given name. If no element found returns null
  /// If element is inside list - may work inconsistent.
  /// </summary>
  /// <param name="parent" />
  /// <param name="name">Id of element</param>
  /// <typeparam name="T">Type of element</typeparam>
  /// <returns>Element</returns>
  public static T TryGetBeControlById<T>(this BeControl parent, string name) where T : BeControl
  {
    BeControl beControlById = parent.Descendants().FirstOrDefault<BeControl>((Func<BeControl, bool>) (c => ((IReadonlyProperty<string>) c.ControlId).Maybe.HasValue && ((IReadonlyProperty<string>) c.ControlId).Maybe.Value == name));
    if (beControlById == null)
      return default (T);
    object obj1 = (object) (beControlById as T);
    object obj2 = obj1;
    bool flag;
    JetNotNullConditionalInterpolatedStringHandler interpolatedStringHandler = new JetNotNullConditionalInterpolatedStringHandler(34, 2, obj1, ref flag);
    if (flag)
    {
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("Type of named control is not ");
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted(nameof (T));
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" but ");
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted(((object) parent).GetType().Name);
    }
    ref JetNotNullConditionalInterpolatedStringHandler local = ref interpolatedStringHandler;
    Assertion.AssertNotNull(obj2, ref local);
    return (T) beControlById;
  }

  public static IEnumerable<BeControl> Descendants(this BeControl @this)
  {
    yield return @this;
    switch (@this)
    {
      case BeGrid beGrid:
        if (((IReadonlyProperty<List<BeGridElement>>) beGrid.Items).Maybe.ValueOrDefault == null)
          yield break;
        foreach (BeGridElement beGridElement in beGrid.Items.Value)
        {
          foreach (BeControl descendant in beGridElement.Content.Descendants())
            yield return descendant;
        }
        break;
      case BeSpanGrid beSpanGrid:
        List<BeSpanRowElement> valueOrDefault1 = ((IReadonlyProperty<List<BeSpanRowElement>>) beSpanGrid.Items).Maybe.ValueOrDefault;
        if (valueOrDefault1 != null)
        {
          foreach (BeSpanRowElement beSpanRowElement in valueOrDefault1)
          {
            List<BeSpanColumnElement> valueOrDefault2 = ((IReadonlyProperty<List<BeSpanColumnElement>>) beSpanRowElement.Content).Maybe.ValueOrDefault;
            if (valueOrDefault2 != null)
            {
              foreach (BeSpanColumnElement spanColumnElement in valueOrDefault2)
              {
                foreach (BeControl descendant in spanColumnElement.Content.Content.Descendants())
                  yield return descendant;
              }
            }
          }
          break;
        }
        break;
      case BeTabbedControl beTabbedControl:
        foreach (BeControl beControl in ((IEnumerable<BeTab>) beTabbedControl.Tabs).SelectMany<BeTab, BeControl>((Func<BeTab, IEnumerable<BeControl>>) (tab => tab.Content.Descendants())))
          yield return beControl;
        break;
      case BeCollapsiblePanel collapsiblePanel:
        foreach (BeControl descendant in collapsiblePanel.Content.Descendants())
          yield return descendant;
        break;
      case BeDialog beDialog:
        foreach (BeControl descendant in beDialog.Content.Value.Descendants())
          yield return descendant;
        break;
      case BeScrollablePanel beScrollablePanel:
        foreach (BeControl descendant in beScrollablePanel.Content.Descendants())
          yield return descendant;
        break;
      case BeStyleControl beStyleControl:
        foreach (BeControl descendant in beStyleControl.Content.Descendants())
          yield return descendant;
        break;
      case BeToolbar toolbar:
        foreach (BeControl beControl in toolbar.PrimaryLeftItems.Value.SelectMany<BeControl, BeControl>((Func<BeControl, IEnumerable<BeControl>>) (item => item.Descendants())))
          yield return beControl;
        foreach (BeControl beControl in toolbar.PrimaryRightItems.Value.SelectMany<BeControl, BeControl>((Func<BeControl, IEnumerable<BeControl>>) (item => item.Descendants())))
          yield return beControl;
        break;
      case BeTreeGrid beTreeGrid:
        foreach (BeControl beControl in ((IEnumerable<BeTreeGridLine>) beTreeGrid.FakeRoot.Children).SelectMany<BeTreeGridLine, BeControl>((Func<BeTreeGridLine, IEnumerable<BeControl>>) (child => child.Descendants())))
          yield return beControl;
        break;
      case BeSplitControl splitControl:
        foreach (BeControl descendant in splitControl.FirstPanel.Descendants())
          yield return descendant;
        foreach (BeControl descendant in splitControl.SecondPanel.Descendants())
          yield return descendant;
        break;
      case BeTreeGridLine treeGridLine:
        foreach (BeControl columnElement in treeGridLine.ColumnElements)
        {
          foreach (BeControl descendant in columnElement.Descendants())
            yield return descendant;
        }
        foreach (BeControl child in (IEnumerable<BeTreeGridLine>) treeGridLine.Children)
        {
          foreach (BeControl descendant in child.Descendants())
            yield return descendant;
        }
        break;
      case BeComboBox beComboBox:
        foreach (BeControl beControl in (IEnumerable<BeControl>) beComboBox.Values)
          yield return beControl;
        break;
      case BeMenuItem menuItem:
        yield return menuItem.Header.Value;
        foreach (BeControl beControl in menuItem.InnerMenuItems.Value)
          yield return beControl;
        break;
    }
    toolbar = (BeToolbar) null;
    splitControl = (BeSplitControl) null;
    treeGridLine = (BeTreeGridLine) null;
    menuItem = (BeMenuItem) null;
  }

  /// <summary>
  /// Get control descendants of given type. If parent type equals given type parent is returned too.
  /// If parent contains any lists - may work inconsistent/
  /// </summary>
  /// <param name="parent"></param>
  /// <typeparam name="T">Type of children</typeparam>
  /// <returns>List of children</returns>
  [NotNull]
  public static IEnumerable<T> Descendants<T>(this BeControl parent) where T : BeControl
  {
    return parent.Descendants().OfType<T>();
  }

  public static void DescendantsListEvents(
    this BeControl @this,
    Lifetime lifetime,
    IListEvents<BeControl> listEvents)
  {
    ((ICollection<BeControl>) listEvents).Add(@this);
    if (@this is BeGrid beGrid)
    {
      if (((IReadonlyProperty<List<BeGridElement>>) beGrid.Items).Maybe.ValueOrDefault == null)
        return;
      foreach (BeGridElement beGridElement in beGrid.Items.Value)
        beGridElement.Content.DescendantsListEvents(lifetime, listEvents);
    }
    if (@this is BeSpanGrid beSpanGrid)
    {
      List<BeSpanRowElement> valueOrDefault1 = ((IReadonlyProperty<List<BeSpanRowElement>>) beSpanGrid.Items).Maybe.ValueOrDefault;
      if (valueOrDefault1 != null)
      {
        foreach (BeSpanRowElement beSpanRowElement in valueOrDefault1)
        {
          List<BeSpanColumnElement> valueOrDefault2 = ((IReadonlyProperty<List<BeSpanColumnElement>>) beSpanRowElement.Content).Maybe.ValueOrDefault;
          if (valueOrDefault2 != null)
          {
            foreach (BeSpanColumnElement spanColumnElement in valueOrDefault2)
              spanColumnElement.Content.Content.DescendantsListEvents(lifetime, listEvents);
          }
        }
      }
    }
    if (@this is BeTabbedControl beTabbedControl)
      AdviseAddRemove<BeTab>(beTabbedControl.Tabs, (Func<BeTab, BeControl>) (t => t.Content));
    if (@this is BeCollapsiblePanel collapsiblePanel)
    {
      foreach (BeControl descendant in collapsiblePanel.Content.Descendants())
        ((ICollection<BeControl>) listEvents).Add(descendant);
    }
    if (@this is BeScrollablePanel beScrollablePanel)
      beScrollablePanel.Content.DescendantsListEvents(lifetime, listEvents);
    if (@this is BeDialog beDialog)
      beDialog.Content.Value.DescendantsListEvents(lifetime, listEvents);
    if (@this is BeStyleControl beStyleControl)
      beStyleControl.Content.DescendantsListEvents(lifetime, listEvents);
    if (@this is BeToolbar beToolbar)
    {
      foreach (BeControl this1 in beToolbar.PrimaryLeftItems.Value)
        this1.DescendantsListEvents(lifetime, listEvents);
      foreach (BeControl this2 in beToolbar.PrimaryRightItems.Value)
        this2.DescendantsListEvents(lifetime, listEvents);
    }
    if (@this is BeTreeGrid beTreeGrid)
      AdviseAddRemove<BeTreeGridLine>(beTreeGrid.FakeRoot.Children, (Func<BeTreeGridLine, BeControl>) (t => (BeControl) t));
    if (@this is BeSplitControl beSplitControl)
    {
      beSplitControl.FirstPanel.DescendantsListEvents(lifetime, listEvents);
      beSplitControl.SecondPanel.DescendantsListEvents(lifetime, listEvents);
    }
    if (!(@this is BeTreeGridLine beTreeGridLine))
      return;
    foreach (BeControl columnElement in beTreeGridLine.ColumnElements)
      columnElement.DescendantsListEvents(lifetime, listEvents);
    AdviseAddRemove<BeTreeGridLine>(beTreeGridLine.Children, (Func<BeTreeGridLine, BeControl>) (t => (BeControl) t));

    void AdviseAddRemove<TControl>(
      IViewableList<TControl> property,
      Func<TControl, BeControl> getContent)
      where TControl : BeControl
    {
      ReactiveEx.AdviseAddRemove<TControl>(property, lifetime, (Action<AddRemove, int, TControl>) ((@event, _, control) =>
      {
        if (@event != null)
        {
          if (@event != 1)
            return;
          foreach (BeControl beControl in getContent(control).Descendants().Where<BeControl>(new Func<BeControl, bool>(((ICollection<BeControl>) listEvents).Contains)))
            ((ICollection<BeControl>) listEvents).Remove(beControl);
        }
        else
          getContent(control).DescendantsListEvents(lifetime, listEvents);
      }));
    }
  }

  public static IEnumerable<BeTreeGridLine> Subtree(this BeTreeGridLine root)
  {
    yield return root;
    if (root != null)
    {
      foreach (BeTreeGridLine child in (IEnumerable<BeTreeGridLine>) root.Children)
      {
        foreach (BeTreeGridLine beTreeGridLine in child.Subtree())
          yield return beTreeGridLine;
      }
    }
  }

  public static IEnumerable<BeTreeGridLine> AllLines(this BeTreeGrid tree)
  {
    foreach (BeTreeGridLine child in (IEnumerable<BeTreeGridLine>) tree.FakeRoot.Children)
    {
      foreach (BeTreeGridLine beTreeGridLine in child.Subtree())
        yield return beTreeGridLine;
    }
  }

  public static BeTreeGridLine TryGetElementByIndex(this BeTreeGrid tree, int index)
  {
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    return tree.AllLines().Select<BeTreeGridLine, Pair<BeTreeGridLine, int>>(BeGetterExtensions.\u003C\u003EO.\u003C0\u003E__Of ?? (BeGetterExtensions.\u003C\u003EO.\u003C0\u003E__Of = new Func<BeTreeGridLine, int, Pair<BeTreeGridLine, int>>(Pair.Of<BeTreeGridLine, int>))).FirstOrDefault<Pair<BeTreeGridLine, int>>((Func<Pair<BeTreeGridLine, int>, bool>) (pair => pair.Second == index)).First;
  }
}
