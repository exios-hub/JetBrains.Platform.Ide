// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.IDialogHost
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Parts;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using System;

#nullable disable
namespace JetBrains.IDE.UI;

[DerivedComponentsInstantiationRequirement]
[ZoneMarker(new Type[] {typeof (IRiderModelZone)})]
public interface IDialogHost
{
  [Obsolete("Use overload with Func<Lifetime, BeDialog>, it guarantees that lifetime for this dialog will be terminated")]
  void Show([NotNull] BeDialog dialog, Lifetime parentLifetime = default (Lifetime), Action onDialogDispose = null);

  void Show([NotNull] Func<Lifetime, BeDialog> getDialog, Lifetime parentLifetime = default (Lifetime), Action onDialogDispose = null);
}
