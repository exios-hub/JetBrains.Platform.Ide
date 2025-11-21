// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.TreeBrowser.TreeModelBrowserDescriptorBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.UI.ActionSystem.ActionBar;
using JetBrains.Application.UI.Components;
using JetBrains.Application.UI.Controls.TreeView;
using JetBrains.Application.UI.Controls.Utils;
using JetBrains.Application.UI.PopupLayout;
using JetBrains.Application.UI.TreeModels;
using JetBrains.DataFlow;
using JetBrains.IDE.Resources;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.UI.Icons;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.TreeBrowser;

public abstract class TreeModelBrowserDescriptorBase : TreeViewController
{
  protected readonly Lifetime myLifetime;
  protected ISolution mySolution;

  [NotNull]
  public IUIApplication Environment { get; }

  [NotNull]
  public LifetimeDefinition LifetimeDefinition { get; }

  protected TreeModelBrowserDescriptorBase(ISolution solution, [NotNull] IUIApplication environment)
  {
    this.mySolution = solution;
    this.Environment = environment;
    string name = ((object) this).GetType().Name;
    this.LifetimeDefinition = LifetimeEx.EnsureEverTerminated_FreeThreaded(Lifetime.Define(Lifetime.Eternal, name, (Action<LifetimeDefinition>) null), name, false);
    this.myLifetime = this.LifetimeDefinition.Lifetime;
    this.Title = (IProperty<string>) new Property<string>(this.myLifetime, name + "::Title");
    this.Image = (IProperty<IconId>) new Property<IconId>(this.myLifetime, name + "::Image");
    ((Lifetime) ref this.myLifetime).OnTermination((Action) (() => this.mySolution = (ISolution) null));
  }

  [CanBeNull]
  public virtual ISolution Solution => this.mySolution;

  public IProperty<string> Title { get; }

  public IProperty<IconId> Image { get; }

  public abstract TreeModel Model { get; }

  public abstract StructuredPresenter<TreeModelNode, IPresentableItem> Presenter { get; }

  public virtual string PreviewActionName => Strings.ShowPreview_Text;

  [CanBeNull]
  public virtual string ContextMenuID => (string) null;

  [CanBeNull]
  public virtual string ActionBarID => (string) null;

  public virtual bool ModelHandlesQuickSearch => false;

  public virtual bool CustomizeActionBar(IActionBar bar) => false;

  public virtual bool Navigate(
    [NotNull] TreeModelNode node,
    PopupWindowContextSource windowContext,
    bool transferFocus,
    TabOptions options = 2)
  {
    if (node == null)
      throw new ArgumentNullException(nameof (node));
    return false;
  }

  public virtual bool AcceptOccurrence(object value) => true;

  public virtual UpdateKind NeedUpdate() => UpdateKind.None;

  public virtual void Update(UpdateKind updateKind)
  {
    if (updateKind != UpdateKind.Structure)
      return;
    this.Model.Update();
  }

  public event UpdateEventHandler UpdateRequested;

  protected virtual void RequestUpdate(
    UpdateKind kind,
    bool immediate,
    [CanBeNull] IEnumerable<TreeModelNode> nodes = null)
  {
    UpdateEventHandler updateRequested = this.UpdateRequested;
    if (updateRequested == null)
      return;
    updateRequested((object) this, new UpdateEventArgs(kind, immediate, nodes));
  }
}
