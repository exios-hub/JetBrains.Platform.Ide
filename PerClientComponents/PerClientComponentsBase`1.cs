// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.PerClientComponentsBase`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Catalogs;
using JetBrains.Application.Catalogs.Filtering;
using JetBrains.Application.Components;
using JetBrains.Application.Environment;
using JetBrains.Application.Extensibility;
using JetBrains.Application.Parts;
using JetBrains.Application.Threading;
using JetBrains.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.Lifetimes;
using JetBrains.Rd;
using JetBrains.Util;
using JetBrains.Util.dataStructures.Sources;
using JetBrains.Util.Utils.ClientIdUtils;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

public abstract class PerClientComponentsBase<TAttribute> where TAttribute : PartAttribute
{
  private readonly IClientSessionManager myClientSessionManager;
  private readonly ConcurrentDictionary<ClientId, IComponentContainer> myContainerPerClients = new ConcurrentDictionary<ClientId, IComponentContainer>();
  protected readonly ILogger Logger;
  protected readonly IThreading Threading;

  protected PerClientComponentsBase(
    Lifetime lifetime,
    ILogger logger,
    IThreading shellLocks,
    IClientSessionManager clientSessionManager,
    ShellPartCatalogSet catalogueSet,
    IComponentContainer parentContainer,
    Func<ClientId, IInitializationStrategy> getInitializationStrategy = null,
    Action<ComponentContainer> prepareContainer = null,
    Action<ComponentContainer, IInitializationStrategy, ClientSessionBase> afterCompose = null)
  {
    this.Logger = logger;
    this.Threading = shellLocks;
    this.myClientSessionManager = clientSessionManager;
    this.Init(lifetime, shellLocks, catalogueSet, parentContainer, getInitializationStrategy, prepareContainer, afterCompose);
  }

