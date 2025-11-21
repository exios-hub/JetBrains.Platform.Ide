// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ClientKind
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

/// <summary>
///   An enum describing various client types and their combinations.<br />
///   Unlike <see cref="T:JetBrains.IDE.PerClientComponents.ClientType" /> that lists only concrete users.<br />
///   For example when injecting or traversing components, it could be useful to get them for a certain combination thus
///   <see cref="T:JetBrains.IDE.PerClientComponents.ClientKind" /> is used.<br />
///   Each client however specifies its
///   <see cref="P:JetBrains.IDE.PerClientComponents.IClientSession.ClientType">IClientSession.ClientType</see>.<br />
/// </summary>
public enum ClientKind
{
  /// <summary>
  ///   A local owner of the IDE. Operates with IDE on the same computer.
  /// </summary>
  Local,
  /// <summary>
  ///   A remote owner connected to the IDE. Operates with IDE being connected through the Gateway.
  /// </summary>
  Controller,
  /// <summary>
  ///   A remote user working inside the Code With Me session in IDE. Joined by invitation from the
  ///   <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Local" />.
  /// </summary>
  Guest,
  /// <summary>
  ///   A collective state that combines main users of the IDE. Either <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Local" /> or
  ///   <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Controller" />.
  /// </summary>
  Owner,
  /// <summary>
  ///   A collective state that remotely connected users of the IDE. Either <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Controller" /> or
  ///   <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Guest" />.
  /// </summary>
  Remote,
  /// <summary>
  ///   A collective state that combines all kinds of users. <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Local" />, <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Controller" />,
  ///   <see cref="F:JetBrains.IDE.PerClientComponents.ClientKind.Guest" />
  /// </summary>
  All,
}
