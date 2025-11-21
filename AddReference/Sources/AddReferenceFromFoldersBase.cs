// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Sources.AddReferenceFromFoldersBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.IDE.AddReference.Items;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Model2.Assemblies.Interfaces;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.AddReference.Sources;

public abstract class AddReferenceFromFoldersBase : IAddReferenceSource
{
  public 
  #nullable disable
  IEnumerable<IAddReferenceItem> GetAddReferenceItems(Lifetime lifetime, IProject project)
  {
    if (!project.CanAddAssemblyReferences())
      return (IEnumerable<IAddReferenceItem>) EmptyList<IAddReferenceItem>.Instance;
    IModuleReferencesResolveStore resolveStore = project.GetComponent<IModuleReferencesResolveStore>();
    ISet<VirtualFileSystemPath> set1 = EnumerableExJet.ToSet<VirtualFileSystemPath>(CollectionUtil.SelectNotNull<IAssemblyFile, VirtualFileSystemPath>(project.GetSolution().GetAllAssemblies().SelectMany<IAssembly, IAssemblyFile>((Func<IAssembly, IEnumerable<IAssemblyFile>>) (x => (IEnumerable<IAssemblyFile>) x.GetFiles())), (Func<IAssemblyFile, VirtualFileSystemPath>) (x => x.Location?.AssemblyPhysicalPath)));
    ISet<VirtualFileSystemPath> set2 = EnumerableExJet.ToSet<VirtualFileSystemPath>(CollectionUtil.SelectNotNull<IAssemblyFile, VirtualFileSystemPath>(CollectionUtil.SelectNotNull<IProjectToAssemblyReference, IAssembly>(project.GetAllModuleReferences().OfType<IProjectToAssemblyReference>(), (Func<IProjectToAssemblyReference, IAssembly>) (x => ModuleReferencesResolveStoreEx.ResolveResult(x, resolveStore))).SelectMany<IAssembly, IAssemblyFile>((Func<IAssembly, IEnumerable<IAssemblyFile>>) (x => (IEnumerable<IAssemblyFile>) x.GetFiles())), (Func<IAssemblyFile, VirtualFileSystemPath>) (x => x.Location?.AssemblyPhysicalPath)));
    return (IEnumerable<IAddReferenceItem>) this.GetAssemblyReferenceLocations(new AddReferenceFromFoldersBase.Context(lifetime, project, set1, set2));
  }

  protected abstract IEnumerable<AddAssemblyReference> GetAssemblyReferenceLocations(
    [NotNull] AddReferenceFromFoldersBase.Context context);

  protected sealed class Context
  {
    private readonly Lifetime myLifetime;

    [NotNull]
    public IProject Project { get; }

    [NotNull]
    public ISet<VirtualFileSystemPath> SolutionAssemblies { get; }

    [NotNull]
    public ISet<VirtualFileSystemPath> ProjectAssemblies { get; }

    public Context(
      Lifetime lifetime,
      [NotNull] IProject project,
      [NotNull] ISet<VirtualFileSystemPath> solutionAssemblies,
      [NotNull] ISet<VirtualFileSystemPath> projectAssemblies)
    {
      this.myLifetime = lifetime;
      this.Project = project;
      this.SolutionAssemblies = solutionAssemblies;
      this.ProjectAssemblies = projectAssemblies;
    }

    public bool IsInterrupted => ((Lifetime) ref this.myLifetime).IsNotAlive;

    public AddReferenceItemModificators GetModificators([NotNull] VirtualFileSystemPath location)
    {
      AddReferenceItemModificators modificators = AddReferenceItemModificators.None;
      if (this.SolutionAssemblies.Contains(location))
        modificators |= AddReferenceItemModificators.ExistingLibrary;
      if (this.ProjectAssemblies.Contains(location))
        modificators |= AddReferenceItemModificators.AlreadyAdded;
      if (((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) location).IsEmpty || !((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) location).IsAbsolute || !((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) location).ExistsFile)
        modificators |= AddReferenceItemModificators.Missing;
      return modificators;
    }
  }
}
