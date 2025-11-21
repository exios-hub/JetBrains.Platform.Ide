// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.AddReferenceItemVisitor`1
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.AddReference.Items;
using System;

#nullable disable
namespace JetBrains.IDE.AddReference;

public abstract class AddReferenceItemVisitor<T> : AddReferenceItemVisitor
{
  public sealed override void VoidVisit(AddAssemblyReference addAssemblyReference)
  {
    this.Visit(addAssemblyReference);
  }

  public sealed override void VoidVisit(AddProjectReference addProjectReference)
  {
    this.Visit(addProjectReference);
  }

  public sealed override void VoidVisit(AddComReference addComReference)
  {
    this.Visit(addComReference);
  }

  public virtual T Visit(AddAssemblyReference addAssemblyReference)
  {
    throw new NotSupportedException();
  }

  public virtual T Visit(AddProjectReference addProjectReference)
  {
    throw new NotSupportedException();
  }

  public virtual T Visit(AddComReference addComReference) => throw new NotSupportedException();
}
