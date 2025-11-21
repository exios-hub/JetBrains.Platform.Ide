// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.AddReferenceGroup
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using System;

#nullable disable
namespace JetBrains.IDE.AddReference;

public class AddReferenceGroup : IEquatable<AddReferenceGroup>
{
  public string PresentableName { get; }

  public int Priority { get; }

  public AddReferenceGroup(string presentableName, int priority)
  {
    this.PresentableName = presentableName;
    this.Priority = priority;
  }

  public bool Equals(AddReferenceGroup other)
  {
    if (other == null)
      return false;
    return this == other || string.Equals(this.PresentableName, other.PresentableName);
  }

  public override bool Equals(object obj)
  {
    if (obj == null)
      return false;
    if (this == obj)
      return true;
    return !(obj.GetType() != typeof (AddReferenceGroup)) && this.Equals((AddReferenceGroup) obj);
  }

  public override int GetHashCode() => this.PresentableName.GetHashCode();
}
