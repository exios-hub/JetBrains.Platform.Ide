// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.BeTreeGridDataRuleProvider`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.DataContext;
using JetBrains.Util;
using System;
using System.Collections.Generic;

#nullable enable
namespace JetBrains.IDE.UI.Extensions.Properties;

public abstract class BeTreeGridDataRuleProvider<T> where T : 
#nullable disable
class
{
  private IdMap<object> myMap;
  private Func<object, object> myNodeConverter;

  public void SetMap(IdMap<object> map, Func<object, object> nodeConverter)
  {
    this.myMap = map;
    this.myNodeConverter = nodeConverter;
  }

  protected BeTreeGridDataRuleProvider() => this.myMap = new IdMap<object>();

  public IEnumerable<IDataRule> GetDataRules([CanBeNull] List<string> nodeIds)
  {
    BeTreeGridDataRuleProvider<T> dataRuleProvider = this;
    foreach (IDataRule treeDataRule in dataRuleProvider.GetTreeDataRules())
      yield return treeDataRule;
    if (!CollectionUtil.IsNullOrEmpty<string>((ICollection<string>) nodeIds))
    {
      // ISSUE: reference to a compiler-generated method
      IEnumerable<T> nodes = CollectionUtil.SelectNotNull<string, T>((IEnumerable<string>) nodeIds, new Func<string, T>(dataRuleProvider.\u003CGetDataRules\u003Eb__4_0));
      foreach (IDataRule dataRule in dataRuleProvider.GetDataRules(nodes))
        yield return dataRule;
    }
  }

  protected virtual IEnumerable<IDataRule> GetTreeDataRules()
  {
    yield break;
  }

  public virtual IEnumerable<IDataRule> GetDataRules(IEnumerable<T> nodes)
  {
    return new BeTreeGridDataConstants<T>().CreateDataRules(nodes);
  }
}
