// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Options.OptionsTableConfiguration`3
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Application.Settings;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.Application.UI.Options;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.IDE.UI.Extensions;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.IDE.UI.Extensions.Validation;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
namespace JetBrains.IDE.UI.Options;

public class OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> : 
  IOptionsTreeGridConfiguration
{
  private TableModel<TKeyClass, TEntryClass, TEntryValue> myModel;

  private TEntryClass DefaultKey { get; }

  private TEntryValue DefaultValue { get; }

  public OptionsTableConfiguration(TEntryClass defaultKey = null, TEntryValue defaultValue = null)
  {
    this.DefaultKey = defaultKey;
    this.DefaultValue = defaultValue;
  }

  public OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> AddColumn(
    string columnName,
    BeSizingType size,
    Func<TableEntry<TEntryClass, TEntryValue>, Lifetime, BeControl> getControl)
  {
    this.Columns.Add(new OptionsTableColumn<TEntryClass, TEntryValue>(columnName, size, getControl));
    return this;
  }

  public OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> AddStringColumnFromValue(
    string columnName,
    BeSizingType size,
    Func<TEntryValue, string> convert,
    Func<string, TEntryValue> convertBack,
    OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue>.BeSimpleStringValidationRules[] rules = null)
  {
    this.Columns.Add(new OptionsTableColumn<TEntryClass, TEntryValue>(columnName, size, (Func<TableEntry<TEntryClass, TEntryValue>, Lifetime, BeControl>) ((e1, lt) =>
    {
      BeTextBox beTextBox = e1.Value.SelectTwoWay<TEntryValue, string>(lt, (Func<TEntryValue, string>) (e2 => convert(e2)), (Func<string, TEntryValue>) (s => convertBack(LocalizedStringExtensions.NON_LOCALIZABLE(s)))).GetBeTextBox(lt);
      if (rules != null)
      {
        foreach (OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue>.BeSimpleStringValidationRules rule in rules)
        {
          if (rule == OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue>.BeSimpleStringValidationRules.SHOULD_NOT_BE_EMPTY)
            beTextBox.WithValidationRule<BeTextBox, string>(lt, (Func<string, bool>) (text => !StringUtil.IsNullOrWhitespace(text)), JetBrains.IDE.Resources.Strings.ValueCannotBeEmpty_Text);
        }
      }
      return (BeControl) beTextBox;
    })));
    return this;
  }

  public OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> AddStringColumnFromKey(
    string columnName,
    BeSizingType size,
    Func<TEntryClass, string> convert,
    Func<string, TEntryClass> convertBack)
  {
    this.Columns.Add(new OptionsTableColumn<TEntryClass, TEntryValue>(columnName, size, (Func<TableEntry<TEntryClass, TEntryValue>, Lifetime, BeControl>) ((e, lt) => (BeControl) e.Key.SelectTwoWay<TEntryClass, string>(lt, (Func<TEntryClass, string>) (e => convert(e)), (Func<string, TEntryClass>) (s => convertBack(LocalizedStringExtensions.NON_LOCALIZABLE(s)))).GetBeTextBox(lt))));
    return this;
  }

  public List<OptionsTableColumn<TEntryClass, TEntryValue>> Columns { get; set; } = new List<OptionsTableColumn<TEntryClass, TEntryValue>>();

  public bool AddRemoveButtons { get; set; }

  public bool ReorderButtons { get; set; }

  public string[] GetColumnsString()
  {
    return this.Columns.Select<OptionsTableColumn<TEntryClass, TEntryValue>, string>((Func<OptionsTableColumn<TEntryClass, TEntryValue>, string>) (c => string.Join(",", c.Name, c.Size == BeSizingType.Fit ? "auto" : "*"))).ToArray<string>();
  }

  public BeControl LoadCustomization(BeControl control, Lifetime lifetime)
  {
    return control.WithMinSize(BeControlSizes.GetSize(height: BeControlSizeType.TINY), lifetime);
  }

  public BeToolbar LoadToolbar(BeToolbar toolbar)
  {
    if (this.AddRemoveButtons)
      toolbar.AddButtonWithListAction<TableEntry<TEntryClass, TEntryValue>>(BeListAddAction.ADD, (Func<int, TableEntry<TEntryClass, TEntryValue>>) (_ => this.myModel.GetNewEntry(this.DefaultKey, this.DefaultValue))).AddButtonWithListAction<TableEntry<TEntryClass, TEntryValue>>(BeListAction.REMOVE, new Action<int>(this.myModel.RemoveSelectedEntry));
    if (this.ReorderButtons)
      toolbar.AddButtonWithListAction<TableEntry<TEntryClass, TEntryValue>>(BeListAction.MOVE_UP).AddButtonWithListAction<TableEntry<TEntryClass, TEntryValue>>(BeListAction.MOVE_DOWN);
    return toolbar;
  }

  [NotNull]
  public BeToolbar LoadFilesAndDirsToolbar(
    [NotNull] BeToolbar toolbar,
    Lifetime lifetime,
    [NotNull] ISolution solution,
    [NotNull] IShellLocks locks,
    [NotNull] ICommonFileDialogs commonFileDialogs,
    [ItemNotNull] IEnumerable<string> additionalPaths = null,
    BeAbstractText addFileButtonControl = null,
    BeAbstractText addFolderButtonControl = null)
  {
    TreeGridActionData<TableEntry<TEntryClass, TEntryValue>> actionData = toolbar.GetExtended<TreeGridActionData<TableEntry<TEntryClass, TEntryValue>>>();
    Assertion.Assert(actionData != null, "actionData != null");
    VirtualFileSystemPath virtualFileSystemPath = solution.SolutionFilePath;
    if (((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).IsEmpty)
      virtualFileSystemPath = solution.SolutionDirectory;
    FileSystemPath nativeFileSystemPath = VirtualFileSystemPathExtensions.ToNativeFileSystemPath(virtualFileSystemPath);
    BeButton pathSelectionButton1 = BeControls.GetPathSelectionButton(addFileButtonControl, BrowsePathOptions.OpenFile, lifetime, commonFileDialogs, nativeFileSystemPath, onFinished: (Action<FileSystemPath>) (path => IShellLocksEx.ExecuteOrQueueReadLockEx(locks, "LoadFilesAndDirsToolbar.OnAdd", (Action) (() => OnAdd(((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path).FullPath)), "Src\\UI\\Options\\BeSimpleOptionsPage.AddTable.cs", nameof (LoadFilesAndDirsToolbar))));
    BeButton pathSelectionButton2 = BeControls.GetPathSelectionButton(addFolderButtonControl, BrowsePathOptions.OpenFolder, lifetime, commonFileDialogs, nativeFileSystemPath, onFinished: (Action<FileSystemPath>) (path => IShellLocksEx.ExecuteOrQueueReadLockEx(locks, "LoadFilesAndDirsToolbar.OnAdd", (Action) (() => OnAdd(((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) path).FullPath)), "Src\\UI\\Options\\BeSimpleOptionsPage.AddTable.cs", nameof (LoadFilesAndDirsToolbar))));
    toolbar.AddItem((BeControl) pathSelectionButton1).AddItem((BeControl) pathSelectionButton2).AddButtonWithListAction<TableEntry<TEntryClass, TEntryValue>>(BeListAction.REMOVE, new Action<int>(this.myModel.RemoveSelectedEntry));
    if (additionalPaths == null)
      return toolbar;
    IShellLocksEx.ExecuteOrQueueReadLockEx(locks, "LoadFilesAndDirsToolbar.OnAdd", (Action) (() =>
    {
      foreach (string additionalPath in additionalPaths)
        OnAdd(additionalPath);
    }), "Src\\UI\\Options\\BeSimpleOptionsPage.AddTable.cs", nameof (LoadFilesAndDirsToolbar));
    return toolbar;

    void OnAdd([NotNull] string path)
    {
      VirtualFileSystemPath virtualPathSafe = VirtualFileSystemPathExtensions.ParseVirtualPathSafe(path, InteractionContext.SolutionContext, (FileSystemPathInternStrategy) 0);
      if (((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualPathSafe).IsEmpty)
        return;
      IProjectItem projectItem = solution.FindProjectItemsByLocation(virtualPathSafe).FirstOrDefault<IProjectItem>();
      string str = projectItem == null || projectItem.GetProject().IsMiscFilesProject() ? FileSystemPathEx.NormalizeSeparators(virtualPathSafe, (FileSystemPathEx.SeparatorStyle) 1) : projectItem.GetPersistentID();
      if (!(str is TEntryClass))
        return;
      TEntryClass addedKey = str as TEntryClass;
      TableEntry<TEntryClass, TEntryValue> tableEntry1 = ((IEnumerable<TableEntry<TEntryClass, TEntryValue>>) actionData.Collection).FirstOrDefault<TableEntry<TEntryClass, TEntryValue>>((Func<TableEntry<TEntryClass, TEntryValue>, bool>) (entry => object.Equals((object) entry.Key.Value, (object) addedKey)));
      if (tableEntry1 != null)
      {
        actionData.SelectedElement.Value = tableEntry1;
      }
      else
      {
        TableEntry<TEntryClass, TEntryValue> tableEntry2 = actionData.SelectedElement.Value;
        actionData.SelectedElement.Value = (TableEntry<TEntryClass, TEntryValue>) null;
        int num = ((IList<TableEntry<TEntryClass, TEntryValue>>) actionData.Collection).IndexOf(tableEntry2);
        TableEntry<TEntryClass, TEntryValue> withAcknowledgement = this.myModel.GetNewEntryWithAcknowledgement(addedKey, this.DefaultValue);
        if (withAcknowledgement == null)
          return;
        if (num < 0)
          ((ICollection<TableEntry<TEntryClass, TEntryValue>>) actionData.Collection).Add(withAcknowledgement);
        else
          ((IList<TableEntry<TEntryClass, TEntryValue>>) actionData.Collection).Insert(num + 1, withAcknowledgement);
        actionData.SelectedElement.Value = withAcknowledgement;
      }
    }
  }

  public OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> AddAddRemoveButtons()
  {
    this.AddRemoveButtons = true;
    return this;
  }

  public OptionsTableConfiguration<TKeyClass, TEntryClass, TEntryValue> AddReorderButtons()
  {
    this.ReorderButtons = true;
    return this;
  }

  public IProperty<TableEntry<TEntryClass, TEntryValue>> SelectedEntry
  {
    get => this.myModel?.SelectedEntry;
  }

  public BeToolbar GetTable(
    Lifetime lifetime,
    [NotNull] Expression<Func<TKeyClass, IIndexedEntry<TEntryClass, TEntryValue>>> lambdaExpression,
    [NotNull] OptionsSettingsSmartContext smartContext,
    [NotNull] IIconHost iconHost,
    BeBackendContextMenu contextMenu = null,
    Predicate<TableEntry<TEntryClass, TEntryValue>> showTableEntryFilter = null)
  {
    return (this.myModel ?? (this.myModel = new TableModel<TKeyClass, TEntryClass, TEntryValue>(lifetime, smartContext, lambdaExpression, filter: showTableEntryFilter))).SelectedEntry.GetBeSingleSelectionListWithToolbar<TableEntry<TEntryClass, TEntryValue>>((IListEvents<TableEntry<TEntryClass, TEntryValue>>) this.myModel.Entries, lifetime, (PresentListLine<TableEntry<TEntryClass, TEntryValue>>) ((entryLt, line, properties) => this.Columns.Select<OptionsTableColumn<TEntryClass, TEntryValue>, BeControl>((Func<OptionsTableColumn<TEntryClass, TEntryValue>, BeControl>) (c => c.GetPresentation(line, entryLt))).ToList<BeControl>()), iconHost, this.GetColumnsString(), contextMenu: contextMenu);
  }

  public enum BeSimpleStringValidationRules
  {
    SHOULD_NOT_BE_EMPTY,
  }
}
