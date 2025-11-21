// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.BeTreeGridExtensions
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Application.Settings;
using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.DataFlow;
using JetBrains.Diagnostics;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Threading;
using JetBrains.Util;
using JetBrains.Util.dataStructures;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.UI.Extensions;

public static class BeTreeGridExtensions
{
  private const int RECURSION_DEPTH_LIMIT = 100;
  private static readonly ILogger ourLogger = Logger.GetLogger(nameof (BeTreeGridExtensions));

  /// <summary>
  /// Gets list control model from static list of data model elements.
  /// </summary>
  /// <param name="items">List of elements</param>
  /// <param name="lifetime" />
  /// <param name="presentLine">Gets list of controls (one for one column) representing current data model elements</param>
  /// <param name="configuration">defines if list has single or multiselection</param>
  /// //todo: change to enum value
  ///             <param name="id">Id for search this control inside parent element</param>
  /// <typeparam name="T">Type of data element</typeparam>
  /// <returns>Created list control model</returns>
  [CoveredInTest]
  public static BeTreeGrid GetBeList<T>(
    this IEnumerable<T> items,
    Lifetime lifetime,
    PresentListLine<T> presentLine,
    TreeConfiguration configuration,
    string id = "")
  {
    return items.ToListEvents<T>(StringUtil.IsEmpty(id) ? "GetBeListWrapper" : id).GetBeList<T>(lifetime, presentLine, configuration);
  }

  internal static IListEvents<T> ToListEvents<T>(this IEnumerable<T> items, string listEventsId)
  {
    ListEvents<T> listEvents = new ListEvents<T>(listEventsId, false);
    ((CollectionEvents<T>) listEvents).AddRange(items);
    return (IListEvents<T>) listEvents;
  }

  [NotNull]
  public static BeTreeGrid GetBeList<T>(
    this IListEvents<T> items,
    Lifetime lifetime,
    PresentListLine<T> presentLine,
    TreeConfiguration configuration,
    [Localizable(false)] string id = "")
  {
    GroupingEventForCollection<T> groupingEventForCollection = (GroupingEventForCollection<T>) null;
    Func<Lifetime, GroupingEvent> createGroupingEvent = configuration.CreateGroupingEvent;
    if (createGroupingEvent != null)
      groupingEventForCollection = new GroupingEventForCollection<T>(lifetime, createGroupingEvent);
    BeTreeGrid beTreeGrid = BeTreeGridExtensions.GetBeTree<T>(lifetime, (PresentTreeLineWithChildren<T, T>) ((nodeLifetime, _, isFakeRoot, nodeModel, listProperties, treeProperties) =>
    {
      if (!isFakeRoot)
        return presentLine(nodeLifetime, nodeModel, listProperties);
      if (groupingEventForCollection != null)
      {
        groupingEventForCollection.TargetCollection = (IList<T>) treeProperties.Children;
        ((IReadonlyListEvents<T>) items).AddRemove.Advise(nodeLifetime, (Action<AddRemoveIndexEventArgs<T>>) (args =>
        {
          if (((AddRemoveEventArgs<T>) args).IsAdding)
            groupingEventForCollection.EnqueueAdd(((EventArgs<T>) args).Value, new int?(args.Index));
          if (!((AddRemoveEventArgs<T>) args).IsRemoving)
            return;
          groupingEventForCollection.EnqueueRemove(((EventArgs<T>) args).Value, new int?(args.Index));
        }));
      }
      else
        ((IReadonlyListEvents<T>) items).BindOneWay<T, T>(nodeLifetime, (IList<T>) treeProperties.Children);
      return new List<BeControl>();
    }), configuration.GetBeTreeConfiguration(true), StringUtil.IsNullOrEmpty(id) ? ((PropertyId) ((IReadonlyCollectionEvents<T>) items).Id).Id : id);
    Comparer<T>[] comparers = configuration.GetColumnComparers<T>();
    if (groupingEventForCollection != null && comparers != null)
    {
      beTreeGrid.SortKeys.Value = new SortKey[1]
      {
        configuration.DefaultSortKey
      };
      groupingEventForCollection.AfterOutgoingEvent = (Action) (() => beTreeGrid.ViewToModelMap.Value = groupingEventForCollection.TargetCollection.BuildViewToModelMap<T>(beTreeGrid.SortKeys.Value, comparers));
      ((ISource<SortKey[]>) beTreeGrid.SortKeys).Advise(lifetime, (Action<SortKey[]>) (keys => beTreeGrid.ViewToModelMap.Value = groupingEventForCollection.TargetCollection.BuildViewToModelMap<T>(keys, comparers)));
    }
    return beTreeGrid;
  }

  public static BeTreeGrid GetBeTree<T>(
    [NotNull] this IListEvents<T> items,
    Lifetime lifetime,
    [NotNull] PresentTreeLine<T> presentLine,
    [NotNull] Func<T, IListEvents<T>> getChildren,
    [NotNull] BeTreeConfiguration configuration,
    string id = "")
  {
    return BeTreeGridExtensions.GetBeTree<T>(lifetime, (PresentTreeLineWithChildren<T, T>) ((nodeLifetime, _, isFakeRoot, nodeModel, listProperties, treeProperties) =>
    {
      if (isFakeRoot)
      {
        ((IReadonlyListEvents<T>) items).BindOneWay<T, T>(nodeLifetime, (IList<T>) treeProperties.Children);
        return new List<BeControl>();
      }
      ((IReadonlyListEvents<T>) getChildren(nodeModel)).BindOneWay<T, T>(nodeLifetime, (IList<T>) treeProperties.Children);
      return presentLine(nodeLifetime, nodeModel, listProperties, new TreeNodeProperties(treeProperties.Expanded));
    }), configuration, id);
  }

  [NotNull]
  [CoveredInTest]
  public static BeTreeGrid GetBeTree<T>(
    [NotNull] this IListEvents<T> items,
    Lifetime lifetime,
    [NotNull] PresentTreeLine<T> presentLine,
    [NotNull] Func<T, IListEvents<T>> getChildren,
    [NotNull] TreeConfiguration configuration,
    string id = "")
  {
    return items.GetBeTree<T>(lifetime, presentLine, getChildren, configuration.GetBeTreeConfiguration(false), id);
  }

  public static BeTreeGrid GetBeTree<T>(
    this IEnumerable<T> items,
    Lifetime lifetime,
    PresentTreeLine<T> presentLine,
    Func<T, IListEvents<T>> getChildren,
    TreeConfiguration configuration,
    string id = "")
  {
    return items.ToListEvents<T>("GetBeTreeWrapper").GetBeTree<T>(lifetime, presentLine, getChildren, configuration, id);
  }

  public static BeTreeGrid GetBeTree<T>(
    this IEnumerable<T> items,
    Lifetime lifetime,
    PresentTreeLine<T> presentLine,
    Func<T, IEnumerable<T>> getChildren,
    TreeConfiguration configuration,
    string id = "")
  {
    return items.ToListEvents<T>("GetBeTreeWrapper").GetBeTree<T>(lifetime, presentLine, (Func<T, IListEvents<T>>) (t => getChildren(t).ToListEvents<T>("GetBeTreeWrapper")), configuration, id);
  }

