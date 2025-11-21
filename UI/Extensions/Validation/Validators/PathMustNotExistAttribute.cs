// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.Validators.PathMustNotExistAttribute
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.Resources;
using JetBrains.ProjectModel;
using JetBrains.Util;
using JetBrains.Util.Extension;
using System;
using System.ComponentModel.DataAnnotations;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation.Validators;

public class PathMustNotExistAttribute : ReSharperValidationAttribute
{
  private readonly FileSystemPath.Existence myExistence;

  public override bool RequiresValidationContext => true;

  public PathMustNotExistAttribute(FileSystemPath.Existence existence = 3)
  {
    this.myExistence = existence;
  }

  protected override bool IsValidCore(object value, ValidationContext ctx)
  {
    VirtualFileSystemPath path = this.GetPath(value, ctx);
    if (FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>.op_Equality((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) path, (FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) null))
      return true;
    if (((Enum) (object) this.myExistence).HasFlag((Enum) (object) (FileSystemPath.Existence) 2) && ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) path).ExistsDirectory)
    {
      this.ErrorMessageResourceType = typeof (Strings);
      this.ErrorMessageResourceName = "Validation_Validators_DirectoryAlreadyExists_Text";
      return false;
    }
    if (!((Enum) (object) this.myExistence).HasFlag((Enum) (object) (FileSystemPath.Existence) 1) || !((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) path).ExistsFile)
      return true;
    this.ErrorMessageResourceType = typeof (Strings);
    this.ErrorMessageResourceName = "Validation_Validators_FileAlreadyExists_Text";
    return false;
  }

  protected virtual VirtualFileSystemPath GetPath(object value, ValidationContext ctx)
  {
    switch (value)
    {
      case VirtualFileSystemPath path:
        return path;
      case string str:
        return !FileSystemPathEx.IsNullOrEmpty(RelativePath.TryParse(str)) ? this.GetPath((object) RelativePath.Parse(str), ctx) : (VirtualFileSystemPath) null;
      case RelativePath relativePath:
        VirtualFileSystemPath root = this.GetRoot(ctx);
        return FileSystemPathEx.IsNullOrEmpty((IPath) root) ? (VirtualFileSystemPath) null : IPathEx.MakeAbsoluteBasedOn<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>((IPath) relativePath, (FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) root);
      default:
        throw new NotSupportedException();
    }
  }

  protected virtual VirtualFileSystemPath GetRoot(ValidationContext ctx)
  {
    return ServiceProviderExtensions.GetService<ISolution>((IServiceProvider) ctx).SolutionDirectory;
  }
}
