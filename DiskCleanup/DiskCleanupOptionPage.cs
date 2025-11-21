// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.DiskCleanup.DiskCleanupOptionPage
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DiskCleanup;
using JetBrains.Application.I18n;
using JetBrains.Application.Settings;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Options;
using JetBrains.Application.UI.Options.OptionsDialog;
using JetBrains.Application.UI.Options.OptionsDialog.SimpleOptions;
using JetBrains.DataFlow;
using JetBrains.IDE.UI;
using JetBrains.IDE.UI.Extensions;
using JetBrains.IDE.UI.Extensions.Properties;
using JetBrains.IDE.UI.Options;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Threading;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

#nullable disable
namespace JetBrains.IDE.DiskCleanup;

[OptionsPage("DiskCleanupOptionPagePagePID", "Disk Cleanup", typeof (JetBrains.Application.UI.Icons.CommonThemedIcons.CommonThemedIcons.Cleanup))]
public class DiskCleanupOptionPage : BeSimpleOptionsPage
{
  public const string PID = "DiskCleanupOptionPagePagePID";

  public DiskCleanupOptionPage(
    Lifetime lifetime,
    TimeoutDiskCleanup diskCleanup,
    IThreading threading,
    ActionGroupHost actionGroupHost,
    IIconHost iconHost,
    OptionsPageContext optionsPageContext,
    OptionsSettingsSmartContext optionsSettingsSmartContext)
    : base(lifetime, optionsPageContext, optionsSettingsSmartContext, true)
  {
    this.AddKeyword("Clear");
    this.AddKeyword("Remove");
    this.AddKeyword("Folder");
    this.AddKeyword("Directory");
    this.AddText(JetBrains.IDE.Resources.Strings.TemporaryFilesAndLocationsToCleanUp_Text_Text);
    this.AddHeader(JetBrains.IDE.Resources.Strings.FilesAndFoldersToClean_Header_Text);
    this.AddText(JetBrains.IDE.Resources.Strings.SpecifyPathTemplatesForTemporaryFiles_Text_Text);
    this.AddText(JetBrains.IDE.Resources.Strings.FilesInTheMatchingDirectoriesAreConsideredOutdtated_Text_Text);
    Property<bool> cleanupEnabledProperty = new Property<bool>(lifetime, "CleanupEnabled", true);
    Property<string> cleanupResultProperty = new Property<string>(lifetime, "CleanupResult", string.Empty);
    OptionsTableConfiguration<DiskCleanupSettingsKey, string, PathCleanupEntry> configuration = new OptionsTableConfiguration<DiskCleanupSettingsKey, string, PathCleanupEntry>("", new PathCleanupEntry(JetBrains.IDE.Resources.Strings.TempFolder_Text, TimeSpan.FromDays(7.0))).AddStringColumnFromKey(JetBrains.IDE.Resources.Strings.PathTemplates_StringColumnFromKey_Text, BeSizingType.Fill, (Func<string, string>) (_ => LocalizedStringExtensions.NON_LOCALIZABLE(_)), (Func<string, string>) (_ => _)).AddColumn(JetBrains.IDE.Resources.Strings.OutdatedAfterDays_Column_Text, BeSizingType.Fit, (Func<TableEntry<string, PathCleanupEntry>, Lifetime, BeControl>) ((entry, entryLifetime) => (BeControl) entry.Value.SelectTwoWay<PathCleanupEntry, int>(entryLifetime, (Func<PathCleanupEntry, int>) (e => e.ClearAfterTimeout.Days), (Func<int, PathCleanupEntry>) (i => !(TimeSpan.FromDays((double) i) == entry.Value.Value.ClearAfterTimeout) ? new PathCleanupEntry(entry.Value.Value.Description, TimeSpan.FromDays((double) i)) : entry.Value.Value)).GetBeSpinner(entryLifetime, 1, 100, 1))).AddColumn(JetBrains.IDE.Resources.Strings.SpaceOccupied_Column_Text, BeSizingType.Fill, (Func<TableEntry<string, PathCleanupEntry>, Lifetime, BeControl>) ((entry, entryLifetime) =>
    {
      Property<string> clearInfoProperty = new Property<string>("::ClearInfo");
      Property<bool> evaluationRequiredProperty = new Property<bool>(entryLifetime, "EvaluationRequired");
      IPropertyEx.ForEachValue<bool>((IProperty<bool>) evaluationRequiredProperty, entryLifetime, (Action<Lifetime, bool>) ((valueLifetime, b) =>
      {
        clearInfoProperty.Value = JetBrains.IDE.Resources.Strings.Evaluating_Text;
        TimeSpan clearTimeout = entry.Value.Value.ClearAfterTimeout;
        string str = entry.Key.Value;
        TaskEx.NoAwait(((DiskCleanupBase) diskCleanup).CollectAsync(valueLifetime, str).ContinueWith((Action<Task<ICollection<CleanupTarget>>>) (task => ((Lifetime) ref valueLifetime).TryExecute((Action) (() =>
        {
          if (!task.IsCanceled)
          {
            AggregateException exception = task.Exception;
            if ((exception != null ? (ExceptionEx.IsOperationCanceled((Exception) exception) ? 1 : 0) : 0) == 0)
            {
              if (task.IsFaulted)
              {
                if (task.Exception != null)
                  Logger.LogException((Exception) task.Exception);
                clearInfoProperty.Value = JetBrains.IDE.Resources.Strings.ErrorOccurred_Text;
                return;
              }
              ICollection<CleanupTarget> result = task.Result;
              if (CollectionUtil.IsEmpty<CleanupTarget>(result))
              {
                clearInfoProperty.Value = JetBrains.IDE.Resources.Strings.NoMatchingFilesFound_Text;
                return;
              }
              long num3 = result.Select<CleanupTarget, long>((Func<CleanupTarget, long>) (info => ((CleanupTarget) ref info).Size)).Sum();
              DateTime now = DateTime.UtcNow;
              long num4 = result.Where<CleanupTarget>((Func<CleanupTarget, bool>) (info => now - ((CleanupTarget) ref info).LastWriteTimeUtc > clearTimeout)).ToList<CleanupTarget>().Select<CleanupTarget, long>((Func<CleanupTarget, long>) (info => ((CleanupTarget) ref info).Size)).Sum();
              clearInfoProperty.Value = LocalizedStringExtensions.Format(JetBrains.IDE.Resources.Strings._Outdated_Total_Text, new object[2]
              {
                num4 == 0L ? (object) JetBrains.IDE.Resources.Strings.No_Text : (object) LocalizedStringExtensions.StrFormatByteSize(num4),
                (object) LocalizedStringExtensions.StrFormatByteSize(num3)
              });
              return;
            }
          }
          clearInfoProperty.Value = JetBrains.IDE.Resources.Strings.Interrupted_Text;
        }), false)), Lifetime.op_Implicit(lifetime), TaskContinuationOptions.None, (TaskScheduler) threading.Dispatcher.AsTaskScheduler));
      }));
      IPropertyEx.ForEachValue<string>(entry.Key, entryLifetime, (Action<Lifetime, string>) ((pathPatternLifetime, pathPattern) => evaluationRequiredProperty.Value = !evaluationRequiredProperty.Value));
      IPropertyEx.ForEachValue<PathCleanupEntry>(entry.Value, entryLifetime, (Action<Lifetime, PathCleanupEntry>) ((valueLifetime, value) => evaluationRequiredProperty.Value = !evaluationRequiredProperty.Value));
      IPropertyEx.WhenTrue((IProperty<bool>) cleanupEnabledProperty, entryLifetime, (Action<Lifetime>) (trueLifetime => evaluationRequiredProperty.Value = !evaluationRequiredProperty.Value));
      return (BeControl) ((IProperty<string>) clearInfoProperty).GetBeLabel(entryLifetime);
    })).AddColumn(JetBrains.IDE.Resources.Strings.Description_Column_Text, BeSizingType.Fill, (Func<TableEntry<string, PathCleanupEntry>, Lifetime, BeControl>) ((entry, entryLifetime) => (BeControl) entry.Value.SelectTwoWay<PathCleanupEntry, string>(entryLifetime, (Func<PathCleanupEntry, string>) (e => e.Description), (Func<string, PathCleanupEntry>) (s => !(s == entry.Value.Value.Description) ? new PathCleanupEntry(LocalizedStringExtensions.NON_LOCALIZABLE(s), entry.Value.Value.ClearAfterTimeout) : entry.Value.Value)).GetBeTextBox(entryLifetime))).AddAddRemoveButtons();
    this.AddTableOption<DiskCleanupSettingsKey, string, PathCleanupEntry>((Expression<Func<DiskCleanupSettingsKey, IIndexedEntry<string, PathCleanupEntry>>>) (s => s.PathsToClean), configuration, iconHost);
    this.AddHeader(JetBrains.IDE.Resources.Strings.ManualCleanup_Header_Text);
    BeButton button1 = BeControls.GetButton(JetBrains.IDE.Resources.Strings.CleanUpO_utdatedSelected_Button_Text, lifetime, (Action) (() =>
    {
      Pair<string, TimeSpan>[] pathsToClean = new Pair<string, TimeSpan>[1]
      {
        Pair.Of<string, TimeSpan>(configuration.SelectedEntry.Value.Key.Value, configuration.SelectedEntry.Value.Value.Value.ClearAfterTimeout)
      };
      DiskCleanupOptionPage.PerformCleanup(lifetime, diskCleanup, (IProperty<bool>) cleanupEnabledProperty, (IProperty<string>) cleanupResultProperty, threading, (IList<Pair<string, TimeSpan>>) pathsToClean);
    }));
    this.AddBinding<bool>((BeControl) button1, (BindingStyle) 0, (IProperty<bool>) cleanupEnabledProperty, (Func<bool, object>) (b => (object) true.Equals(b)));
    BeButton button2 = BeControls.GetButton(JetBrains.IDE.Resources.Strings.CleanUpAll_Selected_Button_Text, lifetime, (Action) (() =>
    {
      Pair<string, TimeSpan>[] pathsToClean = new Pair<string, TimeSpan>[1]
      {
        Pair.Of<string, TimeSpan>(configuration.SelectedEntry.Value.Key.Value, TimeSpan.Zero)
      };
      DiskCleanupOptionPage.PerformCleanup(lifetime, diskCleanup, (IProperty<bool>) cleanupEnabledProperty, (IProperty<string>) cleanupResultProperty, threading, (IList<Pair<string, TimeSpan>>) pathsToClean);
    }));
    this.AddBinding<bool>((BeControl) button2, (BindingStyle) 0, (IProperty<bool>) cleanupEnabledProperty, (Func<bool, object>) (b => (object) true.Equals(b)));
    BeButton button3 = BeControls.GetButton(JetBrains.IDE.Resources.Strings.Delete_Outdated_Button_Text, lifetime, (Action) (() => DiskCleanupOptionPage.PerformCleanup(lifetime, diskCleanup, (IProperty<bool>) cleanupEnabledProperty, (IProperty<string>) cleanupResultProperty, threading, DiskCleanupEx.ReadDiskCleanupPathPatterns((IContextBoundSettingsStore) optionsSettingsSmartContext, false))));
    this.AddBinding<bool>((BeControl) button3, (BindingStyle) 0, (IProperty<bool>) cleanupEnabledProperty, (Func<bool, object>) (b => (object) true.Equals(b)));
    BeButton button4 = BeControls.GetButton(JetBrains.IDE.Resources.Strings.Delete_All_Button_Text, this.Lifetime, (Action) (() => DiskCleanupOptionPage.PerformCleanup(lifetime, diskCleanup, (IProperty<bool>) cleanupEnabledProperty, (IProperty<string>) cleanupResultProperty, threading, DiskCleanupEx.ReadDiskCleanupPathPatterns((IContextBoundSettingsStore) optionsSettingsSmartContext, true))));
    this.AddBinding<bool>((BeControl) button4, (BindingStyle) 0, (IProperty<bool>) cleanupEnabledProperty, (Func<bool, object>) (b => (object) true.Equals(b)));
    this.AddControl((BeControl) BeControls.GetSpanGrid("auto, *").AddColumnElementsToNewRow(BeSizingType.Fit, true, (BeControl) button1, (BeControl) JetBrains.IDE.Resources.Strings.CleanUpSelectedLocationAccordingToThe_Text.GetBeLabel()).AddColumnElementsToNewRow(BeSizingType.Fit, true, (BeControl) button2, (BeControl) JetBrains.IDE.Resources.Strings.DeleteEverythingInTheSelectedLocation_Text.GetBeLabel()).AddColumnElementsToNewRow(BeSizingType.Fit, true, (BeControl) button3, (BeControl) JetBrains.IDE.Resources.Strings.CleanUpEachLocationAccordingToTheir_Text.GetBeLabel()).AddColumnElementsToNewRow(BeSizingType.Fit, true, (BeControl) button4, (BeControl) JetBrains.IDE.Resources.Strings.DeleteEverythingInEveryLocationIgnore_Text.GetBeLabel()));
    this.AddControl((BeControl) ((IProperty<string>) cleanupResultProperty).GetBeLabel(lifetime));
    this.AddHeader(JetBrains.IDE.Resources.Strings.AutomaticCleanup_Header_Text);
    this.AddBoolOption<DiskCleanupSettingsKey>((Expression<Func<DiskCleanupSettingsKey, bool>>) (s => s.IsAutomaticCleanupAllowed), JetBrains.UI.RichText.RichText.op_Implicit(JetBrains.IDE.Resources.Strings._PerformCleanupPeriodically_BoolOption_Text));
    using (this.Indent())
      this.AddBinding<DiskCleanupSettingsKey, bool>(this.AddIntOption<DiskCleanupSettingsKey, TimeSpan>((Expression<Func<DiskCleanupSettingsKey, TimeSpan>>) (s => s.BetweenRunsTimeout), JetBrains.IDE.Resources.Strings._DaysBetweenAutomaticCleanups_IntOption_Text, (Func<TimeSpan, int>) (span => span.Days), (Func<int, TimeSpan>) (i => TimeSpan.FromDays((double) i)), maxValue: 100, postfixText: JetBrains.IDE.Resources.Strings.Days_Postfix_Text), (BindingStyle) 0, (Expression<Func<DiskCleanupSettingsKey, bool>>) (s => s.IsAutomaticCleanupAllowed), (Func<bool, object>) (b => (object) b));
  }

