// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.DialogHostExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Threading;
using System;

#nullable disable
namespace JetBrains.IDE.UI;

public static class DialogHostExtensions
{
  /// <summary>
  /// Ensures that windows will be shown modal even under ReentrancyGuard.
  /// Use this only for compatibility with legacy synchronous code.
  /// </summary>
  [Obsolete]
  public static void ShowDialogEnsureModal(
    this IDialogHost dialogHost,
    Func<Lifetime, BeDialog> getDialog,
    Lifetime parentLifetime = default (Lifetime),
    Action onDialogDispose = null)
  {
    if (ReentrancyGuard.Current.IsExecuting)
      ReentrancyGuard.Current.AllowNestedExecution("ShowBeDialogEnsureModal", new Action(ShowDialog), "Src\\UI\\IDialogHost.cs", nameof (ShowDialogEnsureModal));
    else
      ShowDialog();

    void ShowDialog() => dialogHost.Show(getDialog, parentLifetime, onDialogDispose);
  }
}