  public static BeTreeGrid GetBeTree<T>(
    this IEnumerable<T> items,
    Lifetime lifetime,
    PresentTreeLine<T> presentLine,
    Func<T, IEnumerable<T>> getChildren,
    BeTreeConfiguration configuration,
    string id = "")
  {
    return items.ToListEvents<T>("GetBeTreeWrapper").GetBeTree<T>(lifetime, presentLine, (Func<T, IListEvents<T>>) (t => getChildren(t).ToListEvents<T>("GetBeTreeWrapper")), configuration, id);
  }

  private static BeTreeGrid GetBeTree<T>(
    Lifetime lifetime,
    PresentTreeLineWithChildren<T, T> presentLine,
    TreeConfiguration configuration,
    [NotNull] string id)
  {
    return BeTreeGridExtensions.GetBeTree<T>(lifetime, presentLine, configuration.GetBeTreeConfiguration(false), id);
  }

  private static BeTreeGrid GetBeTree<T>(
    Lifetime lifetime,
    PresentTreeLineWithChildren<T, T> presentLine,
    BeTreeConfiguration configuration,
    string id)
  {
    return ((IProperty<T>) new Property<T>("GetBeTreeRootWrapper", default (T))).GetBeTree<T, T>(lifetime, (Func<Lifetime, T, T>) ((_, t) => t), presentLine, configuration, id);
  }

  public static BeTreeGrid GetBeTree<TRootContext, T>(
    this IProperty<TRootContext> rootContext,
    Lifetime lifetime,
    Func<Lifetime, TRootContext, T> getRootNode,
    PresentTreeLineWithChildren<TRootContext, T> presentLine,
    BeTreeConfiguration configuration,
    string id)
  {
    BeTreeGridLine fakeRoot = new BeTreeGridLine(new List<BeControl>());
    IdMap<object> idMap = new IdMap<object>();
    IPropertyEx.ForEachValue<TRootContext>(rootContext, lifetime, (Action<Lifetime, TRootContext>) ((rootLifetime, currentRootContext) =>
    {
      PresentTreeLineWithChildren<TRootContext, T> presentLine1 = presentLine;
      if (configuration.BackendContextMenu != null)
      {
        idMap.Clear();
        presentLine1 = (PresentTreeLineWithChildren<TRootContext, T>) ((lt, context, isFakeRoot, element, properties, children) =>
        {
          if ((object) element != null)
          {
            Func<object, object> safeExtended = configuration.GetSafeExtended<Func<object, object>>(JetFunc<object>.Identity);
            string generatedId = idMap.AddAndGenerateId(safeExtended((object) element));
            properties.Id.Value = generatedId;
            IPropertySignalEx.Advise_NoAcknowledgement<string>(properties.Id.Change, lt, (Action<PropertyChangedEventArgs<string>>) (v =>
            {
              if (!v.HasNew || !v.New.Equals(generatedId))
                return;
              Assertion.Fail("Id for this node is already set and cannot be set twice");
            }));
            ((Lifetime) ref lt).OnTermination((Action) (() => idMap.RemoveById(generatedId)));
          }
          return presentLine(lt, context, isFakeRoot, element, properties, children);
        });
      }
      BeTreeGridExtensions.BuildTreeNode<TRootContext, T>(rootLifetime, currentRootContext, getRootNode(rootLifetime, currentRootContext), presentLine1, (Func<List<BeControl>, BeTreeGridLine>) (_ => fakeRoot), true, new Boxed<int>(0));
    }));
    BeTreeGrid control = new BeTreeGrid(fakeRoot, configuration);
    control.Init(id);
    control.ValidationResult.Value = new ValidationResult();
    if (configuration.BackendContextMenu != null)
    {
      if (StringUtil.IsNullOrEmpty(id))
        Assertion.Fail("Control id should be specified");
      control.Extend<IdMap<object>>(idMap);
    }
    return control;
  }

