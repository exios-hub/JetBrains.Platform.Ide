// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Executor.AddReferencesSession
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Application.Threading;
using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.DocumentManagers.Transactions;
using JetBrains.IDE.AddReference.Action;
using JetBrains.IDE.AddReference.Items;
using JetBrains.Lifetimes;
using JetBrains.Platform.MsBuildHost.ProjectModel;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.ProjectsHost;
using JetBrains.ProjectModel.ProjectsHost.MsBuild;
using JetBrains.ProjectModel.ProjectsHost.SolutionHost;
using JetBrains.Rd.Base;
using JetBrains.Rd.Tasks;
using JetBrains.Rider.Model;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.AddReference.Executor;

public class AddReferencesSession
{
  private readonly LifetimeDefinition myLifetimeDefinition;
  private readonly IShellLocks myLocks;
  private readonly ISolutionHost mySolutionHost;
  private readonly IProject myProject;
  private readonly List<AddReferenceExtension> myExtensions;
  private readonly List<IAddReferenceSource> myReferenceSources;
  private readonly RdAddReferenceSession mySessionModel;
  private readonly System.Action<System.Action> myInvokeUnderTransaction;
  private readonly Dictionary<int, IAddReferenceItem> myItemsMapping = new Dictionary<int, IAddReferenceItem>();
  private readonly Dictionary<AddReferenceGroup, int> myGroupsMapping = new Dictionary<AddReferenceGroup, int>();
  private readonly object myLocker = new object();
  private int myNextItemId;
  private int myNextGroupId;

  public AddReferencesSession(
    Lifetime lifetime,
    IShellLocks locks,
    ISolutionHost solutionHost,
    IProject project,
    System.Action<System.Action> invokeUnderTransaction,
    RdAddReferenceSession sessionModel)
  {
    AddReferencesSession referencesSession = this;
    this.myLifetimeDefinition = ((Lifetime) ref lifetime).CreateNested();
    this.myLocks = locks;
    this.mySolutionHost = solutionHost;
    this.myProject = project;
    this.myInvokeUnderTransaction = invokeUnderTransaction;
    ISolution solution = project.GetSolution();
    this.myExtensions = solution.GetComponents<AddReferenceExtension>().Where<AddReferenceExtension>((Func<AddReferenceExtension, bool>) (x => x.IsApplicable(project))).ToList<AddReferenceExtension>();
    this.myReferenceSources = solution.GetComponents<IAddReferenceSource>().Where<IAddReferenceSource>((Func<IAddReferenceSource, bool>) (source => referencesSession.myExtensions.All<AddReferenceExtension>((Func<AddReferenceExtension, bool>) (ext => ext.IsSupportedSource(source))))).ToList<IAddReferenceSource>();
    this.mySessionModel = sessionModel;
    RdTaskEx.SetVoid<List<int>>(this.mySessionModel.Add, new System.Action<List<int>>(this.AddHandler), (IScheduler) null, (IScheduler) null);
    RdTaskEx.SetVoid<List<string>>(this.mySessionModel.AddByPath, new System.Action<List<string>>(this.AddByPathHandler), (IScheduler) null, (IScheduler) null);
    this.mySessionModel.ClearRecent.Advise(lifetime, new System.Action<Unit>(this.ClearRecentHandler));
    ICollection<TargetFrameworkId> ids;
    if (this.myProject.ShouldAddAssemblyReferencesFor(out ids))
      RdReactiveEx.SetValue<string>(this.mySessionModel.Message, LocalizedStringExtensions.Format(JetBrains.IDE.Resources.Strings.AssemblyReferencesWillBeAddedOnlyFor_Text, new object[1]
      {
        (object) LocalizedStringUtils.JoinEnumeration(ids.Select<TargetFrameworkId, string>((Func<TargetFrameworkId, string>) (x => LocalizedStringExtensions.NON_LOCALIZABLE(x.PresentableString))))
      }));
    this.CollectPossibleReferences();
  }

  private async void CollectPossibleReferences()
  {
    AddReferencesSession referencesSession = this;
    // ISSUE: reference to a compiler-generated method
    await Task.WhenAll(referencesSession.myReferenceSources.Select<IAddReferenceSource, Task>(new Func<IAddReferenceSource, Task>(referencesSession.\u003CCollectPossibleReferences\u003Eb__14_0)));
    // ISSUE: reference to a compiler-generated method
    IThreadingEx.Queue((IThreading) referencesSession.myLocks, OuterLifetime.op_Implicit(referencesSession.myLifetimeDefinition.Lifetime), "Finish calculating possible references", new System.Action(referencesSession.\u003CCollectPossibleReferences\u003Eb__14_1), "Src\\AddReference\\Executor\\AddReferencesSession.cs", nameof (CollectPossibleReferences));
  }

  private void AddHandler(List<int> ids)
  {
    List<IAddReferenceItem> list;
    lock (this.myLocker)
      list = ids.Select<int, IAddReferenceItem>((Func<int, IAddReferenceItem>) (id => this.myItemsMapping[id])).ToList<IAddReferenceItem>();
    this.Commit((ICollection<IAddReferenceItem>) list);
  }

