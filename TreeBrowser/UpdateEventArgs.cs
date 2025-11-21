// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.TreeBrowser.UpdateEventArgs
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.UI.TreeModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace JetBrains.IDE.TreeBrowser;

[DebuggerStepThrough]
public class UpdateEventArgs : EventArgs
{
  private readonly UpdateKind myKind;
  private readonly bool myImmediate;
  private readonly IEnumerable<TreeModelNode> myRelatedNodes;

  /// <summary>Constructor</summary>
  /// <param name="kind">Update kind</param>
  /// <param name="immediate">Should it be performed now or delayed</param>
  /// <param name="relatedNodes">Nodes to update or null to update all nodes</param>
  public UpdateEventArgs(UpdateKind kind, bool immediate, IEnumerable<TreeModelNode> relatedNodes = null)
  {
    this.myKind = kind;
    this.myImmediate = immediate;
    this.myRelatedNodes = relatedNodes;
  }

  public bool Immediate => this.myImmediate;

  public UpdateKind Kind => this.myKind;

  public IEnumerable<TreeModelNode> RelatedNodes => this.myRelatedNodes;
}
