// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.BeControlSizes
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Rider.Model.UIAutomation;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public static class BeControlSizes
{
  public static BeControlSize GetDefaultSize() => BeControlSizes.GetSize();

  public static BeControlSize GetCustomSize(int width = -1, int height = -1)
  {
    return (BeControlSize) new BeControlSizeCustom(width, height);
  }

  public static BeControlSize GetSize(BeControlSizeType width = BeControlSizeType.FIT_TO_CONTENT, BeControlSizeType height = BeControlSizeType.FIT_TO_CONTENT)
  {
    return (BeControlSize) new BeControlSizePredefined(new BeSize(width), new BeSize(height));
  }
}
