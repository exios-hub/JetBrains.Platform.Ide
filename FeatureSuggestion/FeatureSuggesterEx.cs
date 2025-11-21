// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.FeatureSuggestion.FeatureSuggesterEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;

#nullable disable
namespace JetBrains.IDE.FeatureSuggestion;

public static class FeatureSuggesterEx
{
  [CanBeNull]
  [Pure]
  public static TAspect TryGetAspect<TAspect>([NotNull] this IFeatureSuggester suggester) where TAspect : class, IFeatureSuggestionAspect
  {
    foreach (IFeatureSuggestionAspect aspect1 in suggester.Aspects)
    {
      if (aspect1 is TAspect aspect2)
        return aspect2;
    }
    return default (TAspect);
  }

  [Pure]
  public static bool HasAspect<TAspect>([NotNull] this IFeatureSuggester suggester) where TAspect : class, IFeatureSuggestionAspect
  {
    return (object) suggester.TryGetAspect<TAspect>() != null;
  }
}
