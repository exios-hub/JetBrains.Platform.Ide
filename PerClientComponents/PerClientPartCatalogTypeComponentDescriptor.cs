// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.PerClientPartCatalogTypeComponentDescriptor
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Catalogs;
using JetBrains.Application.Components;
using JetBrains.Application.Extensibility;
using JetBrains.Application.Parts;
using JetBrains.Rd;
using System;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

internal class PerClientPartCatalogTypeComponentDescriptor : 
  PartCatalogTypeComponentDescriptor,
  IPerClientComponentDescriptor,
  IComponentDescriptor,
  IValueDescriptor
{
  public PerClientPartCatalogTypeComponentDescriptor(
    [NotNull] IComponentContainer container,
    PartCatalogType part,
    [CanBeNull] Type attributeType,
    Instantiation defaultInstantiation,
    ClientId clientId)
  {
    this.ClientId = clientId;
    // ISSUE: explicit constructor call
    base.\u002Ector(container, part, attributeType, defaultInstantiation);
  }

  public ClientId ClientId { get; }

  protected virtual object DoCreateInstance(ConstructiorBindigns bindings, object[] dependencies)
  {
    using (ClientId.CreateCookie(new ClientId?(this.ClientId)))
      return base.DoCreateInstance(bindings, dependencies);
  }

  protected virtual string Present() => $"PerClient {{ {base.Present()} }} for {this.ClientId}";

  protected virtual string PresentDebug()
  {
    return $"PerClient {{ {base.PresentDebug()} }} for {this.ClientId}";
  }
}
