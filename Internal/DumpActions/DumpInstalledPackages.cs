// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Internal.DumpActions.DumpInstalledPackages
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.BuildScript.Application;
using JetBrains.Application.BuildScript.Solution;
using JetBrains.Application.DataContext;
using JetBrains.Application.Environment;
using JetBrains.Application.UI.Actions;
using JetBrains.Application.UI.ActionsRevised.Menu;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Util;
using JetBrains.Util.Special;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

#nullable enable
namespace JetBrains.IDE.Internal.DumpActions;

[Action("DumpInstalledPackages", typeof (JetBrains.IDE.Resources.Strings), "DumpInstalledPackagesActionText", Id = 23023)]
public class DumpInstalledPackages : IExecutableAction, IAction
{
  private const 
  #nullable disable
  string dgmlNS = "http://schemas.microsoft.com/vs/2009/dgml";

  public bool Update(
    IDataContext context,
    ActionPresentation presentation,
    DelegateUpdate nextUpdate)
  {
    return true;
  }

  public void Execute(IDataContext context, DelegateExecute nextExecute)
  {
    ApplicationPackagesLocallyInstalled component = ApplicationDataConstantsExtensions.GetComponent<ApplicationPackagesLocallyInstalled>(context);
    List<DumpInstalledPackages.DGMLNode> nodes = new List<DumpInstalledPackages.DGMLNode>();
    List<DumpInstalledPackages.DGMLLink> links = new List<DumpInstalledPackages.DGMLLink>();
    foreach (IApplicationPackageLocallyInstalled locallyInstalled in (IEnumerable<IApplicationPackageLocallyInstalled>) component)
    {
      nodes.Add(new DumpInstalledPackages.DGMLNode()
      {
        Category = SubplatformName.op_Inequality(((IApplicationPackage) locallyInstalled).SubplatformName, (SubplatformName) null) ? "SubPlatform" : (string) null,
        Label = $"{((IApplicationPackage) locallyInstalled).Id}.{((IApplicationPackage) locallyInstalled).Version} {GeneralUtil.IfNotNull<SubplatformName, string>(((IApplicationPackage) locallyInstalled).SubplatformName, (Func<SubplatformName, string>) (_ => $"({_})"))}",
        Name = ((IApplicationPackage) locallyInstalled).Id
      });
      foreach (ApplicationPackageReference reference in (IEnumerable<ApplicationPackageReference>) ((IApplicationPackage) locallyInstalled).References)
        links.Add(new DumpInstalledPackages.DGMLLink()
        {
          SourceName = ((IApplicationPackage) locallyInstalled).Id,
          DestName = reference.PackageId
        });
    }
    Process.Start(((FileSystemPathBase<FileSystemPath, FileSystemEntryInfo, DirectoryEntryData>) FileSystemDefinition.CreateTemporaryFile((FileSystemPath) null, ".dgml", "packages", (Action<FileStream>) (stream =>
    {
      using (XmlWriter writer = XmlWriter.Create((Stream) stream))
        this.GenerateDGML(nodes, links).Save(writer);
    }))).FullPath);
  }

  private XDocument GenerateDGML(
    List<DumpInstalledPackages.DGMLNode> nodes,
    List<DumpInstalledPackages.DGMLLink> links)
  {
    bool flag = false;
    return new XDocument(new object[1]
    {
      (object) new XElement(XName.Get("DirectedGraph", "http://schemas.microsoft.com/vs/2009/dgml"), new object[5]
      {
        (object) new XAttribute((XName) "GraphDirection", (object) "LeftToRight"),
        (object) new XElement(XName.Get("Nodes", "http://schemas.microsoft.com/vs/2009/dgml"), (object) nodes.Select<DumpInstalledPackages.DGMLNode, XElement>((Func<DumpInstalledPackages.DGMLNode, XElement>) (item => new XElement(XName.Get("Node", "http://schemas.microsoft.com/vs/2009/dgml"), new object[3]
        {
          (object) new XAttribute((XName) "Id", (object) item.Name),
          (object) new XAttribute((XName) "Label", (object) item.Label),
          (object) new XAttribute((XName) "Category", (object) item.Category)
        })))),
        (object) new XElement(XName.Get("Links", "http://schemas.microsoft.com/vs/2009/dgml"), (object) links.Select<DumpInstalledPackages.DGMLLink, XElement>((Func<DumpInstalledPackages.DGMLLink, XElement>) (item => new XElement(XName.Get("Link", "http://schemas.microsoft.com/vs/2009/dgml"), new object[3]
        {
          (object) new XAttribute((XName) "Source", (object) item.SourceName),
          (object) new XAttribute((XName) "Target", (object) item.DestName),
          (object) new XAttribute((XName) "Category", (object) item.Category)
        })))),
        (object) new XElement(XName.Get("Categories", "http://schemas.microsoft.com/vs/2009/dgml"), new object[2]
        {
          (object) new XElement(XName.Get("Category", "http://schemas.microsoft.com/vs/2009/dgml"), (object) new XAttribute((XName) "Id", (object) "SubPlatform")),
          (object) new XElement(XName.Get("Category", "http://schemas.microsoft.com/vs/2009/dgml"), (object) new XAttribute((XName) "Id", (object) "Package"))
        }),
        (object) new XElement(XName.Get("Styles", "http://schemas.microsoft.com/vs/2009/dgml"), new object[2]
        {
          (object) DumpInstalledPackages.StyleElement("SubPlatform", "Node", "Background", "Blue"),
          flag ? (object) DumpInstalledPackages.StyleElement("Package Dependency", "Link", "Background", "Yellow") : (object) (XElement) null
        })
      })
    });
  }

  private static XElement StyleElement(
    string category,
    string targetType,
    string propertyName,
    string propertyValue)
  {
    return new XElement(XName.Get("Style", "http://schemas.microsoft.com/vs/2009/dgml"), new object[5]
    {
      (object) new XAttribute((XName) "TargetType", (object) targetType),
      (object) new XAttribute((XName) "GroupLabel", (object) category),
      (object) new XAttribute((XName) "ValueLabel", (object) "True"),
      (object) new XElement(XName.Get("Condition", "http://schemas.microsoft.com/vs/2009/dgml"), (object) new XAttribute((XName) "Expression", (object) string.Format((IFormatProvider) CultureInfo.InvariantCulture, "HasCategory('{0}')", (object) category))),
      (object) new XElement(XName.Get("Setter", "http://schemas.microsoft.com/vs/2009/dgml"), new object[2]
      {
        (object) new XAttribute((XName) "Property", (object) propertyName),
        (object) new XAttribute((XName) "Value", (object) propertyValue)
      })
    });
  }

  private class DGMLNode : IEquatable<DumpInstalledPackages.DGMLNode>
  {
    public string Name { get; set; }

    public string Label { get; set; }

    public string Category { get; set; }

    public bool Equals(DumpInstalledPackages.DGMLNode other)
    {
      return this.Name.Equals(other.Name, StringComparison.OrdinalIgnoreCase);
    }
  }

  private class DGMLLink
  {
    public string SourceName { get; set; }

    public string DestName { get; set; }

    public string Category { get; set; }
  }
}
