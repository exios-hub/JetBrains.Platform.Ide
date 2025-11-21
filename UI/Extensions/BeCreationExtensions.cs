// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeCreationExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.DataFlow;
using JetBrains.IDE.Resources;
using JetBrains.IDE.UI.Extensions.Validation;
using JetBrains.Lifetimes;
using JetBrains.Platform.RdFramework.Util;
using JetBrains.Rd.Base;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.HighlighterRegistration;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.UI.RichText;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeCreationExtensions
{
  public static BeButton AddAction([NotNull] this BeButton button, Lifetime lifetime, Action onClick)
  {
    if (button.Action is BeUserAction action)
      ((ISource<Unit>) action.Click).Advise(lifetime, (Action<Unit>) (v => onClick()));
    return button;
  }

  [Obsolete]
  public static BeControl GetPathSelector(
    this IProperty<string> property,
    Lifetime lifetime,
    ICommonFileDialogs dialogs,
    [CanBeNull] IList<string> initialValues = null,
    string buttonText = null,
    IconModel icon = null,
    BrowsePathOptions type = BrowsePathOptions.OpenFile,
    ChooseFileType[] fileTypes = null)
  {
    if (buttonText == null)
      buttonText = Strings.Browse_FilePath_Button_Text;
    return (BeControl) BeCreationExtensions.GetPathSelector(initialValues == null ? (BeControl) property.GetBeTextBox(lifetime) : (BeControl) property.GetEditableBeComboBox<string>(lifetime, initialValues), property, lifetime, buttonText, dialogs, icon, type, fileTypes);
  }

  [Obsolete]
  private static BeGrid GetPathSelector(
    BeControl inputBox,
    IProperty<string> text,
    Lifetime lifetime,
    string buttonText,
    ICommonFileDialogs dialogs,
    IconModel icon,
    BrowsePathOptions options,
    ChooseFileType[] fileTypes)
  {
    BeButtonStyle style = icon == null ? BeButtonStyle.DEFAULT : BeButtonStyle.ICON;
    BeButton pathSelectionButton = BeControls.GetPathSelectionButton(style == BeButtonStyle.ICON ? (BeAbstractText) string.Empty.GetBeLabel(icon) : (BeAbstractText) buttonText.GetBeLabel(), text, options, lifetime, dialogs, fileTypes, style);
    return BeCreationExtensions.GetPathSelector(inputBox, lifetime, buttonText, icon, pathSelectionButton);
  }

  private static BeGrid GetPathSelector(
    BeControl inputBox,
    Lifetime lifetime,
    string buttonText,
    IconModel icon,
    BeButton button)
  {
    if (icon != null)
      RdReactiveEx.SetValue<string>(button.Tooltip, buttonText);
    return BeControls.GetGrid(GridOrientation.Horizontal, (inputBox, BeSizingType.Fill), ((BeControl) button, BeSizingType.Fit));
  }

  [CoveredInTest]
  public static BeTextBox GetBeTextBox(
    this IProperty<string> property,
    Lifetime lifetime,
    bool isReadOnly = false,
    ValidationStyle style = ValidationStyle.Border,
    BeInvalidValuePropagation propagateValueWhenInvalid = BeInvalidValuePropagation.SAVE_ANY,
    UpdateSourceTrigger updateSourceTrigger = UpdateSourceTrigger.TextChanged)
  {
    BeTextBox textBox = BeControls.GetTextBox(lifetime, isReadOnly, PropertyId<string>.op_Implicit(property.Id), style, updateSourceTrigger: updateSourceTrigger);
    IProperty<string> point1 = property;
    if (propagateValueWhenInvalid != BeInvalidValuePropagation.SAVE_ANY)
      point1 = BeUtil.GetValidatedProperty<string>(property, lifetime, (BeControlWithValidation) textBox, propagateValueWhenInvalid);
    point1.Bind<string>(lifetime, textBox.Text);
    textBox.Settings.SelectionLength.Value = textBox.Text.Value.Length;
    return textBox;
  }

  /// <summary>be
  /// Makes textbox readonly.
  /// </summary>
  /// <param name="textBox" />
  /// <returns> text box control</returns>
  [ReadyForTest]
  public static BeTextBox WithReadOnly(this BeTextBox textBox, bool readonlyValue = true)
  {
    textBox.Settings.Readonly.Value = readonlyValue;
    return textBox;
  }

  /// <summary>Sets monospace font for text box control font.</summary>
  /// <returns>text box control</returns>
  [CoveredInTest]
  public static BeTextBox WithMonospaceFont(this BeTextBox textBox)
  {
    textBox.Settings.TextSettings.FontStyle.Value = BeFontStyle.MONOSPACE;
    return textBox;
  }

  public static BeTextBox WithPlaceholder(this BeTextBox textBox, string placeholder)
  {
    textBox.Placeholder.Value = placeholder;
    return textBox;
  }

  /// <summary>
  /// Allows to set selection for not rendered BeTextBox.
  /// If you want to change selection after rendering - see SetSelection
  /// </summary>
  /// <param name="textBox"></param>
  /// <param name="selectionLength"></param>
  /// <returns></returns>
  public static BeTextBox WithSelection(this BeTextBox textBox, int selectionLength)
  {
    if (textBox.Settings.Caret.Value + selectionLength > textBox.Text.Value.Length)
      selectionLength = textBox.Text.Value.Length - textBox.Settings.Caret.Value;
    textBox.Settings.SelectionLength.Value = selectionLength;
    return textBox;
  }

  /// <summary>
  /// Allows to set selection and focus from code behind for rendered TextBox.
  /// If you want just set initial selection length - use WithSelection
  /// </summary>
  /// <param name="textBox"></param>
  /// <param name="selectionLength"></param>
  /// <param name="focus"></param>
  /// <returns></returns>
  public static BeTextBox SetSelection(this BeTextBox textBox, int selectionLength, bool focus)
  {
    if (textBox.Settings.Caret.Value + selectionLength > textBox.Text.Value.Length)
      selectionLength = textBox.Text.Value.Length - textBox.Settings.Caret.Value;
    textBox.Settings.SelectionLength.Value = selectionLength;
    if (focus)
      ReactiveEx.Fire(textBox.Focus);
    return textBox;
  }

  [Obsolete("Please use the other overload")]
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static BeSpinner GetBeSpinner(
    IProperty<int> property,
    Lifetime lifetime,
    int min = -2147483648 /*0x80000000*/,
    int max = 2147483647 /*0x7FFFFFFF*/)
  {
    return property.GetBeSpinner(lifetime, min, max, 1);
  }

  [CoveredInTest]
  public static BeSpinner GetBeSpinner(
    this IProperty<int> property,
    Lifetime lifetime,
    int min = -2147483648 /*0x80000000*/,
    int max = 2147483647 /*0x7FFFFFFF*/,
    int step = 1)
  {
    BeSpinner beSpinner = BeCreationExtensions.GetBeSpinner(lifetime, min, max, step, PropertyId<int>.op_Implicit(property.Id));
    property.Bind<int>(lifetime, beSpinner.Value);
    return beSpinner;
  }

  public static BeSpinner GetBeSpinner(
    Lifetime lifetime,
    int min = -2147483648 /*0x80000000*/,
    int max = 2147483647 /*0x7FFFFFFF*/,
    int step = 1,
    string controlId = "")
  {
    BeSpinner control = new BeSpinner(min, max, step);
    control.ControlId.Value = controlId;
    if (!min.Equals(int.MinValue))
      control.WithValidationRule<BeSpinner, int>(lifetime, (Func<int, string>) (i =>
      {
        if (i >= min)
          return string.Empty;
        return LocalizedStringExtensions.Format(Strings.ValueShouldBeAtLeast__Text, new object[1]
        {
          (object) min
        });
      }), getPropertyForRule: (Func<BeSpinner, IViewableProperty<int>>) (s => s.Value));
    if (!max.Equals(int.MaxValue))
      control.WithValidationRule<BeSpinner, int>(lifetime, (Func<int, string>) (i =>
      {
        if (i <= max)
          return string.Empty;
        return LocalizedStringExtensions.Format(Strings.ValueShouldNotBeMoreThan__Text, new object[1]
        {
          (object) max
        });
      }), getPropertyForRule: (Func<BeSpinner, IViewableProperty<int>>) (s => s.Value));
    return control;
  }

  /// <summary>
  /// Get label control model with shortcut added from symbol after '_' inside description.
  /// </summary>
  /// <param name="description">Text in label.Can have '_' for accelerator</param>
  /// <param name="iconId">If not null - given icon will be displayed before the label</param>
  /// <param name="lifetime">Can be null if text in label never be changed</param>
  /// <param name="capitalize">Should text in label be capitalised</param>
  /// <param name="wrapText">Allow label to occupy multiple lines if necessary</param>
  /// <param name="boldText">Should text in label be presented in bold</param>
  /// <returns>New label control</returns>
  [CoveredInTest]
  public static BeLabel GetBeLabelWithShortCut(
    this string title,
    [CanBeNull] IconModel iconId = null,
    Lifetime lifetime = default (Lifetime),
    bool capitalize = true,
    bool wrapText = false,
    bool boldText = false)
  {
    string str = title;
    if (capitalize)
    {
      int num = 0;
      for (int index = 0; index < str.Length; ++index)
      {
        if (CharEx.IsLetterFast(str[index]))
        {
          num = index;
          break;
        }
      }
      str = (num > 0 ? str.Substring(0, num) : "") + StringUtil.Capitalize(str.Substring(num));
    }
    BeLabel beLabel = str.GetBeLabel(iconId, wrapText);
    if (boldText)
      beLabel.SetText(new JetBrains.UI.RichText.RichText(str, new TextStyle((JetFontStyles) 1)));
    else
      beLabel.SetText(str, true);
    return beLabel;
  }

  /// <summary>Get label control model</summary>
  /// <param name="description">Text in label</param>
  /// <param name="iconId">If not null - given icon will be displayed before the label</param>
  /// <param name="wrapText"></param>
  /// <returns>New label control</returns>
  [NotNull]
  public static BeLabel GetBeLabel(this string description, [CanBeNull] IconModel iconId = null, bool wrapText = false)
  {
    BeLabel label = BeControls.GetLabel(wrapText);
    label.SetText(description);
    if (iconId != null)
      label.Icon.Value = iconId;
    return label;
  }

  public static BeLabel GetBeLabelWithShortcut(
    this IProperty<string> description,
    Lifetime lifetime,
    IconModel icon = null,
    bool wrapText = false)
  {
    BeLabel beLabelWithShortCut = description.Value.GetBeLabelWithShortCut(icon, lifetime, false, wrapText);
    description.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<string>>) (v =>
    {
      if (!v.HasNew)
        return;
      beLabelWithShortCut.SetText(v.New, true);
    }));
    return beLabelWithShortCut;
  }

  public static BeRichText GetBeRichText(
    this IProperty<RichTextModel> modelRichText,
    Lifetime lifetime,
    bool wrap = false)
  {
    BeRichText richText = BeControls.GetRichText(wrap);
    modelRichText.FlowIntoRd<RichTextModel>(lifetime, richText.Text);
    return richText;
  }

  public static BeLabel GetBeLabel(
    this IProperty<string> description,
    Lifetime lifetime,
    IconModel icon = null,
    bool wrapText = false)
  {
    BeLabel label = BeControls.GetLabel(wrapText);
    description.FlowIntoRd<string, string>(lifetime, label.Text, (Func<string, string>) (s => s));
    if (icon != null)
      label.Icon.Value = icon;
    return label;
  }

  public static BeControl GetBeMultilineLabel(
    this IProperty<string> description,
    Lifetime lifetime,
    string delimiter,
    IconModel icon = null)
  {
    BeRichText beRichText = IPropertyEx.Select<string, RichTextModel>(description, lifetime, "BeRichText.Convert", (Func<Lifetime, string, RichTextModel>) ((lt, s) => new JetBrains.UI.RichText.RichText(LocalizedStringExtensions.NON_LOCALIZABLE(s.Replace(delimiter, "\n"))).ToModelRichText())).GetBeRichText(lifetime, true);
    if (icon != null)
      beRichText.Icon.Value = icon;
    return (BeControl) beRichText;
  }

  public static BeRichText GetBeRichText(
    this IProperty<JetBrains.UI.RichText.RichText> description,
    Lifetime lifetime,
    bool wrap = false)
  {
    return IPropertyEx.Select<JetBrains.UI.RichText.RichText, RichTextModel>(description, lifetime, "BeRichText.Convert", (Func<Lifetime, JetBrains.UI.RichText.RichText, RichTextModel>) ((lt, s) => s.ToModelRichText())).GetBeRichText(lifetime);
  }

  public static void SetText(this BeAbstractText textControl, JetBrains.UI.RichText.RichText text)
  {
    switch (textControl)
    {
      case BeLabel beLabel:
        beLabel.Text.Value = text.Text;
        break;
      case BeRichText beRichText:
        beRichText.Text.Value = text.ToModelRichText();
        break;
    }
  }

  public static void SetText(this BeAbstractText textControl, string text)
  {
    switch (textControl)
    {
      case BeLabel beLabel:
        beLabel.Text.Value = text;
        break;
      case BeRichText beRichText:
        beRichText.Text.Value = new JetBrains.UI.RichText.RichText(text).ToModelRichText();
        break;
      case BeRichAttributedText richAttributedText:
        richAttributedText.Text.Value = RichAttributedTextExtensions.ToAttributedRichText(text);
        break;
    }
  }

  [NotNull]
  public static string GetText([NotNull] this BeControl model)
  {
    return (model != null ? model.TryGetText() : throw new ArgumentNullException(nameof (model))) ?? throw new ArgumentException($"Unexpected type of model: {((object) model).GetType()}", nameof (model));
  }

  [NotNull]
  public static Property<string> GetTextLive([NotNull] this BeControl model, Lifetime lifetime)
  {
    Property<string> textLive = new Property<string>(lifetime, "BeControl::GetTextLive", (string) null);
    switch (model)
    {
      case null:
        return textLive;
      case BeTextBox beTextBox:
        ((IReadonlyProperty<string>) beTextBox.Text).FlowInto<string>(lifetime, LocalizedStringExtensions.NON_LOCALIZABLE((IProperty<string>) textLive));
        break;
      case BeRichText beRichText:
        ((IReadonlyProperty<RichTextModel>) beRichText.Text).FlowInto<RichTextModel, string>(lifetime, LocalizedStringExtensions.NON_LOCALIZABLE((IProperty<string>) textLive), (Func<RichTextModel, string>) (textModel => textModel.ToRichText().Text));
        break;
      case BeRichAttributedText richAttributedText:
        ((IReadonlyProperty<RichAttributedTextModel>) richAttributedText.Text).FlowInto<RichAttributedTextModel, string>(lifetime, LocalizedStringExtensions.NON_LOCALIZABLE((IProperty<string>) textLive), (Func<RichAttributedTextModel, string>) (textModel => textModel.ToText()));
        break;
      case BeLabel beLabel:
        ((IReadonlyProperty<string>) beLabel.Text).FlowInto<string>(lifetime, LocalizedStringExtensions.NON_LOCALIZABLE((IProperty<string>) textLive));
        break;
      case BePasswordTextBox bePasswordTextBox:
        ((IReadonlyProperty<string>) bePasswordTextBox.Text).FlowInto<string>(lifetime, LocalizedStringExtensions.NON_LOCALIZABLE((IProperty<string>) textLive));
        break;
    }
    return textLive;
  }

  [CanBeNull]
  public static string TryGetText([CanBeNull] this BeControl model)
  {
    string text;
    switch (model)
    {
      case null:
        return (string) null;
      case BeTextBox beTextBox:
        text = LocalizedStringExtensions.NON_LOCALIZABLE(beTextBox.Text.Value);
        break;
      case BeRichText beRichText:
        text = LocalizedStringExtensions.NON_LOCALIZABLE(beRichText.Text.Value.ToRichText().Text);
        break;
      case BeRichAttributedText richAttributedText:
        text = LocalizedStringExtensions.NON_LOCALIZABLE(richAttributedText.Text.Value.ToText());
        break;
      case BeLabel beLabel:
        text = LocalizedStringExtensions.NON_LOCALIZABLE(beLabel.Text.Value);
        break;
      case BePasswordTextBox bePasswordTextBox:
        text = LocalizedStringExtensions.NON_LOCALIZABLE(bePasswordTextBox.Text.Value);
        break;
      default:
        text = (string) null;
        break;
    }
    return text;
  }

  public static void SetText(this BeAbstractText textControl, string text, bool withShortcut)
  {
    if (withShortcut && !StringUtil.IsNullOrWhitespace(text))
    {
      int shortcut = BeCreationExtensions.GetShortcut(ref text);
      textControl.ShortcutIndex.Value = shortcut;
    }
    textControl.SetText(text);
  }

  /// <summary>
  /// Rich text that can be rendered inside BeControls, including BeTreeList/Grid
  /// </summary>
  /// <param name="modelRichText"></param>
  /// <param name="iconId"></param>
  /// <param name="wrap"></param>
  /// <param name="tooltip"></param>
  /// <returns></returns>
  [NotNull]
  public static BeRichText GetBeRichText(
    this RichTextModel modelRichText,
    [CanBeNull] IconModel iconId = null,
    bool wrap = false,
    [CanBeNull] string tooltip = null)
  {
    BeRichText richText = BeControls.GetRichText(wrap);
    richText.Text.Value = modelRichText;
    if (iconId != null)
      richText.Icon.Value = iconId;
    richText.Visible.Value = ControlVisibility.Visible;
    richText.Tooltip.Value = tooltip;
    return richText;
  }

  public static BeRichText GetBeRichText(this JetBrains.UI.RichText.RichText modelRichText, [CanBeNull] IconModel iconId = null, bool wrap = false)
  {
    return modelRichText.ToModelRichText().GetBeRichText(iconId, wrap);
  }

  [NotNull]
  public static BeRichText GetBeRichText(
    this RichStringModel modelRichString,
    [CanBeNull] IconModel iconId = null,
    bool wrap = false)
  {
    return modelRichString.ToModelRichText().GetBeRichText(iconId, wrap);
  }

  public static BeRichText GetBeRichTextWithShortCut(
    this JetBrains.UI.RichText.RichText modelRichText,
    [CanBeNull] IconModel iconId = null,
    bool wrap = false)
  {
    int num = modelRichText.Text.IndexOf("_");
    if (num >= 0)
      modelRichText = modelRichText.Remove(num, 1);
    BeRichText beRichText = modelRichText.ToModelRichText().GetBeRichText(iconId, wrap);
    beRichText.ShortcutIndex.Value = num;
    return beRichText;
  }

  public static RichTextModel ToModelRichText(this RichStringModel modelRichString)
  {
    return new RichTextModel(new List<RichStringModel>()
    {
      modelRichString
    });
  }

  [NotNull]
  public static RichTextModel ToModelRichText([NotNull] this string text)
  {
    return new RichStringModel(text).ToModelRichText();
  }

  public static BeRichAttributedText Append(
    this BeRichAttributedText richText,
    ITextAttributesKeyProvider keyProvider,
    string text,
    AttributeId id = null)
  {
    richText.Text.Value.Parts.Add(new RichAttributedStringModel(keyProvider.TryGetKeyModel(id?.ID), text));
    return richText;
  }

  public static BeRichAttributedText AddLine(
    this BeRichAttributedText richText,
    ITextAttributesKeyProvider keyProvider,
    string text,
    AttributeId id = null)
  {
    richText.Add(keyProvider, LocalizedStringExtensions.NON_LOCALIZABLE(text + "\n"), id);
    return richText;
  }

  public static BeRichAttributedText AddLine(
    this BeRichAttributedText richText,
    string text,
    TextAttributesKeyModel keyModel)
  {
    richText.Add(text + "\n", keyModel);
    return richText;
  }

  public static BeRichAttributedText Add(
    this BeRichAttributedText richText,
    ITextAttributesKeyProvider keyProvider,
    string text,
    AttributeId id = null)
  {
    return richText.Add(text, keyProvider.TryGetKeyModel(id?.ID));
  }

  public static BeRichAttributedText Add(
    this BeRichAttributedText richText,
    string text,
    TextAttributesKeyModel keyModel)
  {
    richText.Text.Value.Parts.Add(new RichAttributedStringModel(keyModel, text));
    return richText;
  }

  public static BeRichAttributedText Add(
    this BeRichAttributedText richText,
    RichAttributedTextModel source)
  {
    richText.Text.Value.Parts.AddRange((IEnumerable<RichAttributedStringModel>) source.Parts);
    return richText;
  }

  public static BeRichAttributedText AddLine(
    this BeRichAttributedText richText,
    [NotNull] RichAttributedTextModel source)
  {
    int count = source.Parts.Count;
    for (int index = 0; index < count; ++index)
    {
      RichAttributedStringModel part = source.Parts[index];
      richText.Add(part.Text + (index == count - 1 ? "\n" : ""), part.TextAttributesKey);
    }
    return richText;
  }

  public static BeRichAttributedText AddLines(
    this BeRichAttributedText richText,
    ITextAttributesKeyProvider keyProvider,
    RichAttributedTextModel source)
  {
    foreach (RichAttributedStringModel part in source.Parts)
      richText.AddLine(LocalizedStringExtensions.TODO(part.Text), part.TextAttributesKey);
    return richText;
  }

  private static int GetShortcut(ref string localizedText)
  {
    string str1 = localizedText;
    int startIndex = -1;
    bool flag1 = false;
    for (int index = 0; index < str1.Length; ++index)
    {
      bool flag2 = str1[index] == '_';
      if (!(flag1 & flag2))
      {
        if (flag1)
        {
          startIndex = index - 1;
          break;
        }
        flag1 = flag2;
      }
    }
    if (startIndex >= 0)
    {
      string str2 = str1.Remove(startIndex, 1);
      localizedText = LocalizedStringExtensions.NON_LOCALIZABLE(str2);
    }
    return startIndex;
  }

  public static BeLabel WithCustomTextSize(this BeLabel text, BeFontSize size)
  {
    text.Settings.FontSize.Value = size;
    return text;
  }

  public static BeRichText WithCustomTextSize(this BeRichText text, BeFontSize size)
  {
    text.Settings.FontSize.Value = size;
    return text;
  }

  public static BeLabel WithCustomTextStyle(this BeLabel text, BeFontStyle style)
  {
    text.Settings.FontStyle.Value = style;
    return text;
  }

  public static BeRichText WithCustomTextStyle(this BeRichText text, BeFontStyle style)
  {
    text.Settings.FontStyle.Value = style;
    return text;
  }

  public static BeHeader WithCustomHeaderSize(this BeHeader text, BeFontSize size)
  {
    text.FontSize.Value = size;
    return text;
  }
}
