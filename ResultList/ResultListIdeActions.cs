// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ResultList.ResultListIdeActions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.DataContext;
using JetBrains.Application.ResultList;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Lifetimes;
using System;

#nullable disable
namespace JetBrains.IDE.ResultList;

/// <summary>
/// Integration of the result list operations into the IDE. Reqiured to enable overriding in VS environment.
/// Executes the given actions on the currently active result list handler.
/// Base implementation works on our result list object only.
/// </summary>
[ShellComponent]
public class ResultListIdeActions : IResultListHandler
{
  protected readonly ResultListValue myResultListValue;

  public ResultListIdeActions([NotNull] ResultListValue resultListValue)
  {
    this.myResultListValue = resultListValue != null ? resultListValue : throw new ArgumentNullException(nameof (resultListValue));
  }

  public virtual Action GoToNextLocation(
    Lifetime lifetimeExec,
    IDataContext context,
    ActionPresentation presentation)
  {
    return this.myResultListValue.CurrentResultListHandler.Value?.GoToNextLocation(lifetimeExec, context, presentation);
  }

  public virtual Action GoToPrevLocation(
    Lifetime lifetimeExec,
    IDataContext context,
    ActionPresentation presentation)
  {
    return this.myResultListValue.CurrentResultListHandler.Value?.GoToPrevLocation(lifetimeExec, context, presentation);
  }

  public virtual IActionRequirement GetActionRequirement(IDataContext dataContext)
  {
    return !(this.myResultListValue.CurrentResultListHandler.Value is IActionWithExecuteRequirement executeRequirement) ? (IActionRequirement) EmptyRequirement.Instance : executeRequirement.GetRequirement(dataContext);
  }
}
