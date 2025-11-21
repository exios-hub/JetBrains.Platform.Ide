// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ShellPerClientComponents
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.Components;
using JetBrains.Application.Environment;
using JetBrains.Application.Threading;
using JetBrains.Diagnostics;
using JetBrains.Diagnostics.StringInterpolation;
using JetBrains.Lifetimes;
using JetBrains.Rd;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

[ShellComponent]
public class ShellPerClientComponents(
  Lifetime lifetime,
  ILogger logger,
  ShellClientSessionManager clientSessionManager,
  ShellPartCatalogSet catalogueSet,
  IComponentContainer parentContainer,
  IThreading shellLocks,
  IInitializationStrategy initializationStrategy) : 
  PerClientComponentsBase<ShellPerClientComponentAttribute>(lifetime, logger, shellLocks, (IClientSessionManager) clientSessionManager, catalogueSet, parentContainer, (Func<ClientId, IInitializationStrategy>) (clientId => !ClientIdEx.IsLocal(clientId) ? (IInitializationStrategy) null : initializationStrategy), afterCompose: (Action<ComponentContainer, IInitializationStrategy, ClientSessionBase>) ((_1, _2, shellClientSession) => shellClientSession.IsInitialized.Value = true))
{
  protected override void PrepareSession(Lifetime clientLifetime, IClientSession session)
  {
    if (session is ShellClientSession shellClientSession)
    {
      shellClientSession.Lifetime = clientLifetime;
      shellClientSession.Container = this;
    }
    else
    {
      ILogger logger = this.Logger;
      ILogger ilogger = logger;
      bool flag;
      JetLogErrorInterpolatedStringHandler interpolatedStringHandler = new JetLogErrorInterpolatedStringHandler(28, 3, (ILog) logger, ref flag);
      if (flag)
      {
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<IClientSession>(session);
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" is expected to be ");
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<Type>(typeof (IShellClientSession));
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendLiteral(" but was ");
        ((JetLogErrorInterpolatedStringHandler) ref interpolatedStringHandler).AppendFormatted<Type>(session.GetType());
      }
      ref JetLogErrorInterpolatedStringHandler local = ref interpolatedStringHandler;
      ILoggerEx.Error(ilogger, ref local);
    }
  }
}
