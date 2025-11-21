// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ResultList.AnonymousResultListHandler
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.DataContext;
using JetBrains.Application.ResultList;
using JetBrains.Application.UI.Actions;
using JetBrains.Lifetimes;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.ResultList;

/// <summary>Default implementation.</summary>
public class AnonymousResultListHandler : IResultListHandler
{
  [NotNull]
  private readonly string myDiagName;
  [NotNull]
  private readonly AnonymousResultListHandler.Handler myFNext;
  [NotNull]
  private readonly AnonymousResultListHandler.Handler myFPrev;
  [NotNull]
  public static readonly AnonymousResultListHandler Empty = new AnonymousResultListHandler((AnonymousResultListHandler.Handler) ((lifetime, context, presentation) => (Action) null), (AnonymousResultListHandler.Handler) ((lifetime, context, presentation) => (Action) null), nameof (Empty));

  public AnonymousResultListHandler(
    [NotNull] AnonymousResultListHandler.Handler FNext,
    [NotNull] AnonymousResultListHandler.Handler FPrev,
    [NotNull] string sDiagName)
  {
    if (sDiagName == null)
      throw new ArgumentNullException(nameof (sDiagName));
    this.myFNext = FNext ?? throw new ArgumentNullException(nameof (FNext));
    this.myFPrev = FPrev ?? throw new ArgumentNullException(nameof (FPrev));
    this.myDiagName = sDiagName.StartsWith("ResultList(") ? StringUtil.TrimFromEnd(StringUtil.TrimFromStart(sDiagName, "ResultList("), ")") : sDiagName;
  }

  public override string ToString()
  {
    return StringEx.FormatEx<string>("ResultList({0})", this.myDiagName);
  }

  Action IResultListHandler.GoToNextLocation(
    Lifetime lifetimeExec,
    [NotNull] IDataContext context,
    [NotNull] ActionPresentation presentation)
  {
    if (context == null)
      throw new ArgumentNullException(nameof (context));
    if (presentation == null)
      throw new ArgumentNullException(nameof (presentation));
    return this.myFNext(lifetimeExec, context, presentation);
  }

  Action IResultListHandler.GoToPrevLocation(
    Lifetime lifetimeExec,
    [NotNull] IDataContext context,
    [NotNull] ActionPresentation presentation)
  {
    if (context == null)
      throw new ArgumentNullException(nameof (context));
    if (presentation == null)
      throw new ArgumentNullException(nameof (presentation));
    return this.myFPrev(lifetimeExec, context, presentation);
  }

  [CanBeNull]
  public delegate Action Handler(
    Lifetime lifetimeExec,
    [NotNull] IDataContext context,
    [NotNull] ActionPresentation presentation);
}