  private static void PerformCleanup(
    Lifetime lifetime,
    TimeoutDiskCleanup diskCleanup,
    IProperty<bool> isCleanupEnabledProperty,
    IProperty<string> cleanupResultProperty,
    IThreading threading,
    IList<Pair<string, TimeSpan>> pathsToClean)
  {
    isCleanupEnabledProperty.Value = false;
    cleanupResultProperty.Value = JetBrains.IDE.Resources.Strings.RunningCleanup_Result_Text;
    diskCleanup.PerformCleanupWithTimeout(lifetime, pathsToClean).ContinueWith((Action<Task<DiskCleanupResult>>) (task =>
    {
      if (!task.IsCanceled)
      {
        AggregateException exception = task.Exception;
        if ((exception != null ? (ExceptionEx.IsOperationCanceled((Exception) exception) ? 1 : 0) : 0) == 0)
        {
          if (task.IsFaulted)
          {
            cleanupResultProperty.Value = JetBrains.IDE.Resources.Strings.CleanupFailed_Result_Text;
            goto label_6;
          }
          cleanupResultProperty.Value = LocalizedStringExtensions.Format(JetBrains.IDE.Resources.Strings._Cleared_Result_Text, new object[1]
          {
            (object) LocalizedStringExtensions.StrFormatByteSize(task.Result.CleanedSize)
          });
          goto label_6;
        }
      }
      cleanupResultProperty.Value = JetBrains.IDE.Resources.Strings.CleanupInterrupted_Result_Text;
label_6:
      isCleanupEnabledProperty.Value = true;
    }), Lifetime.op_Implicit(lifetime), TaskContinuationOptions.None, (TaskScheduler) threading.Dispatcher.AsTaskScheduler);
  }
}
