// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.EditorManagerEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Changes;
using JetBrains.Application.Threading;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.ProjectModel;
using JetBrains.TextControl;
using JetBrains.TextControl.Transport;
using JetBrains.Threading;
using JetBrains.Util;
using JetBrains.Util.Logging;
using JetBrains.Util.Special;
using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

#nullable enable
namespace JetBrains.IDE;

public static class EditorManagerEx
{
  /// <summary>
  /// Begins closing the text control, and does not wait for the operation to complete. Use async version to control that.
  /// </summary>
  public static void CloseTextControl(
    this IEditorManager editorManager,
    ITextControl textControl,
    CloseTextControlSaveOptions mode = 1)
  {
    TaskEx.NoAwait(editorManager.CloseTextControlAsync(textControl, mode));
  }

  public static Task<ITextControl?> OpenFile(
    this IEditorManager editorManager,
    VirtualFileSystemPath fileName,
    OpenFileOptions options,
    IThreading threading,
    Action<ITextControl> whenTextControlBoundAction,
    Action? noTextControlAction = null)
  {
    return TextControlExtensions.WhenBound(editorManager.OpenFileAsync(fileName, options), threading, whenTextControlBoundAction, noTextControlAction);
  }

  /// <summary> Opens project file async and executes action when text control is created and bound. If no text control nothing is performed
  /// </summary>
  public static Task<ITextControl?> OpenProjectFile(
    this IEditorManager editorManager,
    IProjectFile projectFile,
    OpenFileOptions options,
    IThreading threading,
    Action<ITextControl> whenTextControlBoundAction,
    Action? noTextControlAction = null)
  {
    return TextControlExtensions.WhenBound(editorManager.OpenProjectFileAsync(projectFile, options), threading, whenTextControlBoundAction, noTextControlAction);
  }

  /// <summary>
  /// After we already got a text control, ensure applicable open-options on it.
  /// Either when we decide we got an already-open good text control (then it's the only place), or after calling front (as a backup in case front messes up).
  /// </summary>
  /// <param name="textControl">Target.</param>
  /// <param name="options">Options for:
  /// • Activation (make visible, set focus).
  /// • Selection.
  /// • Caret.
  /// Any others are not applicable at this moment (though we might think of doing TargetFramework context etc).</param>
  public static void TextControlLevelOpenFileOptionsHelper(
    ITextControl textControl,
    OpenFileOptions options)
  {
    ILogger logger = Logger.GetLogger(typeof (ITextControl));
    ILogger ilogger = logger;
    bool flag;
    JetLogVerboseInterpolatedStringHandler interpolatedStringHandler = new JetLogVerboseInterpolatedStringHandler(37, 4, (ILog) logger, ref flag);
    if (flag)
    {
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted(nameof (TextControlLevelOpenFileOptionsHelper));
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" working on text control ");
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<ITextControl>(textControl);
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" to apply ");
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted("OpenFileOptions");
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" ");
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<GeneralUtil.DeferQuotedObject>(GeneralUtil.QuoteIfNeeded((object) options));
      ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(".");
    }
    ref JetLogVerboseInterpolatedStringHandler local = ref interpolatedStringHandler;
    ILoggerEx.Verbose(ilogger, ref local);
    switch (((OpenFileOptions) ref options).Activation - -1)
    {
      case 0:
        (ImmutableArray<DocOffsetAndVirtualRange>, ModificationStamp)? selectionAndCaret = ((OpenFileOptions) ref options).SelectionAndCaret;
        if (!selectionAndCaret.HasValue)
          break;
        (ImmutableArray<DocOffsetAndVirtualRange>, ModificationStamp) valueOrDefault = selectionAndCaret.GetValueOrDefault();
        textControl.Transport.AwdSelection.Value = ImmutableArrayExtensions.ToArray<DocOffsetAndVirtualRange>(valueOrDefault.Item1);
        DocOffsetAndVirtual end = ImmutableArrayExtensions.Last<DocOffsetAndVirtualRange>(valueOrDefault.Item1).End;
        textControl.Scrolling.ScrollTo(textControl.Coords.FromDocOffsetAndVirtual(end), (TextControlScrollType) 5);
        break;
      case 1:
        textControl.Window.Focus();
        goto case 0;
      case 2:
        textControl.Window.Show();
        goto case 0;
      default:
        ILoggerEx.LogAssertion(Logger.GetLogger<OpenFileOptions>(), (Exception) new ArgumentOutOfRangeException("TabActivation", (object) ((OpenFileOptions) ref options).Activation, "Unsupported tab activation mode."));
        goto case 1;
    }
  }
}
