// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.StackTrace.StackTraceBuilderBase
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.ProjectModel;
using JetBrains.Util;
using JetBrains.Util.StackTraceParser;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.StackTrace;

public abstract class StackTraceBuilderBase : StackTraceNodeVisitor
{
  private readonly ISolution mySolution;
  private readonly string myText;
  private readonly StackTracePathResolverCache myPathResolverCache;
  protected const string MethodColor = "#008B8B";
  protected const string TypeColor = "#00008B";
  protected const string ParameterColor = "#000000";
  protected const string KeywordColor = "#0000FF";
  protected const string InvalidPathColor = "#8B8B8B";

  protected StackTraceBuilderBase(
    ISolution solution,
    StackTracePathResolverCache pathResolverCache,
    string text)
  {
    this.mySolution = solution;
    this.myText = text;
    this.myPathResolverCache = pathResolverCache;
  }

  public ISolution Solution => this.mySolution;

  protected abstract void AppendQuotedNodeText(StackTraceNode node);

  public virtual void VisitText(TextNode node) => this.AppendQuotedNodeText((StackTraceNode) node);

  public virtual void VisitMethod(MethodNode node)
  {
    using (this.Colorize("#008B8B"))
      ((StackTraceNode) node.Name).Accept((StackTraceNodeVisitor) this);
    this.Append("(");
    if (node.ParameterList != null)
      ((StackTraceNode) node.ParameterList).Accept((StackTraceNodeVisitor) this);
    this.Append(")");
  }

  protected abstract void LinkGenerated(string uri, IProjectFile file, int line, int col);

  protected abstract void AppendPath(string path, int line, int column);

  public virtual void VisitPath(PathNode node)
  {
    int line = Math.Max(node.Line, 1);
    int col = Math.Max(node.Column, 1);
    VirtualFileSystemPath virtualFileSystemPath = VirtualFileSystemPathExtensions.ParseVirtualPathSafe(node.Path, InteractionContext.SolutionContext, (FileSystemPathInternStrategy) 0);
    IProjectFile file = node.Resolve(this.myPathResolverCache);
    if (file != null)
    {
      string str = "projectfile:" + Uri.EscapeDataString($"{file.GetPersistentID()}?{line}?{col}");
      this.LinkGenerated(str, file, line, col);
      using (this.Link(str))
        this.AppendPath(file.Name, node.Line, node.Column);
    }
    else
    {
      if (!((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).IsAbsolute)
      {
        VirtualFileSystemPath solutionDirectory = this.Solution.SolutionDirectory;
        if (this.Solution != null && ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) solutionDirectory).IsAbsolute)
          virtualFileSystemPath = IPathEx.MakeAbsoluteBasedOn<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>((IPath) virtualFileSystemPath, (FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) solutionDirectory);
      }
      if (((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).IsAbsolute && ((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) virtualFileSystemPath).ExistsFile)
      {
        using (this.Link("ordinalfile:" + Uri.EscapeDataString($"{node.Path}?{line}?{col}")))
          this.AppendPath(node.Path, node.Line, node.Column);
      }
      else
      {
        using (this.Colorize("#8B8B8B"))
          this.AppendPath(node.Path, node.Line, node.Column);
      }
    }
  }

  public virtual void VisitParameter(ParameterNode node)
  {
    if (node.Type != null)
    {
      if (node.Kind == 1)
      {
        using (this.Colorize("#0000FF"))
          this.Append("ref&nbsp;");
      }
      using (this.Colorize("#00008B"))
        ((StackTraceNode) node.Type).Accept((StackTraceNodeVisitor) this);
      if (node.ArrayBounds > 0)
        this.Append($"[{new string(',', node.ArrayBounds - 1)}]");
      if (node.Kind == 2)
        this.Append("*");
    }
    if (node.Name == null)
      return;
    if (node.Type != null)
      this.Append("&nbsp;");
    using (this.Colorize("#000000"))
      ((StackTraceNode) node.Name).Accept((StackTraceNodeVisitor) this);
  }

  protected abstract void AppendIdentifierName(IdentifierNode node);

  public virtual void VisitIdentifier(IdentifierNode node)
  {
    if (node.Qualifier != null)
    {
      using (this.Colorize("#00008B"))
        ((StackTraceNode) node.Qualifier).Accept((StackTraceNodeVisitor) this);
      this.Append(".");
    }
    this.AppendIdentifierName(node);
    if (node.TypeParameters == null)
      return;
    this.Append("&lt;");
    bool flag = true;
    foreach (IdentifierNode typeParameter in (IEnumerable<IdentifierNode>) node.TypeParameters)
    {
      if (!flag)
        this.Append(",");
      using (this.Colorize("#00008B"))
        ((StackTraceNode) typeParameter).Accept((StackTraceNodeVisitor) this);
      flag = false;
    }
    this.Append("&gt;");
  }

  public virtual void VisitCompositeNode(CompositeNode node)
  {
    foreach (StackTraceNode node1 in node.Nodes)
      node1.Accept((StackTraceNodeVisitor) this);
  }

  public virtual void VisitParameterList(ParameterListNode node)
  {
    bool flag = true;
    foreach (StackTraceNode node1 in ((CompositeNode) node).Nodes)
    {
      if (!flag)
        this.Append(",&nbsp;");
      node1.Accept((StackTraceNodeVisitor) this);
      flag = false;
    }
  }

  protected abstract IDisposable Colorize(string color);

  protected abstract IDisposable Link(string href);

  protected abstract IDisposable LinkEmuLink(string href);

  protected abstract void Append(string text);

  protected abstract void AppendQuoted(string text);

  protected string Text => this.myText;
}
