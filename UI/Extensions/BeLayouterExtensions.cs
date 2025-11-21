// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeLayouterExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using JetBrains.Util.Extension;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeLayouterExtensions
{
  /// <summary>
  ///   Get one-dimension directional grid control with initial elements inside with auto sizes
  /// </summary>
  /// <param name="initial">elements to add into grid</param>
  /// <param name="orientation">Direction of grid</param>
  /// <returns>New grid control</returns>
  [CoveredInTest]
  public static BeGrid GetGrid(this IEnumerable<BeControl> initial, GridOrientation orientation = GridOrientation.Vertical)
  {
    return BeControls.GetEmptyGrid(orientation).AddElements(CollectionUtil.AsArray<BeControl>(initial));
  }

  /// <summary>
  ///   Get one-dimension directional grid control with initial elements inside with specified sizes
  /// </summary>
  /// <param name="initial">elements to add into grid with sizes</param>
  /// <param name="orientation">Direction of grid</param>
  /// <returns>New grid control</returns>
  [CoveredInTest]
  public static BeGrid GetGrid(
    this IEnumerable<(BeControl, BeSizingType)> initial,
    GridOrientation orientation = GridOrientation.Vertical)
  {
    return BeControls.GetEmptyGrid(orientation).AddElements(CollectionUtil.AsArray<(BeControl, BeSizingType)>(initial));
  }

  /// <summary>Adds this control into grid with auto-size</summary>
  /// <param name="control" />
  /// <param name="orientation">Direction of grid</param>
  /// <returns>New grid control</returns>
  public static BeGrid InAutoGrid(this BeControl control, GridOrientation orientation = GridOrientation.Vertical)
  {
    return control.InGrid(orientation);
  }

  /// <summary>Adds this control into grid with specified size</summary>
  /// <param name="control" />
  /// <param name="orientation">Direction of grid</param>
  /// <param name="size"></param>
  /// <param name="intercellSpacing"></param>
  /// <returns>New grid control</returns>
  [CoveredInTest]
  public static BeGrid InGrid(
    this BeControl control,
    GridOrientation orientation = GridOrientation.Vertical,
    BeSizingType size = BeSizingType.Fit,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    return BeControls.GetEmptyGrid(orientation, intercellSpacing).AddElement(control, size);
  }

  /// <summary>Adds given elements into grid with specified size</summary>
  /// <param name="grid" />
  /// <param name="controls" />
  /// <returns>Same grid</returns>
  [NotNull]
  [CoveredInTest]
  public static BeGrid AddElements(
    [NotNull] this BeGrid grid,
    params (BeControl control, BeSizingType size)[] controls)
  {
    BeLayouterExtensions.AddElements(grid, ((IEnumerable<(BeControl, BeSizingType)>) controls).Select<(BeControl, BeSizingType), BeGridElement>((Func<(BeControl, BeSizingType), BeGridElement>) (control => control.control.GetBeGridElement(control.size))));
    return grid;
  }

  /// <summary>Adds given elements into grid with specified size</summary>
  /// <param name="grid" />
  /// <param name="controls" />
  /// <returns>Same grid</returns>
  [NotNull]
  [CoveredInTest]
  public static BeGrid AddElements(
    [NotNull] this BeGrid grid,
    params (BeControl control, BeSizingType size, int multiplier)[] controls)
  {
    BeLayouterExtensions.AddElements(grid, ((IEnumerable<(BeControl, BeSizingType, int)>) controls).Select<(BeControl, BeSizingType, int), BeGridElement>((Func<(BeControl, BeSizingType, int), BeGridElement>) (control => control.control.GetBeGridElement(control.size, control.multiplier))));
    return grid;
  }

  /// <summary>Adds elements to grid with auto size</summary>
  [CoveredInTest]
  public static BeGrid AddElements(this BeGrid grid, params BeControl[] controls)
  {
    BeLayouterExtensions.AddElements(grid, ((IEnumerable<BeControl>) ArrayUtil.WhereNotNull<BeControl>(controls)).Select<BeControl, BeGridElement>((Func<BeControl, BeGridElement>) (control => control.GetBeGridElement())));
    return grid;
  }

  private static void AddElements(BeGrid grid, IEnumerable<BeGridElement> beGridElements)
  {
    List<BeGridElement> list = (((IReadonlyProperty<List<BeGridElement>>) grid.Items).Maybe.HasValue ? (IEnumerable<BeGridElement>) grid.Items.Value : Enumerable.Empty<BeGridElement>()).Concat<BeGridElement>(beGridElements).ToList<BeGridElement>();
    grid.Items.Value = list;
  }

  /// <summary>
  /// Adds element to new row into directional simple grid with specified size(auto\*)
  /// </summary>
  [CoveredInTest]
  public static BeGrid AddElement(
    this BeGrid grid,
    BeControl control,
    BeSizingType size = BeSizingType.Fit,
    BeAlignment alignment = BeAlignment.JustifiedDefault)
  {
    BeLayouterExtensions.AddElements(grid, (IEnumerable<BeGridElement>) new BeGridElement[1]
    {
      control.GetBeGridElement(size, alignment: alignment)
    });
    return grid;
  }

  public static BeGridElement GetBeGridElement(
    this BeControl control,
    BeSizingType size = BeSizingType.Fit,
    int multiplier = 1,
    BeAlignment alignment = BeAlignment.JustifiedDefault)
  {
    return control.GetBeGridElement(BeControls.GetUnitSize(size, multiplier), alignment);
  }

  public static BeGridElement GetBeGridElement(
    this BeControl control,
    BeUnitSize size,
    BeAlignment alignment = BeAlignment.JustifiedDefault)
  {
    return new BeGridElement(control, size, alignment);
  }

  /// <summary>
  /// Replaces all elements inside grid with given element with specified size
  /// </summary>
  /// <returns>Same grid</returns>
  public static BeGrid SetElement(this BeGrid grid, BeControl control, BeSizingType size = BeSizingType.Fill)
  {
    if (((IReadonlyProperty<List<BeGridElement>>) grid.Items).Maybe.HasValue)
      grid.Items.Value.Clear();
    List<BeGridElement> beGridElementList = new List<BeGridElement>()
    {
      control.GetBeGridElement(size)
    };
    grid.Items.Value = beGridElementList;
    return grid;
  }

  private static BeMutableGrid Add(
    this BeMutableGrid grid,
    IEnumerable<BeGridElement> beGridElements)
  {
    CollectionUtil.AddRange<BeGridElement, BeGridElement>((ICollection<BeGridElement>) grid.Items, beGridElements);
    return grid;
  }

  public static BeMutableGrid Add(
    this BeMutableGrid grid,
    params (BeControl control, BeSizingType size)[] elements)
  {
    CollectionUtil.AddRange<BeGridElement, BeGridElement>((ICollection<BeGridElement>) grid.Items, ((IEnumerable<(BeControl, BeSizingType)>) elements).Select<(BeControl, BeSizingType), BeGridElement>((Func<(BeControl, BeSizingType), BeGridElement>) (control => control.control.GetBeGridElement(control.size))));
    return grid;
  }

  public static BeMutableGrid Add(this BeMutableGrid grid, BeControl control, BeSizingType size = BeSizingType.Fit)
  {
    return grid.Add((control, size));
  }

  public static BeMutableGrid Insert(
    this BeMutableGrid grid,
    params (BeControl control, BeSizingType size, int index)[] elements)
  {
    foreach ((BeControl control, BeSizingType size, int index) in elements)
      ((IList<BeGridElement>) grid.Items).Insert(index, control.GetBeGridElement(size));
    return grid;
  }

  public static BeMutableGrid Insert(
    this BeMutableGrid grid,
    BeControl control,
    BeSizingType size = BeSizingType.Fit,
    int index = -1)
  {
    return grid.Insert((control, size, index));
  }

  public static BeMutableGrid Remove(this BeMutableGrid grid, params int[] indices)
  {
    foreach (int index in indices)
      ((IList<BeGridElement>) grid.Items).RemoveAt(index);
    return grid;
  }

  private static BeMutableSpanGrid Add(
    this BeMutableSpanGrid grid,
    IEnumerable<BeSpanRowElement> beGridElements)
  {
    CollectionUtil.AddRange<BeSpanRowElement, BeSpanRowElement>((ICollection<BeSpanRowElement>) grid.Items, beGridElements);
    return grid;
  }

  private static BeMutableSpanGrid Insert(
    this BeMutableSpanGrid grid,
    IEnumerable<(BeSpanRowElement element, int index)> beRowElements,
    int index = 0)
  {
    foreach ((BeSpanRowElement element, int num) in beRowElements)
      grid.Insert(element, num);
    return grid;
  }

  private static BeMutableSpanGrid Insert(
    this BeMutableSpanGrid grid,
    BeSpanRowElement element,
    int i)
  {
    ((IList<BeSpanRowElement>) grid.Items).Insert(i, element);
    return grid;
  }

  private static BeMutableSpanGrid Insert(
    this BeMutableSpanGrid grid,
    IEnumerable<BeSpanRowElement> beRowElements,
    int index = 0)
  {
    if (!(beRowElements is BeSpanRowElement[] beSpanRowElementArray))
      beSpanRowElementArray = beRowElements.ToArray<BeSpanRowElement>();
    BeSpanRowElement[] source = beSpanRowElementArray;
    for (int index1 = 0; index1 < ((IEnumerable<BeSpanRowElement>) source).Count<BeSpanRowElement>(); ++index1)
      grid.Insert(source[index1], index + index1);
    return grid;
  }

  public static BeMutableSpanGrid Remove(this BeMutableSpanGrid grid, params int[] indices)
  {
    foreach (int index in indices)
      grid.Remove(index);
    return grid;
  }

  public static BeMutableSpanGrid Remove(this BeMutableSpanGrid grid, int index)
  {
    ((IList<BeSpanRowElement>) grid.Items).RemoveAt(index);
    return grid;
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with size and span</param>
  /// <returns>Same span grid control</returns>
  public static BeMutableSpanGrid AddToNewRow(
    this BeMutableSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params (BeControl control, BeSizingType size, int span)[] elements)
  {
    for (int index = 0; index < elements.Length; ++index)
    {
      (BeControl control, BeSizingType size, int span) element = elements[index];
      control = index == 0 ? control.AddToNewRow(element.control, element.size, element.span, rowSize, expandGrid) : control.AddToLastRow(element.control, element.size, element.span, expandGrid);
    }
    return control;
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with span</param>
  /// <returns>Same span grid control</returns>
  public static BeMutableSpanGrid AddToNewRow(
    this BeMutableSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params (BeControl, BeSizingType)[] elements)
  {
    return control.AddToNewRow(rowSize, expandGrid, ((IEnumerable<(BeControl, BeSizingType)>) elements).Select<(BeControl, BeSizingType), (BeControl, BeSizingType, int)>((Func<(BeControl, BeSizingType), (BeControl, BeSizingType, int)>) (e => (e.Item1, e.Item2, 1))).ToArray<(BeControl, BeSizingType, int)>());
  }

  public static BeMutableSpanGrid AddAutoToNewRow(
    this BeMutableSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params BeControl[] elements)
  {
    return control.AddToNewRow(rowSize, expandGrid, ((IEnumerable<BeControl>) elements).Select<BeControl, (BeControl, BeSizingType, int)>((Func<BeControl, (BeControl, BeSizingType, int)>) (e => (e, BeSizingType.Fit, 1))).ToArray<(BeControl, BeSizingType, int)>());
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with span</param>
  /// <returns>Same span grid control</returns>
  public static BeMutableSpanGrid AddToNewRow(
    this BeMutableSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params (BeControl, int)[] elements)
  {
    return control.AddToNewRow(rowSize, expandGrid, ((IEnumerable<(BeControl, int)>) elements).Select<(BeControl, int), (BeControl, BeSizingType, int)>((Func<(BeControl, int), (BeControl, BeSizingType, int)>) (e =>
    {
      (BeControl, int) tuple = e;
      return (tuple.Item1, BeSizingType.Fill, tuple.Item2);
    })).ToArray<(BeControl, BeSizingType, int)>());
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with span</param>
  /// <returns>Same span grid control</returns>
  public static BeMutableSpanGrid AddToNewRow(
    this BeMutableSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params BeControl[] elements)
  {
    return control.AddToNewRow(rowSize, expandGrid, ((IEnumerable<BeControl>) elements).Select<BeControl, (BeControl, BeSizingType, int)>((Func<BeControl, (BeControl, BeSizingType, int)>) (e => (e, BeSizingType.Fill, 1))).ToArray<(BeControl, BeSizingType, int)>());
  }

  public static BeMutableSpanGrid InsertRow(
    this BeMutableSpanGrid spanGrid,
    int rowIndex,
    BeSizingType rowSize,
    bool expandGrid,
    params (BeControl control, BeSizingType size, int span)[] elements)
  {
    BeSpanRowElement element = new BeSpanRowElement(new BeUnitSize(rowSize));
    foreach ((BeControl control, BeSizingType size, int span) in elements)
    {
      BeControl newElement = control;
      int elementSize = (int) size;
      int columnSpan = span < 0 ? spanGrid.Columns.Count : span;
      int num = expandGrid ? 1 : 0;
      BeSizingType beSizingType = rowSize;
      int intercellSpacing = (int) spanGrid.IntercellSpacing;
      BeSpanRowElement rowElement = element;
      int rowSize1 = (int) beSizingType;
      BeLayouterExtensions.PrepareRows(newElement, (BeSizingType) elementSize, columnSpan, num != 0, (BeMarginType) intercellSpacing, rowElement, (BeSizingType) rowSize1);
    }
    return spanGrid.Insert(element, rowIndex);
  }

  public static BeMutableSpanGrid InsertRow(
    this BeMutableSpanGrid spanGrid,
    BeControl columnElement,
    BeSizingType elementSize = BeSizingType.Fill,
    int columnSpan = -1,
    BeSizingType rowSize = BeSizingType.Fit,
    bool expandGrid = true,
    int rowIndex = -1)
  {
    BeControl newElement = columnElement;
    int elementSize1 = (int) elementSize;
    int columnSpan1 = columnSpan < 0 ? spanGrid.Columns.Count : columnSpan;
    int num = expandGrid ? 1 : 0;
    BeSizingType beSizingType = rowSize;
    int intercellSpacing = (int) spanGrid.IntercellSpacing;
    int rowSize1 = (int) beSizingType;
    IEnumerable<BeSpanRowElement> beRowElements = BeLayouterExtensions.PrepareRows(newElement, (BeSizingType) elementSize1, columnSpan1, num != 0, (BeMarginType) intercellSpacing, rowSize: (BeSizingType) rowSize1);
    return spanGrid.Insert(beRowElements, rowIndex);
  }

  public static BeMutableSpanGrid ReplaceRow(
    this BeMutableSpanGrid spanGrid,
    BeControl columnElement,
    int rowIndex,
    BeSizingType elementSize = BeSizingType.Fill,
    int columnSpan = -1,
    BeSizingType rowSize = BeSizingType.Fit,
    bool expandGrid = true)
  {
    spanGrid.Remove(rowIndex);
    BeControl newElement = columnElement;
    int elementSize1 = (int) elementSize;
    int columnSpan1 = columnSpan < 0 ? spanGrid.Columns.Count : columnSpan;
    int num = expandGrid ? 1 : 0;
    BeSizingType beSizingType = rowSize;
    int intercellSpacing = (int) spanGrid.IntercellSpacing;
    int rowSize1 = (int) beSizingType;
    IEnumerable<BeSpanRowElement> beRowElements = BeLayouterExtensions.PrepareRows(newElement, (BeSizingType) elementSize1, columnSpan1, num != 0, (BeMarginType) intercellSpacing, rowSize: (BeSizingType) rowSize1);
    return spanGrid.Insert(beRowElements, rowIndex);
  }

  /// <summary>
  /// Adds given element to layout control to new row with specified size(*\auto) and column span.
  /// May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="spanGrid">Layout control</param>
  /// <param name="columnElement" />
  /// <param name="columnSpan">Number of columns for this element to fill. If less than zero - all available columns</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elementSize">*/auto</param>
  /// <returns>Same span grid control</returns>
  public static BeMutableSpanGrid AddToNewRow(
    this BeMutableSpanGrid spanGrid,
    BeControl columnElement,
    BeSizingType elementSize = BeSizingType.Fill,
    int columnSpan = -1,
    BeSizingType rowSize = BeSizingType.Fit,
    bool expandGrid = true)
  {
    BeControl newElement = columnElement;
    int elementSize1 = (int) elementSize;
    int columnSpan1 = columnSpan < 0 ? spanGrid.Columns.Count : columnSpan;
    int num = expandGrid ? 1 : 0;
    BeSizingType beSizingType = rowSize;
    int intercellSpacing = (int) spanGrid.IntercellSpacing;
    int rowSize1 = (int) beSizingType;
    IEnumerable<BeSpanRowElement> beGridElements = BeLayouterExtensions.PrepareRows(newElement, (BeSizingType) elementSize1, columnSpan1, num != 0, (BeMarginType) intercellSpacing, rowSize: (BeSizingType) rowSize1);
    return spanGrid.Add(beGridElements);
  }

  private static IEnumerable<BeSpanRowElement> PrepareRows(
    BeControl newElement,
    BeSizingType elementSize,
    int columnSpan,
    bool expandGrid,
    BeMarginType intercellSpacing,
    BeSpanRowElement rowElement = null,
    BeSizingType rowSize = BeSizingType.Fit)
  {
    List<BeSpanRowElement> beSpanRowElementList = new List<BeSpanRowElement>();
    if (rowElement == null)
      rowElement = new BeSpanRowElement(new BeUnitSize(rowSize));
    List<BeSpanColumnElement> rdGridElements = ((IReadonlyProperty<List<BeSpanColumnElement>>) rowElement.Content).Maybe.ValueOrDefault ?? new List<BeSpanColumnElement>();
    BeSpanColumnElement beSpanColumnElement = new BeSpanColumnElement(newElement.GetBeGridElement(elementSize), columnSpan);
    if (!expandGrid)
    {
      rdGridElements.Add(beSpanColumnElement);
    }
    else
    {
      switch (newElement)
      {
        case BeGrid beGrid:
          List<BeGridElement> valueOrDefault = ((IReadonlyProperty<List<BeGridElement>>) beGrid.Items).Maybe.ValueOrDefault;
          if (!((IReadonlyProperty<List<BeGridElement>>) beGrid.Items).Maybe.HasValue)
            return (IEnumerable<BeSpanRowElement>) beSpanRowElementList;
          if (beGrid.Orientation == GridOrientation.Horizontal)
          {
            AddGridElementsToSpan(valueOrDefault, beGrid.IntercellSpacing);
            break;
          }
          int index = 0;
          if (index < valueOrDefault.Count)
          {
            BeGridElement beGridElement = valueOrDefault[index];
            beSpanRowElementList.AddRange(BeLayouterExtensions.PrepareRows(beGridElement.Content, elementSize, columnSpan, true, beGrid.IntercellSpacing, rowSize: beGridElement.Size.Unit));
            return (IEnumerable<BeSpanRowElement>) beSpanRowElementList;
          }
          break;
        case BeStyleControl beStyleControl:
          if (beStyleControl.Margin.Value != null && beStyleControl.Content is BeGrid content && content.Orientation == GridOrientation.Horizontal)
          {
            if (!((IReadonlyProperty<List<BeGridElement>>) content.Items).Maybe.HasValue)
              return (IEnumerable<BeSpanRowElement>) beSpanRowElementList;
            AddGridElementsToSpan(CollectionUtil.AsList<BeGridElement>(beStyleControl.Margin.Value.UnwrapWrappedGrid(content)), content.IntercellSpacing);
            break;
          }
          rdGridElements.Add(beSpanColumnElement);
          break;
        default:
          rdGridElements.Add(beSpanColumnElement);
          break;
      }
    }
    rowElement.Content.Value = rdGridElements;
    beSpanRowElementList.Add(rowElement);
    return (IEnumerable<BeSpanRowElement>) beSpanRowElementList;

    int GetAvailableSpan(IEnumerable<BeGridElement> beGridElements)
    {
      BeGridElement[] source = CollectionUtil.AsArray<BeGridElement>(beGridElements);
      int num1 = columnSpan - ((IEnumerable<BeGridElement>) source).Count<BeGridElement>((Func<BeGridElement, bool>) (i => i.Size.Unit == BeSizingType.Fit));
      int num2 = ((IEnumerable<BeGridElement>) source).Count<BeGridElement>((Func<BeGridElement, bool>) (i => i.Size.Unit == BeSizingType.Fill));
      if (num2 == 0 && ((IEnumerable<BeGridElement>) source).Count<BeGridElement>() < columnSpan || num2 != 0 && num1 == 0)
        return -1;
      int availableSpan = 1;
      if (num2 != 0)
      {
        Assertion.Assert(num1 % num2 == 0, "BeGrid items count cannot be applied to this span");
        availableSpan = num1 / num2;
      }
      return availableSpan;
    }

    void AddGridElementsToSpan(List<BeGridElement> gridElements, BeMarginType gridIntercellSpacing)
    {
      int availableSpan = GetAvailableSpan((IEnumerable<BeGridElement>) gridElements);
      if (availableSpan < 0)
      {
        rdGridElements.Add(beSpanColumnElement);
      }
      else
      {
        for (int index = 0; index < gridElements.Count; ++index)
        {
          BeGridElement gridElement = gridElements[index];
          int columnSpan = gridElement.Size.Unit == BeSizingType.Fill ? availableSpan : 1;
          rdGridElements.Add(new BeSpanColumnElement(intercellSpacing == gridIntercellSpacing || index == gridElements.Count - 1 ? gridElement : gridElement.Content.WithMargin(BeMargins.Create(right: gridIntercellSpacing), new Lifetime()).GetBeGridElement(gridElement.Size), columnSpan));
        }
      }
    }
  }

  public static BeMutableSpanGrid AddToLastRow(
    this BeMutableSpanGrid spanGrid,
    BeControl columnElement,
    BeSizingType elementSize = BeSizingType.Fill,
    int columnSpan = -1,
    bool expandHorizontalGrid = true)
  {
    BeSpanRowElement rowElement = ((IEnumerable<BeSpanRowElement>) spanGrid.Items).LastOrDefault<BeSpanRowElement>();
    bool expandGrid = expandHorizontalGrid && columnElement is BeGrid beGrid && beGrid.Orientation != GridOrientation.Vertical;
    BeLayouterExtensions.PrepareRows(columnElement, elementSize, columnSpan < 0 ? spanGrid.Columns.Count : columnSpan, expandGrid, spanGrid.IntercellSpacing, rowElement);
    return rowElement == null ? spanGrid.AddToNewRow(columnElement, elementSize, columnSpan, expandGrid: expandGrid) : spanGrid;
  }

  /// <summary>
  ///   Get layout grid control, which can have multiple columns with given element inside
  /// </summary>
  /// <param name="control"></param>
  /// <param name="columns">sizes of columns(auto\*) splitted by ','</param>
  /// <param name="rowSize">Size of row </param>
  /// <param name="columnSpan">Number of columns this element will fill</param>
  /// <returns>New span control</returns>
  [CoveredInTest]
  public static BeSpanGrid InSpan(
    this BeControl control,
    string columns = "*",
    BeSizingType rowSize = BeSizingType.Fit,
    int columnSpan = -1)
  {
    return BeControls.GetSpanGrid(columns).AddColumnElementToNewRow(control, columnSpan: columnSpan, rowSize: rowSize);
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with size and span</param>
  /// <returns>Same span grid control</returns>
  [CoveredInTest]
  public static BeSpanGrid AddColumnElementsToNewRow(
    this BeSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params (BeControl control, BeSizingType size, int span)[] elements)
  {
    for (int index = 0; index < elements.Length; ++index)
    {
      (BeControl control, BeSizingType size, int span) element = elements[index];
      control = index == 0 ? control.AddColumnElementToNewRow(element.control, element.size, element.span, rowSize, expandGrid) : control.AddColumnElementToLastRow(element.control, element.size, element.span, expandGrid);
    }
    return control;
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with span</param>
  /// <returns>Same span grid control</returns>
  public static BeSpanGrid AddColumnElementsToNewRow(
    this BeSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params (BeControl, BeSizingType)[] elements)
  {
    return control.AddColumnElementsToNewRow(rowSize, expandGrid, ((IEnumerable<(BeControl, BeSizingType)>) elements).Select<(BeControl, BeSizingType), (BeControl, BeSizingType, int)>((Func<(BeControl, BeSizingType), (BeControl, BeSizingType, int)>) (e => (e.Item1, e.Item2, 1))).ToArray<(BeControl, BeSizingType, int)>());
  }

  public static BeSpanGrid AddAutoColumnElementsToNewRow(
    this BeSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params BeControl[] elements)
  {
    return control.AddColumnElementsToNewRow(rowSize, expandGrid, ((IEnumerable<BeControl>) elements).Select<BeControl, (BeControl, BeSizingType, int)>((Func<BeControl, (BeControl, BeSizingType, int)>) (e => (e, BeSizingType.Fit, 1))).ToArray<(BeControl, BeSizingType, int)>());
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with span</param>
  /// <returns>Same span grid control</returns>
  public static BeSpanGrid AddColumnElementsToNewRow(
    this BeSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params (BeControl, int)[] elements)
  {
    return control.AddColumnElementsToNewRow(rowSize, expandGrid, ((IEnumerable<(BeControl, int)>) elements).Select<(BeControl, int), (BeControl, BeSizingType, int)>((Func<(BeControl, int), (BeControl, BeSizingType, int)>) (e =>
    {
      (BeControl, int) tuple = e;
      return (tuple.Item1, BeSizingType.Fill, tuple.Item2);
    })).ToArray<(BeControl, BeSizingType, int)>());
  }

  /// <summary>
  /// Adds given elements to layout control to new row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elements">List of elements with span</param>
  /// <returns>Same span grid control</returns>
  public static BeSpanGrid AddColumnElementsToNewRow(
    this BeSpanGrid control,
    BeSizingType rowSize,
    bool expandGrid,
    params BeControl[] elements)
  {
    return control.AddColumnElementsToNewRow(rowSize, expandGrid, ((IEnumerable<BeControl>) elements).Select<BeControl, (BeControl, BeSizingType, int)>((Func<BeControl, (BeControl, BeSizingType, int)>) (e => (e, BeSizingType.Fill, 1))).ToArray<(BeControl, BeSizingType, int)>());
  }

  /// <summary>
  /// Adds given element to layout control to new row with specified size(*\auto) and column span.
  /// May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="spanGrid">Layout control</param>
  /// <param name="columnElement" />
  /// <param name="columnSpan">Number of columns for this element to fill. If less than zero - all available columns</param>
  /// <param name="rowSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="elementSize">*/auto</param>
  /// <param name="margin"></param>
  /// <returns>Same span grid control</returns>
  [CoveredInTest]
  public static BeSpanGrid AddColumnElementToNewRow(
    this BeSpanGrid spanGrid,
    BeControl columnElement,
    BeSizingType elementSize = BeSizingType.Fill,
    int columnSpan = -1,
    BeSizingType rowSize = BeSizingType.Fit,
    bool expandGrid = true,
    BeMargin margin = null)
  {
    BeSpanRowElement rowElement = new BeSpanRowElement(new BeUnitSize(rowSize));
    BeLayouterExtensions.AddElementToRow(spanGrid, columnElement.WithMargin(margin, new Lifetime()), elementSize, columnSpan, expandGrid, rowElement);
    List<BeSpanColumnElement> valueOrDefault = ((IReadonlyProperty<List<BeSpanColumnElement>>) rowElement.Content).Maybe.ValueOrDefault;
    if ((valueOrDefault != null ? (CollectionUtil.Any<BeSpanColumnElement>((ICollection<BeSpanColumnElement>) valueOrDefault) ? 1 : 0) : 0) != 0)
    {
      List<BeSpanRowElement> beSpanRowElementList = ((IReadonlyProperty<List<BeSpanRowElement>>) spanGrid.Items).Maybe.ValueOrDefault ?? new List<BeSpanRowElement>();
      beSpanRowElementList.Add(rowElement);
      spanGrid.Items.Value = beSpanRowElementList;
    }
    return spanGrid;
  }

  private static void AddElementToRow(
    BeSpanGrid spanGrid,
    BeControl newElement,
    BeSizingType elementSize,
    int columnSpan,
    bool expandGrid,
    BeSpanRowElement rowElement)
  {
    List<BeSpanColumnElement> rdGridElements = new List<BeSpanColumnElement>();
    List<BeSpanColumnElement> valueOrDefault1 = ((IReadonlyProperty<List<BeSpanColumnElement>>) rowElement.Content).Maybe.ValueOrDefault;
    if ((valueOrDefault1 != null ? (CollectionUtil.Any<BeSpanColumnElement>((ICollection<BeSpanColumnElement>) valueOrDefault1) ? 1 : 0) : 0) != 0)
      rdGridElements = rowElement.Content.Value;
    if (columnSpan < 0)
      columnSpan = spanGrid.Columns.Count;
    BeSpanColumnElement beSpanColumnElement = new BeSpanColumnElement(newElement.GetBeGridElement(elementSize), columnSpan);
    if (!expandGrid)
    {
      rdGridElements.Add(beSpanColumnElement);
    }
    else
    {
      switch (newElement)
      {
        case BeGrid beGrid:
          List<BeGridElement> valueOrDefault2 = ((IReadonlyProperty<List<BeGridElement>>) beGrid.Items).Maybe.ValueOrDefault;
          if (!((IReadonlyProperty<List<BeGridElement>>) beGrid.Items).Maybe.HasValue)
            return;
          if (beGrid.Orientation == GridOrientation.Horizontal)
          {
            AddGridElementsToSpan(valueOrDefault2, beGrid.IntercellSpacing);
            break;
          }
          using (List<BeGridElement>.Enumerator enumerator = valueOrDefault2.GetEnumerator())
          {
            while (enumerator.MoveNext())
            {
              BeGridElement current = enumerator.Current;
              spanGrid.AddColumnElementToNewRow(current.Content, elementSize, columnSpan, current.Size.Unit);
            }
            break;
          }
        case BeStyleControl beStyleControl:
          if (beStyleControl.Margin.Value != null && beStyleControl.Content is BeGrid content && content.Orientation == GridOrientation.Horizontal)
          {
            if (!((IReadonlyProperty<List<BeGridElement>>) content.Items).Maybe.HasValue)
              return;
            AddGridElementsToSpan(CollectionUtil.AsList<BeGridElement>(beStyleControl.Margin.Value.UnwrapWrappedGrid(content)), content.IntercellSpacing);
            break;
          }
          rdGridElements.Add(beSpanColumnElement);
          break;
        default:
          rdGridElements.Add(beSpanColumnElement);
          break;
      }
    }
    rowElement.Content.Value = rdGridElements;

    int GetAvailableSpan(IEnumerable<BeGridElement> beGridElements)
    {
      BeGridElement[] source = CollectionUtil.AsArray<BeGridElement>(beGridElements);
      int num1 = columnSpan - ((IEnumerable<BeGridElement>) source).Count<BeGridElement>((Func<BeGridElement, bool>) (i => i.Size.Unit == BeSizingType.Fit));
      int num2 = ((IEnumerable<BeGridElement>) source).Count<BeGridElement>((Func<BeGridElement, bool>) (i => i.Size.Unit == BeSizingType.Fill));
      if (num2 == 0 && ((IEnumerable<BeGridElement>) source).Count<BeGridElement>() < columnSpan || num2 != 0 && num1 == 0)
        return -1;
      int availableSpan = 1;
      if (num2 != 0)
      {
        Assertion.Assert(num1 % num2 == 0, "BeGrid items count cannot be applied to this span");
        availableSpan = num1 / num2;
      }
      return availableSpan;
    }

    void AddGridElementsToSpan(List<BeGridElement> gridElements, BeMarginType gridIntercellSpacing)
    {
      int availableSpan = GetAvailableSpan((IEnumerable<BeGridElement>) gridElements);
      if (availableSpan < 0)
      {
        rdGridElements.Add(beSpanColumnElement);
      }
      else
      {
        for (int index = 0; index < gridElements.Count; ++index)
        {
          BeGridElement gridElement = gridElements[index];
          int columnSpan = gridElement.Size.Unit == BeSizingType.Fill ? availableSpan : 1;
          rdGridElements.Add(new BeSpanColumnElement(spanGrid.IntercellSpacing == gridIntercellSpacing || index == gridElements.Count - 1 ? gridElement : gridElement.Content.WithMargin(BeMargins.Create(right: gridIntercellSpacing), new Lifetime()).GetBeGridElement(gridElement.Size), columnSpan));
        }
      }
    }
  }

  /// <summary>
  /// Adds given element to layout control to last row with specified size(*\auto) and column span.May work unexpectedly if number of columns and total number of elements do not match
  /// </summary>
  /// <param name="control">Layout control</param>
  /// <param name="columnSpan">Number of columns for this element to fill. If less than zero - all available columns</param>
  /// <param name="columnElement" />
  /// <param name="elementSize">Will this row stretch(*) or fill only desired size(auto)</param>
  /// <param name="expandGrid">Will grid elements be extracted from grid and put into different columns of span control</param>
  /// <param name="margin"></param>
  /// <returns>Same span grid control</returns>
  [CoveredInTest]
  public static BeSpanGrid AddColumnElementToLastRow(
    this BeSpanGrid control,
    BeControl columnElement,
    BeSizingType elementSize = BeSizingType.Fill,
    int columnSpan = -1,
    bool expandGrid = true,
    BeMargin margin = null)
  {
    BeSpanRowElement rowElement = (((IReadonlyProperty<List<BeSpanRowElement>>) control.Items).Maybe.ValueOrDefault ?? new List<BeSpanRowElement>()).LastOrDefault<BeSpanRowElement>();
    bool expandGrid1 = expandGrid && columnElement is BeGrid beGrid && beGrid.Orientation != GridOrientation.Vertical;
    BeControl beControl = columnElement.WithMargin(margin, new Lifetime());
    if (rowElement == null)
      return control.AddColumnElementToNewRow(beControl, elementSize, columnSpan, expandGrid: expandGrid1);
    BeLayouterExtensions.AddElementToRow(control, beControl, elementSize, columnSpan, expandGrid1, rowElement);
    return control;
  }

  private static IEnumerable<BeGridElement> UnwrapWrappedGrid(
    this BeMarginModifier wrap,
    BeGrid grid)
  {
    List<BeGridElement> beGridElementList1 = new List<BeGridElement>();
    BeMargin margin = wrap.Margin;
    List<BeGridElement> beGridElementList2 = grid.Items.Value;
    int count = beGridElementList2.Count;
    for (int index = 0; index < count; ++index)
    {
      BeMarginItem left1 = margin.Left;
      BeMarginItem top1 = margin.Top;
      BeMarginItem right1 = margin.Right;
      BeMarginItem bottom = margin.Bottom;
      BeMarginItem right2 = right1;
      BeMarginItem top2 = top1;
      BeMarginItem left2 = left1;
      if (index != 0)
        left2 = new BeMarginItem(BeMarginType.None);
      if (index != count - 1)
        right2 = new BeMarginItem(BeMarginType.None);
      BeGridElement beGridElement = beGridElementList2[index];
      beGridElementList1.Add(beGridElement.Content.WithMargin(new BeMargin(left2, top2, right2, bottom), new Lifetime()).GetBeGridElement(beGridElement.Size));
    }
    return (IEnumerable<BeGridElement>) beGridElementList1;
  }

  /// <summary>
  /// Converts this grid to a span grid with specified columns. Extracts all elements from the grid and puts them into span grid with the given sizes.
  /// If the columns size is greater than the number of elements inside the grid, and any element is * size - it will fill the remaining space.
  /// </summary>
  /// <param name="grid" />
  /// <param name="columnSizes"></param>
  /// <returns>Same span grid</returns>
  [CoveredInTest]
  public static BeSpanGrid WithColumnsFeelingLucky(
    this BeGrid grid,
    string columnSizes,
    BeMarginType intercellSpacing = BeMarginType.DefaultIntercellSpacing)
  {
    int result;
    BeSpanGrid beSpanGrid = new BeSpanGrid(CollectionUtil.AsList<BeGridColumnDefinition>(((IEnumerable<string>) columnSizes.Split(',')).Select<string, BeGridColumnDefinition>((Func<string, BeGridColumnDefinition>) (it => !it.EndsWith("*") ? new BeGridColumnDefinition(BeControls.GetUnitSize(BeSizingType.Fit)) : new BeGridColumnDefinition(BeControls.GetUnitSize(BeSizingType.Fill, int.TryParse(StringExtensions.SubstringBefore(it, "*"), out result) ? result : 1))))), intercellSpacing);
    beSpanGrid.Init();
    beSpanGrid.AddColumnElementToNewRow((BeControl) grid, columnSpan: beSpanGrid.Columns.Count);
    return beSpanGrid;
  }
}
