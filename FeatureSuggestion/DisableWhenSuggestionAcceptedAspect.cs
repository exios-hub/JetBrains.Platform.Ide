// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.FeatureSuggestion.DisableWhenSuggestionAcceptedAspect
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;

#nullable disable
namespace JetBrains.IDE.FeatureSuggestion;

/// <summary>
/// Allows suggester to specify that after accepting its suggestion it should be disabled.
/// </summary>
public sealed class DisableWhenSuggestionAcceptedAspect : IFeatureSuggestionAspect
{
  [NotNull]
  public static readonly DisableWhenSuggestionAcceptedAspect Instance = new DisableWhenSuggestionAcceptedAspect();
}
