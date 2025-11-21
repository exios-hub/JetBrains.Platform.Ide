// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.AddReference.Action.AddReferenceController
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Annotations;
using JetBrains.Application.I18n;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Controls.GotoByName;
using JetBrains.Application.UI.Controls.JetPopupMenu;
using JetBrains.Application.UI.Controls.JetPopupMenu.Detail;
using JetBrains.DataFlow;
using JetBrains.DocumentManagers.Transactions;
using JetBrains.Lifetimes;
using JetBrains.ProjectModel;
using JetBrains.Text;
using JetBrains.UI.RichText;
using JetBrains.Util;
using JetBrains.Util.Media;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JetBrains.IDE.AddReference.Action;

public class AddReferenceController : GotoByNameController
{
  private readonly IList<IAddReferenceItem> myItems;
  private readonly IProjectModelEditor myEditor;
  private readonly IProject myProject;

  public AddReferenceController(
    Lifetime lifetime,
    [NotNull] GotoByNameModel model,
    [NotNull] IShellLocks locks,
    IList<IAddReferenceItem> items,
    IProjectModelEditor editor,
    IProject project)
    : base(lifetime, model, locks)
  {
    this.myItems = items;
    this.myEditor = editor;
    this.myProject = project;
  }

  protected virtual bool ExecuteItem(JetPopupMenuItem item, ISignal<bool> closeBeforeExecute)
  {
    if (!(item.Key is IAddReferenceItem key))
      return false;
    ISolution solution = this.myProject.GetSolution();
    DefaultReferenceExecutor visitor = new DefaultReferenceExecutor(this.myEditor, this.myProject);
    IProjectToModuleReference reference = key.Visit<IProjectToModuleReference>((AddReferenceItemVisitor<IProjectToModuleReference>) visitor);
    if (reference != null)
      solution.GetComponent<AddReferenceNavigationHandlerDefault>().OnReferenceAdded(reference);
    return true;
  }

  public virtual int MenuItemsCountLimit => 20;

  protected virtual bool UpdateItems(
    string filterString,
    Func<IEnumerable<JetPopupMenuItem>, GotoByNameController.AddItemsBehavior, bool> itemsConsumer)
  {
    IdentifierMatcher matcher = new IdentifierMatcher(filterString, (IdentifierMatchingStyle) 2, (TypoCorrectionType) 0);
    IEnumerable<JetPopupMenuItem> jetPopupMenuItems = this.myItems.Where<IAddReferenceItem>((Func<IAddReferenceItem, bool>) (x => matcher.Matches(x.Presentation))).Select<IAddReferenceItem, JetPopupMenuItem>((Func<IAddReferenceItem, JetPopupMenuItem>) (x =>
    {
      string presentation = x.Presentation;
      this.AppendText(JetBrains.UI.RichText.RichText.op_Implicit(presentation), x.Modificators);
      IAddReferenceItem addReferenceItem = x;
      MenuItemDescriptor menuItemDescriptor = new MenuItemDescriptor((object) x);
      menuItemDescriptor.Text = JetBrains.UI.RichText.RichText.op_Implicit(LocalizedStringExtensions.NON_LOCALIZABLE(presentation));
      VirtualFileSystemPath path = x.Path;
      menuItemDescriptor.Tooltip = JetBrains.UI.RichText.RichText.op_Implicit(path != null ? LocalizedStringExtensions.NON_LOCALIZABLE(((FileSystemPathBase<VirtualFileSystemPath, VirtualFileSystemEntryInfo, VirtualDirectoryEntryData>) path).FullPath) : (string) null);
      menuItemDescriptor.Style = (MenuItemStyle) 1;
      return new JetPopupMenuItem((object) addReferenceItem, (IMenuItemDescriptor) menuItemDescriptor);
    }));
    int num = itemsConsumer(jetPopupMenuItems, (GotoByNameController.AddItemsBehavior) 1) ? 1 : 0;
    return true;
  }

  private void AppendText(JetBrains.UI.RichText.RichText text, AddReferenceItemModificators referenceItemPriority)
  {
    if (referenceItemPriority.HasFlag((Enum) AddReferenceItemModificators.ReferenceToSelf))
      text.Append(" (Reference to Self)", TextStyle.FromForeColor(JetRgbaColors.Red));
    else if (referenceItemPriority.HasFlag((Enum) AddReferenceItemModificators.AlreadyAdded))
      text.Append(" (Reference is already added)", TextStyle.FromForeColor(JetRgbaColors.Red));
    else if (referenceItemPriority.HasFlag((Enum) AddReferenceItemModificators.IncompatibleFramework))
    {
      text.Append(" (Incompatible platform)", TextStyle.FromForeColor(JetRgbaColors.Red));
    }
    else
    {
      if (!referenceItemPriority.HasFlag((Enum) AddReferenceItemModificators.ProjectWillAddCircular))
        return;
      text.Append(" (Will introduce circular depenency)", TextStyle.FromForeColor(JetRgbaColors.Red));
    }
  }
}
