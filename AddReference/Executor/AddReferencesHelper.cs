// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Executor.AddReferencesHelper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.IDE.AddReference.Items;
using JetBrains.IDE.Resources;
using JetBrains.Rider.Model;
using JetBrains.Util;

#nullable disable
namespace JetBrains.IDE.AddReference.Executor;

public static class AddReferencesHelper
{
  public static readonly AddReferenceGroup Irrelevant = new AddReferenceGroup(Strings.IrrelevantResults_Text, 1000);

  public static RdAddReferenceItem ToRdAddReferenceItem(
    this IAddReferenceItem referenceItem,
    int id,
    int groupId,
    AddReferenceItemModificators modificators)
  {
    string presentation = $"{referenceItem.Presentation} {referenceItem.DisambiguationPresentation}".Trim();
    RdAddReferenceItemType type = referenceItem.Visit<RdAddReferenceItemType>((AddReferenceItemVisitor<RdAddReferenceItemType>) new AddReferencesHelper.TypeVisitor());
    return new RdAddReferenceItem(id, groupId, presentation, AddReferencesHelper.FailReasonText(modificators), ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) referenceItem.Path)?.FullPath, type);
  }

  [CanBeNull]
  private static string FailReasonText(AddReferenceItemModificators modificators)
  {
    if ((modificators & AddReferenceItemModificators.BadItemMask) == AddReferenceItemModificators.None)
      return (string) null;
    if ((modificators & AddReferenceItemModificators.ReferenceToSelf) != AddReferenceItemModificators.None)
      return Strings.ReferenceToSelf_Text;
    if ((modificators & AddReferenceItemModificators.AlreadyAdded) != AddReferenceItemModificators.None)
      return Strings.AlreadyAdded_Text;
    if ((modificators & AddReferenceItemModificators.IncompatibleFramework) != AddReferenceItemModificators.None)
      return Strings.IncompatibleTargetFramework_Text;
    if ((modificators & AddReferenceItemModificators.ProjectWillAddCircular) != AddReferenceItemModificators.None)
      return Strings.ProducesCircularDependency_Text;
    return (modificators & AddReferenceItemModificators.Missing) != AddReferenceItemModificators.None ? Strings.DoesNotExist_Text : Strings.UnknownError_Text;
  }

  public static AddReferenceGroup GetActualItemGroup(
    this IAddReferenceItem referenceItem,
    AddReferenceItemModificators modificators)
  {
    return (modificators & AddReferenceItemModificators.BadItemMask) == AddReferenceItemModificators.None ? referenceItem.Group : AddReferencesHelper.Irrelevant;
  }

  private class TypeVisitor : AddReferenceItemVisitor<RdAddReferenceItemType>
  {
    public override RdAddReferenceItemType Visit(AddAssemblyReference addAssemblyReference)
    {
      return RdAddReferenceItemType.Assembly;
    }

    public override RdAddReferenceItemType Visit(AddProjectReference addProjectReference)
    {
      return RdAddReferenceItemType.Project;
    }

    public override RdAddReferenceItemType Visit(AddComReference addComReference)
    {
      return RdAddReferenceItemType.ComAssembly;
    }
  }
}
