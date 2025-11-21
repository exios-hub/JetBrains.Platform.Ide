// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.IdeFakeSolutionZoneProvider
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.ProjectModel;
using JetBrains.TextControl;
using System.Collections.Generic;

#nullable enable
namespace JetBrains.IDE;

[ShellComponent]
internal class IdeFakeSolutionZoneProvider : IFakeSolutionZoneProvider
{
  public IEnumerable<FakeSolutionZoneFilter> Zones
  {
    get
    {
      return (IEnumerable<FakeSolutionZoneFilter>) new \u003C\u003Ez__ReadOnlySingleElementList<FakeSolutionZoneFilter>(FakeSolutionZoneFilter.Self<ITextControlsZone>());
    }
  }
}
