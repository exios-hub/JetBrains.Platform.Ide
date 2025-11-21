// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Executor.AddReferenceExtension
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Platform.MsBuildHost.ProjectModel;
using JetBrains.ProjectModel;

#nullable disable
namespace JetBrains.IDE.AddReference.Executor;

public abstract class AddReferenceExtension
{
  public abstract bool IsApplicable([NotNull] IProject project);

  public virtual bool IsSupportedSource([NotNull] IAddReferenceSource referenceSource) => true;

  [CanBeNull]
  public virtual AddReferenceItemVisitor CreateCustomCommitter(
    [NotNull] IProject project,
    [CanBeNull] MsBuildProjectModelSession session)
  {
    return (AddReferenceItemVisitor) null;
  }

  public virtual AddReferenceItemModificators PatchModificators(
    AddReferenceItemModificators modificators)
  {
    return modificators;
  }
}
