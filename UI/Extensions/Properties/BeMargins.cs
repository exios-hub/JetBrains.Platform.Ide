// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.BeMargins
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Rider.Model.UIAutomation;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public static class BeMargins
{
  public static BeMargin Create(
    BeMarginType left = BeMarginType.None,
    BeMarginType top = BeMarginType.None,
    BeMarginType right = BeMarginType.None,
    BeMarginType bottom = BeMarginType.None)
  {
    return BeMargins.Create((left, 1), (top, 1), (right, 1), (bottom, 1));
  }

  public static BeMargin Create(BeMarginType type, int left, int top, int right, int bottom)
  {
    return BeMargins.Create((type, left), (type, top), (type, right), (type, bottom));
  }

  public static BeMargin Create(int left = 0, int top = 0, int right = 0, int bottom = 0)
  {
    return BeMargins.Create((BeMarginType.OnePx, left), (BeMarginType.OnePx, top), (BeMarginType.OnePx, right), (BeMarginType.OnePx, bottom));
  }

  public static BeMargin Create(
    (BeMarginType, int) left,
    (BeMarginType, int) top = default ((BeMarginType, int)),
    (BeMarginType, int) right = default ((BeMarginType, int)),
    (BeMarginType, int) bottom = default ((BeMarginType, int)))
  {
    (BeMarginType, int) valueTuple1 = (BeMarginType.None, 1);
    (BeMarginType, int) tuple1 = left;
    (BeMarginType, int) valueTuple2 = tuple1.Item1 != BeMarginType.None || tuple1.Item2 != 0 ? left : valueTuple1;
    (BeMarginType, int) tuple2 = top;
    (BeMarginType, int) valueTuple3 = tuple2.Item1 != BeMarginType.None || tuple2.Item2 != 0 ? top : valueTuple1;
    (BeMarginType, int) tuple3 = right;
    (BeMarginType, int) valueTuple4 = tuple3.Item1 != BeMarginType.None || tuple3.Item2 != 0 ? right : valueTuple1;
    (BeMarginType, int) tuple4 = bottom;
    (BeMarginType, int) valueTuple5 = tuple4.Item1 != BeMarginType.None || tuple4.Item2 != 0 ? bottom : valueTuple1;
    return new BeMargin(new BeMarginItem(valueTuple2.Item1, valueTuple2.Item2), new BeMarginItem(valueTuple3.Item1, valueTuple3.Item2), new BeMarginItem(valueTuple4.Item1, valueTuple4.Item2), new BeMarginItem(valueTuple5.Item1, valueTuple5.Item2));
  }

  public static bool IsEmpty(this BeMargin margin)
  {
    return margin.Bottom.Unit == BeMarginType.None && margin.Left.Unit == BeMarginType.None && margin.Right.Unit == BeMarginType.None && margin.Top.Unit == BeMarginType.None;
  }

  public static BeMargin TreeLineMargin
  {
    get
    {
      (BeMarginType, int) valueTuple = (BeMarginType.OnePx, 1);
      return BeMargins.Create(valueTuple, valueTuple, valueTuple, valueTuple);
    }
  }

  public static BeMargin PopupMargin
  {
    get
    {
      (BeMarginType, int) valueTuple = (BeMarginType.OnePx, 5);
      return BeMargins.Create(valueTuple, valueTuple, valueTuple, valueTuple);
    }
  }

  public static BeMargin CheckBoxMargin
  {
    get
    {
      (BeMarginType, int) right;
      return BeMargins.Create(right = (BeMarginType.OnePx, 2), (), right, ());
    }
  }

  public static BeMargin RichTextIconMargin => BeMargins.Create(2, 2, 3, 2);
}
