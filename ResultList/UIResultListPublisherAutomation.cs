// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ResultList.UIResultListPublisherAutomation
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.ResultList;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.Threading;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;

#nullable enable
namespace JetBrains.IDE.ResultList;

/// <summary>
///   <para>Helps with publishing result lists from UI components.</para>
///   <para>To be used in viewmodels. Bind to the view with a behavior for getting focus and keyboard events.</para>
/// </summary>
/// <remarks>
/// Behavior:
/// See <see cref="T:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState" /> for possible states of publishing the result list.
/// Initially, when the control is created, we'd publish the result list and keep it even on focus loss.
/// After that, we'd publish our result list on any focus entry, but it would be revoked automatically on focus loss if there were no explicit user actions on items (like using the result list next/prev actions, or executing a node with Enter). But if there were, it's the same way as on control creation once again, until smb else pushes us out.
/// This behavior seems to be the most friendly in terms of the implicit modality.
/// </remarks>
public class UIResultListPublisherAutomation
{
  private readonly 
  #nullable disable
  ILogger myLogger;
  /// <summary>
  /// The original result list, as provided by the owner of this object. This is NOT submitted to the <see cref="T:JetBrains.IDE.ResultList.ResultListManager" />.
  /// </summary>
  public readonly IResultListHandler ResultListByOwner;
  /// <summary>
  /// The wrapped result list created by this object which reports when an action is executed, so that to switch to <see cref="F:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState.HardPublished" /> when it happens.
  /// </summary>
  public readonly IResultListHandler ResultListWrapped;

  [Guard]
  public UIResultListPublisherAutomation(
    Lifetime lifetime,
    [NotNull] ResultListManager resultListManager,
    [NotNull] IResultListHandler resultListHandler)
  {
    if (resultListManager == null)
      throw new ArgumentNullException(nameof (resultListManager));
    this.ResultListByOwner = resultListHandler != null ? resultListHandler : throw new ArgumentNullException(nameof (resultListHandler));
    this.myLogger = Logger.GetLogger($"{this.GetType().FullName}+{this.ResultListByOwner?.ToString()}+{StringUtil.GenerateRandomNameForObject((object) this.ResultListByOwner)}");
    ILoggerEx.LogBracket(this.myLogger, lifetime, (LoggingLevel) 5, "ResultList UI binding automation object {0}.", new object[1]
    {
      (object) this
    });
    this.IsKeyboardFocusWithin = (IProperty<bool>) new Property<bool>(lifetime, nameof (IsKeyboardFocusWithin));
    IPropertyEx.LogChanges<bool>(this.IsKeyboardFocusWithin, lifetime, this.myLogger, (LoggingLevel) 6);
    this.ItemExecuted = (ISimpleSignal) new SimpleSignal(lifetime, nameof (ItemExecuted));
    ISignalEx.LogFirings<bool>((ISignal<bool>) this.ItemExecuted, lifetime, this.myLogger, (LoggingLevel) 6);
    this.State = (IProperty<UIResultListPublisherAutomation.PublishingState>) new Property<UIResultListPublisherAutomation.PublishingState>(lifetime, nameof (State));
    IPropertyEx.LogChanges<UIResultListPublisherAutomation.PublishingState>(this.State, lifetime, this.myLogger, (LoggingLevel) 6);
    this.ResultListWrapped = (IResultListHandler) new AnonymousResultListHandler((AnonymousResultListHandler.Handler) ((lifetimeExec, context, presentation) =>
    {
      Action F = this.ResultListByOwner.GoToNextLocation(lifetimeExec, context, presentation);
      return F == null ? (Action) null : (Action) (() =>
      {
        ILoggerEx.Trace(this.myLogger, "Result list wrapper GoToNextLocation execution intercepted, firing item execution.");
        this.ItemExecuted.Fire();
        F();
      });
    }), (AnonymousResultListHandler.Handler) ((lifetimeExec, context, presentation) =>
    {
      Action F = this.ResultListByOwner.GoToPrevLocation(lifetimeExec, context, presentation);
      return F == null ? (Action) null : (Action) (() =>
      {
        ILoggerEx.Trace(this.myLogger, "Result list wrapper GoToPrevLocation execution intercepted, firing item execution.");
        this.ItemExecuted.Fire();
        F();
      });
    }), this.ResultListByOwner.ToString());
    this.InitResultListPublishing(lifetime, resultListManager);
    this.InitFocusTracking(lifetime);
    this.InitItemExecution(lifetime);
  }

  /// <summary>
  /// For binding from UI. Tells when actual keyboard focus is within the control. Controls the <see cref="F:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState.FocusPublished" /> state.
  /// Unguarded, as this is for binding from UI.
  /// </summary>
  [Guard]
  public IProperty<bool> IsKeyboardFocusWithin { get; set; }

