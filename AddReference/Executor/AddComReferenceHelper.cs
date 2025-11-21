// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Executor.AddComReferenceHelper
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.I18n;
using JetBrains.Diagnostics;
using JetBrains.IDE.Resources;
using JetBrains.Interop.WinApi;
using JetBrains.Util;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Text;

#nullable disable
namespace JetBrains.IDE.AddReference.Executor;

public static class AddComReferenceHelper
{
  public static bool TryCalculateName(
    ICollection<VirtualFileSystemPath> locations,
    out string name,
    out string failReason)
  {
    Assertion.Assert(CollectionUtil.Any<VirtualFileSystemPath>(locations), "There is no locations for calculating");
    if (!PlatformUtil.IsRunningUnderWindows)
    {
      name = (string) null;
      failReason = Strings.COMReferencesAreAvailableOnlyOnWindows_Text;
      return false;
    }
    StringBuilder stringBuilder = new StringBuilder();
    foreach (VirtualFileSystemPath location in (IEnumerable<VirtualFileSystemPath>) locations)
    {
      ITypeLib typelib;
      int num = OleAut32Dll.LoadTypeLib(((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) location).FullPath, ref typelib);
      if (num == 0)
      {
        string typeLibName = AddComReferenceHelper.GetTypeLibName(typelib);
        if (StringUtil.IsNullOrEmpty(typeLibName))
        {
          stringBuilder.AppendLine(LocalizedStringExtensions.Format(Strings.CanTEvaluateANameForCOMTypeFrom__Text, new object[1]
          {
            (object) location
          }));
        }
        else
        {
          name = typeLibName;
          failReason = (string) null;
          return true;
        }
      }
      else
        stringBuilder.AppendLine(LocalizedStringExtensions.Format(Strings.CanTLoadCOMTypeFrom_ErrorCode__Text, new object[2]
        {
          (object) location,
          (object) num
        }));
    }
    name = (string) null;
    failReason = stringBuilder.Length > 0 ? LocalizedStringExtensions.NON_LOCALIZABLE(stringBuilder.ToString()) : Strings.UnknownError_Text;
    return false;
  }

  [SecurityCritical]
  private static string GetTypeLibName(ITypeLib typelib)
  {
    if (typelib == null)
      throw new ArgumentNullException(nameof (typelib));
    string strName;
    typelib.GetDocumentation(-1, out strName, out string _, out int _, out string _);
    return strName;
  }
}
