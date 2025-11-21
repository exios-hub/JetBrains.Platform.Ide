// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ResultList.ResultListValue
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.ResultList;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.Threading;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.ResultList;

/// <summary>
/// Implementation backend.
/// Call <see cref="M:JetBrains.IDE.ResultList.ResultListManager.PublishResultList(JetBrains.Lifetimes.LifetimeDefinition,JetBrains.Application.ResultList.IResultListHandler)" />.
/// </summary>
[ShellComponent]
public class ResultListValue
{
  /// <summary>The currently active result list, if published.</summary>
  [NotNull]
  [Guard]
  public readonly IProperty<IResultListHandler> CurrentResultListHandler;

  public ResultListValue([NotNull] ILogger logger)
  {
    if (logger == null)
      throw new ArgumentNullException(nameof (logger));
    this.CurrentResultListHandler = (IProperty<IResultListHandler>) new Property<IResultListHandler>(nameof (CurrentResultListHandler));
    IPropertyEx.LogChanges<IResultListHandler>(this.CurrentResultListHandler, Lifetime.Eternal, logger, (LoggingLevel) 6);
  }
}
