// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.IconHostBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Threading;
using JetBrains.Rd;
using JetBrains.Rider.Model;
using JetBrains.UI.Icons;
using System;

#nullable enable
namespace JetBrains.IDE.UI;

[ShellComponent]
[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
public class IconHostBase : IIconHost
{
  public readonly 
  #nullable disable
  IShellLocks Locks;

  public IconHostBase(IShellLocks locks, [CanBeNull] IProtocol protocol = null)
  {
    this.Locks = locks;
    ((ISerializersContainer) protocol?.Serializers).RegisterToplevelOnce(typeof (IconHostBase.IconLocalStub), (Action<ISerializers>) (szr => ((ISerializersContainer) szr).Register<IconHostBase.IconLocalStub>(IconHostBase.IconLocalStub.Read, IconHostBase.IconLocalStub.Write, new long?())));
  }

  public virtual IconModel Transform([CanBeNull] IconId iconId)
  {
    return !IconId.op_Equality(iconId, (IconId) null) ? (IconModel) new IconHostBase.IconLocalStub(iconId) : (IconModel) null;
  }

  public virtual IconId UnTransform(IconModel icon)
  {
    if (icon == null)
      return (IconId) null;
    return icon is IconHostBase.IconLocalStub iconLocalStub ? iconLocalStub.IconId : throw new ArgumentException($"Icon of type {icon.GetType().Name} can't be untransformed");
  }

  public class IconLocalStub : IconModel
  {
    public static CtxReadDelegate<IconHostBase.IconLocalStub> Read = new CtxReadDelegate<IconHostBase.IconLocalStub>((object) IconHostBase.IconLocalStub.\u003C\u003Ec.\u003C\u003E9, __methodptr(\u003C\u002Ecctor\u003Eb__7_0));
    public static CtxWriteDelegate<IconHostBase.IconLocalStub> Write = new CtxWriteDelegate<IconHostBase.IconLocalStub>((object) IconHostBase.IconLocalStub.\u003C\u003Ec.\u003C\u003E9, __methodptr(\u003C\u002Ecctor\u003Eb__7_1));

    public IconId IconId { get; }

    public IconLocalStub()
    {
    }

    public IconLocalStub(IconId iconId) => this.IconId = iconId;
  }
}
