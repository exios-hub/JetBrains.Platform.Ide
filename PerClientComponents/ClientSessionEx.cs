// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ClientSessionEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

public static class ClientSessionEx
{
  public static bool IsLocal(this IClientSession session) => session.ClientType.IsLocal();

  public static bool IsController(this IClientSession session) => session.ClientType.IsController();

  public static bool IsGuest(this IClientSession session) => session.ClientType.IsGuest();

  public static bool IsOwner(this IClientSession session) => session.ClientType.IsOwner();

  public static bool IsRemote(this IClientSession session) => session.ClientType.IsRemote();
}
