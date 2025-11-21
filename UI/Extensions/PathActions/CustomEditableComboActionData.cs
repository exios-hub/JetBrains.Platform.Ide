// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PathActions.CustomEditableComboActionData
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.PathActions;

public class CustomEditableComboActionData : EditableComboPathControlData
{
  private readonly Action<FileSystemPath> myProcessNewPath;

  public CustomEditableComboActionData(
    IProperty<string> newPath,
    Action<FileSystemPath> processNewPath,
    BeInvalidValuePropagation propagateValue = BeInvalidValuePropagation.INITIAL,
    FileSystemPath defaultValue = null,
    IEnumerable<string> predefinedValues = null,
    BrowsePathOptions pathChooser = BrowsePathOptions.OpenFile,
    (BeSimplePathValidationRules rule, ValidationStates state)[] rules = null,
    bool checkFirstValue = true)
    : base(newPath, propagateValue, defaultValue, predefinedValues, pathChooser, rules, checkFirstValue: checkFirstValue)
  {
    this.myProcessNewPath = processNewPath;
  }

  public override void ProcessPath(FileSystemPath path) => this.myProcessNewPath(path);
}
