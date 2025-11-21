// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Resources.Strings
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.I18n;
using JetBrains.Application.I18n.Plurals;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

#nullable disable
namespace JetBrains.IDE.Resources;

[DebuggerNonUserCode]
[CompilerGenerated]
public static class Strings
{
  private static readonly ILogger ourLog = Logger.GetLogger("JetBrains.IDE.Resources.Strings");
  private static Lazy<JetResourceManager> ourResourceManager = (Lazy<JetResourceManager>) null;

  static Strings()
  {
    CultureContextComponent.Instance.Change.Advise(Lifetime.Eternal, (Action<PropertyChangedEventArgs<CultureContextComponent>>) (args =>
    {
      CultureContextComponent instance = args.HasNew ? args.New : (CultureContextComponent) null;
      if (instance != null)
      {
        // ISSUE: reference to a compiler-generated field
        Strings.ourResourceManager = new Lazy<JetResourceManager>((Func<JetResourceManager>) (() => instance.CreateResourceManager("JetBrains.IDE.Resources.Strings", typeof (Strings).Assembly)));
      }
      else
      {
        // ISSUE: reference to a compiler-generated field
        Strings.ourResourceManager = (Lazy<JetResourceManager>) null;
      }
    }));
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  public static JetResourceManager ResourceManager
  {
    get
    {
      Lazy<JetResourceManager> resourceManager = Strings.ourResourceManager;
      return resourceManager == null ? (JetResourceManager) ErrorJetResourceManager.Instance : resourceManager.Value;
    }
  }

  public static string Choice(string format, params object[] args)
  {
    ChoiceFormatter choiceFormatter = Strings.ResourceManager.ChoiceFormatter;
    return choiceFormatter == null ? "???" : string.Format((IFormatProvider) choiceFormatter, format, args);
  }

  public static string ActionBarActionGroupText
  {
    get => Strings.ResourceManager.GetString(nameof (ActionBarActionGroupText), (CultureInfo) null);
  }

  public static string AnalyzeProjectReferenceProblemsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (AnalyzeProjectReferenceProblemsActionText), (CultureInfo) null);
    }
  }

  public static string CollectGarbageActionText
  {
    get => Strings.ResourceManager.GetString(nameof (CollectGarbageActionText), (CultureInfo) null);
  }

  public static string CompactLOHActionText
  {
    get => Strings.ResourceManager.GetString(nameof (CompactLOHActionText), (CultureInfo) null);
  }

  public static string ConfiguresFeatureSuggestionSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ConfiguresFeatureSuggestionSettingDescription), (CultureInfo) null);
    }
  }

  public static string DiskCleanupOptionPageTitle
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DiskCleanupOptionPageTitle), (CultureInfo) null);
    }
  }

  public static string DumpAllTargetFrameworkScopesActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpAllTargetFrameworkScopesActionText), (CultureInfo) null);
    }
  }

  public static string DumpAppDomainInformationActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpAppDomainInformationActionText), (CultureInfo) null);
    }
  }

  public static string DumpChangeManagerActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpChangeManagerActionText), (CultureInfo) null);
    }
  }

  public static string DumpCurrentProjectsProjectModelActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpCurrentProjectsProjectModelActionText), (CultureInfo) null);
    }
  }

  public static string DumpDocumentMarkupActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpDocumentMarkupActionText), (CultureInfo) null);
    }
  }

  public static string DumpFileSystemPathInterningStatsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpFileSystemPathInterningStatsActionText), (CultureInfo) null);
    }
  }

  public static string DumpFileSystemTrackerActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpFileSystemTrackerActionText), (CultureInfo) null);
    }
  }

  public static string DumpInstalledPackagesActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpInstalledPackagesActionText), (CultureInfo) null);
    }
  }

  public static string DumpLevelDbMapsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpLevelDbMapsActionText), (CultureInfo) null);
    }
  }

  public static string DumpLevelDbMapsStatsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpLevelDbMapsStatsActionText), (CultureInfo) null);
    }
  }

  public static string DumpMsbuildDataActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpMsbuildDataActionText), (CultureInfo) null);
    }
  }

  public static string DumpNonBlittableStructsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNonBlittableStructsActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetActionGroupText
  {
    get => Strings.ResourceManager.GetString(nameof (DumpNuGetActionGroupText), (CultureInfo) null);
  }

  public static string DumpNuGetConfigWatcherActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetConfigWatcherActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetContentFileStorageActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetContentFileStorageActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetIconLoaderActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetIconLoaderActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetNuGetFolderManagerActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetNuGetFolderManagerActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetNuGetLockFileTrackerActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetNuGetLockFileTrackerActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetNuGetPackageUsageTrackerActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetNuGetPackageUsageTrackerActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetNupkgStorageActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetNupkgStorageActionText), (CultureInfo) null);
    }
  }

  public static string DumpNuGetPackageReferenceTrackerActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpNuGetPackageReferenceTrackerActionText), (CultureInfo) null);
    }
  }

  public static string DumpOutputAssembliesActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpOutputAssembliesActionText), (CultureInfo) null);
    }
  }

  public static string DumpPlatformsActionText
  {
    get => Strings.ResourceManager.GetString(nameof (DumpPlatformsActionText), (CultureInfo) null);
  }

  public static string DumpProjectFileDataCacheActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpProjectFileDataCacheActionText), (CultureInfo) null);
    }
  }

  public static string DumpProjectModelActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpProjectModelActionText), (CultureInfo) null);
    }
  }

  public static string DumpProjectResolveContextsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpProjectResolveContextsActionText), (CultureInfo) null);
    }
  }

  public static string DumpProjectsTargetFrameworkScopesActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpProjectsTargetFrameworkScopesActionText), (CultureInfo) null);
    }
  }

  public static string DumpReSharperShortcutsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpReSharperShortcutsActionText), (CultureInfo) null);
    }
  }

  public static string DumpSharedDocumentsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpSharedDocumentsActionText), (CultureInfo) null);
    }
  }

  public static string DumpSolutionLoadStatisticsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpSolutionLoadStatisticsActionText), (CultureInfo) null);
    }
  }

  public static string DumpTargetFrameworkIdsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpTargetFrameworkIdsActionText), (CultureInfo) null);
    }
  }

  public static string DumpFleetDocumentsActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DumpFleetDocumentsActionText), (CultureInfo) null);
    }
  }

  public static string GoToNextLocationActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (GoToNextLocationActionText), (CultureInfo) null);
    }
  }

  public static string GoToPreviousLocationActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (GoToPreviousLocationActionText), (CultureInfo) null);
    }
  }

  public static string PreviewPanelOrientationSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PreviewPanelOrientationSettingDescription), (CultureInfo) null);
    }
  }

  public static string PreviewPanelSplitterHorizontalPositionSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PreviewPanelSplitterHorizontalPositionSettingDescription), (CultureInfo) null);
    }
  }

  public static string PreviewPanelSplitterHorizontalProportionSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PreviewPanelSplitterHorizontalProportionSettingDescription), (CultureInfo) null);
    }
  }

  public static string PreviewPanelSplitterVerticalPositionSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PreviewPanelSplitterVerticalPositionSettingDescription), (CultureInfo) null);
    }
  }

  public static string PreviewPanelSplitterVerticalProportionSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PreviewPanelSplitterVerticalProportionSettingDescription), (CultureInfo) null);
    }
  }

  public static string ShowTipsInBulbMenuSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ShowTipsInBulbMenuSettingDescription), (CultureInfo) null);
    }
  }

  public static string ShowTipsInCompletionPopupSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ShowTipsInCompletionPopupSettingDescription), (CultureInfo) null);
    }
  }

  public static string SynchronizeWithFileSystemActionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SynchronizeWithFileSystemActionText), (CultureInfo) null);
    }
  }

  public static string TestLicensesActionText
  {
    get => Strings.ResourceManager.GetString(nameof (TestLicensesActionText), (CultureInfo) null);
  }

  public static string TreeModelBrowserStateSettingsSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (TreeModelBrowserStateSettingsSettingDescription), (CultureInfo) null);
    }
  }

  public static string WhetherPreviewPanelIsVisibleSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (WhetherPreviewPanelIsVisibleSettingDescription), (CultureInfo) null);
    }
  }

  public static string TemporaryFilesAndLocationsToCleanUp_Text_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (TemporaryFilesAndLocationsToCleanUp_Text_Text), (CultureInfo) null);
    }
  }

  public static string FilesAndFoldersToClean_Header_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (FilesAndFoldersToClean_Header_Text), (CultureInfo) null);
    }
  }

  public static string SpecifyPathTemplatesForTemporaryFiles_Text_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SpecifyPathTemplatesForTemporaryFiles_Text_Text), (CultureInfo) null);
    }
  }

  public static string FilesInTheMatchingDirectoriesAreConsideredOutdtated_Text_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (FilesInTheMatchingDirectoriesAreConsideredOutdtated_Text_Text), (CultureInfo) null);
    }
  }

  public static string PathTemplates_StringColumnFromKey_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PathTemplates_StringColumnFromKey_Text), (CultureInfo) null);
    }
  }

  public static string OutdatedAfterDays_Column_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (OutdatedAfterDays_Column_Text), (CultureInfo) null);
    }
  }

  public static string Days_Postfix_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Days_Postfix_Text), (CultureInfo) null);
  }

  public static string SpaceOccupied_Column_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SpaceOccupied_Column_Text), (CultureInfo) null);
    }
  }

  public static string TempFolder_Text
  {
    get => Strings.ResourceManager.GetString(nameof (TempFolder_Text), (CultureInfo) null);
  }

  public static string Evaluating_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Evaluating_Text), (CultureInfo) null);
  }

  public static string Interrupted_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Interrupted_Text), (CultureInfo) null);
  }

  public static string ErrorOccurred_Text
  {
    get => Strings.ResourceManager.GetString(nameof (ErrorOccurred_Text), (CultureInfo) null);
  }

  public static string NoMatchingFilesFound_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (NoMatchingFilesFound_Text), (CultureInfo) null);
    }
  }

  public static string _Outdated_Total_Text
  {
    get => Strings.ResourceManager.GetString(nameof (_Outdated_Total_Text), (CultureInfo) null);
  }

  public static string No_Text
  {
    get => Strings.ResourceManager.GetString(nameof (No_Text), (CultureInfo) null);
  }

  public static string Description_Column_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Description_Column_Text), (CultureInfo) null);
  }

  public static string ManualCleanup_Header_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ManualCleanup_Header_Text), (CultureInfo) null);
    }
  }

  public static string CleanUpO_utdatedSelected_Button_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CleanUpO_utdatedSelected_Button_Text), (CultureInfo) null);
    }
  }

  public static string CleanUpAll_Selected_Button_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CleanUpAll_Selected_Button_Text), (CultureInfo) null);
    }
  }

  public static string Delete_Outdated_Button_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Delete_Outdated_Button_Text), (CultureInfo) null);
    }
  }

  public static string Delete_All_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Delete_All_Button_Text), (CultureInfo) null);
  }

  public static string CleanUpSelectedLocationAccordingToThe_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CleanUpSelectedLocationAccordingToThe_Text), (CultureInfo) null);
    }
  }

  public static string DeleteEverythingInTheSelectedLocation_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DeleteEverythingInTheSelectedLocation_Text), (CultureInfo) null);
    }
  }

  public static string CleanUpEachLocationAccordingToTheir_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CleanUpEachLocationAccordingToTheir_Text), (CultureInfo) null);
    }
  }

  public static string DeleteEverythingInEveryLocationIgnore_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (DeleteEverythingInEveryLocationIgnore_Text), (CultureInfo) null);
    }
  }

  public static string AutomaticCleanup_Header_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (AutomaticCleanup_Header_Text), (CultureInfo) null);
    }
  }

  public static string _PerformCleanupPeriodically_BoolOption_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (_PerformCleanupPeriodically_BoolOption_Text), (CultureInfo) null);
    }
  }

  public static string _DaysBetweenAutomaticCleanups_IntOption_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (_DaysBetweenAutomaticCleanups_IntOption_Text), (CultureInfo) null);
    }
  }

  public static string RunningCleanup_Result_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (RunningCleanup_Result_Text), (CultureInfo) null);
    }
  }

  public static string CleanupInterrupted_Result_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CleanupInterrupted_Result_Text), (CultureInfo) null);
    }
  }

  public static string CleanupFailed_Result_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CleanupFailed_Result_Text), (CultureInfo) null);
    }
  }

  public static string _Cleared_Result_Text
  {
    get => Strings.ResourceManager.GetString(nameof (_Cleared_Result_Text), (CultureInfo) null);
  }

  public static string ChangesOnThisPageWillBeSavedForTheCurrent_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ChangesOnThisPageWillBeSavedForTheCurrent_Text), (CultureInfo) null);
    }
  }

  public static string HowItWorks_Text
  {
    get => Strings.ResourceManager.GetString(nameof (HowItWorks_Text), (CultureInfo) null);
  }

  public static string ToSaveTheChangesGloballyClickSaveTo_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ToSaveTheChangesGloballyClickSaveTo_Text), (CultureInfo) null);
    }
  }

  public static string ToSaveTheChangesGloballyChooseThisComputer_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ToSaveTheChangesGloballyChooseThisComputer_Text), (CultureInfo) null);
    }
  }

  public static string Browse_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Browse_Button_Text), (CultureInfo) null);
  }

  public static string Reset_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Reset_Button_Text), (CultureInfo) null);
  }

  public static string PasswordShouldNotBeEmpty_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PasswordShouldNotBeEmpty_Text), (CultureInfo) null);
    }
  }

  public static string PasswordsMustMatch_Text
  {
    get => Strings.ResourceManager.GetString(nameof (PasswordsMustMatch_Text), (CultureInfo) null);
  }

  public static string ValueCannotBeEmpty_Text
  {
    get => Strings.ResourceManager.GetString(nameof (ValueCannotBeEmpty_Text), (CultureInfo) null);
  }

  public static string SelectFile_Caption
  {
    get => Strings.ResourceManager.GetString(nameof (SelectFile_Caption), (CultureInfo) null);
  }

  public static string SaveAs_Caption
  {
    get => Strings.ResourceManager.GetString(nameof (SaveAs_Caption), (CultureInfo) null);
  }

  public static string Save_Caption
  {
    get => Strings.ResourceManager.GetString(nameof (Save_Caption), (CultureInfo) null);
  }

  public static string SaveTo_Caption
  {
    get => Strings.ResourceManager.GetString(nameof (SaveTo_Caption), (CultureInfo) null);
  }

  public static string SelectFiles_Caption
  {
    get => Strings.ResourceManager.GetString(nameof (SelectFiles_Caption), (CultureInfo) null);
  }

  public static string InconsistentModificationsWereMadeTo_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (InconsistentModificationsWereMadeTo_Text), (CultureInfo) null);
    }
  }

  public static string TheFile__Text
  {
    get => Strings.ResourceManager.GetString(nameof (TheFile__Text), (CultureInfo) null);
  }

  public static string _Files_Text
  {
    get => Strings.ResourceManager.GetString(nameof (_Files_Text), (CultureInfo) null);
  }

  public static string TestLicenses_Text
  {
    get => Strings.ResourceManager.GetString(nameof (TestLicenses_Text), (CultureInfo) null);
  }

  public static string NoTargetFrameworkIdProblemInReferences_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (NoTargetFrameworkIdProblemInReferences_Text), (CultureInfo) null);
    }
  }

  public static string ValueShouldBeAtLeast__Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ValueShouldBeAtLeast__Text), (CultureInfo) null);
    }
  }

  public static string ValueShouldNotBeMoreThan__Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ValueShouldNotBeMoreThan__Text), (CultureInfo) null);
    }
  }

  public static string PathCannotBeEmpty_Text
  {
    get => Strings.ResourceManager.GetString(nameof (PathCannotBeEmpty_Text), (CultureInfo) null);
  }

  public static string PathIsNotValid_Text
  {
    get => Strings.ResourceManager.GetString(nameof (PathIsNotValid_Text), (CultureInfo) null);
  }

  public static string PathIsNotAbsolute_Text
  {
    get => Strings.ResourceManager.GetString(nameof (PathIsNotAbsolute_Text), (CultureInfo) null);
  }

  public static string PathDoesnTExistAndWillBeCreated_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PathDoesnTExistAndWillBeCreated_Text), (CultureInfo) null);
    }
  }

  public static string PathDoesnTExist_Text
  {
    get => Strings.ResourceManager.GetString(nameof (PathDoesnTExist_Text), (CultureInfo) null);
  }

  public static string PathAlreadyExists_Text
  {
    get => Strings.ResourceManager.GetString(nameof (PathAlreadyExists_Text), (CultureInfo) null);
  }

  public static string ShowPreview_Text
  {
    get => Strings.ResourceManager.GetString(nameof (ShowPreview_Text), (CultureInfo) null);
  }

  public static string Add_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Add_Button_Text), (CultureInfo) null);
  }

  public static string Edit_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Edit_Button_Text), (CultureInfo) null);
  }

  public static string Remove_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Remove_Button_Text), (CultureInfo) null);
  }

  public static string Yes_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Yes_Button_Text), (CultureInfo) null);
  }

  public static string No_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (No_Button_Text), (CultureInfo) null);
  }

  public static string Add_DescriptionText
  {
    get => Strings.ResourceManager.GetString(nameof (Add_DescriptionText), (CultureInfo) null);
  }

  public static string Close_DescriptionText
  {
    get => Strings.ResourceManager.GetString(nameof (Close_DescriptionText), (CultureInfo) null);
  }

  public static string CollapseAll_DescriptionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CollapseAll_DescriptionText), (CultureInfo) null);
    }
  }

  public static string Copy_DescriptionText
  {
    get => Strings.ResourceManager.GetString(nameof (Copy_DescriptionText), (CultureInfo) null);
  }

  public static string Edit_DescriptionText
  {
    get => Strings.ResourceManager.GetString(nameof (Edit_DescriptionText), (CultureInfo) null);
  }

  public static string ExpandAll_DescriptionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ExpandAll_DescriptionText), (CultureInfo) null);
    }
  }

  public static string MoveDown_DescriptionText
  {
    get => Strings.ResourceManager.GetString(nameof (MoveDown_DescriptionText), (CultureInfo) null);
  }

  public static string MoveUp_DescriptionText
  {
    get => Strings.ResourceManager.GetString(nameof (MoveUp_DescriptionText), (CultureInfo) null);
  }

  public static string NextSearchResult_DescriptionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (NextSearchResult_DescriptionText), (CultureInfo) null);
    }
  }

  public static string PreviousSearchResult_DescriptionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (PreviousSearchResult_DescriptionText), (CultureInfo) null);
    }
  }

  public static string Remove_DescriptionText
  {
    get => Strings.ResourceManager.GetString(nameof (Remove_DescriptionText), (CultureInfo) null);
  }

  public static string SelectNext_DescriptionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SelectNext_DescriptionText), (CultureInfo) null);
    }
  }

  public static string SelectPrevious_DescriptionText
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SelectPrevious_DescriptionText), (CultureInfo) null);
    }
  }

  public static string COMReferencesAreAvailableOnlyOnWindows_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (COMReferencesAreAvailableOnlyOnWindows_Text), (CultureInfo) null);
    }
  }

  public static string CanTAddCOMReference_N__Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CanTAddCOMReference_N__Text), (CultureInfo) null);
    }
  }

  public static string CanTEvaluateANameForCOMTypeFrom__Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CanTEvaluateANameForCOMTypeFrom__Text), (CultureInfo) null);
    }
  }

  public static string CanTLoadCOMTypeFrom_ErrorCode__Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CanTLoadCOMTypeFrom_ErrorCode__Text), (CultureInfo) null);
    }
  }

  public static string UnknownError_Text
  {
    get => Strings.ResourceManager.GetString(nameof (UnknownError_Text), (CultureInfo) null);
  }

  public static string CanNotReadAssemblyMetadataFrom__Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CanNotReadAssemblyMetadataFrom__Text), (CultureInfo) null);
    }
  }

  public static string AddReferencesSettingsSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (AddReferencesSettingsSettingDescription), (CultureInfo) null);
    }
  }

  public static string RecentlyAddedReferencePathsSettingDescription
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (RecentlyAddedReferencePathsSettingDescription), (CultureInfo) null);
    }
  }

  public static string CanNotAddReference_Caption
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (CanNotAddReference_Caption), (CultureInfo) null);
    }
  }

  public static string Projects_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Projects_Text), (CultureInfo) null);
  }

  public static string SystemLibraries_Text
  {
    get => Strings.ResourceManager.GetString(nameof (SystemLibraries_Text), (CultureInfo) null);
  }

  public static string COMLibraries_Text
  {
    get => Strings.ResourceManager.GetString(nameof (COMLibraries_Text), (CultureInfo) null);
  }

  public static string OtherLibraries_Text
  {
    get => Strings.ResourceManager.GetString(nameof (OtherLibraries_Text), (CultureInfo) null);
  }

  public static string DoesNotExist_Text
  {
    get => Strings.ResourceManager.GetString(nameof (DoesNotExist_Text), (CultureInfo) null);
  }

  public static string ProducesCircularDependency_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ProducesCircularDependency_Text), (CultureInfo) null);
    }
  }

  public static string IncompatibleTargetFramework_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (IncompatibleTargetFramework_Text), (CultureInfo) null);
    }
  }

  public static string AlreadyAdded_Text
  {
    get => Strings.ResourceManager.GetString(nameof (AlreadyAdded_Text), (CultureInfo) null);
  }

  public static string ReferenceToSelf_Text
  {
    get => Strings.ResourceManager.GetString(nameof (ReferenceToSelf_Text), (CultureInfo) null);
  }

  public static string Recent_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Recent_Text), (CultureInfo) null);
  }

  public static string IrrelevantResults_Text
  {
    get => Strings.ResourceManager.GetString(nameof (IrrelevantResults_Text), (CultureInfo) null);
  }

  public static string AssemblyReferencesWillBeAddedOnlyFor_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (AssemblyReferencesWillBeAddedOnlyFor_Text), (CultureInfo) null);
    }
  }

  public static string OK_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (OK_Button_Text), (CultureInfo) null);
  }

  public static string Cancel_Button_Text
  {
    get => Strings.ResourceManager.GetString(nameof (Cancel_Button_Text), (CultureInfo) null);
  }

  public static string Invalid_ComboBoxElement_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Invalid_ComboBoxElement_Text), (CultureInfo) null);
    }
  }

  public static string Browse_FilePath_Button_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Browse_FilePath_Button_Text), (CultureInfo) null);
    }
  }

  public static string UnitTesting_Session_OutputPanel_Header_Inconclusive
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UnitTesting_Session_OutputPanel_Header_Inconclusive), (CultureInfo) null);
    }
  }

  public static string UnitTesting_Session_OutputPanel_Header_Ignored
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UnitTesting_Session_OutputPanel_Header_Ignored), (CultureInfo) null);
    }
  }

  public static string UnitTesting_Session_OutputPanel_Header_Passed
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UnitTesting_Session_OutputPanel_Header_Passed), (CultureInfo) null);
    }
  }

  public static string UnitTesting_Session_OutputPanel_Header_Failed
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UnitTesting_Session_OutputPanel_Header_Failed), (CultureInfo) null);
    }
  }

  public static string UnitTesting_Session_OutputPanel_Header_Aborted
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UnitTesting_Session_OutputPanel_Header_Aborted), (CultureInfo) null);
    }
  }

  public static string UnitTesting_Session_OutputPanel_Header_Pending
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UnitTesting_Session_OutputPanel_Header_Pending), (CultureInfo) null);
    }
  }

  public static string UnitTesting_Session_OutputPanel_Header_Running
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UnitTesting_Session_OutputPanel_Header_Running), (CultureInfo) null);
    }
  }

  public static string Validation_Validators_Required_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Validation_Validators_Required_Text), (CultureInfo) null);
    }
  }

  public static string Validation_Validators_MustBeValidClassName_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Validation_Validators_MustBeValidClassName_Text), (CultureInfo) null);
    }
  }

  public static string Validation_Validators_MustBeValidNamespace_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Validation_Validators_MustBeValidNamespace_Text), (CultureInfo) null);
    }
  }

  public static string Validation_Validators_MustBeValidRelativePath_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Validation_Validators_MustBeValidRelativePath_Text), (CultureInfo) null);
    }
  }

  public static string Validation_Validators_DirectoryAlreadyExists_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Validation_Validators_DirectoryAlreadyExists_Text), (CultureInfo) null);
    }
  }

  public static string Validation_Validators_FileAlreadyExists_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (Validation_Validators_FileAlreadyExists_Text), (CultureInfo) null);
    }
  }

  public static string TestRunner_DefaultSettings_Name
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (TestRunner_DefaultSettings_Name), (CultureInfo) null);
    }
  }

  public static string WaitSolutionPerClientComponentsCompose_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (WaitSolutionPerClientComponentsCompose_Text), (CultureInfo) null);
    }
  }

  public static string SuggestionNotification_SuggestionNotification_Learn_More
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SuggestionNotification_SuggestionNotification_Learn_More), (CultureInfo) null);
    }
  }

  public static string SuggestionNotification_SuggestionNotification_Try_now
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SuggestionNotification_SuggestionNotification_Try_now), (CultureInfo) null);
    }
  }

  public static string SuggestionNotification_SuggestionNotification_Tooltip_Close_And_Disable
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SuggestionNotification_SuggestionNotification_Tooltip_Close_And_Disable), (CultureInfo) null);
    }
  }

  public static string SuggestionNotification_SuggestionNotification_Tooltip_Close
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SuggestionNotification_SuggestionNotification_Tooltip_Close), (CultureInfo) null);
    }
  }

  public static string SuggestionNotification_SuggestionNotification_Don_t_show_again
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SuggestionNotification_SuggestionNotification_Don_t_show_again), (CultureInfo) null);
    }
  }

  public static string SuggestionNotification_SuggestionNotification_Disable_all_tips
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (SuggestionNotification_SuggestionNotification_Disable_all_tips), (CultureInfo) null);
    }
  }

  public static string ChangesInThisSectionWillBeSavedForTheCurrent_Text
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (ChangesInThisSectionWillBeSavedForTheCurrent_Text), (CultureInfo) null);
    }
  }

  public static string UsageStatisticsNotifyIconTitle__0
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UsageStatisticsNotifyIconTitle__0), (CultureInfo) null);
    }
  }

  public static string UsageStatisticsNotifyIconText__0
  {
    get
    {
      return Strings.ResourceManager.GetString(nameof (UsageStatisticsNotifyIconText__0), (CultureInfo) null);
    }
  }
}
