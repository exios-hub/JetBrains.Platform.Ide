// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.WellKnownGroups
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.Resources;

#nullable disable
namespace JetBrains.IDE.AddReference;

public static class WellKnownGroups
{
  public static readonly AddReferenceGroup Projects = new AddReferenceGroup(Strings.Projects_Text, 10);
  public static readonly AddReferenceGroup SystemLibraries = new AddReferenceGroup(Strings.SystemLibraries_Text, 20);
  public static readonly AddReferenceGroup ComLibraries = new AddReferenceGroup(Strings.COMLibraries_Text, 30);
  public static readonly AddReferenceGroup OtherLibraries = new AddReferenceGroup(Strings.OtherLibraries_Text, 40);
}
