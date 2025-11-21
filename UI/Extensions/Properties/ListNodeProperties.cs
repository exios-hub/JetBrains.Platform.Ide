// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Properties.ListNodeProperties
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Properties;

public class ListNodeProperties
{
  public IProperty<string> Id { get; } = (IProperty<string>) new Property<string>("ListNodeProperties.Id", "");

  public IProperty<bool> Selected { get; } = (IProperty<bool>) new Property<bool>("ListNodeProperties.Selected", false);

  public IProperty<bool> Enabled { get; } = (IProperty<bool>) new Property<bool>("ListNodeProperties.Enabled", true);

  public IProperty<bool> Highlighted { get; } = (IProperty<bool>) new Property<bool>("ListNodeProperties.Highlighted", false);

  public SimpleSignal Signal { get; } = new SimpleSignal("ListNodeProperties.Signal");
}
