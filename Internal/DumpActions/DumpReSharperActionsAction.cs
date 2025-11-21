// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpReSharperActionsAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.Shortcuts;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.Actions.ActionManager;
using JetBrains.Application.UI.ActionsRevised.Loader;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionsRevised.Shortcuts;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Util;
using JetBrains.Util.Special;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.DumpActions;

[Action(typeof (JetBrains.IDE.Resources.Strings), "DumpReSharperShortcutsActionText", Id = 2267)]
public class DumpReSharperActionsAction : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return true;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer =>
    {
      IActionShortcuts component1 = ApplicationDataConstantsExtensions.GetComponent<IActionShortcuts>(context);
      writer.WriteLine("Scheme: {0}", (object) component1.CurrentScheme);
      writer.WriteLine();
      IActionManager component2 = ApplicationDataConstantsExtensions.GetComponent<IActionManager>(context);
      foreach (IActionDefWithId allActionDef in component2.Defs.GetAllActionDefs())
      {
        IList<ActionShortcut> assignedShortcuts = component2.Shortcuts.GetAssignedShortcuts((IActionDefWithIdDescriptor) allActionDef);
        if (assignedShortcuts.Count > 0)
          writer.WriteLine("{0} \"{1}\": {2} {3}", (object) ((IActionDefWithIdDescriptor) allActionDef).ActionId, (object) allActionDef.Text, (object) ((IActionDefWithIdDescriptor) allActionDef).ShortcutScope, (object) GeneralUtil.QuoteListIfNeeded((IEnumerable) assignedShortcuts.Select<ActionShortcut, string>((Func<ActionShortcut, string>) (x => x.ToString()))));
      }
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
