// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.AddReferenceUtils
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.ProjectModel;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.AddReference;

public static class AddReferenceUtils
{
  public static bool CanAddAssemblyReferences(this IProject project)
  {
    if (project.GetProjectKind() == ProjectKind.WEB_SITE)
      return false;
    return !project.IsDotNetCoreProject() || project.TargetFrameworkIds.Any<TargetFrameworkId>((Func<TargetFrameworkId, bool>) (x => !x.IsCoreTargetFramework()));
  }

  public static bool ShouldAddAssemblyReferencesFor(
    this IProject project,
    out ICollection<TargetFrameworkId> ids)
  {
    ids = (ICollection<TargetFrameworkId>) project.TargetFrameworkIds.Where<TargetFrameworkId>((Func<TargetFrameworkId, bool>) (x => !x.IsCoreTargetFramework())).ToList<TargetFrameworkId>();
    return project.IsDotNetCoreProject() && ids.Count != project.TargetFrameworkIds.Count && ids.Count != 0;
  }

  public static bool IsCoreTargetFramework(this TargetFrameworkId targetFrameworkId)
  {
    return targetFrameworkId.IsNetCore || targetFrameworkId.IsNetCoreApp || targetFrameworkId.IsNetStandard;
  }
}
