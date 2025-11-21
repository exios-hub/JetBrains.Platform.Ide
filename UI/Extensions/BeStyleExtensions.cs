// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeStyleExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util.Media;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeStyleExtensions
{
  public static BeControl WithLineBorder(
    this BeControl control,
    BeShowBorders border = BeShowBorders.All,
    Lifetime lifetime = default (Lifetime))
  {
    BeStyleControl style = control.GetOrCreateStyle(lifetime);
    style.Border.Value = new BeBorderModifier((BeAbstractBorder) new BeLineBorder(border));
    return (BeControl) style;
  }

  public static BeControl WithoutBorder(this BeControl control, Lifetime lifetime = default (Lifetime))
  {
    BeStyleControl style = control.GetOrCreateStyle(lifetime);
    style.Border.Value = new BeBorderModifier((BeAbstractBorder) new BeEmptyBorder());
    return (BeControl) style;
  }

  public static BeControl WithTitledBorder(
    this BeControl control,
    string title,
    int indent,
    BeMargin insets,
    Lifetime lifetime = default (Lifetime))
  {
    BeStyleControl style = control.GetOrCreateStyle(lifetime);
    style.Border.Value = new BeBorderModifier((BeAbstractBorder) new BeTitledBorder(title, indent, insets));
    return (BeControl) style;
  }

  public static BeControl WithSize(
    this BeControl content,
    BeControlSize size,
    BeBoundsType type,
    Lifetime lifetime)
  {
    BeStyleControl style = content.GetOrCreateStyle(lifetime);
    ((ICollection<BeSizeModifier>) style.Sizes).Add(new BeSizeModifier(type, size));
    return (BeControl) style;
  }

  public static BeControl WithMinSize(
    this BeControl content,
    BeControlSize size,
    Lifetime lifetime)
  {
    return content.WithSize(size, BeBoundsType.MIN_SIZE, lifetime);
  }

  [ReadyForTest]
  public static BeControl WithFixedSize(
    this BeControl content,
    BeControlSize size,
    Lifetime lifetime = default (Lifetime))
  {
    return content.WithSize(size, BeBoundsType.FIXED_SIZE, lifetime);
  }

  public static BeControl WithMaxSize(
    this BeControl content,
    BeControlSize size,
    Lifetime lifetime = default (Lifetime))
  {
    return content.WithSize(size, BeBoundsType.MAX_SIZE, lifetime);
  }

  [CoveredInTest]
  public static BeControl WithMargin(this BeControl control, BeMargin margin, Lifetime lifetime = default (Lifetime))
  {
    if (margin == null || margin.IsEmpty())
      return control;
    BeStyleControl style = control.GetOrCreateStyle(lifetime, (control is BeStyleControl beStyleControl ? beStyleControl.Margin.Value : (BeMarginModifier) null) != null);
    style.Margin.Value = new BeMarginModifier(margin);
    return (BeControl) style;
  }

  public static BeControl WithColor(this BeControl control, JetRgbaColor color, Lifetime lifetime = default (Lifetime))
  {
    BeStyleControl style = control.GetOrCreateStyle(lifetime);
    style.BackgroundColor.Value = new BeBackgroundColorModifier((AbstractColor) color.ToModel(), (ColorKeyModel) null, (AbstractColor) null);
    return (BeControl) style;
  }

  public static BeControl WithColor(this BeControl control, AbstractColor color, Lifetime lifetime = default (Lifetime))
  {
    BeStyleControl style = control.GetOrCreateStyle(lifetime);
    style.BackgroundColor.Value = new BeBackgroundColorModifier(color, (ColorKeyModel) null, (AbstractColor) null);
    return (BeControl) style;
  }

  public static BeControl WithCustomTooltip(
    this BeControl control,
    string title,
    string text,
    BeLink link = null,
    Lifetime lifetime = default (Lifetime))
  {
    BeStyleControl style = control.GetOrCreateStyle(lifetime);
    style.CustomTooltip.Value = new BeTooltip(title, text, link, BePosition.DEFAULT, -1);
    return (BeControl) style;
  }

  public static BeControl WithOpacity(this BeControl control, float opacity, Lifetime lifetime = default (Lifetime))
  {
    BeStyleControl style = control.GetOrCreateStyle(lifetime);
    style.Opacity.Value = new BeOpacityModifier(opacity);
    return (BeControl) style;
  }

  public static BeStyleControl GetOrCreateStyle(
    this BeControl control,
    Lifetime lifetime = default (Lifetime),
    bool forceCreate = false,
    BeDependancy dependency = BeDependancy.BOTH)
  {
    if (control is BeStyleControl style && !forceCreate)
      return style;
    BeStyleControl control1 = new BeStyleControl(control);
    control1.InitWithDependency(lifetime, control, dependency);
    control1.BackgroundColor.Value = (BeBackgroundColorModifier) null;
    control1.Margin.Value = (BeMarginModifier) null;
    control1.Opacity.Value = (BeOpacityModifier) null;
    control1.CustomTooltip.Value = (BeTooltip) null;
    control1.Border.Value = (BeBorderModifier) null;
    return control1;
  }
}
