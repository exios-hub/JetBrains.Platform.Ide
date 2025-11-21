// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Documents.SharedDocumentsInconsistentModificationsHandler
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.I18n;
using JetBrains.DocumentManagers;
using JetBrains.IDE.Resources;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Threading;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.Documents;

[SolutionComponent]
public class SharedDocumentsInconsistentModificationsHandler
{
  public SharedDocumentsInconsistentModificationsHandler(
    Lifetime lifetime,
    SharedDocumentsSynchronizer sharedDocumentsSynchronizer,
    IEditorManager editorManager)
  {
    sharedDocumentsSynchronizer.InconsistentModificationsWhileSync.Advise(lifetime, (Action<HashSet<VirtualFileSystemPath>>) (paths =>
    {
      string str;
      if (!CollectionUtil.IsSingle<VirtualFileSystemPath>((ICollection<VirtualFileSystemPath>) paths))
        str = LocalizedStringExtensions.Format(Strings._Files_Text, new object[1]
        {
          (object) paths.Count
        });
      else
        str = LocalizedStringExtensions.Format(Strings.TheFile__Text, new object[1]
        {
          (object) CollectionUtil.SingleItem<VirtualFileSystemPath>((IEnumerable<VirtualFileSystemPath>) paths, (VirtualFileSystemPath) null)
        });
      if (!MessageBox.ShowYesNo(LocalizedStringExtensions.Format(Strings.InconsistentModificationsWereMadeTo_Text, new object[1]
      {
        (object) str
      }), (string) null, false))
        return;
      foreach (VirtualFileSystemPath path in paths)
        TaskEx.NoAwait((Task) editorManager.OpenFileAsync(path, OpenFileOptions.DefaultActivate));
    }));
  }
}
