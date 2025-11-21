// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.TreeGridActionData`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public class TreeGridActionData<T>
{
  public BeControl ControlContent { get; }

  public IProperty<T> SelectedElement { get; }

  public IListEvents<T> Collection { get; }

  public Lifetime Lifetime { get; }

  public IIconHost IconHost { get; }

  public TreeGridActionData(
    IProperty<T> selectedElement,
    IListEvents<T> collection,
    Lifetime lifetime,
    IIconHost iconHost,
    BeControl controlContent,
    SimpleSignal signalAfterAction = null)
  {
    this.ControlContent = controlContent;
    this.SelectedElement = selectedElement;
    this.Collection = collection;
    this.Lifetime = lifetime;
    this.IconHost = iconHost;
    if (!(controlContent is BeTreeGrid beTreeGrid))
      return;
    beTreeGrid.Configuration.AutoScroll.Value = BeScrollSettings.AUTOSCROLL_TO_SELECTION;
  }
}
