// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.IdMap`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Util.dataStructures;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public class IdMap<T> : ContextIdMap
{
  private ulong myNextId;
  private readonly BidirectionalMapOnDictionary<string, T> myControlIdToNodeMap = new BidirectionalMapOnDictionary<string, T>();

  public void Clear()
  {
    this.myNextId = 0UL;
    this.myControlIdToNodeMap.Clear();
  }

  public string AddAndGenerateId(T modelNode)
  {
    string id = this.myNextId++.ToString();
    this.myControlIdToNodeMap.Add(id, modelNode);
    return id;
  }

  public void RemoveByNode(T modelNode) => this.myControlIdToNodeMap.RemoveRight(modelNode);

  public void RemoveById(string nodeId) => this.myControlIdToNodeMap.RemoveLeft(nodeId);

  public T GetNode(string nodeId) => this.myControlIdToNodeMap.GetRightByLeft(nodeId);

  public bool TryGetNode(string nodeId, out T node)
  {
    return this.myControlIdToNodeMap.TryGetRightByLeft(nodeId, ref node);
  }
}
