// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.TableModelEntry
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.UI.Options;

public abstract class TableModelEntry
{
  [NotNull]
  private ISimpleSignal saveRequested;

  protected TableModelEntry([NotNull] ISimpleSignal saveRequested)
  {
    this.saveRequested = saveRequested;
  }

  public abstract List<BeControl> GetPresentation(IIconHost iconHost, Lifetime entryLt);

  public class TableModelOption<T>
  {
    public IProperty<T> Content { get; }

    public T Value => this.Content.Value;

    public TableModelOption(Lifetime lifetime, ISimpleSignal saveRequested, T initialValue = null)
    {
      this.Content = (IProperty<T>) new Property<T>(lifetime, "EnvironmentVariablesLine.Name", initialValue);
      IPropertySignalEx.Advise_NoAcknowledgement<T>(this.Content.Change, lifetime, new Action(saveRequested.Fire));
    }
  }
}
