// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.StackTrace.StackTracePathResolverCache
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.changes;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Util;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.StackTrace;

[SolutionComponent]
public class StackTracePathResolverCache
{
  private readonly ISolution mySolution;
  private readonly object myLock = new object();
  private OneToListMap<string, IProjectFile> myNameToFile;

  public StackTracePathResolverCache(
    Lifetime lifetime,
    ISolution solution,
    ChangeManager changeManager)
  {
    this.mySolution = solution;
    changeManager?.Changed.Advise(lifetime, new Action<ChangeEventArgs>(this.OnChanged));
  }

  private void OnChanged(ChangeEventArgs args)
  {
    if (args.ChangeMap.GetChange<ProjectModelChange>((IChangeProvider) this.mySolution) == null)
      return;
    lock (this.myLock)
      this.myNameToFile = (OneToListMap<string, IProjectFile>) null;
  }

  public IList<IProjectFile> GetProjectFiles(string name)
  {
    if (this.myNameToFile == null)
    {
      lock (this.myLock)
      {
        if (this.myNameToFile == null)
        {
          this.myNameToFile = new OneToListMap<string, IProjectFile>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase);
          this.mySolution.Accept((ProjectVisitor) new StackTracePathResolverCache.CollectorVisitor(this.myNameToFile));
        }
      }
    }
    return (IList<IProjectFile>) this.myNameToFile[name];
  }

  private class CollectorVisitor : RecursiveProjectVisitor
  {
    private readonly OneToListMap<string, IProjectFile> myMap;

    public CollectorVisitor(OneToListMap<string, IProjectFile> map) => this.myMap = map;

    public override void VisitProjectFile(IProjectFile projectFile)
    {
      base.VisitProjectFile(projectFile);
      this.myMap.AddValue(projectFile.Name, projectFile);
    }
  }
}
