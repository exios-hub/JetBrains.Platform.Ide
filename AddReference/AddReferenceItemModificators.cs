// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.AddReferenceItemModificators
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using System;

#nullable disable
namespace JetBrains.IDE.AddReference;

[Flags]
public enum AddReferenceItemModificators
{
  None = 0,
  ExistingLibrary = 1,
  ProjectWillAddCircular = 2,
  IncompatibleFramework = 4,
  AlreadyAdded = 8,
  ReferenceToSelf = 16, // 0x00000010
  Missing = 32, // 0x00000020
  BadItemMask = Missing | ReferenceToSelf | AlreadyAdded | IncompatibleFramework | ProjectWillAddCircular, // 0x0000003E
}
