// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.AddReferenceItemCollector
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.AddReference.Items;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.AddReference;

[SolutionComponent]
public class AddReferenceItemCollector
{
  private readonly IEnumerable<IAddReferenceSource> myAddReferenceSources;

  public AddReferenceItemCollector(
    IEnumerable<IAddReferenceSource> addReferenceSources)
  {
    this.myAddReferenceSources = addReferenceSources;
  }

  public IList<IAddReferenceItem> CollectAvailableItems(IProject project)
  {
    List<IAddReferenceItem> addReferenceItemList = new List<IAddReferenceItem>();
    foreach (IAddReferenceSource addReferenceSource in this.myAddReferenceSources)
    {
      foreach (IAddReferenceItem addReferenceItem in addReferenceSource.GetAddReferenceItems(Lifetime.Eternal, project))
        addReferenceItemList.Add(addReferenceItem);
    }
    addReferenceItemList.Sort(new Comparison<IAddReferenceItem>(this.CompareAll));
    return (IList<IAddReferenceItem>) addReferenceItemList;
  }

  private int CompareAll(IAddReferenceItem x, IAddReferenceItem y)
  {
    bool flag1 = (x.Modificators & AddReferenceItemModificators.BadItemMask) != 0;
    bool flag2 = (y.Modificators & AddReferenceItemModificators.BadItemMask) != 0;
    if (flag1 != flag2)
      return flag1.CompareTo(flag2);
    int num1 = x.Visit<int>((AddReferenceItemVisitor<int>) AddReferenceItemCollector.PriorityCalculator.Instance);
    int num2 = y.Visit<int>((AddReferenceItemVisitor<int>) AddReferenceItemCollector.PriorityCalculator.Instance);
    return num1 != num2 ? num1.CompareTo(num2) : string.Compare(x.Presentation, y.Presentation, StringComparison.Ordinal);
  }

  private class PriorityCalculator : AddReferenceItemVisitor<int>
  {
    public static readonly AddReferenceItemCollector.PriorityCalculator Instance = new AddReferenceItemCollector.PriorityCalculator();

    public override int Visit(AddAssemblyReference addSystemReference)
    {
      return addSystemReference.Group.Equals(WellKnownGroups.SystemLibraries) ? 1 : 2;
    }

    public override int Visit(AddProjectReference addProjectReference) => 0;

    public override int Visit(AddComReference addComReference) => 3;
  }
}
