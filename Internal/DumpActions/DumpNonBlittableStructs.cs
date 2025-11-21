// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpNonBlittableStructs
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.DataContext;
using JetBrains.Application.Diagnostics;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Util;
using JetBrains.Util.Memory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

#nullable disable
namespace JetBrains.IDE.Internal.DumpActions;

[Action(typeof (JetBrains.IDE.Resources.Strings), "DumpNonBlittableStructsActionText", Id = 3898)]
public class DumpNonBlittableStructs : IExecutableAction, IAction
{
  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return true;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    IEnumerable<Type> nonBlittableStructs = DumpNonBlittableStructs.BlittableHelper.GetNonBlittableStructs(((IEnumerable<Assembly>) AppDomain.CurrentDomain.GetAssemblies()).Where<Assembly>((Func<Assembly, bool>) (a => a.FullName.Contains("JetBrains")))).Where<Type>((Func<Type, bool>) (s => s.IsLayoutSequential && s.Namespace != null && s.Namespace.StartsWith("JetBrains.")));
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer =>
    {
      foreach (Type type in nonBlittableStructs)
        writer.WriteLine((object) type);
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }

  private static class BlittableHelper
  {
    private static IEnumerable<Type> GetNonBlittableStructs(IEnumerable<Type> types)
    {
      return types.Where<Type>((Func<Type, bool>) (type => type.IsValueType && !MemoryUtil.IsBlittable(type)));
    }

    public static IEnumerable<Type> GetNonBlittableStructs(IEnumerable<Assembly> assemblies)
    {
      return assemblies.SelectMany<Assembly, Type>((Func<Assembly, IEnumerable<Type>>) (assembly => DumpNonBlittableStructs.BlittableHelper.GetNonBlittableStructs((IEnumerable<Type>) assembly.GetTypes())));
    }
  }
}
