// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.FeatureSuggestion.ISuggestionNotification
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Help;
using JetBrains.UI.Icons;

#nullable disable
namespace JetBrains.IDE.FeatureSuggestion;

public interface ISuggestionNotification : 
  IFeatureSuggestion,
  INotifySuggestionEvents,
  ISuggestionWithDisableAllAction
{
  [CanBeNull]
  IconId IconId { get; set; }

  [CanBeNull]
  JetBrains.UI.RichText.RichText SuggestionMessage { get; set; }

  [CanBeNull]
  string AcceptText { get; set; }

  [CanBeNull]
  string DisableText { get; set; }

  [CanBeNull]
  string DisableAllText { get; set; }

  /// <summary>
  /// Text to display on close button tooltip.
  /// If not specified or null, default tooltip is used. Default tooltip depends on <see cref="P:JetBrains.IDE.FeatureSuggestion.ISuggestionNotification.DoNotDisableOnClose" /> property.
  /// Empty string to hide the tooltip.
  /// </summary>
  [CanBeNull]
  string CloseButtonTooltip { get; set; }

  bool ShowDisableAction { get; set; }

  bool DoNotDisableOnClose { get; set; }

  /// <summary>
  /// Text to display on link to documentation. "Learn more" by default
  /// </summary>
  [CanBeNull]
  string LearnMoreText { get; set; }

  [CanBeNull]
  string HelpUrl { get; set; }

  HelpId HelpTopicId { get; set; }

  [CanBeNull]
  string ShortDescription { get; set; }

  void Accept();

  void Reject();

  void Disable();
}
