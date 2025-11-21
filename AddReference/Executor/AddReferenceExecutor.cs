// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Executor.AddReferenceExecutor
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.IDE.AddReference.Items;
using JetBrains.Metadata.Utils;
using JetBrains.Platform.MsBuildHost.Models;
using JetBrains.Platform.MsBuildHost.ProjectModel;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.ProjectsHost.MsBuild.Actions;
using JetBrains.ProjectModel.Resolver;
using JetBrains.Util;
using JetBrains.Util.Dotnet.TargetFrameworkIds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace JetBrains.IDE.AddReference.Executor;

public sealed class AddReferenceExecutor : AddReferenceItemVisitor<bool>
{
  private readonly IProject myProject;
  private readonly Action<string> myOnReferenceError;
  private readonly MsBuildAddOrUpdateReference myImpl;

  public AddReferenceExecutor(
    [NotNull] IProject project,
    [NotNull] MsBuildProjectModelSession session,
    [CanBeNull] Func<VirtualFileSystemPath, AssemblyNameInfo, string> assemblyNameFunc = null,
    [CanBeNull] Action<string, string> onReferenceAdd = null,
    [CanBeNull] Action<string> onReferenceError = null)
  {
    this.myProject = project;
    this.myOnReferenceError = onReferenceError;
    this.myImpl = new MsBuildAddOrUpdateReference(project.GetSolution(), project, (IReadOnlyCollection<RdItemMetadata>) EmptyList<RdItemMetadata>.Instance, session, assemblyNameFunc, onReferenceAdd);
  }

  public override bool Visit(AddAssemblyReference addAssemblyReference)
  {
    VirtualFileSystemPath path = addAssemblyReference.Path;
    AssemblyNameInfo assemblyNameInfo = AssemblyNameUtil.GetAssemblyNameInfo(path, this.myProject.GetSolution());
    if (AssemblyNameInfo.op_Equality(assemblyNameInfo, (AssemblyNameInfo) null))
    {
      Action<string> onReferenceError = this.myOnReferenceError;
      if (onReferenceError != null)
        onReferenceError(LocalizedStringExtensions.Format(JetBrains.IDE.Resources.Strings.CanNotReadAssemblyMetadataFrom__Text, new object[1]
        {
          (object) path
        }));
      return false;
    }
    ICollection<TargetFrameworkId> ids;
    string condition = this.myProject.ShouldAddAssemblyReferencesFor(out ids) ? this.CreateCondition(ids) : (string) null;
    this.myImpl.AddAssemblyReference(assemblyNameInfo, path, condition);
    return true;
  }

  private string CreateCondition(ICollection<TargetFrameworkId> targetFrameworkIds)
  {
    return CollectionUtil.AggregateString<string>(targetFrameworkIds.Select<TargetFrameworkId, string>((Func<TargetFrameworkId, string>) (id => $"'$(TargetFramework)' == '{TargetFrameworkIdEx.GetShortFolderName(id)}'")), " OR ", (Func<StringBuilder, string, StringBuilder>) null);
  }

  public override bool Visit(AddProjectReference addProjectReference)
  {
    this.myImpl.AddProjectReference(addProjectReference.Project);
    return true;
  }

  public override bool Visit(AddComReference addComReference)
  {
    string name;
    string failReason;
    if (AddComReferenceHelper.TryCalculateName(addComReference.Locations, out name, out failReason))
    {
      this.myImpl.AddComReference(name, addComReference.Guid, addComReference.MajorVersion, addComReference.MinorVersion, addComReference.Lcid);
      return true;
    }
    MessageBox.ShowError(LocalizedStringExtensions.Format(JetBrains.IDE.Resources.Strings.CanTAddCOMReference_N__Text, new object[2]
    {
      (object) LocalizedStringExtensions.NON_LOCALIZABLE(addComReference.Name),
      (object) failReason
    }), (string) null);
    return false;
  }
}
