// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.AttributeBasedValidator
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Diagnostics;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation;

public static class AttributeBasedValidator
{
  [NotNull]
  private static readonly AttributeBasedValidator.ValidationAttributeStore ourStore = new AttributeBasedValidator.ValidationAttributeStore();

  [ContractAnnotation("=> true, results: null; => false, results: notnull")]
  public static bool ValidateProperty(
    [NotNull] Lazy<object> value,
    [NotNull] ValidationContext validationCtx,
    [CanBeNull] out IReadOnlyCollection<ValidationResult> results)
  {
    IEnumerable<ValidationAttribute> attributes = validationCtx != null ? AttributeBasedValidator.ourStore.GetValidationAttributes(validationCtx) : throw new ArgumentNullException(nameof (validationCtx));
    results = (IReadOnlyCollection<ValidationResult>) AttributeBasedValidator.GetValidationErrors(value, validationCtx, attributes);
    return results == null || results.Count == 0;
  }

  [CanBeNull]
  private static List<ValidationResult> GetValidationErrors(
    [NotNull] Lazy<object> value,
    [NotNull] ValidationContext validationContext,
    [NotNull] IEnumerable<ValidationAttribute> attributes)
  {
    List<ValidationResult> validationErrors = (List<ValidationResult>) null;
    foreach (ValidationAttribute attribute in attributes)
    {
      if (attribute is RequiredAttribute && attribute.ErrorMessageResourceType == (Type) null)
      {
        attribute.ErrorMessageResourceType = typeof (JetBrains.IDE.Resources.Strings);
        attribute.ErrorMessageResourceName = "Validation_Validators_Required_Text";
      }
      ValidationResult result;
      if (!AttributeBasedValidator.TryValidate(value.Value, validationContext, attribute, out result))
      {
        (validationErrors ?? (validationErrors = new List<ValidationResult>())).Add(result);
        if (attribute is RequiredAttribute)
          break;
      }
    }
    return validationErrors;
  }

  [ContractAnnotation("=> true, result: null; => false, result: notnull")]
  private static bool TryValidate(
    [CanBeNull] object value,
    [NotNull] ValidationContext validationContext,
    [NotNull] ValidationAttribute attribute,
    [CanBeNull] out ValidationResult result)
  {
    ValidationResult validationResult = attribute.GetValidationResult(value, validationContext);
    if (validationResult != ValidationResult.Success)
    {
      result = validationResult;
      return false;
    }
    result = (ValidationResult) null;
    return true;
  }

  private class ValidationAttributeStore
  {
    [NotNull]
    private readonly ConcurrentDictionary<Type, AttributeBasedValidator.ValidationAttributeStore.TypeProperties> myTypeMap = new ConcurrentDictionary<Type, AttributeBasedValidator.ValidationAttributeStore.TypeProperties>();

    [NotNull]
    [ItemNotNull]
    public IEnumerable<ValidationAttribute> GetValidationAttributes([NotNull] ValidationContext ctx)
    {
      return this.myTypeMap.GetOrAdd(ctx.ObjectType, (Func<Type, AttributeBasedValidator.ValidationAttributeStore.TypeProperties>) (type => new AttributeBasedValidator.ValidationAttributeStore.TypeProperties(type))).GetValidationAttributes(ctx);
    }

    private class TypeProperties
    {
      [NotNull]
      private readonly Dictionary<string, ValidationAttribute[]> myPropertyMap;

      public TypeProperties([NotNull] Type typeToInspect)
      {
        this.myPropertyMap = TypeDescriptor.GetProperties(typeToInspect).Cast<PropertyDescriptor>().ToDictionary<PropertyDescriptor, string, ValidationAttribute[]>((Func<PropertyDescriptor, string>) (p => p.Name), (Func<PropertyDescriptor, ValidationAttribute[]>) (p => p.Attributes.OfType<ValidationAttribute>().OrderBy<ValidationAttribute, int>((Func<ValidationAttribute, int>) (x => !(x is RequiredAttribute) ? 0 : -1)).ToArray<ValidationAttribute>()));
      }

      [NotNull]
      [ItemNotNull]
      public IEnumerable<ValidationAttribute> GetValidationAttributes([NotNull] ValidationContext ctx)
      {
        ValidationAttribute[] validationAttributes;
        if (this.myPropertyMap.TryGetValue(Assertion.NotNull<string>(ctx.MemberName, "ctx.MemberName"), out validationAttributes))
          return (IEnumerable<ValidationAttribute>) validationAttributes;
        throw new ArgumentException($"Unknown property '{ctx.MemberName}' of type '{ctx.ObjectType}'");
      }
    }
  }
}
