// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.PerClientShellAssertionComponent
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.Components;
using JetBrains.Diagnostics;
using JetBrains.Rd;
using JetBrains.Util.Utils.ClientIdUtils;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

[ShellPerClientComponent]
internal class PerClientShellAssertionComponent : IStartupActivity
{
  public PerClientShellAssertionComponent(ClientId client, IComponentContainer container)
  {
    client.AssertClientIdConsistency("Wrong client id inside per client component constructor");
    if (client.IsLocal())
      return;
    Assertion.NotNull<PerClientShellAssertionComponent.ShellAssertionComponent>(ComponentContainerEx.GetComponent<PerClientShellAssertionComponent.ShellAssertionComponent>(container), "container.GetComponent<ShellAssertionComponent>()");
  }

  [ShellComponent]
  private class ShellAssertionComponent
  {
    public ShellAssertionComponent()
    {
      ClientId.LocalId.AssertClientIdConsistency("Wrong client id inside per client component constructor");
    }
  }
}
