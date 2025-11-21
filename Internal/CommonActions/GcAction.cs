// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.CommonActions.GcAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.IDE.Resources;
using JetBrains.Util;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

#nullable disable
namespace JetBrains.IDE.Internal.CommonActions;

[Action("GC", typeof (Strings), "CollectGarbageActionText", Id = 79)]
public class GcAction : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return true;
  }

  [DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  private static extern int SetProcessWorkingSetSize(
    IntPtr process,
    int minimumWorkingSetSize,
    int maximumWorkingSetSize);

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    FileSystemPath.ClearIntern();
    InteractionContext.Local.ClearIntern();
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    if (Environment.OSVersion.Platform != PlatformID.Win32NT)
      return;
    GcAction.SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
  }
}
