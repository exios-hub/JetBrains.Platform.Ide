// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeSortingEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Diagnostics;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeSortingEx
{
  private static readonly ILogger ourLogger = Logger.GetLogger(typeof (BeSortingEx));

  /// <summary>
  /// Builds a mapping from view indices to model indices based on the provided sort keys and comparers.
  /// </summary>
  /// <typeparam name="T">The type of items in the collection.</typeparam>
  /// <param name="collection">The collection of items to sort.</param>
  /// <param name="keys">An array of sort keys used to determine the order of items.</param>
  /// <param name="comparers">An array of comparers, each corresponding to a sort key, used to compare items.</param>
  /// <param name="preComparer">An optional initial comparer used to pre-sort the collection before the main sorting logic.
  /// If provided, it orders the collection based on its comparison logic before further sorting is done based on the 'keys' and 'comparers'.
  /// It can be used to achieve a certain initial order or sorting by multiple criteria, with some criteria taking precedence over others.</param>
  /// <returns>An array of indices representing the mapping from view to model based on the sorting order.</returns>
  public static int[] BuildViewToModelMap<T>(
    this IEnumerable<T> collection,
    SortKey[] keys,
    Comparer<T>[] comparers,
    Comparer<T> preComparer = null)
  {
    IDisposable disposable = LoggerStructuredEx.PerformanceCookie(BeSortingEx.ourLogger, "BeTreeList-Sorting");
    IEnumerable<Pair<int, T>> source1 = collection.Select<T, Pair<int, T>>((Func<T, int, Pair<int, T>>) ((item, index) => Pair.Of<int, T>(index, item)));
    IOrderedEnumerable<Pair<int, T>> source2 = (IOrderedEnumerable<Pair<int, T>>) null;
    if (preComparer != null)
      source2 = source1.OrderBy<Pair<int, T>, T>((Func<Pair<int, T>, T>) (p => p.Second), (IComparer<T>) preComparer);
    foreach (SortKey sortKey in CollectionUtil.EmptyIfNull<SortKey>((IEnumerable<SortKey>) keys))
    {
      Comparer<T> comparer = comparers[sortKey.ColumnIndex];
      if (source2 == null)
      {
        source2 = sortKey.OrderBy != OrderBy.ASC ? (sortKey.OrderBy != OrderBy.DESC ? source1.OrderBy<Pair<int, T>, int>((Func<Pair<int, T>, int>) (p => p.First)) : source1.OrderByDescending<Pair<int, T>, T>((Func<Pair<int, T>, T>) (p => p.Second), (IComparer<T>) comparer)) : source1.OrderBy<Pair<int, T>, T>((Func<Pair<int, T>, T>) (p => p.Second), (IComparer<T>) comparer);
      }
      else
      {
        Assertion.AssertNotNull((object) source2, "ordered");
        source2 = sortKey.OrderBy != OrderBy.ASC ? (sortKey.OrderBy != OrderBy.DESC ? source2.ThenBy<Pair<int, T>, int>((Func<Pair<int, T>, int>) (p => p.First)) : source2.ThenByDescending<Pair<int, T>, T>((Func<Pair<int, T>, T>) (p => p.Second), (IComparer<T>) comparer)) : source2.ThenBy<Pair<int, T>, T>((Func<Pair<int, T>, T>) (p => p.Second), (IComparer<T>) comparer);
      }
    }
    int[] modelMap = source2 == null ? source1.Select<Pair<int, T>, int>((Func<Pair<int, T>, int>) (p => p.First)).ToArray<int>() : source2.Select<Pair<int, T>, int>((Func<Pair<int, T>, int>) (p => p.First)).ToArray<int>();
    ILoggerEx.Verbose<int>(BeSortingEx.ourLogger, "Sorted and sent {0} items", modelMap.Length);
    disposable.Dispose();
    return modelMap;
  }
}
