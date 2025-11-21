// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpComponentStatesAction
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.Catalogs;
using JetBrains.Application.Catalogs.Filtering;
using JetBrains.Application.Components;
using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.Environment;
using JetBrains.Application.Extensibility;
using JetBrains.Application.Parts;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.Actions.InternalMenu;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.ProjectModel;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.DumpActions;

[Action("Dump Component States")]
public class DumpComponentStatesAction : IExecutableAction, IAction, IInsertLast<InternalDumpMenu>
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return true;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    IComponentContainer container = context.GetData<ComponentContainerForFactoring>(ApplicationDataConstants.ComponentContainerForFactoring)?.Container;
    if (container == null)
      return;
    ShellPartCatalogSet component = ApplicationDataConstantsExtensions.GetComponent<ShellPartCatalogSet>(context);
    IValueResolveContext resolveContext = container.CreateResolveContext(ValueResolveRequester.CreateDynamic((ValueResolveRequester.RequestRoute) 0));
    IEnumerable<DumpComponentStatesAction.ComponentData> data = ((IEnumerable<DumpComponentStatesAction.ComponentData>) EmptyList<DumpComponentStatesAction.ComponentData>.Instance).Concat<DumpComponentStatesAction.ComponentData>(this.GetComponentTypes<EnvironmentComponentAttribute>(container, component, PartSelector.LeafsAndHides, resolveContext)).Concat<DumpComponentStatesAction.ComponentData>(this.GetComponentTypes<ShellComponentAttribute>(container, component, PartSelector.LeafsAndHides, resolveContext)).Concat<DumpComponentStatesAction.ComponentData>(this.GetComponentTypes<SolutionInstanceComponentAttribute>(container, component, PartSelector.LeafsAndHides, resolveContext)).Concat<DumpComponentStatesAction.ComponentData>(this.GetComponentTypes<SolutionComponentAttribute>(container, component, PartSelector.LeafsAndHides, resolveContext));
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer =>
    {
      foreach (DumpComponentStatesAction.ComponentData componentData in data)
        writer.WriteLine("{0}: {1} [{2}] IsInitialized={3}", (object) componentData.PartAttributeTypeName, (object) componentData.Type.FullName, (object) (componentData.Descriptor is IComponentDescriptor descriptor2 ? new ComponentProperties?(descriptor2.Properties) : new ComponentProperties?()), (object) componentData.Descriptor.IsInitialized);
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }

  private IEnumerable<DumpComponentStatesAction.ComponentData> GetComponentTypes<TPartAttribute>(
    IComponentContainer container,
    ShellPartCatalogSet catalogSet,
    IPartSelector selector,
    IValueResolveContext resolveContext)
    where TPartAttribute : PartAttribute
  {
    CatalogAttributeFilter<TPartAttribute> instance = CatalogAttributeFilter<TPartAttribute>.Instance;
    List<IComponentDescriptor> descriptors = CatalogComponentSource.GetDescriptors(container, (IPartCatalogSet) catalogSet, selector, (IEnumerable<IPartCatalogFilter>) new CatalogAttributeFilter<TPartAttribute>[1]
    {
      instance
    }, (Type) null, (Func<IComponentContainer, PartCatalogType, Type, Instantiation, PartCatalogTypeComponentDescriptor>) null, (Func<IComponentContainer, PartCatalogTypeMember, Type, Instantiation, PartCatalogTypeMemberComponentDescriptor>) null);
    List<DumpComponentStatesAction.ComponentData> componentTypes = new List<DumpComponentStatesAction.ComponentData>();
    string partAttributeTypeName = StringUtil.TrimFromEnd(typeof (TPartAttribute).Name, "Attribute");
    foreach (IComponentDescriptor icomponentDescriptor in descriptors)
    {
      if (icomponentDescriptor is PartCatalogTypeComponentDescriptor componentDescriptor)
      {
        PartCatalogType part = componentDescriptor.Part;
        Type type = ((PartCatalogType) ref part).Bind();
        IValueDescriptor descriptor = ValueResolveContextEx.Resolve(resolveContext, type, (ValueResolveFlags) 0);
        componentTypes.Add(new DumpComponentStatesAction.ComponentData(partAttributeTypeName, type, descriptor));
      }
    }
    return (IEnumerable<DumpComponentStatesAction.ComponentData>) componentTypes;
  }

  private class ComponentData
  {
    public string PartAttributeTypeName { get; }

    public Type Type { get; }

    public IValueDescriptor Descriptor { get; }

    public ComponentData(string partAttributeTypeName, Type type, IValueDescriptor descriptor)
    {
      this.PartAttributeTypeName = partAttributeTypeName;
      this.Type = type;
      this.Descriptor = descriptor;
    }
  }
}