  private void Init(
    Lifetime lifetime,
    IThreading shellLocks,
    ShellPartCatalogSet catalogueSet,
    IComponentContainer parentContainer,
    Func<ClientId, IInitializationStrategy> getInitializationStrategy = null,
    Action<ComponentContainer> prepareContainer = null,
    Action<ComponentContainer, IInitializationStrategy, ClientSessionBase> afterCompose = null)
  {
    Signal.PriorityAdviseCookie priorityAdviseCookie = Signal.PriorityAdviseCookie.Create();
    try
    {
      ReactiveEx.View<ClientId, IClientSession>(this.myClientSessionManager.Sessions, lifetime, (Action<Lifetime, KeyValuePair<ClientId, IClientSession>>) ((clientLtRaw, entry) =>
      {
        LifetimeDefinition clientDef = new LifetimeDefinition();
        ClientId clientId1;
        IClientSession clientSession;
        JetKeyValuePair.Deconstruct<ClientId, IClientSession>(entry, ref clientId1, ref clientSession);
        ClientId clientId = clientId1;
        IClientSession session = clientSession;
        ((Lifetime) ref clientLtRaw).OnTermination((Action) (() =>
        {
          using (ClientId.CreateCookie(new ClientId?(clientId)))
            clientDef.Terminate();
        }));
        Lifetime lifetime1 = clientDef.Lifetime;
        using (ClientId.CreateCookie(new ClientId?(clientId)))
        {
          this.PrepareSession(lifetime1, session);
          IThreadingEx.AssertMainThread(shellLocks);
          ILogger logger1 = this.Logger;
          ILogger ilogger1 = logger1;
          bool flag1;
          JetLogVerboseInterpolatedStringHandler interpolatedStringHandler1 = new JetLogVerboseInterpolatedStringHandler(24, 2, (ILog) logger1, ref flag1);
          if (flag1)
          {
            ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler1).AppendLiteral("Creating ");
            ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler1).AppendFormatted(this.GetType().Name);
            ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler1).AppendLiteral(" container for ");
            ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler1).AppendFormatted<ClientId>(clientId);
          }
          ref JetLogVerboseInterpolatedStringHandler local1 = ref interpolatedStringHandler1;
          ILoggerEx.Verbose(ilogger1, ref local1);
          Func<ClientId, IInitializationStrategy> func = getInitializationStrategy;
          IInitializationStrategy iinitializationStrategy = func != null ? func(clientId) : (IInitializationStrategy) null;
          ComponentContainer componentContainer = new ComponentContainer(lifetime1, this.GetType().Name + $"[${clientId}]", iinitializationStrategy);
          IPartCatalogFilter[] ipartCatalogFilterArray = new IPartCatalogFilter[2]
          {
            (IPartCatalogFilter) CatalogAttributeFilter<TAttribute>.Instance,
            (IPartCatalogFilter) new PerClientComponentsBase<TAttribute>.ClientSpecificationFilter(session.ClientType)
          };
          List<IComponentDescriptor> descriptors = CatalogComponentSource.GetDescriptors((IComponentContainer) componentContainer, (IPartCatalogSet) catalogueSet, PartSelector.LeafsAndHides, (IEnumerable<IPartCatalogFilter>) ipartCatalogFilterArray, typeof (TAttribute), (Func<IComponentContainer, PartCatalogType, Type, Instantiation, PartCatalogTypeComponentDescriptor>) ((cc, pct, t, inst) => (PartCatalogTypeComponentDescriptor) new PerClientPartCatalogTypeComponentDescriptor(cc, pct, t, inst, clientId)), (Func<IComponentContainer, PartCatalogTypeMember, Type, Instantiation, PartCatalogTypeMemberComponentDescriptor>) null);
          componentContainer.RegisterDescriptors((IReadOnlyList<IComponentDescriptor>) descriptors);
          ComponentContainerEx.Register(componentContainer, (object) clientId);
          DelegatingContainer.ChainTo(componentContainer, parentContainer);
          Action<ComponentContainer> action1 = prepareContainer;
          if (action1 != null)
            action1(componentContainer);
          this.myContainerPerClients[clientId] = (IComponentContainer) ComponentContainerEx.Register(ComponentContainerEx.Register(componentContainer, (object) lifetime1), (object) session);
          ((Lifetime) ref lifetime1).OnTermination((Action) (() =>
          {
            ILogger logger2 = this.Logger;
            ILogger ilogger2 = logger2;
            bool flag2;
            JetLogVerboseInterpolatedStringHandler interpolatedStringHandler2 = new JetLogVerboseInterpolatedStringHandler(27, 2, (ILog) logger2, ref flag2);
            if (flag2)
            {
              ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler2).AppendLiteral("Terminating ");
              ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler2).AppendFormatted(this.GetType().Name);
              ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler2).AppendLiteral(" container for ");
              ((JetLogVerboseInterpolatedStringHandler) ref interpolatedStringHandler2).AppendFormatted<ClientId>(clientId);
            }
            ref JetLogVerboseInterpolatedStringHandler local2 = ref interpolatedStringHandler2;
            ILoggerEx.Verbose(ilogger2, ref local2);
            clientId.AssertClientIdConsistency("InitClientContainers.lifetime.OnTermination");
            this.myContainerPerClients.TryRemove(clientId, out IComponentContainer _);
          }));
          componentContainer.Compose();
          Action<ComponentContainer, IInitializationStrategy, ClientSessionBase> action2 = afterCompose;
          if (action2 == null)
            return;
          action2(componentContainer, iinitializationStrategy, session as ClientSessionBase);
        }
      }));
    }
    finally
    {
      ((Signal.PriorityAdviseCookie) ref priorityAdviseCookie).Dispose();
    }
  }

  public IComponentContainer TryGetContainer()
  {
    IComponentContainer icomponentContainer;
    return this.myContainerPerClients.TryGetValue(ClientId.Current, out icomponentContainer) ? icomponentContainer : (IComponentContainer) null;
  }

  [NotNull]
  public TComponent GetComponent<TComponent>() where TComponent : class
  {
    return this.GetComponent<TComponent>(ClientId.Current);
  }

  [CanBeNull]
  public TComponent TryGetComponent<TComponent>() where TComponent : class
  {
    return this.DoTryGetComponent<TComponent>(ClientId.Current);
  }

  [CanBeNull]
  public TComponent TryGetComponent<TComponent>(ClientId clientId) where TComponent : class
  {
    return this.DoTryGetComponent<TComponent>(clientId);
  }

  [NotNull]
  private IComponentContainer GetContainerFor(ClientId clientId)
  {
    IComponentContainer containerFor;
    if (this.myContainerPerClients.TryGetValue(clientId, out containerFor))
      return containerFor;
    throw new ArgumentOutOfRangeException($"Component container for '{clientId}' not found");
  }

  [NotNull]
  public TComponent GetComponent<TComponent>(ClientId clientId) where TComponent : class
  {
    return ComponentContainerEx.GetComponent<TComponent>(this.GetContainerFor(clientId));
  }

  [NotNull]
  [ItemNotNull]
  public IEnumerable<TComponent> GetComponents<TComponent>(ClientId clientId) where TComponent : class
  {
    return (IEnumerable<TComponent>) ComponentContainerEx.GetComponents<TComponent>(this.GetContainerFor(clientId));
  }

  [CanBeNull]
  private TComponent DoTryGetComponent<TComponent>(ClientId clientId) where TComponent : class
  {
    return ComponentContainerEx.TryGetComponent<TComponent>(this.GetContainerFor(clientId));
  }

  public List<TComponent> GetComponentsForAllClients<TComponent>() where TComponent : class
  {
    List<TComponent> componentsForAllClients = new List<TComponent>();
    foreach (ClientId key in (IEnumerable<ClientId>) this.myContainerPerClients.Keys)
    {
      TComponent component = this.DoTryGetComponent<TComponent>(key);
      if ((object) component != null)
        componentsForAllClients.Add(component);
    }
    return componentsForAllClients;
  }

  public void ViewComponentsForAllClients<TComponent>(
    Lifetime lifetime,
    Action<Lifetime, TComponent> handler)
    where TComponent : class
  {
    ReactiveEx.View<ClientId, IClientSession>(this.myClientSessionManager.Sessions, lifetime, (Action<Lifetime, KeyValuePair<ClientId, IClientSession>>) ((clientLt, entry) =>
    {
      using (ClientId.CreateCookie(new ClientId?(entry.Key)))
      {
        TComponent component = this.TryGetComponent<TComponent>(ClientId.Current);
        if ((object) component == null)
          return;
        handler(clientLt, component);
      }
    }));
  }

  protected abstract void PrepareSession(Lifetime clientLifetime, IClientSession session);

  private class ClientSpecificationFilter : IPartCatalogFilter
  {
    private readonly ClientType myType;

    public ClientSpecificationFilter(ClientType type) => this.myType = type;

    public IEnumerable<PartCatalogType> YieldParts(CollectionSource<PartCatalogType> parts)
    {
      foreach (PartCatalogType part in parts)
      {
        if (this.IsPassing(part))
          yield return part;
      }
    }

    public IEnumerable<PartCatalogTypeMember> YieldParts(
      CollectionSource<PartCatalogTypeMember> parts)
    {
      foreach (PartCatalogTypeMember part in parts)
      {
        if (this.IsPassingAttr(PartCatalogTypeMemberEx.GetPartAttributes<TAttribute>(part)))
          yield return part;
      }
    }

    public CollectionSource<PartCatalogType> GetParts(CollectionSource<PartCatalogType> parts)
    {
      return CollectionSourceEx.AsEnumCollectionSource<PartCatalogType>(this.YieldParts(parts));
    }

    public CollectionSource<PartCatalogTypeMember> GetParts(
      CollectionSource<PartCatalogTypeMember> parts)
    {
      return CollectionSourceEx.AsEnumCollectionSource<PartCatalogTypeMember>(this.YieldParts(parts));
    }

    public bool IsPassing(PartCatalogType part)
    {
      return this.IsPassingAttr(PartCatalogTypeEx.GetPartAttributes<TAttribute>(part));
    }

    /// <inheritdoc />
    public bool IsPassing(PartCatalogTypeMember part)
    {
      return this.IsPassingAttr(PartCatalogTypeMemberEx.GetPartAttributes<TAttribute>(part));
    }

    private bool IsPassingAttr(
      CollectionSource<PartCatalogAttribute> partAttributes)
    {
      if (partAttributes.Count <= 0)
        return false;
      PartCatalogAttribute catalogAttribute = CollectionSourceEx.First<PartCatalogAttribute>(ref partAttributes);
      ClientKind kind = ClientKind.All;
      PartCatalogAttributeArguments arguments = ((PartCatalogAttribute) ref catalogAttribute).Arguments;
      if (((PartCatalogAttributeArguments) ref arguments).All.Count == 1)
      {
        arguments = ((PartCatalogAttribute) ref catalogAttribute).Arguments;
        CollectionSource<PartCatalogAttributeArgument> all = ((PartCatalogAttributeArguments) ref arguments).All;
        PartCatalogAttributeArgument attributeArgument = CollectionSourceEx.First<PartCatalogAttributeArgument>(ref all);
        kind = (ClientKind) ((PartCatalogAttributeArgument) ref attributeArgument).GetInt32Value();
      }
      return this.myType.Matches(kind);
    }
  }
}
