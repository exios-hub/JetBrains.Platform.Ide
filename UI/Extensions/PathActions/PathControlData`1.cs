// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PathActions.PathControlData`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.DataFlow;
using JetBrains.IDE.UI.Extensions.Validation;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.PathActions;

public abstract class PathControlData<T> : IPathControlData<T> where T : BeControlWithEditableText
{
  private bool myCheckFirstValue;

  public IProperty<string> NewPath { get; }

  public FileSystemPath DefaultValue { get; }

  public Func<FileSystemPath> ResetHandler { get; set; }

  public Func<IPath, (string error, IconModel icon, ValidationStates states)> Validate { get; set; }

  public Func<string, (string, IconModel, ValidationStates)> DefaultValidate { get; protected set; }

  public IProperty<DataForPathSelectionDialog> DataForDialog { get; set; }

  public BeInvalidValuePropagation PropagateValue { get; }

  public IProperty<bool> ValueIsChecked { get; private set; }

  protected PathControlData(
    IProperty<string> newPath,
    BeInvalidValuePropagation propagateValue = BeInvalidValuePropagation.INITIAL,
    FileSystemPath defaultValue = null,
    BrowsePathOptions pathChooser = BrowsePathOptions.OpenFile,
    (BeSimplePathValidationRules rule, ValidationStates state)[] validationRules = null,
    ChooseFileType[] fileTypes = null,
    IShellLocks shellLocks = null,
    bool checkFirstValue = true)
  {
    PathControlData<T> pathControlData = this;
    this.NewPath = newPath;
    this.PropagateValue = propagateValue;
    this.DefaultValue = defaultValue;
    this.ShellLocks = shellLocks;
    this.DataForDialog = (IProperty<DataForPathSelectionDialog>) new Property<DataForPathSelectionDialog>("PathControlData.DataForDialog", new DataForPathSelectionDialog()
    {
      FileTypes = fileTypes,
      PathChooser = pathChooser
    });
    (string, IconModel, ValidationStates) validationPassed = (string.Empty, (IconModel) null, ValidationStates.validationPassed);
    this.Validate = (Func<IPath, (string, IconModel, ValidationStates)>) (path => validationPassed);
    this.myCheckFirstValue = checkFirstValue;
    this.ValueIsChecked = (IProperty<bool>) new Property<bool>("PathControlData.ValueIsChecked", false);
    this.DefaultValidate = (Func<string, (string, IconModel, ValidationStates)>) (path =>
    {
      if (!pathControlData.myCheckFirstValue)
      {
        pathControlData.myCheckFirstValue = true;
        return (string.Empty, (IconModel) null, ValidationStates.validationPassed);
      }
      pathControlData.ValueIsChecked.Value = true;
      FileSystemPath fileSystemPath = FileSystemPath.TryParse(path, (FileSystemPathInternStrategy) 0);
      if (validationRules == null)
      {
        // ISSUE: explicit non-virtual call
        return __nonvirtual (pathControlData.Validate)((IPath) fileSystemPath);
      }
      string str1 = string.Empty;
      string str2 = string.Empty;
      foreach ((BeSimplePathValidationRules pathValidationRules, ValidationStates state) in validationRules)
      {
        string error = GetError(pathValidationRules);
        str1 = !StringUtil.IsNullOrEmpty(str1) || state != ValidationStates.validationError ? str1 : error;
        str2 = !StringUtil.IsNullOrEmpty(str2) || state != ValidationStates.validationWarning ? str2 : error;
      }
      if (!StringUtil.IsNullOrEmpty(str1))
        return (str1, (IconModel) null, ValidationStates.validationError);
      // ISSUE: explicit non-virtual call
      return StringUtil.IsNullOrEmpty(str2) ? __nonvirtual (pathControlData.Validate)((IPath) fileSystemPath) : (str2, (IconModel) null, ValidationStates.validationWarning);

      string GetError(BeSimplePathValidationRules currentRule)
      {
        if (StringUtil.IsNullOrEmpty(path))
          return !((IEnumerable<(BeSimplePathValidationRules, ValidationStates)>) validationRules).Any<(BeSimplePathValidationRules, ValidationStates)>((Func<(BeSimplePathValidationRules, ValidationStates), bool>) (i => i.rule.Equals((object) BeSimplePathValidationRules.SHOULD_BE_EMPTY_OR_EXISTS))) ? JetBrains.IDE.Resources.Strings.PathCannotBeEmpty_Text : string.Empty;
        if (currentRule == BeSimplePathValidationRules.SHOULD_NOT_BE_EMPTY)
          return string.Empty;
        if (!((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath).IsValidOnCurrentOS)
          return JetBrains.IDE.Resources.Strings.PathIsNotValid_Text;
        if (currentRule == BeSimplePathValidationRules.SHOULD_BE_VALID)
          return string.Empty;
        if (!((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath).IsAbsolute)
          return JetBrains.IDE.Resources.Strings.PathIsNotAbsolute_Text;
        if (currentRule == BeSimplePathValidationRules.SHOULD_BE_ABSOLUTE)
          return string.Empty;
        FileSystemPath.Existence exists = ((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath).Exists;
        // ISSUE: explicit non-virtual call
        // ISSUE: explicit non-virtual call
        // ISSUE: explicit non-virtual call
        if ((__nonvirtual (pathControlData.DataForDialog).Value.PathChooser == BrowsePathOptions.OpenFile || __nonvirtual (pathControlData.DataForDialog).Value.PathChooser == BrowsePathOptions.SaveFile) && exists != 1 || __nonvirtual (pathControlData.DataForDialog).Value.PathChooser == BrowsePathOptions.OpenFolder && exists != 2)
        {
          switch (currentRule)
          {
            case BeSimplePathValidationRules.SHOULD_EXIST:
            case BeSimplePathValidationRules.SHOULD_BE_EMPTY_OR_EXISTS:
              return JetBrains.IDE.Resources.Strings.PathDoesnTExist_Text;
            case BeSimplePathValidationRules.CAN_EXIST_OR_CREATED:
              return JetBrains.IDE.Resources.Strings.PathDoesnTExistAndWillBeCreated_Text;
          }
        }
        return exists != null && currentRule == BeSimplePathValidationRules.SHOULD_NOT_EXIST ? JetBrains.IDE.Resources.Strings.PathAlreadyExists_Text : string.Empty;
      }
    });
  }

  public abstract T GetControl(Lifetime lifetime);

  public abstract void ProcessPath(FileSystemPath path);

  public virtual FileSystemPath TryParse(string newPathValue)
  {
    return FileSystemPath.TryParse(newPathValue, (FileSystemPathInternStrategy) 1);
  }

  public IShellLocks ShellLocks { get; }

  public BeButton GetBrowseButton(
    Lifetime lifetime,
    IIconHost iconHost,
    Action<FileSystemPath> processNewPath,
    ICommonFileDialogs dialogs)
  {
    FileSystemPath fileSystemPath1 = this.TryParse(this.NewPath.Value);
    Property<FileSystemPath> pathProperty = new Property<FileSystemPath>("FileSystemPath.Property", FileSystemPathEx.IsNullOrEmpty(fileSystemPath1) ? this.DefaultValue : fileSystemPath1);
    IconModel iconId = iconHost?.Transform(JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.More.Id);
    BeLabel content = iconId != null ? string.Empty.GetBeLabel(iconId) : JetBrains.IDE.Resources.Strings.Browse_Button_Text.GetBeLabel();
    BeButtonStyle beButtonStyle = iconId != null ? BeButtonStyle.ICON : BeButtonStyle.DEFAULT;
    BeLocalCookie localCookie = new BeLocalCookie();
    if (processNewPath == null)
      processNewPath = new Action<FileSystemPath>(this.ProcessPath);
    Property<FileSystemPath> property = pathProperty;
    IProperty<DataForPathSelectionDialog> dataForDialog = this.DataForDialog;
    Lifetime lifetime1 = lifetime;
    ICommonFileDialogs dialogs1 = dialogs;
    int style = (int) beButtonStyle;
    Action<FileSystemPath> onFinished = (Action<FileSystemPath>) (fileSystemPath => localCookie.Execute((Action) (() => processNewPath(fileSystemPath))));
    BeButton pathSelectionButton = BeControls.GetPathSelectionButton((BeAbstractText) content, (IProperty<FileSystemPath>) property, dataForDialog, lifetime1, dialogs1, (BeButtonStyle) style, onFinished);
    pathSelectionButton.Tooltip.Value = JetBrains.IDE.Resources.Strings.Browse_Button_Text;
    this.NewPath.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<string>>) (v =>
    {
      if (!v.HasNew || v.New == null)
        return;
      localCookie.Execute((Action) (() => pathProperty.Value = this.TryParse(v.New)));
    }));
    pathProperty.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<FileSystemPath>>) (v =>
    {
      if (!v.HasNew)
        return;
      FileSystemPath fileSystemPath = v.New;
      localCookie.Execute((Action) (() => processNewPath(fileSystemPath)));
    }));
    return pathSelectionButton;
  }

  public BeButton GetResetButton(
    Lifetime lifetime,
    IIconHost iconHost,
    Action<FileSystemPath> processNewPath)
  {
    BeLabel control = iconHost != null ? string.Empty.GetBeLabel(iconHost.Transform(JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Undo.Id)) : JetBrains.IDE.Resources.Strings.Reset_Button_Text.GetBeLabel();
    BeButtonStyle beButtonStyle = iconHost != null ? BeButtonStyle.ICON : BeButtonStyle.DEFAULT;
    if (processNewPath == null)
      processNewPath = new Action<FileSystemPath>(this.ProcessPath);
    Lifetime lifetime1 = lifetime;
    Action onClick = (Action) (() => processNewPath(this.ResetHandler != null ? this.ResetHandler() : this.DefaultValue));
    int style = (int) beButtonStyle;
    BeButton button = BeControls.GetButton((BeAbstractText) control, lifetime1, onClick, (BeButtonStyle) style);
    button.Tooltip.Value = JetBrains.IDE.Resources.Strings.Reset_Button_Text;
    return button;
  }

  public BeGrid GetPathSelectionElement<T1>(
    Lifetime lifetime,
    [CanBeNull] IIconHost iconHost,
    ICommonFileDialogs dialogs,
    T1 control,
    Action<FileSystemPath> processNewPath,
    [CanBeNull] string description = null,
    ValidationStyle validationStyle = ValidationStyle.Border)
    where T1 : BeControlWithEditableText
  {
    BeGrid grid = BeControls.GetGrid(GridOrientation.Horizontal);
    control.WithValidationRule<T1, string>(lifetime, (Func<string, (string, IconModel, ValidationStates)>) (v => this.DefaultValidate(v)), this.ShellLocks);
    BeControl control1 = (BeControl) control;
    if (!StringUtil.IsNullOrEmpty(description))
      control1 = control1.WithDescription(description, lifetime);
    control.ValidationStyle.Value = validationStyle;
    grid.AddElement(control1, BeSizingType.Fill);
    if (!(this is ExtendableTextBoxPathData))
    {
      grid.AddElement((BeControl) this.GetBrowseButton(lifetime, iconHost, processNewPath, dialogs));
      if (FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>.op_Inequality((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) this.DefaultValue, (FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) null) || this.ResetHandler != null)
        grid.AddElement((BeControl) this.GetResetButton(lifetime, iconHost, processNewPath));
    }
    grid.DisableDescendantsWhenDisabled(lifetime);
    return grid;
  }
}
