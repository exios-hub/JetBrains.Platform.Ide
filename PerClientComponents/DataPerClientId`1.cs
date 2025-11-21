// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.DataPerClientId`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using JetBrains.Rd;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

[Obsolete("To store data per-client, consider using ShellPerClientComponentAttribute or SolutionPerClientComponentAttribute. See IClientSession docs.")]
public class DataPerClientId<T> where T : class
{
  private readonly Func<T> myInitialValueFactory;
  private readonly ConcurrentDictionary<ClientId, T> myPerClientData = new ConcurrentDictionary<ClientId, T>();

  public DataPerClientId(
    Lifetime lifetime,
    Func<T> initialValueFactory,
    IViewableMap<ClientId, IClientSession> clients)
  {
    this.myInitialValueFactory = initialValueFactory;
    ReactiveEx.View<ClientId, IClientSession>(clients, lifetime, (Action<Lifetime, KeyValuePair<ClientId, IClientSession>>) ((clientLifetime, session) => ((Lifetime) ref clientLifetime).OnTermination((Action) (() => this.myPerClientData.TryRemove(session.Key, out T _)))));
  }

  public T Value
  {
    get
    {
      return this.myPerClientData.GetOrAdd(ClientId.Current, (Func<ClientId, T>) (id => this.myInitialValueFactory()));
    }
  }
}
