// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.UI.Extensions.PathActions.BeSimplePathValidationRules
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

#nullable disable
namespace JetBrains.IDE.UI.Extensions.PathActions;

public enum BeSimplePathValidationRules
{
  EMPTY_OR_EXISTS,
  SHOULD_NOT_BE_EMPTY,
  SHOULD_BE_VALID,
  SHOULD_BE_ABSOLUTE,
  SHOULD_EXIST,
  CAN_EXIST_OR_CREATED,
  SHOULD_NOT_EXIST,
  SHOULD_BE_EMPTY_OR_EXISTS,
}
