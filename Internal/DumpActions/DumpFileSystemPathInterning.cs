// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpFileSystemPathInterning
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Diagnostics;
using JetBrains.IDE.Diagnostics;
using JetBrains.IDE.Resources;
using JetBrains.Util;
using System;
using System.IO;
using System.Reflection;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.DumpActions;

[Action("DumpFileSystemPathInterning", typeof (Strings), "DumpFileSystemPathInterningStatsActionText", Id = 133123)]
public sealed class DumpFileSystemPathInterning : IExecutableAction, IAction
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
    FileSystemPathInternByConcurrentDictionary concurrentDictionary = (FileSystemPathInternByConcurrentDictionary) Assertion.NotNull<FieldInfo>(typeof (FileSystemPath).GetField("ourIntern", BindingFlags.Static | BindingFlags.NonPublic), "type.GetField(\"ourIntern\", BindingFlags.NonPublic | BindingFlags.Static)").GetValue((object) null);
    EditorDumper component = ApplicationDataConstantsExtensions.TryGetComponent<EditorDumper>(context);
    if (component != null)
      component.Dump(new Action<StreamWriter>(((FileSystemPathInternByConcurrentDictionaryBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) concurrentDictionary).Dump));
    else
      Dumper.DumpToNotepad(new Action<StreamWriter>(((FileSystemPathInternByConcurrentDictionaryBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) concurrentDictionary).Dump), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }
}
