// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PathActions.TextBoxInGridPathData
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Threading;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.UI.Design;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.PathActions;

public class TextBoxInGridPathData(
  IProperty<string> newPath,
  BeInvalidValuePropagation propagateValue = BeInvalidValuePropagation.INITIAL,
  FileSystemPath defaultValue = null,
  BrowsePathOptions pathChooser = BrowsePathOptions.OpenFile,
  (BeSimplePathValidationRules rule, ValidationStates state)[] rules = null,
  ChooseFileType[] fileTypes = null,
  IShellLocks shellLocks = null,
  bool checkFirstValue = true) : PathControlData<BeTextBox>(newPath, propagateValue, defaultValue, pathChooser, rules, fileTypes, shellLocks, checkFirstValue)
{
  public override BeTextBox GetControl(Lifetime lifetime)
  {
    return this.Control ?? (this.Control = this.NewPath.GetBeTextBox(lifetime, propagateValueWhenInvalid: this.PropagateValue));
  }

  public void AddClearButton(Lifetime lifetime, IIconHost iconHost)
  {
    if (this.Control == null)
      this.Control = this.NewPath.GetBeTextBox(lifetime, propagateValueWhenInvalid: this.PropagateValue);
    BeButton button = BeControls.GetButton((BeAbstractText) string.Empty.GetBeLabel(iconHost.Transform(DesignSystemIcons.CancelSearch12.Id)), lifetime, (Action) (() => this.Control.Text.Value = ""));
    ((ISource<string>) this.Control.Text).Advise(lifetime, (Action<string>) (s => button.Visible.Value = StringUtil.IsEmpty(s) ? ControlVisibility.Collapsed : ControlVisibility.Visible));
    this.Control.RightActions.Value.Add((BeAbstractButton) button);
  }

  public BeTextBox Control { get; protected set; }

  public override void ProcessPath(FileSystemPath path)
  {
    this.Control.Text.Value = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path).FullPath;
  }
}
