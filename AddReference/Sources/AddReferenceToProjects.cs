// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Sources.AddReferenceToProjects
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.AddReference.Items;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Model2.Assemblies.Interfaces;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable
namespace JetBrains.IDE.AddReference.Sources;

[SolutionComponent]
public class AddReferenceToProjects : IAddReferenceSource
{
  private readonly 
  #nullable disable
  ISolution mySolution;

  public AddReferenceToProjects(ISolution solution) => this.mySolution = solution;

  public virtual IEnumerable<IAddReferenceItem> GetAddReferenceItems(
    Lifetime lifetime,
    IProject project)
  {
    HashSet<IProject> projectSet = new HashSet<IProject>();
    HashSet<IProject> allReferencingSet = new HashSet<IProject>()
    {
      project
    };
    this.DoClosure(project, projectSet);
    JetHashSet<IProject> referencedSet = EnumerableExJet.ToJetHashSet<IProject>(CollectionUtil.SelectNotNull<IProjectToProjectReference, IProject>(project.GetAllModuleReferences().OfType<IProjectToProjectReference>(), (Func<IProjectToProjectReference, IProject>) (x => ModuleReferencesResolveStoreEx.ResolveResult(x))));
    ICollection<IProject> allProjects = this.mySolution.GetAllProjects();
    foreach (IProject currentProject in (IEnumerable<IProject>) allProjects)
    {
      if (((Lifetime) ref lifetime).IsNotAlive)
        yield break;
      this.SearchReferencing(currentProject, allReferencingSet, new HashSet<IProject>((IEnumerable<IProject>) projectSet));
    }
    foreach (IProject project1 in allProjects.Where<IProject>((Func<IProject, bool>) (x => x.IsProjectFromUserView())))
    {
      if (((Lifetime) ref lifetime).IsNotAlive)
        break;
      AddReferenceItemModificators modificators = project1.IsSharedProject() || this.IsCompatibleFramework(project, project1) ? AddReferenceItemModificators.None : AddReferenceItemModificators.IncompatibleFramework;
      if (referencedSet.Contains(project1))
        modificators |= AddReferenceItemModificators.AlreadyAdded | modificators;
      else if (project1.Equals((object) project))
        modificators |= AddReferenceItemModificators.ReferenceToSelf | modificators;
      else if (allReferencingSet.Contains(project1))
        modificators |= AddReferenceItemModificators.ProjectWillAddCircular | modificators;
      yield return (IAddReferenceItem) new AddProjectReference(project1, modificators);
    }
  }

  private bool IsCompatibleFramework(IProject project, IProject otherProject)
  {
    foreach (TargetFrameworkId targetFrameworkId1 in (IEnumerable<TargetFrameworkId>) project.TargetFrameworkIds)
    {
      foreach (TargetFrameworkId targetFrameworkId2 in (IEnumerable<TargetFrameworkId>) otherProject.TargetFrameworkIds)
      {
        if (TargetFrameworkIdEx.IsReferenceAllowed(targetFrameworkId1, targetFrameworkId2))
          return true;
      }
    }
    return false;
  }

  private bool SearchReferencing(
    IProject currentProject,
    HashSet<IProject> allReferencing,
    HashSet<IProject> passed)
  {
    if (allReferencing.Contains(currentProject))
      return true;
    if (!passed.Add(currentProject))
      return false;
    bool flag = false;
    foreach (IProjectToProjectReference reference in currentProject.GetAllModuleReferences().OfType<IProjectToProjectReference>())
    {
      IProject currentProject1 = ModuleReferencesResolveStoreEx.ResolveResult(reference);
      if (currentProject1 != null)
        flag |= this.SearchReferencing(currentProject1, allReferencing, passed);
    }
    if (flag)
      allReferencing.Add(currentProject);
    return flag;
  }

  private void DoClosure(IProject currentProject, HashSet<IProject> closure)
  {
    if (!closure.Add(currentProject))
      return;
    foreach (IProjectToProjectReference reference in currentProject.GetAllModuleReferences().OfType<IProjectToProjectReference>())
    {
      IProject currentProject1 = ModuleReferencesResolveStoreEx.ResolveResult(reference);
      if (currentProject1 != null)
        this.DoClosure(currentProject1, closure);
    }
  }
}
