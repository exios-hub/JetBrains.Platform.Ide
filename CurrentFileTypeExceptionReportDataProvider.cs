// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.CurrentFileTypeExceptionReportDataProvider
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.Components;
using JetBrains.Application.ExceptionReport;
using JetBrains.Application.Threading;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.TextControl;
using JetBrains.TextControl.CodeWithMe;
using JetBrains.TextControl.TextControlsManagement;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

#nullable disable
namespace JetBrains.IDE;

[ShellComponent]
public class CurrentFileTypeExceptionReportDataProvider : IExceptionReportDataProvider
{
  [CanBeNull]
  private readonly ILazy<TextControlProperties> myTextControlProperties;
  private readonly IShellLocks myShellLocks;

  public ViewableCollection<CurrentFileTypeExceptionReportDataProvider.IHandler> Handlers { get; }

  public CurrentFileTypeExceptionReportDataProvider(
    Lifetime lifetime,
    IShellLocks shellLocks,
    [CanBeNull, Optional] ILazy<TextControlProperties> textControlProperties)
  {
    this.myTextControlProperties = textControlProperties;
    this.myShellLocks = shellLocks;
    this.Handlers = new ViewableCollection<CurrentFileTypeExceptionReportDataProvider.IHandler>(lifetime);
  }

  void IExceptionReportDataProvider.ProvideExceptionData(Exception ex)
  {
    if (this.myTextControlProperties == null || !this.myTextControlProperties.IsValueCreated)
      return;
    ITextControl focusedTextControl = TextControlClientIdExtensions.ForCurrentClient(this.myTextControlProperties.Value.LastFocusedTextControlPerClient);
    if (focusedTextControl == null)
      return;
    new StringBuilder().Append("Current file extension: ");
    List<string> source = new List<string>();
    foreach (CurrentFileTypeExceptionReportDataProvider.IHandler handler in this.Handlers)
      source.AddRange((IEnumerable<string>) handler.Handle(this.myShellLocks, focusedTextControl));
    ExceptionEx.AddDataUnsafe<Exception>(ex, "LastExtension", CollectionUtil.IsSingle<string>((ICollection<string>) source) ? (object) source.Single<string>() : (object) source.ToArray<string>());
  }

  public interface IHandler
  {
    ICollection<string> Handle(IShellLocks shellLocks, ITextControl focusedTextControl);
  }
}
