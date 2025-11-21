// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.IdMapEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Lifetimes;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public static class IdMapEx
{
  public static string AddNode<T>(this IdMap<T> idMap, Lifetime nodeLifetime, T modelNode)
  {
    string nodeId = (string) null;
    ((Lifetime) ref nodeLifetime).Bracket((Action) (() => nodeId = idMap.AddAndGenerateId(modelNode)), (Action) (() => idMap.RemoveByNode(modelNode)));
    return nodeId;
  }
}
