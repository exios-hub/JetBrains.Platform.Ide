// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.IClientSession
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Lifetimes;
using JetBrains.Rd;
using System.Collections.Generic;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

/// <summary>
///   An object associated with each participant working inside an IDE.<br />
///   There's always the session of the local owner of the IDE, this session lives as long as the shell or solution
///   component container itself.<br />
///   In case of Code With Me, there can also be other client sessions corresponding to the joined guests.<br />
///   In case of Gateway, there can also be the client working with the IDE remotely.<br />
///   <br />
///   One can create per-client components when it's needed to<br />
///   1) alter the behavior between the <see cref="F:JetBrains.IDE.PerClientComponents.ClientType.Local" />, <see cref="F:JetBrains.IDE.PerClientComponents.ClientType.Controller" />, and
///   <see cref="F:JetBrains.IDE.PerClientComponents.ClientType.Guest" /><br />
///   2) to have the data kept on a per-client basis<br />
///   <br />
///   Injecting <see cref="T:JetBrains.IDE.PerClientComponents.IShellClientSession" /> or <see cref="T:JetBrains.IDE.PerClientComponents.ISolutionClientSession" /> into
///   <see cref="T:JetBrains.IDE.PerClientComponents.ShellPerClientComponentAttribute" /> or <see cref="T:JetBrains.IDE.PerClientComponents.SolutionPerClientComponentAttribute" />
///   component's constructor or getting it with
///   <see cref="M:JetBrains.IDE.PerClientComponents.IClientSession.GetComponent``1">IClientSession.GetComponent</see> searches through per-client
///   components of the current <see cref="T:JetBrains.Rd.ClientId" />.<br />
///   <br />
///   There is also <see cref="T:JetBrains.IDE.PerClientComponents.IClientSessionManager" /> for getting sessions or components for all clients, if you
///   need more control over client sessions.<br />
///   <br />
///   Avoid exposing <see cref="T:JetBrains.IDE.PerClientComponents.IClientSession" /> and its inheritors in the public API.<br />
///   Use sessions and per-client components internally in your code instead of relying on
///   <see cref="T:JetBrains.Rd.ClientId" /> implicitly stored in the context of execution.<br />
/// </summary>
public interface IClientSession
{
  Lifetime Lifetime { get; }

  ClientId ClientId { get; }

  ClientType ClientType { get; }

  TComponent GetComponent<TComponent>() where TComponent : class;

  TComponent? TryGetComponent<TComponent>() where TComponent : class;

  IEnumerable<TComponent> GetComponents<TComponent>() where TComponent : class;
}
