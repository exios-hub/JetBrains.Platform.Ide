// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PlatformTextAttributesKeyProvider
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Parts;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.HighlighterRegistration;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

[ShellComponent]
[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
[DerivedComponentsInstantiationRequirement]
public class PlatformTextAttributesKeyProvider : ITextAttributesKeyProvider
{
  public virtual TextAttributesKeyModel GetKeyModel(string attributeId)
  {
    return (TextAttributesKeyModel) new LightTextAttributesKey(attributeId);
  }

  public TextAttributesKeyModel TryGetKeyModel(string attributeId)
  {
    return attributeId == null ? (TextAttributesKeyModel) null : this.GetKeyModel(attributeId);
  }
}
