// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.GroupingEventForCollection`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Threading;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public class GroupingEventForCollection<T>
{
  private readonly GroupingEvent myGroupingEvent;
  private readonly Queue<GroupingEventForCollection<T>.AddRemoveValue> myAddRemoveQueue;
  public IList<T> TargetCollection;
  public Action AfterOutgoingEvent;

  public GroupingEventForCollection(
    Lifetime lifetime,
    [NotNull] Func<Lifetime, GroupingEvent> createGroupingEvent)
  {
    this.myGroupingEvent = createGroupingEvent(lifetime);
    this.myAddRemoveQueue = new Queue<GroupingEventForCollection<T>.AddRemoveValue>();
    ((ISignal<bool>) this.myGroupingEvent.Outgoing).Advise(lifetime, (Action<bool>) (_ =>
    {
      while (this.myAddRemoveQueue.Count > 0)
      {
        GroupingEventForCollection<T>.AddRemoveValue addRemoveValue = this.myAddRemoveQueue.Dequeue();
        AddRemove action = addRemoveValue.Action;
        if (action != null)
        {
          if (action != 1)
            throw new ArgumentOutOfRangeException();
          if (addRemoveValue.Index.HasValue)
            this.TargetCollection.RemoveAt(addRemoveValue.Index.Value);
          else if (addRemoveValue.RemovePredicate != null)
            CollectionUtil.RemoveRange<T, T>((ICollection<T>) this.TargetCollection, (IEnumerable<T>) this.TargetCollection.Where<T>(addRemoveValue.RemovePredicate).ToArray<T>());
          else
            this.TargetCollection.Remove(addRemoveValue.Value);
        }
        else if (addRemoveValue.Index.HasValue)
          this.TargetCollection.Insert(addRemoveValue.Index.Value, addRemoveValue.Value);
        else
          this.TargetCollection.Add(addRemoveValue.Value);
      }
      Action afterOutgoingEvent = this.AfterOutgoingEvent;
      if (afterOutgoingEvent == null)
        return;
      afterOutgoingEvent();
    }));
  }

  public void EnqueueAdd(T value, int? index)
  {
    this.myAddRemoveQueue.Enqueue(new GroupingEventForCollection<T>.AddRemoveValue((AddRemove) 0, value, index));
    this.myGroupingEvent.FireIncomingDontProlongate();
  }

  public void EnqueueRemove(T value, int? index)
  {
    this.myAddRemoveQueue.Enqueue(new GroupingEventForCollection<T>.AddRemoveValue((AddRemove) 1, value, index));
    this.myGroupingEvent.FireIncomingDontProlongate();
  }

  public void EnqueueRemoveAll(Func<T, bool> predicate)
  {
    this.myAddRemoveQueue.Enqueue(new GroupingEventForCollection<T>.AddRemoveValue((AddRemove) 1, default (T), new int?(), predicate));
    this.myGroupingEvent.FireIncomingDontProlongate();
  }

  private struct AddRemoveValue(
    AddRemove action,
    T value,
    int? index,
    Func<T, bool> removePredicate = null)
  {
    public readonly AddRemove Action = action;
    public readonly T Value = value;
    public readonly int? Index = index;
    [CanBeNull]
    public readonly Func<T, bool> RemovePredicate = removePredicate;
  }
}
