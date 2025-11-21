// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.RichTextExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Rider.Model;
using JetBrains.UI.RichText;
using JetBrains.Util.Media;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class RichTextExtensions
{
  public static TextStyle.EffectStyle ToEffectStyle(this EffectStyle effectStyle)
  {
    switch (effectStyle)
    {
      case EffectStyle.None:
        return (TextStyle.EffectStyle) 0;
      case EffectStyle.StraightUnderline:
        return (TextStyle.EffectStyle) 1;
      case EffectStyle.WeavyUnderline:
        return (TextStyle.EffectStyle) 2;
      case EffectStyle.StrikeOut:
        return (TextStyle.EffectStyle) 3;
      case EffectStyle.SearchMatch_IDEA:
        return (TextStyle.EffectStyle) 0;
      default:
        throw new ArgumentOutOfRangeException($"Unknown effect style {effectStyle.GetType()}");
    }
  }

  public static EffectStyle ToModel(this TextStyle.EffectStyle effectStyle)
  {
    switch ((int) effectStyle)
    {
      case 0:
        return EffectStyle.None;
      case 1:
        return EffectStyle.StraightUnderline;
      case 2:
        return EffectStyle.WeavyUnderline;
      case 3:
        return EffectStyle.StrikeOut;
      default:
        throw new ArgumentOutOfRangeException($"Unknown effect style {effectStyle.GetType()}");
    }
  }

  public static JetFontStyles ToFontStyle(this FontStyle fontStyle)
  {
    switch (fontStyle)
    {
      case FontStyle.Regular:
        return (JetFontStyles) 0;
      case FontStyle.Bold:
        return (JetFontStyles) 1;
      case FontStyle.Italic:
        return (JetFontStyles) 2;
      default:
        throw new ArgumentOutOfRangeException($"Unknown font style {fontStyle.GetType()}");
    }
  }

  public static FontStyle ToModel(this JetFontStyles fontStyle)
  {
    switch ((int) fontStyle)
    {
      case 0:
        return FontStyle.Regular;
      case 1:
        return FontStyle.Bold;
      case 2:
        return FontStyle.Italic;
      case 3:
        return FontStyle.Italic;
      default:
        throw new ArgumentOutOfRangeException($"Unknown font style {fontStyle.GetType()}");
    }
  }

  [CoveredInTest]
  [NotNull]
  public static RichTextModel ToModelRichText([CanBeNull] this JetBrains.UI.RichText.RichText richText)
  {
    if (richText == null)
      richText = JetBrains.UI.RichText.RichText.op_Implicit(string.Empty);
    IList<RichString> formattedParts = richText.GetFormattedParts();
    List<RichStringModel> parts = new List<RichStringModel>(formattedParts.Count);
    foreach (RichString richString in (IEnumerable<RichString>) formattedParts)
    {
      TextStyle style = richString.Style;
      RichStringModel richStringModel = new RichStringModel(richString.Text, (AbstractColor) ((TextStyle) ref style).ForegroundColor.ToModel(), (AbstractColor) ((TextStyle) ref style).BackgroundColor.ToModel(), (AbstractColor) ((TextStyle) ref style).EffectColor.ToModel(), ((TextStyle) ref style).Effect.ToModel(), ((TextStyle) ref style).FontStyle.ToModel());
      parts.Add(richStringModel);
    }
    return new RichTextModel(parts);
  }

  [CoveredInTest]
  [NotNull]
  public static CompletionPresentationModel ToCompletionPresentationModel([CanBeNull] this JetBrains.UI.RichText.RichText richText)
  {
    if (richText == null)
      richText = JetBrains.UI.RichText.RichText.Empty;
    IList<RichString> formattedParts = richText.GetFormattedParts();
    List<CompletionPresentationPart> parts = new List<CompletionPresentationPart>(formattedParts.Count);
    foreach (RichString richString in (IEnumerable<RichString>) formattedParts)
    {
      string text = richString.Text;
      TextStyle style = richString.Style;
      int model1 = (int) ((TextStyle) ref style).Effect.ToModel();
      style = richString.Style;
      int model2 = (int) ((TextStyle) ref style).FontStyle.ToModel();
      CompletionPresentationPart presentationPart = new CompletionPresentationPart(text, false, (EffectStyle) model1, (FontStyle) model2);
      parts.Add(presentationPart);
    }
    return new CompletionPresentationModel(parts);
  }

  public static ContentAlignmentKind ToModelContentAlignment(
    this RichTextBlockParameters.ContentAlignment contentAlignment)
  {
    return contentAlignment == 1 ? ContentAlignmentKind.TopLeft : ContentAlignmentKind.None;
  }

  public static RichTextBlockModel ToModelRichTextBlock(this RichTextBlock richTextBlock)
  {
    List<RichTextModel> lines1 = new List<RichTextModel>();
    IList<JetBrains.UI.RichText.RichText> lines2 = richTextBlock.Lines;
    for (int index = 0; index < lines2.Count; ++index)
    {
      JetBrains.UI.RichText.RichText richText = lines2[index];
      lines1.Add(LocalizedRichTextExtension.NON_LOCALIZABLE(richText).ToModelRichText());
    }
    RichTextBlockParameters parameters = richTextBlock.Parameters;
    ContentAlignmentKind contentAlignment = ((RichTextBlockParameters) ref parameters).Alignment.ToModelContentAlignment();
    return new RichTextBlockModel(lines1, contentAlignment, ((RichTextBlockParameters) ref parameters).InterlineSpacing);
  }

  public static TextStyle ToTextStyle(this RichStringModel richString)
  {
    return new TextStyle(richString.FontStyle.ToFontStyle(), richString.ForegroundColor.ToColor(), GetBackgroundColor(), richString.EffectStyle.ToEffectStyle(), richString.EffectColor.ToColor(), (string) null);

    JetRgbaColor GetBackgroundColor()
    {
      return richString.EffectStyle == EffectStyle.SearchMatch_IDEA ? JetRgbaColors.YellowGreen : richString.BackgroundColor.ToColor();
    }
  }

  public static JetBrains.UI.RichText.RichText ToRichText(this RichTextModel richText)
  {
    JetBrains.UI.RichText.RichText richText1 = new JetBrains.UI.RichText.RichText();
    foreach (RichStringModel part in richText.Parts)
      richText1.Append(part.Text, part.ToTextStyle());
    return richText1;
  }
}