  private static BeTreeGridLine BuildTreeNode<TRootContext, T>(
    Lifetime lifetime,
    TRootContext rootContext,
    T model,
    PresentTreeLineWithChildren<TRootContext, T> presentLine,
    Func<List<BeControl>, BeTreeGridLine> nodeBuilder,
    bool isFakeRoot,
    Boxed<int> recursionDepth)
  {
    if (recursionDepth.Value > 100)
      throw ExceptionEx.AddDataUnsafe<ApplicationException>(new ApplicationException("Possible stack overflow exception occurred"), "Depth limit", (object) 100);
    ListNodeProperties listNodeProperties = new ListNodeProperties();
    TreeNodePropertiesWithChildren<T> treeNodePropertiesWithChildren = new TreeNodePropertiesWithChildren<T>();
    List<BeControl> source = presentLine(lifetime, rootContext, isFakeRoot, model, listNodeProperties, treeNodePropertiesWithChildren);
    foreach (BeControlWithValidation controlWithValidation in source.SelectMany<BeControl, BeControlWithValidation>((Func<BeControl, IEnumerable<BeControlWithValidation>>) (n => n.Descendants<BeControlWithValidation>())))
      controlWithValidation.HandledByParent.Value = true;
    BeTreeGridLine node = nodeBuilder(source);
    node.ControlId.Value = listNodeProperties.Id.Value;
    listNodeProperties.Selected.Bind<bool>(lifetime, node.IsSelected);
    ((ISource<Unit>) node.Signal).Advise(lifetime, (Action<Unit>) (_ => listNodeProperties.Signal.Fire()));
    treeNodePropertiesWithChildren.Expanded.Bind<bool>(lifetime, node.IsExpanded);
    List<LifetimeDefinition> childrenLifetimes = new List<LifetimeDefinition>();
    ((IReadonlyListEvents<T>) treeNodePropertiesWithChildren.Children).AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (e =>
    {
      try
      {
        ++recursionDepth.Value;
        int index = e.Index;
        if (((AddRemoveEventArgs<T>) e).IsAdding)
        {
          LifetimeDefinition lifetimeDefinition = Lifetime.Define(lifetime, (string) null, (Action<LifetimeDefinition>) null);
          childrenLifetimes.Insert(index, lifetimeDefinition);
          Lifetime lifetime1 = lifetimeDefinition.Lifetime;
          ((IList<BeTreeGridLine>) node.Children).Insert(index, BeTreeGridExtensions.BuildTreeNode<TRootContext, T>(lifetime1, rootContext, ((EventArgs<T>) e).Value, presentLine, (Func<List<BeControl>, BeTreeGridLine>) (presentation => new BeTreeGridLine(presentation)), false, recursionDepth));
        }
        else
        {
          ((IList<BeTreeGridLine>) node.Children).RemoveAt(index);
          childrenLifetimes[index].Terminate();
          childrenLifetimes.RemoveAt(index);
        }
      }
      finally
      {
        --recursionDepth.Value;
      }
    }));
    return node;
  }

  public static void BindValidation(
    this BeTreeGrid treeGrid,
    Lifetime lifetime,
    IProperty<string> errorProperty,
    ValidationStates state = ValidationStates.validationError)
  {
    errorProperty.Change.Advise(lifetime, (Action<PropertyChangedEventArgs<string>>) (v =>
    {
      if (!v.HasNew)
        return;
      BeTreeGridExtensions.SetValidationResult(treeGrid, state, v.New);
    }));
  }

  private static void SetValidationResult(
    BeTreeGrid treeGrid,
    ValidationStates state,
    string error)
  {
    treeGrid.ValidationResult.Value = StringUtil.IsNullOrEmpty(error) ? new ValidationResult() : new ValidationResult(state, error);
  }

  public static void SetWarning(this BeTreeGrid treeGrid, string error)
  {
    BeTreeGridExtensions.SetValidationResult(treeGrid, ValidationStates.validationWarning, error);
  }

  public static void SetError(this BeTreeGrid treeGrid, string error)
  {
    BeTreeGridExtensions.SetValidationResult(treeGrid, ValidationStates.validationError, error);
  }

  public static void SetValid(this BeTreeGrid treeGrid)
  {
    BeTreeGridExtensions.SetValidationResult(treeGrid, ValidationStates.validationPassed, string.Empty);
  }

  public static BeTreeGrid RegisterDataRulesProvider<T>(
    this BeTreeGrid grid,
    Lifetime lifetime,
    BeControlsDataRuleProvider provider,
    BeTreeGridDataRuleProvider<T> dataRuleProvider)
    where T : class
  {
    if (grid.Configuration.BackendContextMenu == null)
      return grid;
    dataRuleProvider.SetMap(grid.GetExtended<IdMap<object>>(), grid.Configuration.GetSafeExtended<Func<object, object>>((Func<object, object>) null));
    string enclosingControlId = grid.ControlId.Value;
    if (StringUtil.IsNullOrEmpty(enclosingControlId))
      throw new ApplicationException("RegisterDataRulesProvider requires BeTreeGrid with non-empty ControlId");
    provider.RegisterDataRuleProvider(lifetime, enclosingControlId, new GetDataRules(dataRuleProvider.GetDataRules));
    return grid;
  }

  public static TreeConfigurationWithListColumnPresentations<T> WithColumn<T>(
    this TreeConfigurationWithListColumnPresentations<T> configuration,
    Lifetime lifetime,
    string columnName,
    BeTreeGridExtensions.ListColumnPresentation<T> getListColumnPresentation,
    BeSizingType columnSize = BeSizingType.Fill,
    int multiplier = 1)
  {
    configuration.AddColumn((columnName, BeControls.GetUnitSize(columnSize, multiplier)), getListColumnPresentation);
    return configuration;
  }

  public static TreeConfigurationWithTreeColumnPresentations<T> WithColumn<T>(
    this TreeConfigurationWithTreeColumnPresentations<T> configuration,
    Lifetime lifetime,
    string columnName,
    BeTreeGridExtensions.TreeColumnPresentation<T> getTreeColumnPresentation,
    BeSizingType columnSize = BeSizingType.Fill,
    int multiplier = 1)
  {
    configuration.AddColumn((columnName, BeControls.GetUnitSize(columnSize, multiplier)), getTreeColumnPresentation);
    return configuration;
  }

  public static BeTreeGrid GetBeList<T>(
    this TreeConfigurationWithListColumnPresentations<T> configuration,
    Lifetime lifetime,
    IEnumerable<T> initialList,
    string id = "")
  {
    return initialList.GetBeList<T>(lifetime, (PresentListLine<T>) ((lt, e, p) =>
    {
      List<BeControl> beList = new List<BeControl>();
      foreach ((BeColumnDefinition, BeTreeGridExtensions.ListColumnPresentation<T>) columnPresentation in (IEnumerable<(BeColumnDefinition, BeTreeGridExtensions.ListColumnPresentation<T>)>) configuration.ColumnPresentations)
        beList.Add(columnPresentation.Item2(lt, e, p));
      return beList;
    }), (TreeConfiguration) configuration, id);
  }

  public static BeTreeGrid GetBeTreeGrid<T>(
    this TreeConfigurationWithTreeColumnPresentations<T> configuration,
    Lifetime lifetime,
    IEnumerable<T> initialList,
    Func<T, IListEvents<T>> getChildren,
    string id = "")
  {
    return initialList.GetBeTree<T>(lifetime, (PresentTreeLine<T>) ((lt, e, p, tp) =>
    {
      List<BeControl> beTreeGrid = new List<BeControl>();
      foreach ((BeColumnDefinition, BeTreeGridExtensions.TreeColumnPresentation<T>) columnPresentation in (IEnumerable<(BeColumnDefinition, BeTreeGridExtensions.TreeColumnPresentation<T>)>) configuration.ColumnPresentations)
        beTreeGrid.Add(columnPresentation.Item2(lt, e, p, tp));
      return beTreeGrid;
    }), getChildren, (TreeConfiguration) configuration, id);
  }

  public static BeTreeGrid WithIndefiniteProgress(
    this BeTreeGrid tree,
    Lifetime lifetime,
    IProperty<bool> inProgress)
  {
    IndefiniteProgress indefiniteProgress = BeControls.GetIndefiniteProgress();
    tree.Progress.Value = (AbstractProgress) indefiniteProgress;
    inProgress.Bind<bool>(lifetime, indefiniteProgress.InProgress);
    return tree;
  }

  public static BeTreeGrid GetSingleSelectionBeList<T>(
    this IProperty<T> resultProperty,
    IEnumerable<T> initialList,
    Lifetime lifetime,
    PresentListLine<T> presentLine,
    string[] columnsAndSizes = null,
    bool hasHeader = true,
    BeBackendContextMenu backendContextMenu = null)
  {
    return resultProperty.GetSingleSelectionBeList<T>(initialList.ToListEvents<T>("GetSingleSelectionBeListWrapper"), lifetime, presentLine, columnsAndSizes, hasHeader, backendContextMenu);
  }

  [ReadyForTest]
  [NotNull]
  public static BeTreeGrid GetSingleSelectionBeList<T>(
    this IProperty<T> resultProperty,
    IEnumerable<T> initialList,
    Lifetime lifetime,
    PresentListLine<T> presentLine,
    TreeConfiguration treeConfiguration)
  {
    return resultProperty.GetSingleSelectionBeList<T>(initialList.ToListEvents<T>("GetSingleSelectionBeListWrapper"), lifetime, presentLine, treeConfiguration);
  }

  [CoveredInTest]
  [NotNull]
  public static BeTreeGrid GetSingleSelectionBeList<T>(
    this IProperty<T> resultProperty,
    IListEvents<T> initialList,
    Lifetime lifetime,
    PresentListLine<T> presentLine,
    string[] columnsAndSizes = null,
    bool hasHeader = true,
    BeBackendContextMenu backendContextMenu = null,
    string id = "")
  {
    return resultProperty.GetSingleSelectionBeList<T>(initialList, lifetime, presentLine, new TreeConfiguration(columnsAndSizes, hasHeader: hasHeader, backendContextMenu: backendContextMenu), id);
  }

  [NotNull]
  [CoveredInTest]
  public static BeTreeGrid GetSingleSelectionBeList<T>(
    this IProperty<T> resultProperty,
    IListEvents<T> initialList,
    Lifetime lifetime,
    PresentListLine<T> presentLine,
    TreeConfiguration treeConfiguration,
    string id = "",
    T defaultValueAfterSelectedItemRemoved = null)
  {
    BeTreeGrid beList = initialList.GetBeList<T>(lifetime, (PresentListLine<T>) ((lt, e, c) =>
    {
      BeLocalCookie localCookie = new BeLocalCookie();
      ((Lifetime) ref lt).OnTermination((Action) (() =>
      {
        if (!c.Selected.Value || !resultProperty.IsNullValueAllowed && (object) (T) defaultValueAfterSelectedItemRemoved == null)
          return;
        resultProperty.Value = defaultValueAfterSelectedItemRemoved;
      }));
      IPropertySignalEx.Advise_HasNew<bool>(c.Selected.Change, lt, (Action<PropertyChangedEventArgs<bool>>) (v => localCookie.Execute((Action) (() =>
      {
        if (!v.New)
          return;
        resultProperty.Value = e;
      }))));
      IPropertySignalEx.Advise_HasNew<T>(resultProperty.Change, lt, (Action<PropertyChangedEventArgs<T>>) (v => localCookie.Execute((Action) (() =>
      {
        T obj;
        if (v.HasNew)
        {
          ref T local3 = ref e;
          if ((object) default (T) == null)
          {
            obj = local3;
            local3 = ref obj;
          }
          // ISSUE: variable of a boxed type
          __Boxed<T> local4 = (object) v.New;
          if (local3.Equals((object) local4))
            c.Selected.Value = true;
        }
        if (!v.HasOld)
          return;
        ref T local = ref e;
        obj = default (T);
        if ((object) obj == null)
        {
          obj = local;
          local = ref obj;
        }
        // ISSUE: variable of a boxed type
        __Boxed<T> old = (object) v.Old;
        if (!local.Equals((object) old))
          return;
        c.Selected.Value = false;
      }))));
      return presentLine(lt, e, c);
    }), treeConfiguration, StringUtil.IsNullOrEmpty(id) ? ((PropertyId) ((IReadonlyCollectionEvents<T>) initialList).Id).Id : id);
    if ((object) resultProperty.Value == null)
    {
      BeTreeGridLine beTreeGridLine = ((IEnumerable<BeTreeGridLine>) beList.FakeRoot.Children).FirstOrDefault<BeTreeGridLine>();
      if (beTreeGridLine != null)
        beTreeGridLine.IsSelected.Value = true;
    }
    beList.ControlId.Value = ((PropertyId) resultProperty.Id).Id;
    return beList;
  }

  public static BeTreeGrid GetSingleSelectionBeTree<T>(
    this IProperty<T> resultProperty,
    [NotNull] IEnumerable<T> items,
    Lifetime lifetime,
    [NotNull] PresentTreeLine<T> presentLine,
    [NotNull] Func<T, IList<T>> getChildren,
    [NotNull] TreeConfiguration configuration,
    string id = "")
  {
    return resultProperty.GetSingleSelectionBeTree<T>(items, lifetime, presentLine, (Func<T, IListEvents<T>>) (t => getChildren(t).ToListEvents<T>("SingleSelectionBeTree." + id)), configuration, StringUtil.IsNullOrEmpty(id) ? ((PropertyId) resultProperty.Id).Id : id);
  }

  public static BeTreeGrid GetSingleSelectionBeTree<T>(
    this IProperty<T> resultProperty,
    [NotNull] IEnumerable<T> items,
    Lifetime lifetime,
    [NotNull] PresentTreeLine<T> presentLine,
    [NotNull] Func<T, IListEvents<T>> getChildren,
    [NotNull] TreeConfiguration configuration,
    string id = "")
  {
    return resultProperty.GetSingleSelectionBeTree<T>(items.ToListEvents<T>("GetSingleSelectionBeListWrapper"), lifetime, presentLine, getChildren, configuration, id);
  }

  public static BeTreeGrid GetSingleSelectionBeTree<T>(
    this IProperty<T> resultProperty,
    [NotNull] IListEvents<T> items,
    Lifetime lifetime,
    [NotNull] PresentTreeLine<T> presentLine,
    [NotNull] Func<T, IListEvents<T>> getChildren,
    [NotNull] TreeConfiguration configuration,
    string id = "")
  {
    return BeTreeGridExtensions.GetBeTree<T>(lifetime, (PresentTreeLineWithChildren<T, T>) ((nodeLifetime, _, isFakeRoot, nodeModel, listProperties, treeProperties) =>
    {
      if ((object) nodeModel != null)
      {
        BeLocalCookie localCookie = new BeLocalCookie();
        IPropertySignalEx.Advise_HasNew<bool>(listProperties.Selected.Change, nodeLifetime, (Action<PropertyChangedEventArgs<bool>>) (value => localCookie.Execute((Action) (() =>
        {
          if (!value.New)
            return;
          resultProperty.Value = nodeModel;
        }))));
        IPropertySignalEx.Advise_HasNew<T>(resultProperty.Change, nodeLifetime, (Action<PropertyChangedEventArgs<T>>) (value => localCookie.Execute((Action) (() =>
        {
          T obj;
          if (value.HasOld)
          {
            ref T local = ref nodeModel;
            if ((object) default (T) == null)
            {
              obj = local;
              local = ref obj;
            }
            // ISSUE: variable of a boxed type
            __Boxed<T> old = (object) value.Old;
            if (local.Equals((object) old))
            {
              listProperties.Selected.Value = false;
              return;
            }
          }
          ref T local3 = ref nodeModel;
          obj = default (T);
          if ((object) obj == null)
          {
            obj = local3;
            local3 = ref obj;
          }
          // ISSUE: variable of a boxed type
          __Boxed<T> local4 = (object) value.New;
          if (!local3.Equals((object) local4))
            return;
          listProperties.Selected.Value = true;
        }))));
        ((Lifetime) ref nodeLifetime).OnTermination((Action) (() =>
        {
          if (!listProperties.Selected.Value || !resultProperty.IsNullValueAllowed)
            return;
          resultProperty.Value = default (T);
        }));
      }
      if (isFakeRoot)
      {
        ((IReadonlyListEvents<T>) items).BindOneWay<T, T>(nodeLifetime, (IList<T>) treeProperties.Children);
        return new List<BeControl>();
      }
      ((IReadonlyListEvents<T>) getChildren(nodeModel)).BindOneWay<T, T>(nodeLifetime, (IList<T>) treeProperties.Children);
      return presentLine(nodeLifetime, nodeModel, listProperties, new TreeNodeProperties(treeProperties.Expanded));
    }), configuration, StringUtil.IsNullOrEmpty(id) ? ((PropertyId) resultProperty.Id).Id : id);
  }

  [CoveredInTest]
  public static BeTreeGrid GetBeListWithCheckBoxes<T>(
    this IEnumerable<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedListLinePresentation<T> getLinePresentation,
    TreeConfiguration configuration,
    string id = "",
    bool joinCheckBoxAndFirstText = false)
  {
    string str = StringUtil.IsNullOrEmpty(id) ? "GetBeListWithCheckBoxesWrapper" : id;
    return initialList.ToListEvents<T>(str).GetBeListWithCheckBoxes<T>(lifetime, getLinePresentation, configuration, str, joinCheckBoxAndFirstText);
  }

  private static TreeConfiguration BeListWithCheckboxesConfiguration(
    TreeConfiguration configuration,
    bool joinCheckBoxAndFirstColumn = false)
  {
    return joinCheckBoxAndFirstColumn ? configuration : new TreeConfiguration(CollectionUtil.AsArray<(string, BeUnitSize, BeAlignment)>(((IEnumerable<(string, BeUnitSize, BeAlignment)>) configuration.ColumnElements).Prepend<(string, BeUnitSize, BeAlignment)>((LocalizedStringExtensions.NON_LOCALIZABLE("     "), BeControls.GetUnitSize(BeSizingType.Fit), BeAlignment.Center))), configuration.Selection, configuration.ChildOffsetSize, configuration.AutoScrollToEnd, configuration.ShowBorders, configuration.AutoStartEditing, configuration.HasHeader);
  }

  public static BeTreeGrid GetBeListWithCheckBoxes<T>(
    this IListEvents<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedListLinePresentation<T> getLinePresentation,
    TreeConfiguration configuration,
    string id = "",
    bool joinCheckBoxAndFirstColumn = false)
  {
    return initialList.GetBeList<T>(lifetime, (PresentListLine<T>) ((l, e, c) => BeTreeGridExtensions.Present<T>(l, e, c, getLinePresentation, joinCheckBoxAndFirstColumn)), BeTreeGridExtensions.BeListWithCheckboxesConfiguration(configuration, joinCheckBoxAndFirstColumn), id);
  }

  private static List<BeControl> Present<T>(
    Lifetime lt,
    T element,
    ListNodeProperties listNodeProperties,
    BeTreeGridExtensions.CheckedListLinePresentation<T> getLinePresentation,
    bool joinCheckBoxAndFirstColumn = false)
  {
    CheckBoxListNodeProperties nodeProperties = new CheckBoxListNodeProperties()
    {
      ListNodeProperties = listNodeProperties
    };
    List<BeControl> source = getLinePresentation(lt, element, nodeProperties);
    BeControl parent = source.FirstOrDefault<BeControl>();
    BeCheckbox beCheckBox;
    if (joinCheckBoxAndFirstColumn && parent.Descendants<BeAbstractText>().FirstOrDefault<BeAbstractText>() != null)
    {
      BeAbstractText text = parent.Descendants<BeAbstractText>().FirstOrDefault<BeAbstractText>();
      beCheckBox = ((IProperty<bool>) nodeProperties.Included).GetBeCheckBox(lt, text);
      source.Remove(parent);
    }
    else
      beCheckBox = ((IProperty<bool>) nodeProperties.Included).GetBeCheckBox(lt, string.Empty);
    beCheckBox.ControlId.Value = "";
    listNodeProperties.Enabled.FlowIntoRd<bool>(lt, beCheckBox.Enabled);
    return source.Prepend<BeControl>((BeControl) beCheckBox).ToList<BeControl>();
  }

  public static BeTreeGrid GetBeTreeWithCheckBoxes<T>(
    this IEnumerable<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedTreeLinePresentation<T> getLinePresentation,
    Func<T, IEnumerable<T>> getChildren,
    TreeConfiguration configuration,
    string id = "")
  {
    return initialList.GetBeTreeWithCheckBoxes<T>(lifetime, getLinePresentation, (Func<T, IListEvents<T>>) (t => getChildren(t).ToListEvents<T>("ListEvents." + id)), configuration, id);
  }

  public static BeTreeGrid GetBeTreeWithCheckBoxes<T>(
    this IListEvents<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedTreeLinePresentation<T> getLinePresentation,
    Func<T, IEnumerable<T>> getChildren,
    TreeConfiguration configuration,
    string id = "")
  {
    return initialList.GetBeTreeWithCheckBoxes<T>(lifetime, getLinePresentation, (Func<T, IListEvents<T>>) (t => getChildren(t).ToListEvents<T>("ListEvents." + id)), configuration, id);
  }

  public static BeTreeGrid GetBeTreeWithCheckBoxes<T>(
    this IEnumerable<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedTreeLinePresentation<T> getLinePresentation,
    Func<T, IEnumerable<T>> getChildren,
    TreeConfiguration configuration,
    TreeCheckBehavior checkBehavior,
    string id = "")
  {
    return initialList.ToListEvents<T>("TreeWithCheckBoxes.InitialList").GetBeTreeWithCheckBoxes<T>(lifetime, getLinePresentation, (Func<T, IListEvents<T>>) (t => getChildren(t).ToListEvents<T>("ListEvents." + id)), configuration, checkBehavior, id);
  }

  [CoveredInTest]
  public static BeTreeGrid GetBeTreeWithCheckBoxes<T>(
    this IEnumerable<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedTreeLinePresentation<T> getLinePresentation,
    Func<T, IListEvents<T>> getChildren,
    TreeConfiguration configuration,
    string id = "TreeWithCheckBoxes.InitialList")
  {
    return initialList.ToListEvents<T>("TreeWithCheckBoxes.InitialList").GetBeTreeWithCheckBoxes<T>(lifetime, getLinePresentation, getChildren, configuration, id);
  }

  [CoveredInTest]
  public static BeTreeGrid GetBeTreeWithCheckBoxes<T>(
    this IEnumerable<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedTreeLinePresentation<T> getLinePresentation,
    Func<T, IListEvents<T>> getChildren,
    TreeConfiguration configuration,
    TreeCheckBehavior checkBehavior,
    string id = "TreeWithCheckBoxes.InitialList")
  {
    return initialList.ToListEvents<T>("TreeWithCheckBoxes.InitialList").GetBeTreeWithCheckBoxes<T>(lifetime, getLinePresentation, getChildren, configuration, checkBehavior, id);
  }

  [CoveredInTest]
  public static BeTreeGrid GetBeTreeWithCheckBoxes<T>(
    this IListEvents<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedTreeLinePresentation<T> getLinePresentation,
    Func<T, IListEvents<T>> getChildren,
    TreeConfiguration configuration,
    string id = "TreeWithCheckBoxes.InitialList")
  {
    return initialList.GetBeTreeWithCheckBoxes<T>(lifetime, getLinePresentation, getChildren, configuration, TreeCheckBehavior.UncheckParentOnAllChildrenUnchecked, id);
  }

  [CoveredInTest]
  public static BeTreeGrid GetBeTreeWithCheckBoxes<T>(
    this IListEvents<T> initialList,
    Lifetime lifetime,
    BeTreeGridExtensions.CheckedTreeLinePresentation<T> getLinePresentation,
    Func<T, IListEvents<T>> getChildren,
    TreeConfiguration configuration,
    TreeCheckBehavior checkBehavior,
    string id = "TreeWithCheckBoxes.InitialList")
  {
    ListEvents<BeTreeGridExtensions.ElementWithCheckBox<T>> elements = new ListEvents<BeTreeGridExtensions.ElementWithCheckBox<T>>(lifetime, id);
    configuration.NodeConverter = (Func<object, object>) (o => (object) (o as BeTreeGridExtensions.ElementWithCheckBox<T>).Value);
    ((IReadonlyListEvents<T>) initialList).AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (args =>
    {
      AddRemove action = ((AddRemoveEventArgs<T>) args).Action;
      if (action != null)
      {
        if (action != 1)
          throw new ArgumentOutOfRangeException();
        BeTreeGridExtensions.ElementWithCheckBox<T> elementWithCheckBox = ((IEnumerable<BeTreeGridExtensions.ElementWithCheckBox<T>>) elements).FirstOrDefault<BeTreeGridExtensions.ElementWithCheckBox<T>>((Func<BeTreeGridExtensions.ElementWithCheckBox<T>, bool>) (e => e.Value.Equals((object) ((EventArgs<T>) args).Value)));
        if (elementWithCheckBox == null)
          return;
        ((CollectionEvents<BeTreeGridExtensions.ElementWithCheckBox<T>>) elements).Remove(elementWithCheckBox);
      }
      else
        elements.Insert(args.Index, new BeTreeGridExtensions.ElementWithCheckBox<T>(((EventArgs<T>) args).Value, new bool?(false)));
    }));
    return ((IListEvents<BeTreeGridExtensions.ElementWithCheckBox<T>>) elements).GetBeTree<BeTreeGridExtensions.ElementWithCheckBox<T>>(lifetime, new PresentTreeLine<BeTreeGridExtensions.ElementWithCheckBox<T>>(Present), (Func<BeTreeGridExtensions.ElementWithCheckBox<T>, IListEvents<BeTreeGridExtensions.ElementWithCheckBox<T>>>) (e => e.Children), configuration, id);

    List<BeControl> Present(
      Lifetime nodeLifetime,
      BeTreeGridExtensions.ElementWithCheckBox<T> element,
      ListNodeProperties listNodeProperties,
      TreeNodeProperties treeNodeProperties)
    {
      CheckBoxTreeNodeProperties checkBoxTreeNodeProperties = new CheckBoxTreeNodeProperties(listNodeProperties);
      element.InitChildren(getChildren, nodeLifetime, checkBehavior);
      BeCheckbox checkBox = BeControls.GetCheckBox(string.Empty, "IsIncluded", new Lifetime());
      checkBox.IsThreeState.Value = true;
      BeLocalCookie backendCookie = new BeLocalCookie();
      IPropertySignalEx.Advise_NoAcknowledgement<bool?>(checkBoxTreeNodeProperties.Included.Change, nodeLifetime, (Action<PropertyChangedEventArgs<bool?>>) (v =>
      {
        string updateFrom = "backend";
        LogWithLevel? nullable = LogEx.Trace((ILog) BeTreeGridExtensions.ourLogger);
        ref LogWithLevel? local = ref nullable;
        if (local.HasValue)
        {
          LogWithLevel valueOrDefault = local.GetValueOrDefault();
          ((LogWithLevel) ref valueOrDefault).Log($"{updateFrom} valueChange: {element}, newValue: {v.New}");
        }
        if (!v.HasNew || !v.New.HasValue)
          return;
        Assertion.Assert(v.New.HasValue, "v.New != null");
        BeTreeGridExtensions.UpdateIsIncluded<T>(backendCookie, updateFrom, element, v.New.Value);
      }));
      BeLocalCookie frontendCookie = new BeLocalCookie();
      ((IReadonlyProperty<bool?>) checkBox.Property).Change.Advise(nodeLifetime, (Action<bool?>) (v =>
      {
        string updateFrom = "frontend";
        LogWithLevel? nullable = LogEx.Trace((ILog) BeTreeGridExtensions.ourLogger);
        ref LogWithLevel? local = ref nullable;
        if (local.HasValue)
        {
          LogWithLevel valueOrDefault = local.GetValueOrDefault();
          ((LogWithLevel) ref valueOrDefault).Log($"{updateFrom} valueChange: {element}, newValue: {v}");
        }
        if (!v.HasValue)
          return;
        BeTreeGridExtensions.UpdateIsIncluded<T>(frontendCookie, updateFrom, element, v.Value);
      }));
      BeLocalCookie localCookie = new BeLocalCookie();
      IPropertySignalEx.Advise_HasNew<bool?>(element.IsIncluded.Change, nodeLifetime, (Action<PropertyChangedEventArgs<bool?>>) (v =>
      {
        string str = "model";
        LogWithLevel? nullable1 = LogEx.Trace((ILog) BeTreeGridExtensions.ourLogger);
        ref LogWithLevel? local = ref nullable1;
        if (local.HasValue)
        {
          LogWithLevel valueOrDefault = local.GetValueOrDefault();
          ((LogWithLevel) ref valueOrDefault).Log($"{str} valueChange: {element}, newValue: {v.New}");
        }
        localCookie.Execute((Action) (() =>
        {
          checkBoxTreeNodeProperties.Included.Value = v.New;
          if (((IReadonlyProperty<bool?>) checkBox.Property).Maybe.HasValue && checkBox.Property.Value.HasValue)
          {
            int num3 = checkBox.Property.Value.Value ? 1 : 0;
            bool? nullable2 = v.New;
            int num4 = nullable2.GetValueOrDefault() ? 1 : 0;
            if (num3 == num4 & nullable2.HasValue)
              return;
          }
          checkBox.Property.Value = v.New;
        }));
      }));
      BeGrid emptyGrid = BeControls.GetEmptyGrid(GridOrientation.Horizontal);
      emptyGrid.AddElement((BeControl) checkBox);
      List<BeControl> source = getLinePresentation(nodeLifetime, element.Value, checkBoxTreeNodeProperties, treeNodeProperties);
      element.IsIncluded.Value = checkBoxTreeNodeProperties.Included.Value;
      checkBox.Property.Value = checkBoxTreeNodeProperties.Included.Value;
      emptyGrid.AddElement(source.First<BeControl>(), BeSizingType.Fill);
      checkBoxTreeNodeProperties.ListNodeProperties.Enabled.FlowIntoRd<bool>(nodeLifetime, checkBox.Enabled);
      return source.Skip<BeControl>(1).Prepend<BeControl>((BeControl) emptyGrid).ToList<BeControl>();
    }
  }

  private static void UpdateIsIncluded<T>(
    BeLocalCookie localCookie,
    string updateFrom,
    BeTreeGridExtensions.ElementWithCheckBox<T> element,
    bool v)
  {
    localCookie.Execute((Action) (() =>
    {
      LogWithLevel? nullable = LogEx.Trace((ILog) BeTreeGridExtensions.ourLogger);
      ref LogWithLevel? local = ref nullable;
      if (local.HasValue)
      {
        LogWithLevel valueOrDefault = local.GetValueOrDefault();
        ((LogWithLevel) ref valueOrDefault).Log($"{updateFrom} valueChange, firing to model: {v}");
      }
      element.IsIncluded.Value = new bool?(v);
    }));
  }

  [CoveredInTest]
  public static BeToolbar GetBeSingleSelectionListWithToolbar<T>(
    this IProperty<T> resultProperty,
    IListEvents<T> initialList,
    Lifetime lifetime,
    PresentListLine<T> presentLine,
    IIconHost iconHost,
    string[] columnsAndSizes = null,
    bool hasHeader = true,
    BeDock dock = BeDock.TOP,
    string toolbarID = null,
    BeBackendContextMenu contextMenu = null,
    BeEmptyText emptyText = null)
  {
    BeTreeGrid singleSelectionBeList = resultProperty.GetSingleSelectionBeList<T>(initialList, lifetime, presentLine, columnsAndSizes, hasHeader, contextMenu);
    if (emptyText != null)
      singleSelectionBeList.EmptyText.Value = emptyText;
    TreeGridActionData<T> treeGridActionData = new TreeGridActionData<T>(resultProperty, initialList, lifetime, iconHost, (BeControl) singleSelectionBeList);
    BeToolbar control = singleSelectionBeList.InToolbar(toolbarID, dock);
    control.Enabled.BindRd<bool>(lifetime, singleSelectionBeList.Enabled);
    control.Extend<TreeGridActionData<T>>(treeGridActionData);
    return control;
  }

  public static BeToolbar WithToolbar(BeTreeGrid tree, BeDock dock = BeDock.TOP, string toolbarID = null)
  {
    return tree.InToolbar(toolbarID, dock);
  }

  public static BeControl WithAdvancedSearchToolbar(
    this BeTreeGrid tree,
    Lifetime lifetime,
    BeAdvancedSearchData data,
    IIconHost iconHost,
    BeBehaviorControl behaviorControlTree,
    IProperty<bool> toolbarVisible = null,
    BeDock dock = BeDock.TOP,
    string toolbarID = null)
  {
    BeGrid emptyGrid = BeControls.GetEmptyGrid(GridOrientation.Horizontal, BeMarginType.None);
    BeSearchBox searchBox = BeControls.GetSearchBox(lifetime, (IProperty<string>) data.SearchTextProperty, Place.Default);
    BePredefinedShortcutListener shortcutListener1 = new BePredefinedShortcutListener(BeCommonBehavior.SEARCH);
    ((ISource<BeData>) shortcutListener1.Reaction).Advise(lifetime, (Action<BeData>) (_ => ReactiveEx.Fire(searchBox.Focus)));
    ((IReadonlyProperty<string>) searchBox.Text).Change.Advise(lifetime, (Action<string>) (s =>
    {
      data.HighlightedIndexIndex = 0;
      if (((CollectionEvents<int>) data.HighlightedIndices).Count <= 0)
        return;
      data.PrevSignal.Fire(data.HighlightedIndices[0]);
    }));
    ((ICollection<BeActionListener>) behaviorControlTree.Behavior).Add((BeActionListener) shortcutListener1);
    BeBehaviorControl control = new BeBehaviorControl((BeControl) searchBox);
    BePredefinedShortcutListener shortcutListener2 = new BePredefinedShortcutListener(BeCommonBehavior.UP);
    ((ISource<BeData>) shortcutListener2.Reaction).Advise(lifetime, (Action<BeData>) (_ =>
    {
      if (data.HighlightedIndexIndex <= 0)
        return;
      data.PrevSignal.Fire(data.HighlightedIndices[--data.HighlightedIndexIndex]);
    }));
    emptyGrid.AddElement((BeControl) control, BeSizingType.Fill);
    BePredefinedShortcutListener shortcutListener3 = new BePredefinedShortcutListener(BeCommonBehavior.DOWN);
    ((ISource<BeData>) shortcutListener3.Reaction).Advise(lifetime, (Action<BeData>) (_ =>
    {
      if (data.HighlightedIndexIndex >= ((CollectionEvents<int>) data.HighlightedIndices).Count - 1)
        return;
      data.NextSignal.Fire(data.HighlightedIndices[++data.HighlightedIndexIndex]);
    }));
    ((ICollection<BeActionListener>) control.Behavior).Add((BeActionListener) shortcutListener2);
    ((ICollection<BeActionListener>) control.Behavior).Add((BeActionListener) shortcutListener3);
    emptyGrid.Visible.Value = ControlVisibility.Visible;
    return (BeControl) BeControls.GetEmptyGrid(intercellSpacing: BeMarginType.None).AddElement((BeControl) emptyGrid, alignment: BeAlignment.Stretch).AddElement((BeControl) behaviorControlTree, BeSizingType.Fill);
  }

  public delegate List<BeControl> CheckedListLinePresentation<in T>(
    Lifetime lifetime,
    T element,
    CheckBoxListNodeProperties nodeProperties);

  public delegate BeControl ListColumnPresentation<in T>(
    Lifetime lifetime,
    T element,
    ListNodeProperties nodeProperties);

  public delegate BeControl TreeColumnPresentation<in T>(
    Lifetime lifetime,
    T element,
    ListNodeProperties nodeProperties,
    TreeNodeProperties properties);

  private class ElementWithCheckBox<T>
  {
    public IProperty<bool?> IsIncluded { get; }

    public T Value { get; }

    public IListEvents<BeTreeGridExtensions.ElementWithCheckBox<T>> Children { get; }

    public ElementWithCheckBox(T value, bool? isIncluded)
    {
      this.Value = value;
      this.Children = (IListEvents<BeTreeGridExtensions.ElementWithCheckBox<T>>) new ListEvents<BeTreeGridExtensions.ElementWithCheckBox<T>>("ElementWithCheckBox.Children");
      this.IsIncluded = (IProperty<bool?>) new Property<bool?>("ElementWithCheckBox.IsIncluded", isIncluded);
    }

    public override string ToString()
    {
      return $"Value: {this.Value}, IsIncluded: {this.IsIncluded.Value}";
    }

    internal void InitChildren(
      Func<T, IListEvents<T>> getChildren,
      Lifetime lifetime,
      TreeCheckBehavior checkBehavior)
    {
      ((IReadonlyListEvents<T>) getChildren(this.Value)).AddRemove.Advise(lifetime, (Action<AddRemoveIndexEventArgs<T>>) (addRemove =>
      {
        LogWithLevel? nullable;
        if (((AddRemoveEventArgs<T>) addRemove).IsAdding)
        {
          BeLocalCookie localCookie = new BeLocalCookie();
          BeTreeGridExtensions.ElementWithCheckBox<T> element = new BeTreeGridExtensions.ElementWithCheckBox<T>(((EventArgs<T>) addRemove).Value, this.IsIncluded.Value);
          nullable = LogEx.Trace((ILog) BeTreeGridExtensions.ourLogger);
          ref LogWithLevel? local = ref nullable;
          if (local.HasValue)
          {
            LogWithLevel valueOrDefault = local.GetValueOrDefault();
            ((LogWithLevel) ref valueOrDefault).Log($"into: ({this}) added: ({element})");
          }
          IPropertySignalEx.Advise_NoAcknowledgement<bool?>(this.IsIncluded.Change, lifetime, (Action<PropertyChangedEventArgs<bool?>>) (change => localCookie.Execute((Action) (() =>
          {
            if (!change.HasNew || !change.New.HasValue)
              return;
            element.IsIncluded.Value = change.New;
          }))));
          IPropertySignalEx.Advise_NoAcknowledgement<bool?>(element.IsIncluded.Change, lifetime, (Action<PropertyChangedEventArgs<bool?>>) (change => localCookie.Execute((Action) (() =>
          {
            if (!change.HasNew)
              return;
            this.IsIncluded.Value = this.CalculateIsIncluded(checkBehavior);
          }))));
          ((ICollection<BeTreeGridExtensions.ElementWithCheckBox<T>>) this.Children).Add(element);
        }
        if (!((AddRemoveEventArgs<T>) addRemove).IsRemoving)
          return;
        BeTreeGridExtensions.ElementWithCheckBox<T> elementWithCheckBox = ((IEnumerable<BeTreeGridExtensions.ElementWithCheckBox<T>>) this.Children).FirstOrDefault<BeTreeGridExtensions.ElementWithCheckBox<T>>((Func<BeTreeGridExtensions.ElementWithCheckBox<T>, bool>) (c => ((EventArgs<T>) addRemove).Value.Equals((object) c.Value)));
        nullable = LogEx.Trace((ILog) BeTreeGridExtensions.ourLogger);
        ref LogWithLevel? local1 = ref nullable;
        if (local1.HasValue)
        {
          LogWithLevel valueOrDefault = local1.GetValueOrDefault();
          ((LogWithLevel) ref valueOrDefault).Log($"from: ({this}) removed: ({elementWithCheckBox})");
        }
        ((ICollection<BeTreeGridExtensions.ElementWithCheckBox<T>>) this.Children).Remove(elementWithCheckBox);
        this.IsIncluded.Value = this.CalculateIsIncluded(checkBehavior);
      }));
    }

    private bool? CalculateIsIncluded(TreeCheckBehavior checkBehavior)
    {
      int count = ((ICollectionEvents<BeTreeGridExtensions.ElementWithCheckBox<T>>) this.Children).Count;
      int num1 = 0;
      int num2 = 0;
      foreach (BeTreeGridExtensions.ElementWithCheckBox<T> child in (IEnumerable<BeTreeGridExtensions.ElementWithCheckBox<T>>) this.Children)
      {
        bool? nullable = child.IsIncluded.Value;
        if (nullable.HasValue)
        {
          if (nullable.GetValueOrDefault())
            ++num1;
        }
        else
          ++num2;
      }
      LogWithLevel? nullable1 = LogEx.Trace((ILog) BeTreeGridExtensions.ourLogger);
      ref LogWithLevel? local = ref nullable1;
      if (local.HasValue)
      {
        LogWithLevel valueOrDefault = local.GetValueOrDefault();
        ((LogWithLevel) ref valueOrDefault).Log($"CalculateIsIncluded {this.Value.ToString()} children count: {count}, " + $"includedChildrenCount: {num1}, nullChildrenCount: {num2}, IsIncluded: {this.IsIncluded.Value}");
      }
      if (count == 0)
        return this.IsIncluded.Value;
      if (num1 == count && (checkBehavior & TreeCheckBehavior.NotCheckParentOnAllChildrenChecked) == TreeCheckBehavior.None)
        return new bool?(true);
      return (checkBehavior & TreeCheckBehavior.UncheckParentOnAllChildrenUnchecked) != TreeCheckBehavior.None && num1 == 0 && num2 == 0 ? new bool?(false) : new bool?();
    }
  }

  public delegate List<BeControl> CheckedTreeLinePresentation<T>(
    Lifetime lifetime,
    T element,
    CheckBoxTreeNodeProperties nodeProperties,
    TreeNodeProperties treeNodeProperties);

  public abstract class DictionaryModel<TKey, TValue>
  {
    protected readonly Lifetime myLifetime;
    [NotNull]
    protected readonly IContextBoundSettingsStore mySmartContext;
    [NotNull]
    protected readonly GroupingEvent mySaveRequested;

    public ListEvents<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry> Entries { get; }

    public IProperty<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry> SelectedEntry { get; }

    protected DictionaryModel(
      [NotNull] Lifetime lifetime,
      [NotNull] GroupingEventHosts hosts,
      [NotNull] IContextBoundSettingsStore smartContext,
      [NotNull] Func<IContextBoundSettingsStore, Func<TKey, TValue, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>, IList<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>> getEntries)
    {
      BeTreeGridExtensions.DictionaryModel<TKey, TValue> dictionaryModel = this;
      this.myLifetime = lifetime;
      this.mySmartContext = smartContext;
      this.mySaveRequested = hosts.CreateEvent(lifetime, this.GetType().Name + ".ValuesChangedGrouped", TimeSpan.FromMilliseconds(100.0), (Rgc) -1, new Action(this.Save));
      this.SelectedEntry = (IProperty<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) new Property<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>(this.GetType().Name + ".SelectedEntry");
      this.Entries = new ListEvents<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>(this.GetType().Name + ".Entries", getEntries(smartContext, (Func<TKey, TValue, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) ((name, value) => new BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry(lifetime, dictionaryModel.mySaveRequested.Incoming, name, value))), false);
    }

    public abstract BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry GetNewEntry();

    public void RemoveSelectedEntry() => this.mySaveRequested.Incoming.Fire();

    protected abstract void Save();

    public abstract class FromIndexed : BeTreeGridExtensions.DictionaryModel<TKey, TValue>
    {
      [NotNull]
      private readonly SettingsIndexedEntry myEntry;

      protected FromIndexed(
        Lifetime lifetime,
        [NotNull] GroupingEventHosts hosts,
        [NotNull] IContextBoundSettingsStore smartContext,
        [NotNull] SettingsIndexedEntry entry)
        : base(lifetime, hosts, smartContext, (Func<IContextBoundSettingsStore, Func<TKey, TValue, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>, IList<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>>) ((store, newEntryConstructor) => (IList<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) smartContext.EnumIndexedValues(entry, (IDictionary<SettingsKey, object>) null).Select<KeyValuePair<object, object>, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>((Func<KeyValuePair<object, object>, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) (p => newEntryConstructor((TKey) p.Key, (TValue) p.Value))).ToList<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>()))
      {
        this.myEntry = Assertion.NotNull<SettingsIndexedEntry>(entry, nameof (entry));
      }

      protected override void Save()
      {
        foreach (KeyValuePair<object, object> keyValuePair in this.mySmartContext.EnumIndexedValues(this.myEntry, (IDictionary<SettingsKey, object>) null).ToList<KeyValuePair<object, object>>())
          this.mySmartContext.RemoveIndexedValue(this.myEntry, keyValuePair.Key, (IDictionary<SettingsKey, object>) null);
        foreach (BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry entry in (CollectionEvents<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) this.Entries)
          this.mySmartContext.SetIndexedValue(this.myEntry, (object) entry.Name.Value, (IDictionary<SettingsKey, object>) null, (object) entry.Value.Value);
      }
    }

    public abstract class FromScalar<TScalarValue> : 
      BeTreeGridExtensions.DictionaryModel<TKey, TValue>
    {
      [NotNull]
      private readonly SettingsScalarEntry myEntry;
      [NotNull]
      private readonly Func<IList<Tuple<TKey, TValue>>, TScalarValue> mySerializer;

      protected FromScalar(
        Lifetime lifetime,
        [NotNull] GroupingEventHosts hosts,
        [NotNull] IContextBoundSettingsStore smartContext,
        [NotNull] SettingsScalarEntry entry,
        [NotNull] Func<TScalarValue, IList<Tuple<TKey, TValue>>> deserializer,
        [NotNull] Func<IList<Tuple<TKey, TValue>>, TScalarValue> serializer)
        : base(lifetime, hosts, smartContext, (Func<IContextBoundSettingsStore, Func<TKey, TValue, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>, IList<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>>) ((_, entryConstructor) => (IList<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) deserializer((TScalarValue) smartContext.GetValue(entry, (IDictionary<SettingsKey, object>) null)).Select<Tuple<TKey, TValue>, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>((Func<Tuple<TKey, TValue>, BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) (v => entryConstructor(v.Item1, v.Item2))).ToList<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>()))
      {
        this.myEntry = entry;
        this.mySerializer = serializer;
      }

      protected override void Save()
      {
        this.mySmartContext.SetValue(this.myEntry, (object) this.mySerializer((IList<Tuple<TKey, TValue>>) ((IEnumerable<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry>) this.Entries).Select<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry, Tuple<TKey, TValue>>((Func<BeTreeGridExtensions.DictionaryModel<TKey, TValue>.Entry, Tuple<TKey, TValue>>) (x => Tuple.Create<TKey, TValue>(x.Name.Value, x.Value.Value))).ToList<Tuple<TKey, TValue>>()), (IDictionary<SettingsKey, object>) null);
      }
    }

    public class Entry
    {
      public IProperty<TKey> Name { get; }

      public IProperty<TValue> Value { get; }

      public Entry(
        Lifetime lifetime,
        [NotNull] ISimpleSignal saveRequested,
        TKey initialKey,
        TValue initialValue)
      {
        this.Name = (IProperty<TKey>) new Property<TKey>("StringDictionaryEntry.Name", initialKey);
        IPropertySignalEx.Advise_NoAcknowledgement<TKey>(this.Name.Change, lifetime, new Action(saveRequested.Fire));
        this.Value = (IProperty<TValue>) new Property<TValue>("StringDictionaryEntry.Value", initialValue);
        IPropertySignalEx.Advise_NoAcknowledgement<TValue>(this.Value.Change, lifetime, new Action(saveRequested.Fire));
      }
    }
  }
}
