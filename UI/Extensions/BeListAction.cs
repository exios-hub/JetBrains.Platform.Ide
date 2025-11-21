// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeListAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.Resources;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public enum BeListAction
{
  [LocalizedDescription("_Edit", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "Edit_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Edit)), CommonBehavior(BeCommonBehavior.TABLE_EDIT)] EDIT,
  [LocalizedDescription("_Remove", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "Remove_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Remove)), CommonBehavior(BeCommonBehavior.TABLE_DELETE)] REMOVE,
  [LocalizedDescription("Move _up", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "MoveUp_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Up)), CommonBehavior(BeCommonBehavior.TABLE_MOVE_UP)] MOVE_UP,
  [LocalizedDescription("Move _down", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "MoveDown_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Down)), CommonBehavior(BeCommonBehavior.TABLE_MOVE_DOWN)] MOVE_DOWN,
}
