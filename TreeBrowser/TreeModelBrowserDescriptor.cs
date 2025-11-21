// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.TreeBrowser.TreeModelBrowserDescriptor
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.UI.Actions.ActionManager;
using JetBrains.Application.UI.Components;
using JetBrains.Application.UI.Controls.TreeView;
using JetBrains.Application.UI.TreeModels;
using JetBrains.Application.UI.UIAutomation;
using JetBrains.ProjectModel;

#nullable disable
namespace JetBrains.IDE.TreeBrowser;

public abstract class TreeModelBrowserDescriptor : TreeModelBrowserDescriptorBase, IPreviewControl
{
  protected readonly IActionManager myActionManager;

  protected TreeModelBrowserDescriptor(
    ISolution solution,
    [NotNull] IUIApplication environment,
    IActionManager actionManager)
    : base(solution, environment)
  {
    this.myActionManager = actionManager;
  }

  /// <summary>Used only in devexpress TreeModelBrowserPanel</summary>
  [NotNull]
  public virtual IAutomation CreateViewAutomation(TreeModel model)
  {
    return (IAutomation) new TreeModelPresentableViewWrapper(model, (ITreeViewController) this);
  }

  IAutomation IPreviewControl.PreviewPanelContent => (IAutomation) this;
}
