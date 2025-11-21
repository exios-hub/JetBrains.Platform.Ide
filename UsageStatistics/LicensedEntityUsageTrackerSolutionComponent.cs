// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.LicensedEntityUsageTrackerSolutionComponent
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Components;
using JetBrains.Application.License2;
using JetBrains.Application.License2.Usage;
using JetBrains.Application.Threading;
using JetBrains.Application.Threading.Tasks;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Tasks;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[SolutionComponent]
public class LicensedEntityUsageTrackerSolutionComponent(
  Lifetime lifetime,
  LicensedEntityUsageTracker usageTracker,
  ISolution solution,
  IViewableProjectsCollection projectsCollection,
  IImmutableEnumerable<ILicensedEntityUsageCheckerByProject> usageCheckers,
  IShellLocks locks,
  ILicense2CheckComponent license2CheckComponent) : 
  ISolutionLoadTasksAfterDoneListener,
  ISolutionLoadTasksListenerBase
{
  public async Task OnSolutionLoadAfterDoneAsync(
    OuterLifetime outerLifetime,
    ISolutionLoadTasksSchedulerThreading threading)
  {
    LicensedEntityUsageTrackerSolutionComponent solutionComponent = this;
    await threading.YieldToIfNeeded(outerLifetime, (Scheduling) 2, "Src\\UsageStatistics\\LicensedEntityUsageTrackerSolutionComponent.cs", nameof (OnSolutionLoadAfterDoneAsync));
    // ISSUE: reference to a compiler-generated method
    projectsCollection.Projects.View(lifetime, new Action<Lifetime, IProject>(solutionComponent.\u003COnSolutionLoadAfterDoneAsync\u003Eb__8_0), "Src\\UsageStatistics\\LicensedEntityUsageTrackerSolutionComponent.cs", nameof (OnSolutionLoadAfterDoneAsync));
    // ISSUE: reference to a compiler-generated method
    IPropertyEx.WhenTrue(((IThreading) locks).Dispatcher.IsAsyncBehaviorAllowed, lifetime, new Action<Lifetime>(solutionComponent.\u003COnSolutionLoadAfterDoneAsync\u003Eb__8_1));
  }

  private void MarkEntitiesUsed(
    IImmutableEnumerable<ILicensedEntityUsageCheckerByProject> checkers,
    ICollection<IProject> projects)
  {
    if (ImmutableEnumerableExtensions.IsEmpty<ILicensedEntityUsageCheckerByProject>(checkers))
      return;
    JetHashSet<ILicensedEntity> jetHashSet = new JetHashSet<ILicensedEntity>();
    foreach (IProject project in (IEnumerable<IProject>) projects)
    {
      foreach (ILicensedEntityUsageCheckerByProject checker in checkers)
      {
        ILicensedEntity usedLicensedEntity = checker.GetUsedLicensedEntity(project);
        if (usedLicensedEntity != null)
          jetHashSet.Add(usedLicensedEntity);
      }
    }
    IReadOnlyCollection<ILicensedEntity> ilicensedEntities = license2CheckComponent.AllowedEntities.Value;
    foreach (ILicensedEntity ilicensedEntity in jetHashSet)
    {
      if (CollectionUtil.Contains<ILicensedEntity>(ilicensedEntities, ilicensedEntity))
        usageTracker.ReportEntityUsed(ilicensedEntity);
    }
  }
}
