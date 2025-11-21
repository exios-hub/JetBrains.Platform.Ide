// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.AbstractColorEx
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Rider.Model;
using JetBrains.Util.Media;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class AbstractColorEx
{
  public static JetRgbaColor ToColor(this AbstractColor abstractColor)
  {
    switch (abstractColor)
    {
      case null:
        return new JetRgbaColor();
      case RgbaColor rgbaColor:
        return AbstractColorEx.ToColor(rgbaColor);
      case RgbColor rgbColor:
        return AbstractColorEx.ToColor(rgbColor);
      case ThemeColorId themeColorId:
        switch (themeColorId.Id)
        {
          case ColorId.DefaultForeground:
          case ColorId.LabelForeground:
          case ColorId.LabelForegroundBrighter:
          case ColorId.LabelDisabled:
          case ColorId.ListBackground:
            return new JetRgbaColor();
          case ColorId.Gray:
            return JetRgbaColors.Gray;
          default:
            throw new ArgumentOutOfRangeException();
        }
      default:
        throw new ArgumentOutOfRangeException($"Not supported abstract color {abstractColor.GetType()}");
    }
  }

  public static JetRgbaColor ToColor(this RgbColor rgbColor)
  {
    return JetRgbaColor.FromRgb((byte) rgbColor.Red, (byte) rgbColor.Green, (byte) rgbColor.Blue);
  }

  public static JetRgbaColor ToColor(this RgbaColor rgbaColor)
  {
    return JetRgbaColor.FromArgb((byte) rgbaColor.Alpha, (byte) rgbaColor.Red, (byte) rgbaColor.Green, (byte) rgbaColor.Blue);
  }

  public static RgbColor ToModel(this JetRgbaColor color)
  {
    return JetRgbaColor.op_Equality(color, new JetRgbaColor()) ? (RgbColor) null : new RgbColor((int) color.R, (int) color.G, (int) color.B);
  }
}
