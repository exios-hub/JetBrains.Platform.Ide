// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PathActions.EditableComboPathControlData
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.PathActions;

public class EditableComboPathControlData : PathControlData<BeComboBox>
{
  protected readonly IListEvents<string> myValues = (IListEvents<string>) new ListEvents<string>("PathSelection.Settings.Values");
  protected BeComboBox Control;

  public override BeComboBox GetControl(Lifetime lifetime)
  {
    return this.Control ?? (this.Control = this.NewPath.GetEditableBeComboBox<string>(lifetime, this.myValues, propagateValueWhenInvalid: this.PropagateValue));
  }

  public EditableComboPathControlData(
    IProperty<string> newPath,
    BeInvalidValuePropagation propagateValue = BeInvalidValuePropagation.INITIAL,
    FileSystemPath defaultValue = null,
    IEnumerable<string> predefinedValues = null,
    BrowsePathOptions pathChooser = BrowsePathOptions.OpenFile,
    (BeSimplePathValidationRules rule, ValidationStates state)[] rules = null,
    ChooseFileType[] fileTypes = null,
    IShellLocks shellLocks = null,
    bool checkFirstValue = true)
    : base(newPath, propagateValue, defaultValue, pathChooser, rules, fileTypes, shellLocks, checkFirstValue)
  {
    if (predefinedValues != null)
      ((ICollectionEvents<string>) this.myValues).AddRange(predefinedValues);
    string str = this.NewPath.Value;
    if (StringUtil.IsNullOrEmpty(str) || ((ICollection<string>) this.myValues).Contains(str))
      return;
    ((ICollection<string>) this.myValues).Add(str);
  }

  public override void ProcessPath(FileSystemPath path)
  {
    string fullPath = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path).FullPath;
    if (!((ICollection<string>) this.myValues).Contains(fullPath))
      ((ICollection<string>) this.myValues).Add(fullPath);
    this.Control.SelectedIndex.Value = ((IList<string>) this.myValues).IndexOf(fullPath);
  }
}
