// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.TreeBrowser.TreeModelPresentableViewWrapper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.UI.Controls.TreeView;
using JetBrains.Application.UI.TreeModels;
using JetBrains.Application.UI.UIAutomation;

#nullable disable
namespace JetBrains.IDE.TreeBrowser;

public class TreeModelPresentableViewWrapper : AAutomation
{
  public TreeModel Model { get; }

  public ITreeViewController Controller { get; }

  public TreeModelPresentableViewWrapper(TreeModel model, ITreeViewController controller)
  {
    this.Model = model;
    this.Controller = controller;
  }
}
