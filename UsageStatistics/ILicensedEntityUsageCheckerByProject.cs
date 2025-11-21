// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.ILicensedEntityUsageCheckerByProject
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.License2;
using JetBrains.ProjectModel;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

/// <summary>
/// Implement the component to count usages of product specific to project type.
/// Make sure the component is marked with corresponding product zone so it is available if and only if the product is enabled.
/// </summary>
public interface ILicensedEntityUsageCheckerByProject
{
  [CanBeNull]
  ILicensedEntity GetUsedLicensedEntity([NotNull] IProject project);
}
