// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ClientSessionBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using JetBrains.Rd;
using System.Collections.Generic;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

public abstract class ClientSessionBase : IClientSession
{
  protected ClientSessionBase(
    LifetimeDefinition childContainersLifetimeDefinition)
  {
    this.ChildContainersLifetimeDefinition = childContainersLifetimeDefinition;
  }

  internal LifetimeDefinition ChildContainersLifetimeDefinition { get; }

  internal IViewableProperty<bool> IsInitialized { get; } = (IViewableProperty<bool>) new ViewableProperty<bool>(false);

  public abstract Lifetime Lifetime { get; internal set; }

  public abstract ClientId ClientId { get; }

  public abstract ClientType ClientType { get; }

  public abstract TComponent GetComponent<TComponent>() where TComponent : class;

  public abstract TComponent? TryGetComponent<TComponent>() where TComponent : class;

  public abstract IEnumerable<TComponent> GetComponents<TComponent>() where TComponent : class;
}
