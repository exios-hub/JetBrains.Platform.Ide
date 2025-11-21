// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ClientType
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

/// <summary>
///   An enum specifying the type of particular client working in IDE instance.<br />
///   Currently, there can be three different types of clients.<br />
///   Each client specifies its
///   <see cref="P:JetBrains.IDE.PerClientComponents.IClientSession.ClientType">IClientSession.ClientType</see>.<br />
///   Also see <see cref="T:JetBrains.IDE.PerClientComponents.ClientKind" /> which lists popular combination of client
///   types.<br />
///   It could be useful to get them for a certain combination thus
///   <see cref="T:JetBrains.IDE.PerClientComponents.ClientKind" /> is used.<br />
/// </summary>
public enum ClientType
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
  ///   <see cref="F:JetBrains.IDE.PerClientComponents.ClientType.Local" />.
  /// </summary>
  Guest,
}