  private void AddByPathHandler(List<string> paths)
  {
    List<VirtualFileSystemPath> list1 = paths.Select<string, VirtualFileSystemPath>((Func<string, VirtualFileSystemPath>) (s => VirtualFileSystemPathExtensions.ParseVirtualPathSafe(s, InteractionContext.SolutionContext, (FileSystemPathInternStrategy) 0))).Where<VirtualFileSystemPath>((Func<VirtualFileSystemPath, bool>) (location => !((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) location).IsEmpty)).ToList<VirtualFileSystemPath>();
    List<IAddReferenceItem> list2 = list1.Select<VirtualFileSystemPath, IAddReferenceItem>((Func<VirtualFileSystemPath, IAddReferenceItem>) (location => (IAddReferenceItem) new AddAssemblyReference(location))).ToList<IAddReferenceItem>();
    AddReferencesFromRecentLocations component = this.myProject.GetComponent<AddReferencesFromRecentLocations>();
    foreach (VirtualFileSystemPath path in list1)
      component.Add(path);
    this.Commit((ICollection<IAddReferenceItem>) list2);
  }

  private void ClearRecentHandler(Unit _)
  {
    this.myProject.GetComponent<AddReferencesFromRecentLocations>().Clear();
  }

  private void SendItems([NotNull] List<IAddReferenceItem> items)
  {
    List<RdAddReferenceGroup> referenceGroups = new List<RdAddReferenceGroup>();
    List<RdAddReferenceItem> referenceItems = new List<RdAddReferenceItem>();
    foreach (IAddReferenceItem referenceItem in items)
    {
      AddReferenceItemModificators modificators = referenceItem.Modificators;
      foreach (AddReferenceExtension extension in this.myExtensions)
        modificators = extension.PatchModificators(modificators);
      AddReferenceGroup actualItemGroup = referenceItem.GetActualItemGroup(modificators);
      int num1;
      if (!this.myGroupsMapping.TryGetValue(actualItemGroup, out num1))
      {
        num1 = this.myNextGroupId++;
        this.myGroupsMapping.Add(actualItemGroup, num1);
        RdAddReferenceGroup addReferenceGroup = new RdAddReferenceGroup(num1, actualItemGroup.PresentableName, actualItemGroup.Priority);
        referenceGroups.Add(addReferenceGroup);
      }
      int num2 = this.myNextItemId++;
      this.myItemsMapping.Add(num2, referenceItem);
      RdAddReferenceItem addReferenceItem = referenceItem.ToRdAddReferenceItem(num2, num1, modificators);
      referenceItems.Add(addReferenceItem);
    }
    this.mySessionModel.References(new RdAddReferenceBatch(referenceGroups, referenceItems));
  }

  private void Commit(ICollection<IAddReferenceItem> addReferenceItems)
  {
    IThreadingEx.AssertMainThread((IThreading) this.myLocks);
    this.myLifetimeDefinition.Terminate();
    if (CollectionUtil.IsEmpty<IAddReferenceItem>(addReferenceItems))
      return;
    IShellLocksEx.UndoUsingReadLock undoUsingReadLock = IShellLocksEx.UsingReadLock(this.myLocks, "Src\\AddReference\\Executor\\AddReferencesSession.cs", nameof (Commit));
    try
    {
      this.ExecuteHost<IProject>(this.mySolutionHost, this.myProject, (System.Action<IProjectHost, IProjectMark, IProject>) ((host, mark, project) =>
      {
        MsBuildProjectHost msBuildHost = host as MsBuildProjectHost;
        if (msBuildHost == null)
          this.VisitElements(addReferenceItems, this.GetCustomCommitter(project, (MsBuildProjectModelSession) null) ?? (AddReferenceItemVisitor) new DefaultReferenceExecutor(project.GetComponent<IProjectModelEditor>(), project));
        else
          this.myInvokeUnderTransaction((System.Action) (() =>
          {
            msBuildHost.EditProject(mark, (System.Action<MsBuildProjectModelSession>) (session => this.VisitElements(addReferenceItems, this.GetCustomCommitter(project, session) ?? (AddReferenceItemVisitor) new AddReferenceExecutor(this.myProject, session, onReferenceError: (System.Action<string>) (error => MessageBox.ShowError(error, JetBrains.IDE.Resources.Strings.CanNotAddReference_Caption))))));
            this.mySolutionHost.ReloadProjectAsync(mark);
          }));
      }));
    }
    finally
    {
      ((IShellLocksEx.UndoUsingReadLock) ref undoUsingReadLock).Dispose();
    }
  }

  [CanBeNull]
  private AddReferenceItemVisitor GetCustomCommitter(
    [NotNull] IProject project,
    [CanBeNull] MsBuildProjectModelSession session)
  {
    foreach (AddReferenceExtension extension in this.myExtensions)
    {
      AddReferenceItemVisitor customCommitter = extension.CreateCustomCommitter(project, session);
      if (customCommitter != null)
        return customCommitter;
    }
    return (AddReferenceItemVisitor) null;
  }

  private void ExecuteHost<TProjectItem>(
    [NotNull] ISolutionHost solutionHost,
    [NotNull] TProjectItem projectItem,
    [NotNull] System.Action<IProjectHost, IProjectMark, TProjectItem> action)
    where TProjectItem : IProjectElement
  {
    IProjectMark projectMark = projectItem.GetProject().GetProjectMark();
    if (projectMark == null)
      return;
    IProjectHost projectHost = solutionHost.GetProjectHost(projectMark);
    if (projectHost == null)
      return;
    action(projectHost, projectMark, projectItem);
  }

  private void VisitElements(
    [NotNull] ICollection<IAddReferenceItem> addReferenceItems,
    [NotNull] AddReferenceItemVisitor committer)
  {
    foreach (IAddReferenceItem addReferenceItem in (IEnumerable<IAddReferenceItem>) addReferenceItems)
      addReferenceItem.Visit(committer);
  }
}
