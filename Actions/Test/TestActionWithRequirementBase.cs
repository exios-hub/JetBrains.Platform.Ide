// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Actions.Test.TestActionWithRequirementBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.I18n;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.DocumentModel;
using JetBrains.DocumentModel.DataContext;
using JetBrains.DocumentModel.Transactions;
using JetBrains.Util;
using JetBrains.Util.dataStructures.TypedIntrinsics;
using JetBrains.Util.Logging;

#nullable disable
namespace JetBrains.IDE.Actions.Test;

public abstract class TestActionWithRequirementBase : 
  IExecutableAction,
  IAction,
  IActionWithExecuteRequirement
{
  public abstract IActionRequirement TryGetRequirement(IDataContext dataContext);

  public IActionRequirement GetRequirement(IDataContext dataContext)
  {
    IActionRequirement requirement = this.TryGetRequirement(dataContext);
    ILoggerEx.Verbose<string>(Logger.GetLogger(this.GetType()), "GetRequirement -> {0}", requirement?.ToString() ?? "<null>");
    return requirement ?? (IActionRequirement) EmptyRequirement.Instance;
  }

  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    bool flag = this.TryGetRequirement(context) != null;
    ILoggerEx.Verbose<bool>(Logger.GetLogger(this.GetType()), "Update -> {0}", flag);
    presentation.Visible = flag;
    return flag;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    ILogger logger = Logger.GetLogger(this.GetType());
    ILoggerEx.Verbose(logger, "Execute started");
    DocumentEditorContext data = context.GetData<DocumentEditorContext>(DocumentModelDataConstants.EDITOR_CONTEXT);
    if (data == null)
    {
      ILoggerEx.Verbose(logger, "Execute cancelled, editorContext == null");
    }
    else
    {
      DocumentTransactionManager component = ApplicationDataConstantsExtensions.GetComponent<DocumentTransactionManager>(context);
      IShellLocksEx.UndoUsingReadLock undoUsingReadLock = IShellLocksEx.UsingReadLock(ApplicationDataConstantsExtensions.GetComponent<IShellLocks>(context), "Src\\Actions\\Test\\TestActionWithRequirement.cs", nameof (Execute));
      try
      {
        using (component.CreateTransactionCookie((DefaultAction) 0, LocalizedStringExtensions.NON_LOCALIZABLE("CommentUncomment")))
        {
          DocumentOffset caretOffset = data.CaretOffset;
          DocumentCoords documentCoords = ((DocumentOffset) ref caretOffset).ToDocumentCoords();
          Int32<DocColumn> int32 = Int32<DocColumn>.op_Subtraction(data.Document.GetLineLength(((DocumentCoords) ref documentCoords).Line), ((DocumentCoords) ref documentCoords).Column);
          IDocument document = data.Document;
          caretOffset = data.CaretOffset;
          DocumentOffset documentOffset = ((DocumentOffset) ref caretOffset).Shift(Int32<DocColumn>.op_Explicit(int32));
          string str = $"// {this.GetActionName(context)}'s completed successfully.";
          DocumentExtensions.InsertText(document, documentOffset, str, (TextModificationSide) 0);
          ILoggerEx.Verbose(logger, "Execute finished");
        }
      }
      finally
      {
        ((IShellLocksEx.UndoUsingReadLock) ref undoUsingReadLock).Dispose();
      }
    }
  }

  protected virtual string GetActionName(IDataContext dataContext)
  {
    IActionRequirement requirement = this.TryGetRequirement(dataContext);
    return $"{this.GetType().Name}<{requirement.GetType().Name}>";
  }
}
