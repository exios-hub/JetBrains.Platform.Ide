// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.SolutionToolWindowContent`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Components;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.ToolWindowManagement;
using JetBrains.Application.UI.UIAutomation;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using System;

#nullable enable
namespace JetBrains.IDE.UI;

/// <summary>
/// Can be used for tool windows whose content object (for first instance or empty content) needs solution components for their factoring.
/// Wrap with this type so that your factory would only be called when solution components are available, and in context of the solution container.
/// </summary>
public class SolutionToolWindowContent<TContent>(
  Lifetime lifetime,
  Optional<ToolWindowInstance> twi,
  SolutionsManager solman,
  IAsyncComposeManager asyncComposeManager,
  IThreading threading) : NestedContainerToolWindowContent<TContent>(lifetime, twi, IPropertyEx.Select<ISolution, IComponentContainer>(solman.RealSolution, "Container", (Func<ISolution, IComponentContainer>) (solution => solution == null ? (IComponentContainer) null : SolutionInstance.GetContainer(solution))), asyncComposeManager, threading)
  where TContent : IAutomation
{
}
