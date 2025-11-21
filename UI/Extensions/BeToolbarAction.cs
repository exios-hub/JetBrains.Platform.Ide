// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeToolbarAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.Resources;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public enum BeToolbarAction
{
  [LocalizedDescription("_Expand All", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "ExpandAll_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.ExpandAll)), CommonBehavior(BeCommonBehavior.TREE_EXPAND_ALL)] EXPAND_ALL,
  [LocalizedDescription("_Collapse All", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "CollapseAll_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.CollapseAll)), CommonBehavior(BeCommonBehavior.TREE_COLLAPSE_ALL)] COLLAPSE_ALL,
  [LocalizedDescription("Select _Next", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "SelectNext_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Down)), CommonBehavior(BeCommonBehavior.DOWN)] SELECT_NEXT,
  [LocalizedDescription("Select _Previous", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "SelectPrevious_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Up)), CommonBehavior(BeCommonBehavior.UP)] SELECT_PREVIOUS,
  [LocalizedDescription("_Close", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "Close_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Close)), CommonBehavior(BeCommonBehavior.CLOSE)] CLOSE,
}
