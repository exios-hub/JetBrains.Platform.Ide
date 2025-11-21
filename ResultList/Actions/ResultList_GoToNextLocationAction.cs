// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ResultList.Actions.ResultList_GoToNextLocationAction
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
using JetBrains.Util;
using JetBrains.Util.Logging;
using JetBrains.Util.Special;
using System;

#nullable disable
namespace JetBrains.IDE.ResultList.Actions;

/// <summary>
/// Base result list handling implementation which only relies on our Result List and does not integrate with an IDE.
/// </summary>
[Action(typeof (Strings), "GoToNextLocationActionText", Icon = typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Down), Id = 19, VsShortcuts = new string[] {"Control+Alt+PageDown"}, IdeaShortcuts = new string[] {"Control+Alt+PageDown", "Control+Alt+Down"})]
public class ResultList_GoToNextLocationAction : 
  IExecutableAction,
  IAction,
  IActionWithUpdateRequirement,
  IActionWithExecuteRequirement,
  INeedMainThreadToUpdateAction,
  IInsertAfter<ResultListActionGroup, ResultList_GoToPrevLocationAction>
{
  private readonly ILogger myLogger = Logger.GetLogger<ResultList_GoToNextLocationAction>();

  void IExecutableAction.Execute(IDataContext context, DelegateExecute nextExecute)
  {
    ILoggerEx.Trace(this.myLogger, "execute");
    Lifetime.Using<Action>((Func<Lifetime, Action>) (lifetime => GeneralUtil.WithNotNull<Action>(ApplicationDataConstantsExtensions.GetComponent<ResultListIdeActions>(context).GoToNextLocation(lifetime, context, new ActionPresentation()), (Action<Action>) (F => F()))));
  }

  bool IExecutableAction.Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    bool flag = Lifetime.Using<bool>((Func<Lifetime, bool>) (lifetime => ApplicationDataConstantsExtensions.GetComponent<ResultListIdeActions>(context).GoToNextLocation(lifetime, context, presentation) != null));
    ILoggerEx.Trace<bool>(this.myLogger, "update {0}", flag);
    return flag;
  }

  public IActionRequirement GetRequirement(IDataContext context)
  {
    return ApplicationDataConstantsExtensions.GetComponent<ResultListIdeActions>(context).GetActionRequirement(context);
  }
}
