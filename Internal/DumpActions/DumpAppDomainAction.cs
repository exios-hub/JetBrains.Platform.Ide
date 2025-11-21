// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpAppDomainAction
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
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;

#nullable disable
namespace JetBrains.IDE.Internal.DumpActions;

[Action(typeof (JetBrains.IDE.Resources.Strings), "DumpAppDomainInformationActionText", Id = 2450)]
public class DumpAppDomainAction : IExecutableAction, IAction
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
    Dumper.DumpToNotepad((Action<StreamWriter>) (writer =>
    {
      AppDomain currentDomain = AppDomain.CurrentDomain;
      writer.WriteLine("ApplicationBase: {0}", (object) currentDomain.SetupInformation.ApplicationBase);
      writer.WriteLine("ApplicationName: {0}", (object) currentDomain.SetupInformation.ApplicationName);
      writer.WriteLine("ConfigurationFile: {0}", (object) currentDomain.SetupInformation.ConfigurationFile);
      writer.WriteLine();
      foreach (Assembly assembly1 in (IEnumerable<Assembly>) ((IEnumerable<Assembly>) currentDomain.GetAssemblies()).OrderBy<Assembly, string>((Func<Assembly, string>) (x => x.FullName)))
      {
        Assembly assembly = assembly1;
        writer.WriteLine(" * {0}", (object) DumpAppDomainAction.GetSafe((Func<string>) (() => assembly.FullName)));
        writer.WriteLine("   CodeBase: {0}", (object) DumpAppDomainAction.GetSafe((Func<string>) (() => assembly.CodeBase)));
        writer.WriteLine("   Location: {0}", (object) DumpAppDomainAction.GetSafe((Func<string>) (() => assembly.Location)));
        if (assembly.GlobalAssemblyCache)
          writer.WriteLine("   GAC: {0}", (object) assembly.GlobalAssemblyCache);
        if (assembly.ReflectionOnly)
          writer.WriteLine("   ReflectionOnly: {0}", (object) assembly.ReflectionOnly);
      }
      writer.WriteLine();
      writer.WriteLine("Configuration file");
      writer.WriteLine("-- BEGIN --");
      FileSystemPath fileSystemPath = FileSystemPath.TryParse(currentDomain.SetupInformation.ConfigurationFile, (FileSystemPathInternStrategy) 0);
      if (!((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath).IsEmpty)
      {
        string text;
        try
        {
          using (StringWriter output = new StringWriter())
          {
            using (XmlWriter writer1 = XmlWriter.Create((TextWriter) output, XmlWriterEx.WriterSettings))
              FileSystemPathOpenEx.ReadTextStream<XDocument, FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath, (Func<StreamReader, XDocument>) (reader => XDocument.Load((TextReader) reader)), (Encoding) null).WriteTo(writer1);
            text = output.ToString();
          }
        }
        catch
        {
          text = FileSystemPathOpenEx.ReadAllText2<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) fileSystemPath, (Encoding) null).Text;
        }
        writer.WriteLine(text);
      }
      writer.WriteLine("-- END --");
    }), ".txt", "", (Encoding) null, (FileSystemPath) null);
  }

  private static string GetSafe(Func<string> getter)
  {
    try
    {
      return getter();
    }
    catch (Exception ex)
    {
      return "exception: " + ex.Message;
    }
  }
}
