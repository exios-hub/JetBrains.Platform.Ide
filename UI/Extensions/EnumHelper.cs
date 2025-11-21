// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.EnumHelper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Rider.Model;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

#nullable enable
namespace JetBrains.IDE.UI.Extensions;

public static class EnumHelper
{
  /// <summary>Gets the description of a specific enum value.</summary>
  [CanBeNull]
  public static 
  #nullable disable
  string Description(this Enum eValue)
  {
    if (eValue == null)
      return (string) null;
    string descriptionViaAttribute = JetResourceManager.GetDescriptionViaAttribute((ICustomAttributeProvider) eValue.GetType().GetField(eValue.ToString()));
    if (descriptionViaAttribute != null)
      return descriptionViaAttribute;
    TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
    return LocalizedStringExtensions.TODO(textInfo.ToTitleCase(textInfo.ToLower(eValue.ToString().Replace("_", " "))));
  }

  [CanBeNull]
  public static IconModel IconId(this Enum eValue, IIconHost iconHostBase)
  {
    return iconHostBase.Transform(eValue.IconId());
  }

  [CanBeNull]
  public static JetBrains.UI.Icons.IconId IconId(this Enum eValue)
  {
    if (eValue == null)
      return (JetBrains.UI.Icons.IconId) null;
    object[] customAttributes = eValue.GetType().GetField(eValue.ToString()).GetCustomAttributes(typeof (IconAttribute), false);
    if (!((IEnumerable<object>) customAttributes).Any<object>())
      return (JetBrains.UI.Icons.IconId) null;
    return customAttributes.OfType<IconAttribute>().FirstOrDefault<IconAttribute>()?.Icon;
  }

  /// <summary>
  ///   Returns an enumerable collection of all values and descriptions for an enum type.
  /// </summary>
  public static IEnumerable<ValueDescription> GetAllValuesAndDescriptions<TEnum>() where TEnum : struct, IConvertible, IComparable, IFormattable
  {
    if (!typeof (TEnum).IsEnum)
      throw new ArgumentException("TEnum must be an Enumeration type");
    return (IEnumerable<ValueDescription>) Enum.GetValues(typeof (TEnum)).Cast<Enum>().Select<Enum, ValueDescription>((Func<Enum, ValueDescription>) (e => new ValueDescription()
    {
      Value = e,
      Description = e.Description()
    })).ToList<ValueDescription>();
  }

  /// <summary>Returns enum value with given description</summary>
  public static TEnum EnumValue<TEnum>(this string description) where TEnum : struct, IConvertible, IComparable, IFormattable
  {
    return CollectionUtil.SelectNotNull<ValueDescription, Enum>(EnumHelper.GetAllValuesAndDescriptions<TEnum>().Where<ValueDescription>((Func<ValueDescription, bool>) (p => p.Description.Equals(description))), (Func<ValueDescription, Enum>) (v => v.Value)).OfType<TEnum>().FirstOrDefault<TEnum>();
  }
}
