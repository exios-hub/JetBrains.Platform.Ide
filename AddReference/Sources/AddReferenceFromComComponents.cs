// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Sources.AddReferenceFromComComponents
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.IDE.AddReference.Items;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Util;
using JetBrains.Util.Logging;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

#nullable disable
namespace JetBrains.IDE.AddReference.Sources;

[SolutionComponent]
public class AddReferenceFromComComponents : IAddReferenceSource
{
  private static readonly Regex ourVersionMatcher = new Regex("(?<Major>\\d+)\\.(?<Minor>\\d+)");

  public virtual IEnumerable<IAddReferenceItem> GetAddReferenceItems(
    Lifetime lifetime,
    IProject project)
  {
    if (!PlatformUtil.IsRunningUnderWindows)
      return (IEnumerable<IAddReferenceItem>) EmptyList<IAddReferenceItem>.Instance;
    if (!project.CanAddAssemblyReferences())
      return (IEnumerable<IAddReferenceItem>) EmptyList<IAddReferenceItem>.Instance;
    try
    {
      using (RegistryKey typeLibKey = Registry.ClassesRoot.OpenSubKey("TypeLib"))
      {
        if (typeLibKey == null)
          return (IEnumerable<IAddReferenceItem>) EmptyList<IAddReferenceItem>.Instance;
        List<IAddReferenceItem> result = new List<IAddReferenceItem>();
        AddReferenceFromComComponents.EnumerateTypeLibs(lifetime, typeLibKey, result);
        return (IEnumerable<IAddReferenceItem>) result;
      }
    }
    catch (Exception ex)
    {
      Logger.LogException(ex);
      return (IEnumerable<IAddReferenceItem>) EmptyList<IAddReferenceItem>.Instance;
    }
  }

  private static void EnumerateTypeLibs(
    Lifetime lifetime,
    RegistryKey typeLibKey,
    List<IAddReferenceItem> result)
  {
    foreach (string subKeyName in typeLibKey.GetSubKeyNames())
    {
      if (((Lifetime) ref lifetime).IsNotAlive)
        break;
      Guid result1;
      if (Guid.TryParse(subKeyName, out result1))
      {
        using (RegistryKey typeLibGuidKey = typeLibKey.OpenSubKey(subKeyName))
        {
          if (typeLibGuidKey != null)
            AddReferenceFromComComponents.EnumerateVersions(result, result1, typeLibGuidKey);
        }
      }
    }
  }

  private static void EnumerateVersions(
    List<IAddReferenceItem> result,
    Guid guid,
    RegistryKey typeLibGuidKey)
  {
    foreach (string subKeyName in typeLibGuidKey.GetSubKeyNames())
    {
      Match match = AddReferenceFromComComponents.ourVersionMatcher.Match(subKeyName);
      int result1;
      int result2;
      if (match.Success && int.TryParse(match.Groups["Major"].Value, out result1) && int.TryParse(match.Groups["Minor"].Value, out result2))
      {
        using (RegistryKey typeLibVersionKey = typeLibGuidKey.OpenSubKey(subKeyName))
        {
          if (typeLibVersionKey != null)
          {
            string name = typeLibVersionKey.GetValue(string.Empty) as string;
            if (!StringUtil.IsNullOrEmpty(name))
              AddReferenceFromComComponents.EnumerateLcids(result, typeLibVersionKey, name, guid, result1, result2);
          }
        }
      }
    }
  }

  private static void EnumerateLcids(
    List<IAddReferenceItem> result,
    RegistryKey typeLibVersionKey,
    string name,
    Guid guid,
    int majorVersion,
    int minorVersion)
  {
    foreach (string subKeyName1 in typeLibVersionKey.GetSubKeyNames())
    {
      int result1;
      if (int.TryParse(subKeyName1, out result1))
      {
        using (RegistryKey registryKey1 = typeLibVersionKey.OpenSubKey(subKeyName1))
        {
          if (registryKey1 != null)
          {
            HashSet<VirtualFileSystemPath> locations = new HashSet<VirtualFileSystemPath>();
            foreach (string subKeyName2 in registryKey1.GetSubKeyNames())
            {
              using (RegistryKey registryKey2 = registryKey1.OpenSubKey(subKeyName2))
              {
                if (registryKey2 != null)
                {
                  VirtualFileSystemPath virtualPathSafe = VirtualFileSystemPathExtensions.ParseVirtualPathSafe(registryKey2.GetValue(string.Empty) as string, InteractionContext.SolutionContext, (FileSystemPathInternStrategy) 0);
                  if (!FileSystemPathEx.IsNullOrEmpty((IPath) virtualPathSafe))
                  {
                    if (((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualPathSafe).IsAbsolute)
                      locations.Add(virtualPathSafe);
                  }
                }
              }
            }
            if (!CollectionUtil.IsEmpty<VirtualFileSystemPath>((ICollection<VirtualFileSystemPath>) locations))
            {
              AddComReference addComReference = new AddComReference(name, guid, majorVersion, minorVersion, result1, (ICollection<VirtualFileSystemPath>) locations, AddReferenceItemModificators.None);
              result.Add((IAddReferenceItem) addComReference);
            }
          }
        }
      }
    }
  }
}
