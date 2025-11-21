// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.ValueEditorWithCustomBeControlPopupExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rd.Base;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class ValueEditorWithCustomBeControlPopupExtensions
{
  public static BeValueEditorWithCustomBeControlPopup GetBeChangeOrderBox(
    this IListEvents<string> orderedValues,
    Lifetime lifetime,
    [CanBeNull] Action<IEnumerable<string>> handleSelected = null)
  {
    Action<int> upInPosition = (Action<int>) (i =>
    {
      if (i == 0 || i == ((ICollectionEvents<string>) orderedValues).Count)
        return;
      string orderedValue = orderedValues[i - 1];
      ((IList<string>) orderedValues).RemoveAt(i - 1);
      ((IList<string>) orderedValues).Insert(i, orderedValue);
    });
    BeGrid grid1 = BeControls.GetGrid(GridOrientation.Horizontal);
    BeGrid grid2 = BeControls.GetGrid();
    Property<int> selectedIndex = new Property<int>("ChangeOrderBox.SelectedIndex.Id", 0);
    BeTreeGrid beTree = orderedValues.GetBeTree<string>(lifetime, (PresentTreeLine<string>) ((_1, element, properties, _2) =>
    {
      properties.Selected.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<bool>>) (args =>
      {
        if (args.IsAcknowledging || !args.HasNew || !args.New)
          return;
        selectedIndex.SetValue(((IList<string>) orderedValues).IndexOf(element));
      }));
      return new List<BeControl>(1)
      {
        (BeControl) element.GetBeLabel()
      };
    }), (Func<string, IListEvents<string>>) (_ => (IListEvents<string>) new ListEvents<string>("ChangeOrderBox.Children")), new BeTreeConfiguration(new List<BeColumnDefinition>(1)
    {
      new BeColumnDefinition("Item", new BeUnitSize(BeSizingType.Fill), BeAlignment.Left)
    }, BeTreeSelection.Single, false, ChildOffsetSize.NONE, false, false), "ChangeOrderBox.Table.Id");
    RdReactiveEx.SetValue<BeScrollSettings>(beTree.Configuration.AutoScroll, BeScrollSettings.AUTOSCROLL_TO_SELECTION);
    BeButton button1 = BeControls.GetButton("Up", lifetime, (Action) (() => upInPosition(selectedIndex.Value)));
    BeButton button2 = BeControls.GetButton("Down", lifetime, (Action) (() => upInPosition(selectedIndex.Value + 1)));
    grid2.AddElement((BeControl) button1).AddElement((BeControl) button2);
    grid1.AddElement((BeControl) beTree, BeSizingType.Fill).AddElement((BeControl) grid2);
    BeValueEditorWithCustomBeControlPopup changeOrderBox = ValueEditorWithCustomBeControlPopupExtensions.CreateControlWithCustomPopup("ChangeOrderBox.Id", StringUtil.Join((IEnumerable<string>) orderedValues, ","), (BeControl) grid1);
    ((IReadonlyListEvents<string>) orderedValues).AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<string>>) (args =>
    {
      if (((AddRemoveEventArgs<string>) args).IsAcknowledging)
        return;
      RdReactiveEx.SetValue<string>(((BeControlWithEditableText) changeOrderBox).Text, StringUtil.Join((IEnumerable<string>) orderedValues, ","));
    }));
    return changeOrderBox;
  }

  public static BeValueEditorWithCustomBeControlPopup GetBeMultiselectBox<T>(
    this IListEvents<T> selectedValues,
    Lifetime lifetime,
    IList<T> values,
    [CanBeNull] Func<T, string> getString,
    [CanBeNull] Action<IEnumerable<T>> handleSelected = null)
  {
    BeGrid grid = BeControls.GetGrid();
    foreach (BeCheckbox control in values.Select<T, BeCheckbox>((Func<T, BeCheckbox>) (it =>
    {
      Func<T, string> func = getString;
      BeCheckbox checkbox = BeControls.GetCheckBox((func != null ? func(it) : (string) null) ?? it.ToString(), "MultiselectBox.Checkbox.Id", lifetime, initialValue: ((ICollection<T>) selectedValues).Contains(it));
      ((IReadonlyListEvents<T>) selectedValues).AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (args =>
      {
        bool flag3 = ((ICollection<T>) selectedValues).Contains(it);
        if (((AddRemoveEventArgs<T>) args).IsAcknowledging)
          return;
        bool? nullable = checkbox.Property.Value;
        bool flag4 = flag3;
        if (nullable.GetValueOrDefault() == flag4 & nullable.HasValue)
          return;
        RdReactiveEx.SetValue<bool?>(checkbox.Property, new bool?(flag3));
      }));
      ((ISource<bool?>) checkbox.Property).Advise(lifetime, (Action<bool?>) (b =>
      {
        if (!b.HasValue)
          return;
        if (b.Value && !((ICollection<T>) selectedValues).Contains(it))
          ((ICollection<T>) selectedValues).Add(it);
        if (b.Value || !((ICollection<T>) selectedValues).Contains(it))
          return;
        ((ICollection<T>) selectedValues).Remove(it);
      }));
      return checkbox;
    })))
      grid.AddElement((BeControl) control);
    BeValueEditorWithCustomBeControlPopup multiselectBox = ValueEditorWithCustomBeControlPopupExtensions.CreateControlWithCustomPopup(PropertyId<T>.op_Implicit(((IReadonlyCollectionEvents<T>) selectedValues).Id), ValueEditorWithCustomBeControlPopupExtensions.CalculateMultiselectBoxResult<T>(values, (IList<T>) selectedValues, getString), (BeControl) grid);
    ((IReadonlyListEvents<T>) selectedValues).AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (args =>
    {
      if (((AddRemoveEventArgs<T>) args).IsAcknowledging)
        return;
      RdReactiveEx.SetValue<string>(((BeControlWithEditableText) multiselectBox).Text, ValueEditorWithCustomBeControlPopupExtensions.CalculateMultiselectBoxResult<T>(values, (IList<T>) selectedValues, getString));
    }));
    return multiselectBox;
  }

  private static string CalculateMultiselectBoxResult<T>(
    [NotNull] IList<T> values,
    [NotNull] IList<T> selectedValues,
    [CanBeNull] Func<T, string> getString)
  {
    if (CollectionUtil.IsEmpty<T>((ICollection<T>) selectedValues))
      return "None";
    StringBuilder stringBuilder = new StringBuilder();
    int num = 0;
    foreach ((T obj, int _) in CollectionUtil.WithIndexes<T>((IEnumerable<T>) values))
    {
      if (selectedValues.Contains(obj))
      {
        ++num;
        stringBuilder.Append((getString != null ? getString(obj) : (string) null) ?? obj.ToString());
        if (num != selectedValues.Count)
          stringBuilder.Append(",");
      }
    }
    return stringBuilder.ToString();
  }

  private static BeValueEditorWithCustomBeControlPopup CreateControlWithCustomPopup(
    string id = "",
    string initialValue = "",
    BeControl initialControl = null)
  {
    BeControl beControl = initialControl ?? (BeControl) BeControls.GetGrid().AddElement((BeControl) "Empty".GetBeLabel());
    BeValueEditorWithCustomBeControlPopup control = new BeValueEditorWithCustomBeControlPopup();
    ((BeControl) control).Init(id);
    RdReactiveEx.SetValue<bool>(control.IsExpanded, false);
    ((BeControlWithEditableText) control).Text.Value = initialValue;
    control.PopupContent.Value = beControl;
    ((BeControlWithValidation) control).ValidationResult.Value = new ValidationResult()
    {
      Icon = {
        Value = (IconModel) null
      }
    };
    ((BeControlWithValidation) control).ValidationStyle.Value = ValidationStyle.Border;
    return control;
  }
}
