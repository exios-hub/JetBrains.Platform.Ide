// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.Actions.Test.TestActionDataRuleProvider
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.DataContext;
using JetBrains.Application.Threading;
using JetBrains.Application.UI.Actions.ActionManager;
using JetBrains.Application.UI.ActionSystem.ActionsRevised.Menu;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using JetBrains.Platform.RdFramework.Actions.Backend;
using JetBrains.Platform.RdFramework.Actions.Frontend;
using JetBrains.Rider.Model;
using JetBrains.Util;
using JetBrains.Util.Logging;
using System;
using System.Collections.Generic;

#nullable disable
namespace JetBrains.IDE.Actions.Test;

[ZoneMarker]
[ShellComponent]
public class TestActionDataRuleProvider : 
  IRdDataRuleProvider,
  IRdDataConstantProvider,
  IRequire<IRdActionsFrontendZone>,
  IRequire<IRdActionsBackendZone>
{
  private readonly ILogger myLogger;
  private Lifetime myRequirementLifetime;
  private RdDataConstant myRdDataConstant;
  private Type myActionRequirementType;
  private IActionRequirement myActionRequirement;

  public TestActionDataRuleProvider(
    Lifetime lifetime,
    ILogger logger,
    IActionManager actionManager)
  {
    this.myLogger = logger;
    actionManager.DataContexts.RegisterDataRule(lifetime, (IDataRule) new DataRule<IActionRequirement>("TestActionRequirement", TestActionWithRequirementDataConstants.REQUIREMENT, (Func<IDataContext, IActionRequirement>) (context => this.myActionRequirement ?? (this.myActionRequirement = this.myActionRequirementType != (Type) null ? this.GetActionRequirement(context, this.myActionRequirementType) : (IActionRequirement) null))));
  }

  IEnumerable<RdDataConstant> IRdDataConstantProvider.GetDataConstants()
  {
    if (this.myRdDataConstant != null)
      yield return this.myRdDataConstant;
  }

  IEnumerable<IDataRule> IRdDataRuleProvider.GetDataRules(RdDataConstant constant)
  {
    TestActionRequirementDataConstant requirementDataConstant = constant as TestActionRequirementDataConstant;
    if (requirementDataConstant != null)
    {
      LogEx.Assert((ILog) this.myLogger, this.myActionRequirementType == (Type) null, "myActionRequirementType == null");
      yield return (IDataRule) new DataRule<IActionRequirement>("TestActionRequirementFromRdDataConstant", TestActionWithRequirementDataConstants.REQUIREMENT, (Func<IDataContext, IActionRequirement>) (context => this.myActionRequirement ?? (this.myActionRequirement = this.GetActionRequirement(context, requirementDataConstant.TestActionRequirementType))));
    }
  }

  public void SetTestActionRequirement<TTestActionRequirement>(
    Lifetime lifetime,
    bool byDataConstant)
  {
    LogEx.Assert((ILog) this.myLogger, this.myActionRequirement == null, "myActionRequirement == null");
    this.myRequirementLifetime = lifetime;
    if (byDataConstant)
      ((Lifetime) ref lifetime).Bracket((Action) (() =>
      {
        if (this.myRdDataConstant != null)
          ILoggerEx.Error<string, RdDataConstant>(this.myLogger, "Not empty prev value of {0} rd data constant: {1}", this.myRdDataConstant.GetType().FullName, this.myRdDataConstant);
        this.myRdDataConstant = (RdDataConstant) new TestActionRequirementDataConstant(typeof (TTestActionRequirement));
      }), (Action) (() =>
      {
        this.myRdDataConstant = (RdDataConstant) null;
        this.myActionRequirement = (IActionRequirement) null;
      }));
    else
      ((Lifetime) ref lifetime).Bracket((Action) (() =>
      {
        if (this.myActionRequirementType != (Type) null)
          ILoggerEx.Error<Type>(this.myLogger, "Not empty prev value of requirement type: {0} ", this.myActionRequirementType);
        this.myActionRequirementType = typeof (TTestActionRequirement);
      }), (Action) (() =>
      {
        this.myActionRequirementType = (Type) null;
        this.myActionRequirement = (IActionRequirement) null;
      }));
  }

  private IActionRequirement GetActionRequirement(IDataContext context, Type requirementType)
  {
    ILogger logger = Logger.GetLogger(requirementType);
    IShellLocks component = ApplicationDataConstantsExtensions.GetComponent<IShellLocks>(context);
    return (IActionRequirement) Activator.CreateInstance(requirementType, (object) this.myRequirementLifetime, (object) logger, (object) component);
  }
}
