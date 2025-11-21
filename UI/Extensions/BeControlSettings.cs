// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeControlSettings
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using System;

#nullable enable
namespace JetBrains.IDE.UI.Extensions;

public static class BeControlSettings
{
  [CoveredInTest]
  public static 
  #nullable disable
  BeControl WithSettings<TControl>(
    this BeControl control,
    Lifetime lifetime,
    Action<TControl> applySetting)
    where TControl : BeControl
  {
    ListEvents<BeControl> listEvents = ListEvents<BeControl>.Create("BeSettings.Descendants");
    control.DescendantsListEvents(lifetime, (IListEvents<BeControl>) listEvents);
    ICollectionSignalEx.Advise_Add<BeControl>(listEvents.AddRemove, lifetime, (Action<AddRemoveIndexEventArgs<BeControl>>) (args =>
    {
      if (!(((EventArgs<BeControl>) args).Value is TControl control2))
        return;
      applySetting(control2);
    }));
    return control;
  }
}
