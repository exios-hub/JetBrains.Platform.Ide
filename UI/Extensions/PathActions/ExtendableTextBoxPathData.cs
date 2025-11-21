// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PathActions.ExtendableTextBoxPathData
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.DataFlow;
using JetBrains.IDE.Resources;
using JetBrains.IDE.UI.Extensions.Validation;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.PathActions;

public class ExtendableTextBoxPathData(
  IProperty<string> newPath,
  BeInvalidValuePropagation propagateValue = BeInvalidValuePropagation.INITIAL,
  FileSystemPath defaultValue = null,
  BrowsePathOptions pathChooser = BrowsePathOptions.OpenFile,
  (BeSimplePathValidationRules rule, ValidationStates state)[] rules = null,
  ChooseFileType[] fileTypes = null,
  IShellLocks shellLocks = null,
  bool checkFirstValue = true) : TextBoxInGridPathData(newPath, propagateValue, defaultValue, pathChooser, rules, fileTypes, shellLocks, checkFirstValue)
{
  public override BeTextBox GetControl(Lifetime lifetime)
  {
    BeTextBox beTextBox1 = this.NewPath.GetBeTextBox(lifetime, propagateValueWhenInvalid: this.PropagateValue);
    if (this.Control == null)
    {
      BeTextBox beTextBox2;
      this.Control = beTextBox2 = beTextBox1;
    }
    this.Control.WithValidationRule<BeTextBox, string>(lifetime, (Func<string, (string, IconModel, ValidationStates)>) (v => this.DefaultValidate(v)), this.ShellLocks);
    return this.Control;
  }

  public void AddBrowseButton(
    Lifetime lifetime,
    IIconHost iconHost,
    ICommonFileDialogs dialogs,
    Action<FileSystemPath> customProcessPath = null,
    string tooltipText = null)
  {
    if (this.Control == null)
      this.Control = this.NewPath.GetBeTextBox(lifetime, propagateValueWhenInvalid: this.PropagateValue);
    BeButton browseButton = this.GetBrowseButton(lifetime, iconHost, customProcessPath ?? new Action<FileSystemPath>(((PathControlData<BeTextBox>) this).ProcessPath), dialogs);
    browseButton.Tooltip.Value = tooltipText ?? Strings.Browse_Button_Text;
    this.Control.RightActions.Value.Add((BeAbstractButton) browseButton);
  }

  public void AddResetButton(
    Lifetime lifetime,
    IIconHost iconHost,
    Action<FileSystemPath> customProcessPath = null)
  {
    if (this.Control == null)
      this.Control = this.NewPath.GetBeTextBox(lifetime, propagateValueWhenInvalid: this.PropagateValue);
    if (!FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>.op_Inequality((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) this.DefaultValue, (FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) null) && this.ResetHandler == null)
      return;
    this.Control.RightActions.Value.Add((BeAbstractButton) this.GetResetButton(lifetime, iconHost, customProcessPath ?? new Action<FileSystemPath>(((PathControlData<BeTextBox>) this).ProcessPath)));
  }

  public override void ProcessPath(FileSystemPath path)
  {
    this.Control.Text.Value = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path).FullPath;
  }
}
