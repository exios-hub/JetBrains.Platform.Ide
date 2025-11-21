// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DocumentMarkupDiagnostics.DumpDocumentMarkupAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.DataContext;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.DocumentModel;
using JetBrains.DocumentModel.DataContext;
using JetBrains.IDE.Resources;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.TextControl.Data;
using JetBrains.TextControl.DocumentMarkup;
using JetBrains.Util;
using JetBrains.Util.dataStructures;
using JetBrains.Util.Special;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.DocumentMarkupDiagnostics;

[Action(typeof (Strings), "DumpDocumentMarkupActionText", Id = 92)]
public class DumpDocumentMarkupAction : IExecutableAction, IAction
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
    IDocument document = context.GetData<IDocument>(DocumentModelDataConstants.DOCUMENT);
    if (document == null)
      return;
    IDocumentMarkupManager component = ApplicationDataConstantsExtensions.TryGetComponent<IDocumentMarkupManager>(context);
    if (component == null)
      return;
    IDocumentMarkup markupModel = component.GetMarkupModel(document);
    ISolution data = context.GetData<ISolution>(ProjectModelDataConstants.SOLUTION);
    if (data == null)
      return;
    IEnumerable<IHighlighter> highlighters = markupModel.GetHighlightersOver(document.DocumentRange, (OnWriteLockRequestedBehavior) 1, (Func<IHighlighter, bool>) null);
    ((InterruptableReadActivity) new InterruptableReadActivityThe(data.GetSolutionLifetimes().UntilSolutionCloseLifetime, data.Locks, (InterruptionSet) null, "Src\\Internal\\DocumentMarkupDiagnostics\\DumpDocumentMarkupAction.cs", nameof (Execute))
    {
      FuncRun = (Action) (() => DumpDocumentMarkupAction.DumpToNotepad((Action<StreamWriter>) (writer =>
      {
        foreach (IHighlighter ihighlighter in highlighters)
        {
          TextRange range = ((IRangeable) ihighlighter).Range;
          writer.Write("[{0},{1}] ", (object) ((TextRange) ref range).StartOffset, (object) ((TextRange) ref range).EndOffset);
          writer.Write(", IsValid={0}", (object) ((IRangeable) ihighlighter).IsValid);
          writer.Write(", {0}", (object) ihighlighter.AttributeId);
          writer.Write(", Key={0} [{1}]", (object) ihighlighter.Key, ihighlighter.Key != null ? (object) ihighlighter.Key.GetHashCode().ToString() : (object) "null");
          writer.Write(", DocHash={0}", (object) ((IRangeable) ihighlighter).Document.GetHashCode());
          writer.Write(", Tooltip={0}", (object) GeneralUtil.QuoteIfNeeded((object) ihighlighter.TryGetTooltip((HighlighterTooltipKind) 1)));
          writer.Write(", Data={0}", ihighlighter.UserData == null ? (object) "null" : (object) ihighlighter.UserData.ToString());
          writer.WriteLine();
        }
        writer.WriteLine();
        foreach (KeyValuePair<object, object> keyValuePair in ((IUserDataHolder) document).EnumerateData())
          writer.WriteLine("{0} = {1}", keyValuePair.Key, keyValuePair.Value);
      })))
    }).DoStart();
  }

  private static void DumpToNotepad(Action<StreamWriter> writer)
  {
    FileSystemPath temporaryFile = FileSystemDefinition.CreateTemporaryFile((FileSystemPath) null, ".txt", "", (Action<FileStream>) null);
    FileSystemPathOpenEx.WriteTextStreamDenyWrite<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) temporaryFile, Encoding.UTF8, writer);
    Process.Start(((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) temporaryFile).FullPath);
  }
}
