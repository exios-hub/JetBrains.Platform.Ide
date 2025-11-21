// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Sources.AddReferenceFromSystemFolders
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Collections;
using JetBrains.IDE.AddReference.Items;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Platforms;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.AddReference.Sources;

[SolutionComponent]
public class AddReferenceFromSystemFolders : AddReferenceFromFoldersBase
{
  private readonly 
  #nullable disable
  IPlatformManager myPlatformManager;

  public AddReferenceFromSystemFolders(IPlatformManager platformManager)
  {
    this.myPlatformManager = platformManager;
  }

  protected override IEnumerable<AddAssemblyReference> GetAssemblyReferenceLocations(
    AddReferenceFromFoldersBase.Context context)
  {
    OneToListMap<string, Pair<VirtualFileSystemPath, TargetFrameworkId>> oneToListMap = new OneToListMap<string, Pair<VirtualFileSystemPath, TargetFrameworkId>>();
    foreach (TargetFrameworkId targetFrameworkId in (IEnumerable<TargetFrameworkId>) context.Project.TargetFrameworkIds)
    {
      if (context.IsInterrupted)
        yield break;
      if (!targetFrameworkId.IsCoreTargetFramework())
      {
        foreach (CompilePlatform compilePlatform in (IEnumerable<CompilePlatform>) this.myPlatformManager.GetCompilePlatforms(targetFrameworkId, context.Project))
        {
          foreach (FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData> assembliesFolder in (IEnumerable<VirtualFileSystemPath>) compilePlatform.ReferenceAssembliesFolders)
          {
            foreach (VirtualFileSystemPath childFile in (IEnumerable<VirtualFileSystemPath>) FileSystemPathEx.GetChildFiles<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>(assembliesFolder, "*.dll", (PathSearchFlags) 0, (FileSystemPathInternStrategy) 0))
              oneToListMap.Add(((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) childFile).Name, new Pair<VirtualFileSystemPath, TargetFrameworkId>(childFile, targetFrameworkId));
          }
        }
      }
    }
    foreach (KeyValuePair<string, IList<Pair<VirtualFileSystemPath, TargetFrameworkId>>> keyValuePair in oneToListMap)
    {
      string str;
      IList<Pair<VirtualFileSystemPath, TargetFrameworkId>> source;
      JetKeyValuePair.Deconstruct<string, IList<Pair<VirtualFileSystemPath, TargetFrameworkId>>>(keyValuePair, ref str, ref source);
      VirtualFileSystemPath virtualFileSystemPath1;
      TargetFrameworkId targetFrameworkId;
      source.OrderByDescending<Pair<VirtualFileSystemPath, TargetFrameworkId>, Version>((Func<Pair<VirtualFileSystemPath, TargetFrameworkId>, Version>) (x => x.Second.Version)).First<Pair<VirtualFileSystemPath, TargetFrameworkId>>().Deconstruct(ref virtualFileSystemPath1, ref targetFrameworkId);
      VirtualFileSystemPath virtualFileSystemPath2 = virtualFileSystemPath1;
      yield return new AddAssemblyReference(virtualFileSystemPath2, context.GetModificators(virtualFileSystemPath2), WellKnownGroups.SystemLibraries, string.Empty);
    }
  }
}
