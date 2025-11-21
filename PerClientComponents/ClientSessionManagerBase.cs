// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ClientSessionManagerBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.Lifetimes;
using JetBrains.Rd;
using JetBrains.Util;
using System;
using System.Collections.Generic;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

public abstract class ClientSessionManagerBase : IClientSessionManager
{
  private readonly ILogger myLogger;

  protected ClientSessionManagerBase(Lifetime lifetime, ILogger logger)
  {
    this.myLogger = logger;
    ((ISource<IClientSession>) this.LocalSession).Advise(lifetime, new Action<IClientSession>(this.FlowIntoSessions));
    ReactiveEx.FlowInto<ClientId, IClientSession>(this.RemoteSessions, lifetime, (IDictionary<ClientId, IClientSession>) this.Sessions);
  }

  public IViewableProperty<IClientSession?> LocalSession { get; } = (IViewableProperty<IClientSession>) new ViewableProperty<IClientSession>();

  public IViewableMap<ClientId, IClientSession> Sessions { get; } = (IViewableMap<ClientId, IClientSession>) new ViewableMap<ClientId, IClientSession>();

  public IViewableMap<ClientId, IClientSession> RemoteSessions { get; } = (IViewableMap<ClientId, IClientSession>) new ViewableMap<ClientId, IClientSession>();

  private void FlowIntoSessions(IClientSession? localSession)
  {
    if (localSession == null)
    {
      if (((IDictionary<ClientId, IClientSession>) this.Sessions).Remove(ClientId.Current))
        return;
      ILoggerEx.Error(this.myLogger, "Couldn't find local cliend session from sessions for removal");
    }
    else
    {
      ClientId clientId = localSession.ClientId;
      if (clientId != ClientId.LocalId)
      {
        ILogger logger = this.myLogger;
        ILogger ilogger = logger;
        bool flag;
        JetLogErrorInterpolatedStringHandler interpolatedStringHandler = new JetLogErrorInterpolatedStringHandler(50, 1, (ILog) logger, ref flag);
        if (flag)
        {
          ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("Client session ID is supposed to be local but was ");
          ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<ClientId>(clientId);
        }
        ref JetLogErrorInterpolatedStringHandler local = ref interpolatedStringHandler;
        ILoggerEx.Error(ilogger, ref local);
      }
      else if (this.Sessions.ContainsKey(ClientId.LocalId))
        ILoggerEx.Error(this.myLogger, "Local client session is already present in sessions");
      else
        this.Sessions[clientId] = localSession;
    }
  }

  protected void BracketWithClientIdAssert(
    Lifetime lt,
    Action opening,
    Action closing,
    ClientId id)
  {
    ((Lifetime) ref lt).Bracket((Action) (() =>
    {
      ILoggerEx.Verbose(this.myLogger, $"Client session with {id} created");
      using (ClientId.CreateCookie(new ClientId?(id)))
        opening();
    }), (Action) (() =>
    {
      ILoggerEx.Verbose(this.myLogger, $"Client session with {id} terminated");
      using (ClientId.CreateCookie(new ClientId?(id)))
        closing();
    }));
  }

  protected static Lifetime GetChildContainersLifetimeFrom(IClientSession session)
  {
    ClientSessionBase clientSessionBase1 = session as ClientSessionBase;
    ClientSessionBase clientSessionBase2 = clientSessionBase1;
    bool flag;
    JetNotNullConditionalInterpolatedStringHandler interpolatedStringHandler = new JetNotNullConditionalInterpolatedStringHandler(47, 1, (object) clientSessionBase1, ref flag);
    if (flag)
    {
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("All sessions are supposed to be derived from '");
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<Type>(typeof (ClientSessionBase));
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("'");
    }
    ref JetNotNullConditionalInterpolatedStringHandler local = ref interpolatedStringHandler;
    return Assertion.NotNull<ClientSessionBase>(clientSessionBase2, ref local).ChildContainersLifetimeDefinition.Lifetime;
  }

  protected static IViewableProperty<bool> GetInitializationPropertyFrom(IClientSession session)
  {
    ClientSessionBase clientSessionBase1 = session as ClientSessionBase;
    ClientSessionBase clientSessionBase2 = clientSessionBase1;
    bool flag;
    JetNotNullConditionalInterpolatedStringHandler interpolatedStringHandler = new JetNotNullConditionalInterpolatedStringHandler(47, 1, (object) clientSessionBase1, ref flag);
    if (flag)
    {
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("All sessions are supposed to be derived from '");
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<Type>(typeof (ClientSessionBase));
      ((JetNotNullConditionalInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral("'");
    }
    ref JetNotNullConditionalInterpolatedStringHandler local = ref interpolatedStringHandler;
    return Assertion.NotNull<ClientSessionBase>(clientSessionBase2, ref local).IsInitialized;
  }
}
