// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.ActionModelOverridingTransformer
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.UI.ActionsRevised.Loader;
using JetBrains.Rider.Model;
using JetBrains.UI.Icons;
using JetBrains.Util;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI;

public class ActionModelOverridingTransformer : ActionModelTransformer
{
  protected ActionModelOverridingTransformer(IconHostBase iconHost)
    : base(iconHost)
  {
  }

  protected ActionDescriptionModel Override(
    IActionDefWithId actionWithId,
    string text = null,
    string defaultShortcutText = null,
    IconId iconId = null)
  {
    return new ActionDescriptionModel(((IActionDefWithIdDescriptor) actionWithId).ActionId, text ?? actionWithId.Text, ((IActionDefWithIdDescriptor) actionWithId).Description ?? string.Empty, IconId.op_Equality(iconId, (IconId) null) ? this.CreateIcon(actionWithId.IconType) : this.IconHost.Transform(iconId), defaultShortcutText ?? this.GetActionShortcut(actionWithId));
  }

  protected override string GetActionShortcut(IActionDefWithId action)
  {
    string actionShortcut1 = base.GetActionShortcut(action);
    if (!StringUtil.IsNullOrEmpty(actionShortcut1))
      return actionShortcut1;
    string[] ideaShortcuts = ((IActionDefWithIdDescriptor) action).IdeaShortcuts;
    string actionShortcut2 = ideaShortcuts != null ? ((IEnumerable<string>) ideaShortcuts).FirstOrDefault<string>() : (string) null;
    if (actionShortcut2 != null)
      return actionShortcut2;
    string[] vsShortcuts = ((IActionDefWithIdDescriptor) action).VsShortcuts;
    return (vsShortcuts != null ? ((IEnumerable<string>) vsShortcuts).FirstOrDefault<string>() : (string) null) ?? string.Empty;
  }
}
