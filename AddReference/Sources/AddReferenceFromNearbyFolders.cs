// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Sources.AddReferenceFromNearbyFolders
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Infra;
using JetBrains.IDE.AddReference.Items;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Platforms;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.AddReference.Sources;

[SolutionComponent]
public class AddReferenceFromNearbyFolders : AddReferenceFromFoldersBase
{
  private readonly IPlatformManager myPlatformManager;
  private readonly AssemblyInfoDatabase myAssemblyInfoDatabase;
  private readonly ISolution mySolution;

  public AddReferenceFromNearbyFolders(
    IPlatformManager platformManager,
    AssemblyInfoDatabase assemblyInfoDatabase,
    ISolution solution)
  {
    this.myPlatformManager = platformManager;
    this.myAssemblyInfoDatabase = assemblyInfoDatabase;
    this.mySolution = solution;
  }

  protected override IEnumerable<AddAssemblyReference> GetAssemblyReferenceLocations(
    AddReferenceFromFoldersBase.Context context)
  {
    HashSet<VirtualFileSystemPath> ignoreDirectories = new HashSet<VirtualFileSystemPath>();
    foreach (IProject allProject in (IEnumerable<IProject>) this.mySolution.GetAllProjects())
    {
      CollectionUtil.AddRange<VirtualFileSystemPath, VirtualFileSystemPath>((ICollection<VirtualFileSystemPath>) ignoreDirectories, (IEnumerable<VirtualFileSystemPath>) allProject.GetOutputDirectories());
      CollectionUtil.AddRange<VirtualFileSystemPath, VirtualFileSystemPath>((ICollection<VirtualFileSystemPath>) ignoreDirectories, (IEnumerable<VirtualFileSystemPath>) allProject.GetIntermediateDirectories());
    }
    IEnumerable<VirtualFileSystemPath> virtualFileSystemPaths = ((IEnumerable<VirtualFileSystemPath>) EnumerableExJet.ToJetHashSet<VirtualFileSystemPath>(context.SolutionAssemblies.Select<VirtualFileSystemPath, VirtualFileSystemPath>((Func<VirtualFileSystemPath, VirtualFileSystemPath>) (x => ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) x).Directory)))).Where<VirtualFileSystemPath>((Func<VirtualFileSystemPath, bool>) (x => !this.myPlatformManager.IsPlatformFolder(x) && !ignoreDirectories.Contains(x)));
    List<VirtualFileSystemPath> source = new List<VirtualFileSystemPath>();
    foreach (VirtualFileSystemPath virtualFileSystemPath in virtualFileSystemPaths)
    {
      if (context.IsInterrupted)
        yield break;
      foreach (VirtualFileSystemPath childFile in (IEnumerable<VirtualFileSystemPath>) FileSystemPathEx.GetChildFiles<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath, "*.dll", (PathSearchFlags) 0, (FileSystemPathInternStrategy) 0))
        source.Add(childFile);
    }
    ISet<string> duplicatedPaths = EnumerableExJet.ToSet<string>(source.GroupBy<VirtualFileSystemPath, string>((Func<VirtualFileSystemPath, string>) (x => ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) x).Name)).Where<IGrouping<string, VirtualFileSystemPath>>((Func<IGrouping<string, VirtualFileSystemPath>, bool>) (x => CollectionUtil.HasMultiple<VirtualFileSystemPath>((IEnumerable<VirtualFileSystemPath>) x))).Select<IGrouping<string, VirtualFileSystemPath>, string>((Func<IGrouping<string, VirtualFileSystemPath>, string>) (x => x.Key)));
    foreach (VirtualFileSystemPath virtualFileSystemPath in source)
    {
      if (context.IsInterrupted)
        break;
      AddReferenceItemModificators modificators = context.GetModificators(virtualFileSystemPath);
      TargetFrameworkId assemblyTargetFrameworkId = this.myAssemblyInfoDatabase.GetTargetFrameworkId(virtualFileSystemPath);
      if (TargetFrameworkId.op_Inequality(assemblyTargetFrameworkId, (TargetFrameworkId) null) && !context.Project.TargetFrameworkIds.Any<TargetFrameworkId>((Func<TargetFrameworkId, bool>) (targetFrameworkId => TargetFrameworkIdEx.IsReferenceAllowed(targetFrameworkId, assemblyTargetFrameworkId))))
        modificators |= AddReferenceItemModificators.IncompatibleFramework;
      string disambiguationPresentation = string.Empty;
      if (duplicatedPaths.Contains(((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).Name))
      {
        VirtualFileSystemPath solutionDirectory = this.mySolution.SolutionDirectory;
        disambiguationPresentation = FileSystemPathEx.IsPrefixOf<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) solutionDirectory, (FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath) ? ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).MakeRelativeTo((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) solutionDirectory).FullPath : ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).FullPath;
      }
      yield return new AddAssemblyReference(virtualFileSystemPath, modificators, WellKnownGroups.OtherLibraries, disambiguationPresentation);
    }
  }
}
