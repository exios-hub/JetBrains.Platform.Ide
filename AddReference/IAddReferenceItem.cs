// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.IAddReferenceItem
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.UI.Icons;
using JetBrains.Util;

#nullable disable
namespace JetBrains.IDE.AddReference;

public interface IAddReferenceItem
{
  AddReferenceItemModificators Modificators { get; }

  [NotNull]
  AddReferenceGroup Group { get; }

  [NotNull]
  string Presentation { get; }

  [NotNull]
  string DisambiguationPresentation { get; }

  [NotNull]
  IconId Icon { get; }

  [CanBeNull]
  VirtualFileSystemPath Path { get; }

  [NotNull]
  T Visit<T>([NotNull] AddReferenceItemVisitor<T> visitor);

  void Visit([NotNull] AddReferenceItemVisitor visitor);
}
