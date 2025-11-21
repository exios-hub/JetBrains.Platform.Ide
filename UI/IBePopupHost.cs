// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.IBePopupHost
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.TextControl;
using JetBrains.TextControl.TextControlsManagement;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI;

public interface IBePopupHost
{
  void Show(Func<Lifetime, BePopup> getPopup, Lifetime parentLifetime = default (Lifetime), Action onDialogDispose = null);

  BeValidationLabel ShowValidationPopup(
    IProperty<string> propertyToValidate,
    Lifetime lifetime,
    ITextControl textControl,
    TextRange range,
    ITextControlIdHost textControlIdHost);
}
