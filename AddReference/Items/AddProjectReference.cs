// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Items.AddProjectReference
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Resources;
using JetBrains.UI.Icons;
using JetBrains.Util;

#nullable disable
namespace JetBrains.IDE.AddReference.Items;

public class AddProjectReference : IAddReferenceItem
{
  private readonly IProject myProject;

  public AddProjectReference(IProject project, AddReferenceItemModificators modificators)
  {
    this.myProject = project;
    this.Modificators = modificators;
  }

  public AddReferenceItemModificators Modificators { get; }

  public AddReferenceGroup Group => WellKnownGroups.Projects;

  public string Presentation => this.myProject.GetPresentableProjectPath();

  public IProject Project => this.myProject;

  public string Tooltip
  {
    get
    {
      IProjectFile projectFile = this.myProject.ProjectFile;
      return projectFile == null ? this.myProject.Presentation : ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) projectFile.Location).FullPath;
    }
  }

  public string DisambiguationPresentation => string.Empty;

  public IconId Icon
  {
    get
    {
      return this.myProject.IsSharedProject() ? ProjectModelThemedIcons.SharedProject.Id : this.myProject.GetSolution().GetComponent<ProjectModelElementPresentationService>().GetIcon((IProjectModelElement) this.myProject);
    }
  }

  public VirtualFileSystemPath Path => this.myProject.ProjectFile?.Location;

  public T Visit<T>(AddReferenceItemVisitor<T> visitor) => visitor.Visit(this);

  public void Visit(AddReferenceItemVisitor visitor) => visitor.VoidVisit(this);
}
