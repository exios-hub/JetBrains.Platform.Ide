// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Items.AddComReference
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.ProjectModel.Resources;
using JetBrains.UI.Icons;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.AddReference.Items;

public class AddComReference : IAddReferenceItem
{
  public readonly string Name;
  public readonly Guid Guid;
  public readonly int MajorVersion;
  public readonly int MinorVersion;
  public readonly int Lcid;
  public readonly ICollection<VirtualFileSystemPath> Locations;

  public AddComReference(
    string name,
    Guid guid,
    int majorVersion,
    int minorVersion,
    int lcid,
    ICollection<VirtualFileSystemPath> locations,
    AddReferenceItemModificators modificators)
  {
    this.Name = name;
    this.Guid = guid;
    this.MajorVersion = majorVersion;
    this.MinorVersion = minorVersion;
    this.Lcid = lcid;
    this.Locations = locations;
    this.Modificators = modificators;
  }

  public AddReferenceItemModificators Modificators { get; }

  public AddReferenceGroup Group => WellKnownGroups.ComLibraries;

  public string Presentation => this.Name;

  public string DisambiguationPresentation
  {
    get => $"{this.MajorVersion}.{this.MinorVersion} {this.Lcid}";
  }

  public IconId Icon => ProjectModelThemedIcons.Assembly.Id;

  public VirtualFileSystemPath Path => this.Locations.FirstOrDefault<VirtualFileSystemPath>();

  public T Visit<T>(AddReferenceItemVisitor<T> visitor) => visitor.Visit(this);

  public void Visit(AddReferenceItemVisitor visitor) => visitor.VoidVisit(this);
}
