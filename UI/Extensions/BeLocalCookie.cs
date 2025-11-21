// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeLocalCookie
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public class BeLocalCookie
{
  private bool CanExecute { get; set; }

  public BeLocalCookie() => this.CanExecute = true;

  private bool Start()
  {
    if (!this.CanExecute)
      return false;
    this.CanExecute = false;
    return true;
  }

  private void End() => this.CanExecute = true;

  public void Execute(Action action)
  {
    if (!this.Start())
      return;
    action();
    this.End();
  }

  public T Execute<T>(Func<T> action, T defaultValue)
  {
    if (!this.Start())
      return defaultValue;
    using (new BeLocalCookie.Cookie(this))
      return action();
  }

  private class Cookie : IDisposable
  {
    private readonly BeLocalCookie myBeLocalCookie;

    public Cookie(BeLocalCookie beLocalCookie) => this.myBeLocalCookie = beLocalCookie;

    public void Dispose() => this.myBeLocalCookie.End();
  }
}
