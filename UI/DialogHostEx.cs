// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.DialogHostEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.IDE.UI.Extensions;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.ComponentModel;

#nullable disable
namespace JetBrains.IDE.UI;

public static class DialogHostEx
{
  public static void ShowModal(
    this IDialogHost dialogHost,
    Lifetime lifetime,
    IShellLocks locks,
    [Localizable(false)] string id,
    string title,
    Func<Lifetime, BeControl> content,
    Action submit,
    Action cancel = null,
    BeControlSize customSize = null)
  {
    dialogHost.Show((Func<Lifetime, BeDialog>) (lt => content(lt).GetBeOkCancelDialog(lt, id, (Action) (() => IThreadingEx.ExecuteOrQueue((IThreading) locks, id + ".Okay()", submit, "Src\\UI\\IDialogHost.cs", nameof (ShowModal))), cancel ?? EmptyAction.Instance, DialogModality.MODAL, title, customSize, layoutPersistenceMode: DialogLayoutPersistenceMode.NONE, controlBox: BeDialogControlBox.CLOSE)), lifetime);
  }
}
