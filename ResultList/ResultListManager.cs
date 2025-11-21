// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.ResultList.ResultListManager
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.ResultList;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Threading;
using System;

#nullable enable
namespace JetBrains.IDE.ResultList;

/// <summary>
///   <para>Allows to publish your “result list” for IDE-global navigation with standard actions (in VS: “Edit.GoToNextLocation”, “Edit.GoToPrevLocation”).</para>
///   <para>Do this when you open a tool window with a list which should be walked when user invokes those commands right from the editor.</para>
/// </summary>
[ShellComponent]
public class ResultListManager
{
  private readonly Lifetime myLifetime;
  private readonly 
  #nullable disable
  ResultListValue myResultListValue;
  /// <summary>
  /// Gets the current result list handler.
  /// To set your own, you should generally use <see cref="M:JetBrains.IDE.ResultList.ResultListManager.PublishResultList(JetBrains.Lifetimes.LifetimeDefinition,JetBrains.Application.ResultList.IResultListHandler)" />.
  /// </summary>
  [NotNull]
  [Guard]
  public readonly IProperty<IResultListHandler> CurrentResultListHandler;

  public ResultListManager([NotNull] Lifetime lifetime, [NotNull] ResultListValue resultListValue)
  {
    if (resultListValue == null)
      throw new ArgumentNullException(nameof (resultListValue));
    this.myLifetime = lifetime;
    this.myResultListValue = resultListValue;
    this.CurrentResultListHandler = resultListValue.CurrentResultListHandler;
  }

  /// <summary>Makes this an active result list in the current IDE.</summary>
  /// <param name="def">Terminates when you request it or when your result list gets pushed out by smb else. Note that termination is NOT guarded here.</param>
  /// <param name="list"></param>
  [Guard]
  public void PublishResultList([NotNull] LifetimeDefinition def, [NotNull] IResultListHandler list)
  {
    if (def == null)
      throw new ArgumentNullException(nameof (def));
    if (list == null)
      throw new ArgumentNullException(nameof (list));
    Lifetime.Define(this.myLifetime, "ResultListPublished", (Action<LifetimeDefinition>) (defPublish =>
    {
      Lifetime lifetime = defPublish.Lifetime;
      Lifetime.Synchronize(new LifetimeDefinition[2]
      {
        def,
        defPublish
      });
      IProperty<IResultListHandler> property = this.myResultListValue.CurrentResultListHandler;
      property.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<IResultListHandler>>) (args =>
      {
        if (!args.HasOld || !object.Equals((object) args.Old, (object) list))
          return;
        defPublish.Terminate();
      }));
      ((Lifetime) ref lifetime).AddAction((Action) (() =>
      {
        if (!object.Equals((object) property.Value, (object) list))
          return;
        property.Value = (IResultListHandler) null;
      }));
      property.Value = list;
    }));
  }
}
