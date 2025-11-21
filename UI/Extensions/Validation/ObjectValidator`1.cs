// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.Validation.ObjectValidator`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Components;
using JetBrains.Application.UI.BindableLinq.DataFlow;
using JetBrains.Application.UI.BindableLinq.Interfaces;
using JetBrains.Application.UI.Extensions;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Util;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Threading;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.Validation;

public class ObjectValidator<T> : UserDataHolder, INotifyDataErrorInfo, IServiceProvider
{
  [NotNull]
  private readonly IComponentContainer myComponentContainer;
  [NotNull]
  private readonly ConcurrentDictionary<string, ISet<string>> myErrors = new ConcurrentDictionary<string, ISet<string>>();
  private int myWasValidated;
  private int myWasSubscribed;

  [NotNull]
  public Lifetime Lifetime { get; }

  [NotNull]
  public T Target { get; }

  [NotNull]
  public IBindable<bool> IsValid { get; }

  public ObjectValidator(
    [NotNull] Lifetime lifetime,
    [NotNull] IComponentContainer componentContainer,
    [NotNull] T validationTarget)
  {
    this.myComponentContainer = componentContainer;
    this.Lifetime = lifetime;
    this.Target = validationTarget;
    this.IsValid = (IBindable<bool>) new VolatileValueProvider<bool>((Func<bool>) (() => !this.HasErrors));
  }

  public bool EnsureValidated()
  {
    this.EnsureSubscribed();
    if (Interlocked.Exchange(ref this.myWasValidated, 1) == 0)
      this.Validate();
    return this.myErrors.Count > 0;
  }

  public void EnsureSubscribed()
  {
    if (Interlocked.Exchange(ref this.myWasSubscribed, 1) != 0)
      return;
    if (this.Target is INotifyPropertyChanged target)
      NotifyPropertyChangedExtensions.Advise_NoAcknowledgement(target, this.Lifetime, (PropertyChangedEventHandler) ((_, args) => this.ValidateProperty(args.PropertyName)));
    foreach (PropertyDescriptor property in TypeDescriptor.GetProperties((object) this.Target))
    {
      if (TypeExtensions.IsGenericDefinedAs(property.PropertyType, typeof (IBindable<>), false))
        this.SubscribeToValueChange(property, "Value");
      else if (TypeExtensions.IsGenericDefinedAs(property.PropertyType, typeof (IProperty<>), false))
        this.SubscribeToValueChange(property, "Value");
    }
  }

  private void Validate()
  {
    foreach (MemberDescriptor property in TypeDescriptor.GetProperties((object) this.Target))
      this.ValidateProperty(property.Name);
  }

  private void SubscribeToValueChange(PropertyDescriptor property, string propertyName)
  {
    if (!(property.GetValue((object) this.Target) is INotifyPropertyChanged notifyPropertyChanged))
      return;
    NotifyPropertyChangedExtensions.Advise_NoAcknowledgement(notifyPropertyChanged, this.Lifetime, (PropertyChangedEventHandler) ((_, args) =>
    {
      if (!(args.PropertyName == propertyName))
        return;
      this.ValidateProperty(property.Name);
    }));
  }

  private void ValidateProperty(string propertyName)
  {
    IReadOnlyCollection<ValidationResult> results;
    if (AttributeBasedValidator.ValidateProperty(new Lazy<object>((Func<object>) (() => ObjectValidator<T>.GetPropertyValue((object) this.Target, propertyName))), new ValidationContext((object) this.Target, (IServiceProvider) this, (IDictionary<object, object>) null)
    {
      MemberName = propertyName
    }, out results))
    {
      if (!this.myErrors.TryRemove(propertyName, out ISet<string> _))
        return;
      this.OnErrorsChanged(propertyName);
    }
    else
      this.ProcessResults(results);
  }

  [CanBeNull]
  private static object GetPropertyValue([NotNull] object item, [NotNull] string propertyName)
  {
    if (item == null)
      throw new ArgumentNullException(nameof (item));
    PropertyInfo propertyInfo = propertyName != null ? item.GetType().GetProperty(propertyName) : throw new ArgumentNullException(nameof (propertyName));
    object obj = !(propertyInfo == (PropertyInfo) null) ? propertyInfo.GetValue(item) : throw new ArgumentException($"Property '{propertyName}' not found on type '{item.GetType()}'");
    return obj != null && (TypeExtensions.IsGenericDefinedAs(propertyInfo.PropertyType, typeof (IProperty<>), false) || TypeExtensions.IsGenericDefinedAs(propertyInfo.PropertyType, typeof (IBindable<>), false)) ? ObjectValidator<T>.GetPropertyValue(obj, "Value") : obj;
  }

  private void ProcessResults([NotNull] IReadOnlyCollection<ValidationResult> results)
  {
    foreach (IGrouping<string, string> grouping in results.Where<ValidationResult>((Func<ValidationResult, bool>) (result => result != ValidationResult.Success)).SelectMany((Func<ValidationResult, IEnumerable<string>>) (result => result.MemberNames), (result, affectedMember) => new
    {
      result = result,
      affectedMember = affectedMember
    }).GroupBy(_param1 => _param1.affectedMember, _param1 => _param1.result.ErrorMessage))
    {
      IGrouping<string, string> group = grouping;
      this.myErrors.AddOrUpdate(group.Key, (Func<string, ISet<string>>) (_ => (ISet<string>) new HashSet<string>((IEnumerable<string>) group)), (Func<string, ISet<string>, ISet<string>>) ((_1, _2) => (ISet<string>) new HashSet<string>((IEnumerable<string>) group)));
      this.OnErrorsChanged(group.Key);
    }
  }

  private void OnErrorsChanged(string propertyName)
  {
    this.IsValid.Value = !this.HasErrors;
    EventHandler<DataErrorsChangedEventArgs> errorsChanged = this.ErrorsChanged;
    if (errorsChanged == null)
      return;
    errorsChanged((object) this.Target, new DataErrorsChangedEventArgs(propertyName));
  }

  public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

  public bool HasErrors => this.EnsureValidated();

  public IEnumerable GetErrors(string propertyName) => this.GetErrors(propertyName, true);

  public IEnumerable GetErrors(string propertyName, bool ensureValidated)
  {
    if (ensureValidated)
      this.EnsureValidated();
    if (StringUtil.IsNullOrWhitespace(propertyName))
      return (IEnumerable) this.myErrors.Values.SelectMany<ISet<string>, string>((Func<ISet<string>, IEnumerable<string>>) (v => (IEnumerable<string>) v.ToList<string>()));
    ISet<string> source;
    return this.myErrors.TryGetValue(propertyName, out source) ? (IEnumerable) source.ToList<string>() : (IEnumerable) null;
  }

  public object GetService(Type serviceType)
  {
    return ComponentContainerEx.GetComponent(this.myComponentContainer, serviceType);
  }
}
