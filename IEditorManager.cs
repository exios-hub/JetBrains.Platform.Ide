// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.IEditorManager
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.DataFlow;
using JetBrains.ProjectModel;
using JetBrains.TextControl;
using JetBrains.Util;
using System.Threading.Tasks;

#nullable enable
namespace JetBrains.IDE;

public interface IEditorManager
{
  Task<ITextControl?> OpenProjectFileAsync(IProjectFile projectFile, OpenFileOptions options);

  Task<ITextControl?> OpenFileAsync(VirtualFileSystemPath fileName, OpenFileOptions options);

  IProperty<bool> IsFileOpenInProgress { get; }

  ITextControl? TryGetTextControl(IProjectFile file);

  bool IsOpenedInTextControl(IProjectFile file);

  Task CloseTextControlAsync(ITextControl textControl, CloseTextControlSaveOptions mode = 1);
}
