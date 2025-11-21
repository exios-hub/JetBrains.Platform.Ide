// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.ActionModelTransformer
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Catalogs;
using JetBrains.Application.UI.ActionsRevised.Loader;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Loader;
using JetBrains.Diagnostics;
using JetBrains.Rider.Model;
using JetBrains.UI.Icons;
using JetBrains.Util;
using System;
using System.Reflection;

#nullable disable
namespace JetBrains.IDE.UI;

public class ActionModelTransformer
{
  protected IconHostBase IconHost { get; }

  public ActionModelTransformer(IconHostBase iconHost) => this.IconHost = iconHost;

  [CanBeNull]
  protected IconModel CreateIcon(PartCatalogType? type)
  {
    if (!type.HasValue)
      return (IconModel) null;
    PartCatalogType partCatalogType = type.Value;
    FieldInfo field = ((PartCatalogType) ref partCatalogType).Bind().GetField("Id", BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
    Assertion.NotNull<FieldInfo>(field, "fieldInfo");
    return this.IconHost.Transform((IconId) field.GetValue((object) null));
  }

  public virtual ActionDescriptionBaseModel Transform(IActionNodeDef action)
  {
    switch (action)
    {
      case IActionGroupDef iactionGroupDef:
        return (ActionDescriptionBaseModel) new ActionDescriptionActionGroup(((IActionDefWithIdDescriptor) iactionGroupDef).ActionId, ((IActionDefWithId) iactionGroupDef).Text, ((IActionDefWithIdDescriptor) iactionGroupDef).Description ?? string.Empty, this.CreateIcon(((IActionDefWithId) iactionGroupDef).IconType), CollectionUtil.ToList<IActionNodeDef, ActionDescriptionBaseModel>(iactionGroupDef.MenuChildren, new Func<IActionNodeDef, ActionDescriptionBaseModel>(this.Transform)));
      case ActionSeparator _:
        return (ActionDescriptionBaseModel) new ActionSeparatorModel();
      case IActionDefWithId actionWithId:
        return (ActionDescriptionBaseModel) this.TransformAction(actionWithId);
      default:
        Assertion.Fail("Unsupported action type: " + action.GetType().Name);
        return (ActionDescriptionBaseModel) null;
    }
  }

  protected virtual ActionDescriptionModel TransformAction(IActionDefWithId actionWithId)
  {
    return new ActionDescriptionModel(((IActionDefWithIdDescriptor) actionWithId).ActionId, actionWithId.Text, ((IActionDefWithIdDescriptor) actionWithId).Description, this.CreateIcon(actionWithId.IconType), this.GetActionShortcut(actionWithId));
  }

  protected virtual string GetActionShortcut(IActionDefWithId action)
  {
    return ((IActionDefWithIdDescriptor) action).DefaultShortcutText;
  }
}
