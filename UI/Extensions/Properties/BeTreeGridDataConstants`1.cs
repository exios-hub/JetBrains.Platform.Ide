// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.BeTreeGridDataConstants`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.DataContext;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public class BeTreeGridDataConstants<T>
{
  [NotNull]
  public static readonly DataConstant<IEnumerable<T>> SELECTED_ELEMENTS = new DataConstant<IEnumerable<T>>("BeTreeGridProvider.SelectedElements");

  [Pure]
  public IEnumerable<IDataRule> CreateDataRules(IEnumerable<T> values)
  {
    return (IEnumerable<IDataRule>) new DataRule<IEnumerable<T>>[1]
    {
      new DataRule<IEnumerable<T>>(BeTreeGridDataConstants<T>.SELECTED_ELEMENTS.Id, BeTreeGridDataConstants<T>.SELECTED_ELEMENTS, (Func<IDataContext, IEnumerable<T>>) (context => values))
    };
  }
}
