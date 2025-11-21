// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.OptionsPageViewFactorySolution
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Components;
using JetBrains.Application.DataContext;
using JetBrains.Application.UI.Options;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Options;

/// <summary>
/// Enables <see cref="T:JetBrains.Application.UI.Options.OptionsPageViewFactoryManager" /> to import Solution components to the ctor (preeempts Shell when a solution is open and it's the current solution).
/// </summary>
[SolutionComponent]
public sealed class OptionsPageViewFactorySolution
{
  private static readonly double Priority = 0.1;

  public OptionsPageViewFactorySolution(
    Lifetime lifetime,
    ISolution solution,
    IComponentContainer containerParent,
    OptionsPageViewFactoryManager optionsPageViewFactoryManager)
  {
    Func<IDataContext, bool> func = (Func<IDataContext, bool>) (dc => dc.GetData<ISolution>(ProjectModelDataConstants.SOLUTION) == solution);
    ICollectionEventsEx.Add<OptionsPageViewFactoryManager.FactoryEntry>(optionsPageViewFactoryManager.Factories, lifetime, new OptionsPageViewFactoryManager.FactoryEntry(containerParent, OptionsPageViewFactorySolution.Priority, func), (object) null);
  }
}
