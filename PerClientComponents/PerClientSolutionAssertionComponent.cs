// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.PerClientSolutionAssertionComponent
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Components;
using JetBrains.Diagnostics;
using JetBrains.ProjectModel;
using JetBrains.Rd;
using JetBrains.Util.Utils.ClientIdUtils;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

[SolutionPerClientComponent]
internal class PerClientSolutionAssertionComponent : IStartupActivity
{
  public PerClientSolutionAssertionComponent(ClientId client, IComponentContainer container)
  {
    client.AssertClientIdConsistency("Wrong client id inside per client component constructor");
    if (client.IsLocal())
      return;
    Assertion.NotNull<PerClientSolutionAssertionComponent.SolutionAssertionComponent>(ComponentContainerEx.GetComponent<PerClientSolutionAssertionComponent.SolutionAssertionComponent>(container), "container.GetComponent<SolutionAssertionComponent>()");
  }

  [SolutionComponent]
  private class SolutionAssertionComponent
  {
    public SolutionAssertionComponent()
    {
      ClientId.LocalId.AssertClientIdConsistency("Wrong client id inside per client component constructor");
    }
  }
}
