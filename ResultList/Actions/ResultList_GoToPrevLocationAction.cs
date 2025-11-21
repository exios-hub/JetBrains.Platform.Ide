// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ResultList.Actions.ResultList_GoToPrevLocationAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.IDE.Resources;
using JetBrains.Lifetimes;
using JetBrains.Util.Special;
using System;

#nullable disable
namespace JetBrains.IDE.ResultList.Actions;

/// <summary>
/// Base result list handling implementation which only relies on our Result List and does not integrate with an IDE.
/// </summary>
[Action(typeof (Strings), "GoToPreviousLocationActionText", Icon = typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Up), Id = 18, VsShortcuts = new string[] {"Control+Alt+PageUp"}, IdeaShortcuts = new string[] {"Control+Alt+PageUp", "Control+Alt+Up"})]
public class ResultList_GoToPrevLocationAction : 
  IExecutableAction,
  IAction,
  IActionWithUpdateRequirement,
  IActionWithExecuteRequirement,
  INeedMainThreadToUpdateAction,
  IInsertFirst<ResultListActionGroup>
{
  void IExecutableAction.Execute(IDataContext context, DelegateExecute nextExecute)
  {
    Lifetime.Using<Action>((Func<Lifetime, Action>) (lifetime => GeneralUtil.WithNotNull<Action>(ApplicationDataConstantsExtensions.GetComponent<ResultListIdeActions>(context).GoToPrevLocation(lifetime, context, new ActionPresentation()), (Action<Action>) (F => F()))));
  }

  bool IExecutableAction.Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return Lifetime.Using<bool>((Func<Lifetime, bool>) (lifetime => ApplicationDataConstantsExtensions.GetComponent<ResultListIdeActions>(context).GoToPrevLocation(lifetime, context, presentation) != null));
  }

  public IActionRequirement GetRequirement(IDataContext context)
  {
    return ApplicationDataConstantsExtensions.GetComponent<ResultListIdeActions>(context).GetActionRequirement(context);
  }
}
