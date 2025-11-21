// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.IdePerSolutionDataRules
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.DocumentManagers;
using JetBrains.DocumentModel;
using JetBrains.DocumentModel.DataContext;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.DataContext;
using System;

#nullable disable
namespace JetBrains.IDE;

[SolutionComponent]
internal class IdePerSolutionDataRules
{
  public IdePerSolutionDataRules(Lifetime lifetime, DocumentManager docman, DataContexts dc)
  {
    dc.RegisterDataRule<IProjectModelElement[]>(lifetime, "DocumentToProjectElementRule", ProjectModelDataConstants.PROJECT_MODEL_ELEMENTS, (Func<IDataContext, IProjectModelElement[]>) (context =>
    {
      IDocument data = context.GetData<IDocument>(DocumentModelDataConstants.DOCUMENT);
      return data == null ? (IProjectModelElement[]) null : docman.TryGetProjectFile(data).ToProjectModelElementsDataConstant();
    }));
  }
}
