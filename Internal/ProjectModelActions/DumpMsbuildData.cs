// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.ProjectModelActions.DumpMsbuildData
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
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.ProjectModel.ExtraData;
using JetBrains.ProjectModel.Update;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.ProjectModelActions;

[Action("DumpMsbuildData", typeof (JetBrains.IDE.Resources.Strings), "DumpMsbuildDataActionText", Id = 8373)]
public class DumpMsbuildData : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return ApplicationDataConstantsExtensions.TryGetComponent<IMsBuildDataStorage>(context) != null;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    IMsBuildDataStorage storage = ApplicationDataConstantsExtensions.TryGetComponent<IMsBuildDataStorage>(context);
    Assertion.Assert(storage != null, "storage != null");
    ISolution solution = context.GetData<ISolution>(ProjectModelDataConstants.SOLUTION);
    Assertion.NotNull<ISolution>(solution, "solution");
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer =>
    {
      List<VirtualFileSystemPath> list = solution.GetAllProjects().Select<IProject, VirtualFileSystemPath>((Func<IProject, VirtualFileSystemPath>) (project => project.ProjectFileLocation)).Where<VirtualFileSystemPath>((Func<VirtualFileSystemPath, bool>) (path => !FileSystemPathEx.IsNullOrEmpty((IPath) path))).ToList<VirtualFileSystemPath>();
      list.Sort((IComparer<VirtualFileSystemPath>) SortUtil.VirtualFileSystemPathComparer.Instance);
      Comparison<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>> comparison = (Comparison<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>>) ((p1, p2) =>
      {
        int num = StringComparer.Ordinal.Compare(p1.Key.First.Name, p2.Key.First.Name);
        return num != 0 ? num : SortUtil.VirtualFileSystemPathComparer.Instance.Compare(p1.Key.Second, p2.Key.Second);
      });
      Func<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>, string> toString = (Func<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>, string>) (pair => $"{pair.Key.Second} ({pair.Key.First}) [{pair.Value}]");
      foreach (VirtualFileSystemPath projectFilePath in list)
      {
        IMsBuildData data = storage.TryGetData(projectFilePath);
        if (data != null)
        {
          writer.WriteLine("Project {0}", (object) projectFilePath);
          writer.WriteLine("Files in all frameworks:");
          DumpMsbuildData.WritePaths<KeyValuePair<VirtualFileSystemPath, BuildAction>>(writer, "Compile items:", (IEnumerable<KeyValuePair<VirtualFileSystemPath, BuildAction>>) data.Files.ItemsInAllTargetFrameworkIds.IncludedItems, (Comparison<KeyValuePair<VirtualFileSystemPath, BuildAction>>) ((p1, p2) => SortUtil.VirtualFileSystemPathComparer.Instance.Compare(p1.Key, p2.Key)), (Func<KeyValuePair<VirtualFileSystemPath, BuildAction>, string>) (p => $"{p.Key.ToString()} {p.Value.ToString()}"));
          DumpMsbuildData.WritePaths<VirtualFileSystemPath>(writer, "Excluded items:", (IEnumerable<VirtualFileSystemPath>) data.Files.ItemsInAllTargetFrameworkIds.ExcludedItems, new Comparison<VirtualFileSystemPath>(SortUtil.VirtualFileSystemPathComparer.Instance.Compare), (Func<VirtualFileSystemPath, string>) (p => p.ToString()));
          foreach (TargetFrameworkId key in (IEnumerable<TargetFrameworkId>) data.Files.ItemsPerTargetFrameworkId.Keys.OrderBy<TargetFrameworkId, string>((Func<TargetFrameworkId, string>) (t => t.PresentableString)))
          {
            writer.WriteLine("Extra files in {0}:", (object) key.PresentableString);
            DumpMsbuildData.WritePaths<KeyValuePair<VirtualFileSystemPath, BuildAction>>(writer, "Compile items:", (IEnumerable<KeyValuePair<VirtualFileSystemPath, BuildAction>>) data.Files.ItemsPerTargetFrameworkId[key].IncludedItems, (Comparison<KeyValuePair<VirtualFileSystemPath, BuildAction>>) ((p1, p2) => SortUtil.VirtualFileSystemPathComparer.Instance.Compare(p1.Key, p2.Key)), (Func<KeyValuePair<VirtualFileSystemPath, BuildAction>, string>) (p => $"{p.Key.ToString()} {p.Value.ToString()}"));
            DumpMsbuildData.WritePaths<VirtualFileSystemPath>(writer, "Excluded items:", (IEnumerable<VirtualFileSystemPath>) data.Files.ItemsPerTargetFrameworkId[key].ExcludedItems, new Comparison<VirtualFileSystemPath>(SortUtil.VirtualFileSystemPathComparer.Instance.Compare), (Func<VirtualFileSystemPath, string>) (p => p.ToString()));
          }
          DumpMsbuildData.WritePaths<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>>(writer, "Referenced projects", (IEnumerable<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>>) data.ReferencedProjects, comparison, toString);
          DumpMsbuildData.WritePaths<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>>(writer, "Referenced assemblies", (IEnumerable<KeyValuePair<Pair<TargetFrameworkId, VirtualFileSystemPath>, IProjectReferenceProperties>>) data.ReferencedAssemblies, comparison, toString);
        }
      }
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }

  private static void WritePaths<T>(
    StreamWriter writer,
    string title,
    IEnumerable<T> items,
    Comparison<T> comparison,
    Func<T, string> toString)
  {
    writer.WriteLine(title);
    List<T> objList = new List<T>(items);
    objList.Sort(comparison);
    foreach (T obj in objList)
      writer.WriteLine("\t{0}", (object) toString(obj));
  }
}
