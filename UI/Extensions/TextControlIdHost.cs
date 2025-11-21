// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.TextControlIdHost
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.ProjectModel;
using JetBrains.Rd;
using JetBrains.Rider.Model;
using JetBrains.TextControl;
using JetBrains.TextControl.TextControlsManagement;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

[SolutionComponent]
[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
public class TextControlIdHost : ITextControlIdHost
{
  [CanBeNull]
  public virtual TextControlId GetTextControlId(ITextControl textControl)
  {
    return new TextControlId((RdDocumentId) new RdProjectFilePersistentDocumentId("", "", ""), 1, TextControlLocation.Unknown, ClientId.LocalId.Value, (RdProjectId) null);
  }
}