  /// <summary>
  /// For binding from viewmodel / UI.
  /// Fire this event when an item has been executed in the control. This means we should enter the <see cref="F:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState.HardPublished" /> state.
  /// Unguarded, as this is for binding from UI.
  /// </summary>
  [Guard]
  public ISimpleSignal ItemExecuted { get; set; }

  /// <summary>
  /// The current state. Reflected into the global result list.
  /// </summary>
  [Guard]
  internal IProperty<UIResultListPublisherAutomation.PublishingState> State { get; set; }

  private void InitFocusTracking(Lifetime lifetime)
  {
    IPropertySignalEx.Advise_RaisingFront<bool>(this.IsKeyboardFocusWithin.Change, lifetime, (Action) (() =>
    {
      if (this.State.Value != UIResultListPublisherAutomation.PublishingState.NotPublished)
        return;
      ILoggerEx.Trace(this.myLogger, "Changing to hard-publishing on reported focused state.");
      this.State.Value = UIResultListPublisherAutomation.PublishingState.HardPublished;
    }));
    IPropertySignalEx.Advise_FallingFrontHasNew(this.IsKeyboardFocusWithin.Change, lifetime, (Action) (() =>
    {
      if (this.State.Value != UIResultListPublisherAutomation.PublishingState.FocusPublished)
        return;
      ILoggerEx.Trace(this.myLogger, "Revoking focus-published on reported loss of focused state.");
      this.State.Value = UIResultListPublisherAutomation.PublishingState.NotPublished;
    }));
  }

  private void InitItemExecution(Lifetime lifetime)
  {
    ISignalEx.Advise<bool>((ISignal<bool>) this.ItemExecuted, lifetime, (Action) (() =>
    {
      ILoggerEx.Trace(this.myLogger, "Hard-publishing on reported item execution.");
      this.State.Value = UIResultListPublisherAutomation.PublishingState.HardPublished;
    }));
  }

  private void InitResultListPublishing(Lifetime lifetime, ResultListManager resultListManager)
  {
    SequentialLifetimes sequencePublish = new SequentialLifetimes(lifetime);
    IProperty<bool> iproperty = IPropertyEx.Select<UIResultListPublisherAutomation.PublishingState, bool>(this.State, lifetime, "IsToPublish", (Func<UIResultListPublisherAutomation.PublishingState, bool>) (state => state != 0));
    IPropertySignalEx.Advise_RaisingFront<bool>(iproperty.Change, lifetime, (Action) (() => sequencePublish.DefineNext((Action<LifetimeDefinition>) (defNext =>
    {
      ILoggerEx.LogBracket(this.myLogger, defNext.Lifetime, (LoggingLevel) 5, "IsToPublish high, publishing the result list.");
      resultListManager.PublishResultList(defNext, this.ResultListWrapped);
      Lifetime lifetime1 = defNext.Lifetime;
      ((Lifetime) ref lifetime1).OnTermination((Action) (() => this.State.Value = UIResultListPublisherAutomation.PublishingState.NotPublished));
    }))));
    IPropertySignalEx.Advise_FallingFront<bool>(iproperty.Change, lifetime, new Action(sequencePublish.TerminateCurrent));
  }

  /// <summary>String representation, for diagnostic needs.</summary>
  /// <returns></returns>
  public override string ToString()
  {
    return $"{this.GetType().Name}+{StringUtil.GenerateRandomNameForObject((object) this.ResultListByOwner)}";
  }

  public enum PublishingState
  {
    /// <summary>
    /// The result list is currently not published.
    /// Entry: (1) when someone else publishes a result list and pushes out our one, (2) when losing focus in <see cref="F:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState.FocusPublished" /> state.
    /// Leave: on any entry event for other states.
    /// </summary>
    NotPublished,
    /// <summary>
    /// The result list has been published for the time while we have keyboard focus.
    /// Entry: control got focus (<see cref="P:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.IsKeyboardFocusWithin" /> going high) while in <see cref="F:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState.NotPublished" /> state.
    /// Leave: (1) control lost focus, (2) switched to <see cref="F:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState.HardPublished" /> due to an explicit user action.
    /// </summary>
    FocusPublished,
    /// <summary>
    /// The result list has been explicitly published, and should persist even when focus goes to another control (e.g. to text control when navigating to the next location).
    /// Entry: (1) control with a result list initially created, (2) an explicit user action, like executing result list actions in <see cref="F:JetBrains.IDE.ResultList.UIResultListPublisherAutomation.PublishingState.FocusPublished" /> mode, or executing an item in the control with mouse or keyboard.
    /// Leave: someone has published another result list and pushed ours out.
    /// </summary>
    HardPublished,
  }
}
