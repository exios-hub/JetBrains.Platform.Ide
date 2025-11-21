// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.ObjectValidatorExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.UI.BindableLinq.Interfaces;
using JetBrains.DataFlow;
using JetBrains.Reflection;
using JetBrains.Util;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Linq;
using System.Linq.Expressions;

#nullable enable
namespace JetBrains.IDE.UI.Extensions.Validation;

public static class ObjectValidatorExtensions
{
  public static bool IsPropertyValid<T, TValue>(
    [NotNull] this 
    #nullable disable
    ObjectValidator<T> validator,
    [NotNull] Expression<Func<T, TValue>> propertyRef,
    bool ensureValidated = true)
  {
    string instanceMemberName = ReflectionExtensions.GetInstanceMemberName<T, TValue>(propertyRef);
    IEnumerable errors = validator.GetErrors(instanceMemberName, ensureValidated);
    return errors == null || !errors.Cast<object>().Any<object>();
  }

  [ContractAnnotation("=> false, value: null; => true, value: notnull")]
  public static bool TryGetValid<T, TValue>(
    [NotNull] this ObjectValidator<T> validator,
    [NotNull] Expression<Func<T, TValue>> propertyRef,
    [CanBeNull] out TValue value)
  {
    bool valid = validator.IsPropertyValid<T, TValue>(propertyRef, false);
    Func<T, TValue> propertyAccessor = validator.GetPropertyAccessor<T, TValue>(propertyRef);
    value = valid ? propertyAccessor(validator.Target) : default (TValue);
    return valid;
  }

  [ContractAnnotation("=> false, value: null; => true, value: notnull")]
  public static bool TryGetValidValue<T, TValue>(
    [NotNull] this ObjectValidator<T> validator,
    [NotNull] Expression<Func<T, IBindable<TValue>>> propertyRef,
    [CanBeNull] out TValue value)
  {
    bool validValue = validator.IsPropertyValid<T, IBindable<TValue>>(propertyRef, false);
    Func<T, TValue> propertyAccessor = validator.GetPropertyAccessor<T, TValue>(propertyRef);
    value = validValue ? propertyAccessor(validator.Target) : default (TValue);
    return validValue;
  }

  [ContractAnnotation("=> false, value: null; => true, value: notnull")]
  public static bool TryGetValidValue<T, TValue>(
    [NotNull] this ObjectValidator<T> validator,
    [NotNull] Expression<Func<T, IProperty<TValue>>> propertyRef,
    [CanBeNull] out TValue value)
  {
    bool validValue = validator.IsPropertyValid<T, IProperty<TValue>>(propertyRef, false);
    Func<T, TValue> propertyAccessor = validator.GetPropertyAccessor<T, TValue>(propertyRef);
    value = validValue ? propertyAccessor(validator.Target) : default (TValue);
    return validValue;
  }

  [NotNull]
  private static Func<T, TValue> GetPropertyAccessor<T, TValue>(
    [NotNull] this ObjectValidator<T> validator,
    [NotNull] Expression<Func<T, TValue>> propertyRef)
  {
    return ObjectValidatorExtensions.PropertyAccessorStore.GetOrCreate((IUserDataHolder) validator).GetAccessor<T, TValue>(propertyRef);
  }

  [NotNull]
  private static Func<T, TValue> GetPropertyAccessor<T, TValue>(
    [NotNull] this ObjectValidator<T> validator,
    [NotNull] Expression<Func<T, IBindable<TValue>>> propertyRef)
  {
    return ObjectValidatorExtensions.PropertyAccessorStore.GetOrCreate((IUserDataHolder) validator).GetAccessor<T, TValue>(propertyRef);
  }

  [NotNull]
  private static Func<T, TValue> GetPropertyAccessor<T, TValue>(
    [NotNull] this ObjectValidator<T> validator,
    [NotNull] Expression<Func<T, IProperty<TValue>>> propertyRef)
  {
    return ObjectValidatorExtensions.PropertyAccessorStore.GetOrCreate((IUserDataHolder) validator).GetAccessor<T, TValue>(propertyRef);
  }

  [CanBeNull]
  public static IEnumerable GetErrors<T, TValue>(
    [NotNull] this ObjectValidator<T> validator,
    Expression<Func<T, TValue>> propertyRef)
  {
    return validator.GetErrors(ReflectionExtensions.GetInstanceMemberName<T, TValue>(propertyRef));
  }

  private class PropertyAccessorStore
  {
    [NotNull]
    private static readonly Key<ObjectValidatorExtensions.PropertyAccessorStore> ourKey = new Key<ObjectValidatorExtensions.PropertyAccessorStore>(nameof (PropertyAccessorStore));
    [NotNull]
    private readonly ConcurrentDictionary<string, object> myCache = new ConcurrentDictionary<string, object>();

    [NotNull]
    public Func<T, TValue> GetAccessor<T, TValue>([NotNull] Expression<Func<T, IBindable<TValue>>> propertyRef)
    {
      string instanceMemberName = ReflectionExtensions.GetInstanceMemberName<T, IBindable<TValue>>(propertyRef);
      object obj1;
      return this.myCache.TryGetValue(instanceMemberName, out obj1) ? (Func<T, TValue>) obj1 : (Func<T, TValue>) this.myCache.GetOrAdd(instanceMemberName, (Func<string, object>) (_ =>
      {
        Func<T, IBindable<TValue>> compiled = propertyRef.Compile();
        return (object) (Func<T, TValue>) (obj => compiled(obj).Value);
      }));
    }

    [NotNull]
    public Func<T, TValue> GetAccessor<T, TValue>([NotNull] Expression<Func<T, IProperty<TValue>>> propertyRef)
    {
      string instanceMemberName = ReflectionExtensions.GetInstanceMemberName<T, IProperty<TValue>>(propertyRef);
      object obj1;
      return this.myCache.TryGetValue(instanceMemberName, out obj1) ? (Func<T, TValue>) obj1 : (Func<T, TValue>) this.myCache.GetOrAdd(instanceMemberName, (Func<string, object>) (_ =>
      {
        Func<T, IProperty<TValue>> compiled = propertyRef.Compile();
        return (object) (Func<T, TValue>) (obj => compiled(obj).Value);
      }));
    }

    [NotNull]
    public Func<T, TValue> GetAccessor<T, TValue>([NotNull] Expression<Func<T, TValue>> propertyRef)
    {
      string instanceMemberName = ReflectionExtensions.GetInstanceMemberName<T, TValue>(propertyRef);
      object obj;
      return this.myCache.TryGetValue(instanceMemberName, out obj) ? (Func<T, TValue>) obj : (Func<T, TValue>) this.myCache.GetOrAdd(instanceMemberName, (Func<string, object>) (_ => (object) propertyRef.Compile()));
    }

    [NotNull]
    public static ObjectValidatorExtensions.PropertyAccessorStore GetOrCreate(
      [NotNull] IUserDataHolder dataHolder)
    {
      return UserDataHolderExtensions.GetOrCreateDataNoLock<ObjectValidatorExtensions.PropertyAccessorStore>(dataHolder, ObjectValidatorExtensions.PropertyAccessorStore.ourKey, (Func<ObjectValidatorExtensions.PropertyAccessorStore>) (() => new ObjectValidatorExtensions.PropertyAccessorStore()));
    }
  }
}
