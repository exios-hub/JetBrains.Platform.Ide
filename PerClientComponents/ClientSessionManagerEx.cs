// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ClientSessionManagerEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Rd;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

public static class ClientSessionManagerEx
{
  private static readonly ILogger ourLog = Logger.GetLogger(typeof (ClientSessionManagerEx));

  /// <summary>
  ///   Runs an action for every connected <see cref="T:JetBrains.Rd.ClientId" />
  /// </summary>
  [Obsolete("Consider separating logic for handling different clients using ShellPerClientComponentAttribute or SolutionPerClientComponentAttribute. See IClientSession docs.")]
  public static void BroadcastAllClients(
    this IClientSessionManager sessionSessionManager,
    [InstantHandle] Action action)
  {
    foreach (ClientId key in (IEnumerable<ClientId>) sessionSessionManager.Sessions.Keys)
    {
      using (ClientId.CreateCookie(new ClientId?(key)))
      {
        try
        {
          action();
        }
        catch (Exception ex)
        {
          ILoggerEx.LogException(ClientSessionManagerEx.ourLog, (LoggingLevel) 2, ex, (ExceptionOrigin) 0, (string) null);
        }
      }
    }
  }

  /// <summary>
  ///   Returns client session for <see cref="P:JetBrains.Rd.ClientId.Current">ClientId.Current</see>.
  /// </summary>
  [Obsolete("Consider separating logic for handling different clients using ShellPerClientComponentAttribute or SolutionPerClientComponentAttribute. See IClientSession docs.")]
  public static IClientSession GetCurrentClientSession(this ISolution solution)
  {
    return solution.GetComponent<IClientSessionManager>().Sessions[ClientId.Current];
  }

  /// <summary>
  ///   Returns client session lifetime for <see cref="P:JetBrains.Rd.ClientId.Current">ClientId.Current</see>.
  /// </summary>
  [Obsolete("Consider separating logic for handling different clients using ShellPerClientComponentAttribute or SolutionPerClientComponentAttribute. See IClientSession docs.")]
  public static Lifetime GetCurrentClientLifetime(this IClientSessionManager manager)
  {
    IClientSession clientSession;
    if (manager.Sessions.TryGetValue(ClientId.Current, ref clientSession))
      return clientSession.Lifetime;
    string str = $"There is no registered client session with {ClientId.Current}. Returning Lifetime.Eternal as default value.";
    ILoggerEx.Error(ClientSessionManagerEx.ourLog, str);
    return Lifetime.Eternal;
  }
}
