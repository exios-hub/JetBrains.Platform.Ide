// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.RichAttributedTextExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.HighlighterRegistration;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class RichAttributedTextExtensions
{
  public static RichAttributedTextModel ToAttributedRichText(string richText)
  {
    RichAttributedTextModel richText1 = new RichAttributedTextModel(new List<RichAttributedStringModel>());
    richText1.Append(richText);
    return richText1;
  }

  public static RichAttributedTextModel Append(this RichAttributedTextModel richText, string text)
  {
    richText.Parts.Add(new RichAttributedStringModel((TextAttributesKeyModel) null, text));
    return richText;
  }

  public static RichAttributedTextModel Append(
    this RichAttributedTextModel richText,
    [NotNull] ITextAttributesKeyProvider keyProvider,
    string text,
    [CanBeNull] AttributeId id)
  {
    richText.Parts.Add(new RichAttributedStringModel(id == null ? (TextAttributesKeyModel) null : keyProvider.GetKeyModel(id.ID), text));
    return richText;
  }

  public static string ToText(this RichAttributedTextModel richText)
  {
    return CollectionUtil.AggregateString<RichAttributedStringModel>((IEnumerable<RichAttributedStringModel>) richText.Parts, (Func<StringBuilder, RichAttributedStringModel, StringBuilder>) ((builder, model) => builder.Append(model.Text)));
  }
}
