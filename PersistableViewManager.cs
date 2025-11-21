// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PersistableViewManager
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application;
using JetBrains.Application.Parts;
using JetBrains.Application.Shortcuts.ShortcutManager;
using JetBrains.Application.UI.PersistableDocument;
using JetBrains.Application.UI.UIAutomation;
using JetBrains.Lifetimes;
using System;

#nullable disable
namespace JetBrains.IDE;

[ShellComponent]
[DerivedComponentsInstantiationRequirement]
public class PersistableViewManager
{
  /// <summary>
  /// Creates a new document tab and opens it with the given content.
  /// </summary>
  /// <param name="lifetimeDefinition">The limiting lifetime definition which will be terminated by the persistable view when its document tab is closed.</param>
  /// <param name="persistableDocument">Descriptor of the document in this document tab.</param>
  /// <param name="content"></param>
  /// <param name="shortcutScope">Global or TextEditor shortcut scope.</param>
  /// <returns></returns>
  [NotNull]
  public virtual IPersistableView CreatePersistableView(
    [NotNull] LifetimeDefinition lifetimeDefinition,
    [NotNull] JetBrains.Application.UI.PersistableDocument.PersistableDocument persistableDocument,
    [NotNull] IAutomation content,
    ShortcutScope shortcutScope = 0)
  {
    if (lifetimeDefinition == null)
      throw new ArgumentNullException(nameof (lifetimeDefinition));
    if (persistableDocument == null)
      throw new ArgumentNullException(nameof (persistableDocument));
    if (content == null)
      throw new ArgumentNullException(nameof (content));
    lifetimeDefinition.Terminate();
    throw new NotSupportedException("This environment does not support the feature.");
  }
}
