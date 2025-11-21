// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UsageStatistics.FileTypesUsagesCollector
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.ProjectModel;
using JetBrains.ProjectModel.FeaturesStatistics;
using JetBrains.UsageStatistics.FUS.Collectors;
using JetBrains.UsageStatistics.FUS.EventLog;
using JetBrains.UsageStatistics.FUS.EventLog.Events;
using JetBrains.UsageStatistics.FUS.EventLog.Fus;

#nullable disable
namespace JetBrains.IDE.UsageStatistics;

[CounterUsagesCollector]
public class FileTypesUsagesCollector : CounterUsagesCollector
{
  private readonly EventLogGroup myGroup;
  private readonly EventId1<string> myEdited;
  private readonly EventId1<string> myOpened;
  private readonly EventId1<string> myClosed;

  public virtual EventLogGroup GetGroup() => this.myGroup;

  public FileTypesUsagesCollector(FeatureUsageLogger featureUsageLogger)
  {
    this.myGroup = new EventLogGroup("dotnet.filetypes", "File Types Editor", 1, featureUsageLogger);
    this.myOpened = this.myGroup.RegisterEvent<string>("opened", "Opened", (EventField<string>) EventFields.StringValidatedByCustomRule("type", "Type", "dotnet_file_extension"));
    this.myClosed = this.myGroup.RegisterEvent<string>("closed", "Opened", (EventField<string>) EventFields.StringValidatedByCustomRule("type", "Type", "dotnet_file_extension"));
    this.myEdited = this.myGroup.RegisterEvent<string>("edited", "Edited", (EventField<string>) EventFields.StringValidatedByCustomRule("type", "Type", "dotnet_file_extension"));
  }

  public void LogOpened(ISolution solution, string ext) => this.myOpened.Log<string>(solution, ext);

  public void LogClosed(ISolution solution, string ext) => this.myClosed.Log<string>(solution, ext);

  public void LogEdited(ISolution solution, string ext) => this.myEdited.Log<string>(solution, ext);
}
