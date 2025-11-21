// Decompiled with JetBrains decompiler
// Type: JetBrains.IDE.PerClientComponents.IShellClientSession
// Assembly: JetBrains.Platform.Ide, Version=777.0.0.0, Culture=neutral, PublicKeyToken=1010a0d8d6380325
// MVID: 7747882B-2AE6-4BC2-A8D0-7AD9CC0A5BF7
// Assembly location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.dll
// XML documentation location: C:\Users\Aleksandr\.nuget\packages\jetbrains.platform.core.ide\252.0.20250812.212219\DotFiles\JetBrains.Platform.Ide.xml

using JetBrains.Application.Parts;

#nullable enable
namespace JetBrains.IDE.PerClientComponents;

/// <summary>
///   An object associated with each participant working inside an IDE.<br />
///   It can be injected in components either marked as <see cref="T:JetBrains.IDE.PerClientComponents.ShellPerClientComponentAttribute" /> or
///   <see cref="T:JetBrains.IDE.PerClientComponents.SolutionPerClientComponentAttribute" /> or can be used to retrieve other shell and solution
///   per-client components with <see cref="M:JetBrains.IDE.PerClientComponents.IClientSession.GetComponent``1">IClientSession.GetComponent</see>.<br />
///   If client is disconnected, this session's lifetime will be terminated.<br />
///   It will also be terminated in case of shell or solution containers termination.<br />
/// </summary>
[DeadlockSafeFor(typeof (ShellPerClientComponentAttribute))]
public interface IShellClientSession : IClientSession
{
  ShellPerClientComponents Container { get; set; }
}
