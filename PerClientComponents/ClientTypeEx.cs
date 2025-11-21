// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ClientTypeEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

public static class ClientTypeEx
{
  public static bool IsLocal(this ClientType clientType) => clientType == ClientType.Local;

  public static bool IsController(this ClientType clientType)
  {
    return clientType == ClientType.Controller;
  }

  public static bool IsGuest(this ClientType clientType) => clientType == ClientType.Guest;

  public static bool IsOwner(this ClientType clientType)
  {
    return clientType.IsLocal() || clientType.IsController();
  }

  public static bool IsRemote(this ClientType clientType)
  {
    return clientType.IsController() || clientType.IsGuest();
  }

  public static bool Matches(this ClientType clientType, ClientKind kind)
  {
    if (kind == ClientKind.All || kind == ClientKind.Local && clientType.IsLocal() || kind == ClientKind.Controller && clientType.IsController() || kind == ClientKind.Guest && clientType.IsGuest() || kind == ClientKind.Owner && clientType.IsOwner())
      return true;
    return kind == ClientKind.Remote && clientType.IsRemote();
  }
}
