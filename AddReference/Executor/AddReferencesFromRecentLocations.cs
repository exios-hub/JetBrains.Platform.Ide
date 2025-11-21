// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Executor.AddReferencesFromRecentLocations
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.DataContext;
using JetBrains.Application.Infra;
using JetBrains.Application.Settings;
using JetBrains.IDE.AddReference.Items;
using JetBrains.IDE.AddReference.Sources;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
namespace JetBrains.IDE.AddReference.Executor;

[SolutionComponent]
public class AddReferencesFromRecentLocations : AddReferenceFromFoldersBase
{
  private readonly ISolution mySolution;
  private readonly AssemblyInfoDatabase myAssemblyInfoDatabase;
  private readonly IContextBoundSettingsStoreLive mySolutionStore;
  private static readonly Expression<Func<AddReferencesSettings, IIndexedEntry<string, bool>>> ourRecentPaths = (Expression<Func<AddReferencesSettings, IIndexedEntry<string, bool>>>) (s => s.RecentPaths);
  private static readonly AddReferenceGroup ourGroup = new AddReferenceGroup(JetBrains.IDE.Resources.Strings.Recent_Text, 15);

  public AddReferencesFromRecentLocations(
    Lifetime lifetime,
    ISolution solution,
    ISettingsStore settingsStore,
    AssemblyInfoDatabase assemblyInfoDatabase)
  {
    this.mySolution = solution;
    this.myAssemblyInfoDatabase = assemblyInfoDatabase;
    Func<Lifetime, DataContexts, IDataContext> dataContext = solution.ToDataContext();
    this.mySolutionStore = settingsStore.BindToContextLive(lifetime, ContextRange.Custom(dataContext, dataContext), (BindToContextFlags) 0);
  }

  protected override IEnumerable<AddAssemblyReference> GetAssemblyReferenceLocations(
    AddReferenceFromFoldersBase.Context context)
  {
    IContextBoundSettingsStoreLive solutionStore = this.mySolutionStore;
    Expression<Func<AddReferencesSettings, IIndexedEntry<string, bool>>> expression = (Expression<Func<AddReferencesSettings, IIndexedEntry<string, bool>>>) (_ => _.RecentPaths);
    foreach (string enumEntryIndex in SettingsStoreEx.EnumEntryIndices<AddReferencesSettings, string, bool>((IContextBoundSettingsStore) solutionStore, expression, (IDictionary<SettingsKey, object>) null))
    {
      if (context.IsInterrupted)
        break;
      VirtualFileSystemPath virtualPathSafe = VirtualFileSystemPathExtensions.ParseVirtualPathSafe(enumEntryIndex, InteractionContext.SolutionContext, (FileSystemPathInternStrategy) 0);
      if (((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualPathSafe).IsAbsolute)
      {
        VirtualFileSystemPath solutionDirectory = this.mySolution.SolutionDirectory;
        string disambiguationPresentation = FileSystemPathEx.IsPrefixOf<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) solutionDirectory, (FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualPathSafe) ? ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualPathSafe).MakeRelativeTo((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) solutionDirectory).FullPath : ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualPathSafe).FullPath;
        AddReferenceItemModificators modificators = context.GetModificators(virtualPathSafe);
        TargetFrameworkId assemblyTargetFrameworkId = this.myAssemblyInfoDatabase.GetTargetFrameworkId(virtualPathSafe);
        if (TargetFrameworkId.op_Inequality(assemblyTargetFrameworkId, (TargetFrameworkId) null) && !context.Project.TargetFrameworkIds.Any<TargetFrameworkId>((Func<TargetFrameworkId, bool>) (targetFrameworkId => TargetFrameworkIdEx.IsReferenceAllowed(targetFrameworkId, assemblyTargetFrameworkId))))
          modificators |= AddReferenceItemModificators.IncompatibleFramework;
        yield return new AddAssemblyReference(virtualPathSafe, modificators, AddReferencesFromRecentLocations.ourGroup, disambiguationPresentation);
      }
    }
  }

  public bool HasAddReferenceItems()
  {
    return SettingsStoreEx.EnumEntryIndices<AddReferencesSettings, string, bool>((IContextBoundSettingsStore) this.mySolutionStore, (Expression<Func<AddReferencesSettings, IIndexedEntry<string, bool>>>) (_ => _.RecentPaths), (IDictionary<SettingsKey, object>) null).Any<string>();
  }

  public void Add([NotNull] VirtualFileSystemPath path)
  {
    SettingsStoreEx.SetIndexedValue<AddReferencesSettings, string, bool>((IContextBoundSettingsStore) this.mySolutionStore, AddReferencesFromRecentLocations.ourRecentPaths, ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) path).FullPath, true, (IDictionary<SettingsKey, object>) null);
  }

  public void Clear()
  {
    ContextBoundSettingStoreEx.ResetIndexedValues<AddReferencesSettings, string, bool>((IContextBoundSettingsStore) this.mySolutionStore, AddReferencesFromRecentLocations.ourRecentPaths, (IDictionary<SettingsKey, object>) null);
  }
}
