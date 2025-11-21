// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeListAddAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.Resources;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public enum BeListAddAction
{
  [LocalizedDescription("_Add", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "Add_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Create)), CommonBehavior(BeCommonBehavior.TABLE_ADD)] ADD,
  [LocalizedDescription("_Add", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "Add_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Create)), CommonBehavior(BeCommonBehavior.TABLE_ADD)] ADD_AFTER_SELECTED,
  [LocalizedDescription("_Copy", DescriptionResourceType = typeof (Strings), DescriptionResourceName = "Copy_DescriptionText"), Icon(typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Copy16x16))] CLONE,
}
