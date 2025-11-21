// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Items.AddAssemblyReference
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.ProjectModel.Resources;
using JetBrains.UI.Icons;
using JetBrains.Util;

#nullable disable
namespace JetBrains.IDE.AddReference.Items;

public class AddAssemblyReference : IAddReferenceItem
{
  private readonly VirtualFileSystemPath myPath;
  private readonly string myDisambiguationPresentation;

  public AddAssemblyReference(VirtualFileSystemPath path)
    : this(path, AddReferenceItemModificators.None, WellKnownGroups.OtherLibraries, string.Empty)
  {
  }

  public AddAssemblyReference(
    VirtualFileSystemPath path,
    AddReferenceItemModificators modificators,
    AddReferenceGroup group,
    string disambiguationPresentation)
  {
    this.myPath = path;
    this.myDisambiguationPresentation = disambiguationPresentation;
    this.Modificators = modificators;
    this.Group = group;
  }

  public AddReferenceItemModificators Modificators { get; }

  public AddReferenceGroup Group { get; }

  public string Presentation
  {
    get
    {
      return ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) this.myPath).NameWithoutExtension;
    }
  }

  public IconId Icon => ProjectModelThemedIcons.Assembly.Id;

  [NotNull]
  public VirtualFileSystemPath Path => this.myPath;

  public T Visit<T>(AddReferenceItemVisitor<T> visitor) => visitor.Visit(this);

  public void Visit(AddReferenceItemVisitor visitor) => visitor.VoidVisit(this);

  public string DisambiguationPresentation
  {
    get
    {
      return !string.IsNullOrEmpty(this.myDisambiguationPresentation) ? " in " + this.myDisambiguationPresentation : string.Empty;
    }
  }
}
