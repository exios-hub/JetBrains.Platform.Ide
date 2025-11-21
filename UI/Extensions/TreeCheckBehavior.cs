// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.TreeCheckBehavior
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

/// <summary>
/// Specifies how checking element in the tree affects its parent and child nodes.
/// </summary>
/// <remarks>
/// The following properties are assumed by default and currently could not be changed:
/// * checking/unchecking element checks/unchecks its children
/// * unchecking some (but not all) children sets parent to indeterminate state
/// * checking all children checks parent
/// </remarks>
[Flags]
public enum TreeCheckBehavior
{
  None = 0,
  UncheckParentOnAllChildrenUnchecked = 1,
  NotCheckParentOnAllChildrenChecked = 2,
  NotCheckParentOnAllCheckedAndUncheckOnAllUnchecked = NotCheckParentOnAllChildrenChecked | UncheckParentOnAllChildrenUnchecked, // 0x00000003
  Default = UncheckParentOnAllChildrenUnchecked, // 0x00000001
}
