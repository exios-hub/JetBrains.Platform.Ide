// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.WellKnownProjectTechnologyProvider
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Aot;
using JetBrains.ProjectModel.Aspire;
using JetBrains.ProjectModel.Assemblies.Interfaces;
using JetBrains.ProjectModel.Properties;
using JetBrains.ProjectModel.Properties.VCXProj;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[ShellComponent]
public class WellKnownProjectTechnologyProvider : IProjectTechnologyProvider
{
  public IEnumerable<string> GetProjectTechnology(IProject project)
  {
    bool isDotnet = WellKnownProjectTechnologyProvider.IsDotnet(project);
    if (isDotnet)
      yield return ".NET";
    if (project.IsDotNetCoreProject())
      yield return ".NET Core";
    else if (isDotnet)
      yield return ".NET Classic";
    if (project.IsWebProject() || project.IsWebApplication())
    {
      if (project.IsDotNetCoreProject())
        yield return "Web Core";
      else
        yield return "Web Classic";
    }
    if (project.ProjectProperties is VCXProjectProperties vcxProjectProperties)
    {
      string name = project.Name;
      if (name == "UE4" || name == "UE5")
      {
        yield return "Unreal Engine (any)";
        yield return "GameDev";
      }
      if (CollectionUtil.SingleItem<IProjectConfiguration>((IEnumerable<IProjectConfiguration>) vcxProjectProperties.ActiveConfigurations.Configurations, (IProjectConfiguration) null) is VCXProjectConfiguration projectConfiguration)
      {
        if (projectConfiguration.Properties.CompileAsManagedOptions.IsManaged())
          yield return "Managed C++";
        else
          yield return "C++";
      }
    }
    if (project.IsAppContainerProject())
      yield return "UWP";
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    if (project.GetAllProjectFiles().Any<IProjectFile>(WellKnownProjectTechnologyProvider.\u003C\u003EO.\u003C0\u003E__IsWindowsForm ?? (WellKnownProjectTechnologyProvider.\u003C\u003EO.\u003C0\u003E__IsWindowsForm = new Func<IProjectFile, bool>(WellKnownProjectTechnologyProvider.IsWindowsForm))))
    {
      if (project.IsDotNetCoreProject())
        yield return "WindowsForms Core";
      else
        yield return "WindowsForms Classic";
    }
    if (project.IsSqlProject())
      yield return "Sql Database Project";
    if (project.IsAspireProject())
      yield return "Aspire";
    if (project.IsAotProject())
      yield return "AOT";
    if (project.GetPackagesReference(new NugetId("Microsoft.ML")) != null)
      yield return "ML.NET";
  }

  private static bool IsDotnet(IProject project)
  {
    return project.TargetFrameworkIds.Any<TargetFrameworkId>((Func<TargetFrameworkId, bool>) (x => x.IsNetFramework || x.IsNetPlatform || x.IsNetStandard || x.IsNetCore || x.IsNetCoreApp));
  }

  private static bool IsWindowsForm(IProjectFile projectFile)
  {
    if (projectFile.Properties is ProjectFileProperties properties)
    {
      switch (properties.SubType)
      {
        case ItemSubType.COMPONENT:
        case ItemSubType.FORM:
        case ItemSubType.USER_CONTROL:
          return true;
      }
    }
    return false;
  }
}
