// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PathActions.IPathControlData`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Controls.FileSystem;
using JetBrains.DataFlow;
using JetBrains.Lifetimes;
using JetBrains.Rider.Model;
using JetBrains.Rider.Model.UIAutomation;
using JetBrains.Util;
using System;

#nullable disable
namespace JetBrains.IDE.UI.Extensions.PathActions;

public interface IPathControlData<out T> where T : BeControlWithEditableText
{
  IProperty<string> NewPath { get; }

  FileSystemPath DefaultValue { get; }

  Func<FileSystemPath> ResetHandler { get; set; }

  Func<string, (string, IconModel, ValidationStates)> DefaultValidate { get; }

  Func<IPath, (string error, IconModel icon, ValidationStates states)> Validate { get; set; }

  BeInvalidValuePropagation PropagateValue { get; }

  IProperty<DataForPathSelectionDialog> DataForDialog { get; set; }

  T GetControl(Lifetime lifetime);

  void ProcessPath(FileSystemPath path);

  FileSystemPath TryParse(string newPathValue);

  IShellLocks ShellLocks { get; }

  BeButton GetBrowseButton(
    Lifetime lifetime,
    IIconHost iconHost,
    Action<FileSystemPath> processNewPath,
    ICommonFileDialogs dialogs);

  BeButton GetResetButton(
    Lifetime lifetime,
    IIconHost iconHost,
    Action<FileSystemPath> processNewPath);

  BeGrid GetPathSelectionElement<T1>(
    Lifetime lifetime,
    [CanBeNull] IIconHost iconHost,
    ICommonFileDialogs dialogs,
    T1 control,
    Action<FileSystemPath> processNewPath,
    [CanBeNull] string description = null,
    ValidationStyle validationStyle = ValidationStyle.Border)
    where T1 : BeControlWithEditableText;
}
