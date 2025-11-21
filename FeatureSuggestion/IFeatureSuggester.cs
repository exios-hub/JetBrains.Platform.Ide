// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.FeatureSuggestion.IFeatureSuggester
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;

#nullable disable
namespace JetBrains.IDE.FeatureSuggestion;

public interface IFeatureSuggester
{
  /// <summary>Subscribes to feature suggestions.</summary>
  [NotNull]
  IProperty<IFeatureSuggestion> Subscribe(Lifetime lifetime, FeatureSuggestionMode mode);

  /// <summary>
  /// Collection of aspects that allow to tweak feature suggester behavior.
  /// </summary>
  /// <remarks>
  /// For details <see cref="T:JetBrains.IDE.FeatureSuggestion.IFeatureSuggestion" /> implementations.
  /// </remarks>
  [NotNull]
  IFeatureSuggestionAspect[] Aspects { get; }
}
