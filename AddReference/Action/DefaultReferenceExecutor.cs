// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Action.DefaultReferenceExecutor
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DocumentManagers.Transactions;
using JetBrains.IDE.AddReference.Items;
using JetBrains.ProjectModel;

#nullable disable
namespace JetBrains.IDE.AddReference.Action;

public class DefaultReferenceExecutor : AddReferenceItemVisitor<IProjectToModuleReference>
{
  private readonly IProjectModelEditor myEditor;
  private readonly IProject myProject;

  public DefaultReferenceExecutor(IProjectModelEditor editor, IProject project)
  {
    this.myEditor = editor;
    this.myProject = project;
  }

  public override IProjectToModuleReference Visit(AddAssemblyReference addAssemblyReference)
  {
    return (IProjectToModuleReference) this.myEditor.AddAssemblyReference(this.myProject, addAssemblyReference.Path, this.myProject.GetCurrentTargetFrameworkId());
  }

  public override IProjectToModuleReference Visit(AddProjectReference addProjectReference)
  {
    return this.myEditor.AddModuleReference(this.myProject, (IModule) addProjectReference.Project, this.myProject.GetCurrentTargetFrameworkId());
  }

  public override IProjectToModuleReference Visit(AddComReference addComReference)
  {
    return (IProjectToModuleReference) null;
  }
}
