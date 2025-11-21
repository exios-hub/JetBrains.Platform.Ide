// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.ShellPerClientDataRulesProvider
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Components;
using JetBrains.Application.DataContext;
using JetBrains.Lifetimes;
using JetBrains.Rd;
using System;

#nullable disable
namespace JetBrains.IDE.PerClientComponents;

public class ShellPerClientDataRulesProvider
{
  public ShellPerClientDataRulesProvider(
    Lifetime lifetime,
    DataContexts contexts,
    IComponentContainer shellPerClientContainer,
    ClientId containerClientId)
  {
    contexts.RegisterDataRule(lifetime, (IDataRule) new ShellPerClientDataRulesProvider.ShellPerClientComponentContainerForFactoringDataRule((Func<IDataContext, ComponentContainerForFactoring>) (_ => ClientId.Current == containerClientId ? new ComponentContainerForFactoring(shellPerClientContainer) : (ComponentContainerForFactoring) null)));
  }

  private class ShellPerClientComponentContainerForFactoringDataRule : 
    DataRule<ComponentContainerForFactoring>
  {
    public ShellPerClientComponentContainerForFactoringDataRule(
      [NotNull] Func<IDataContext, ComponentContainerForFactoring> fTryEvaluate)
      : base(nameof (ShellPerClientComponentContainerForFactoringDataRule), ApplicationDataConstants.ComponentContainerForFactoring, fTryEvaluate)
    {
      this.myPriority = 500.0;
    }
  }
}
