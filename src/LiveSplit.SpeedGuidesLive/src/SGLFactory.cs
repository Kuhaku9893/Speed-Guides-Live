using LiveSplit.Model;
using LiveSplit.SpeedGuidesLive;
using LiveSplit.UI.Components;
using System;

[assembly: ComponentFactory(typeof(SGLFactory))]

namespace LiveSplit.SpeedGuidesLive;

class SGLFactory : IComponentFactory
{
    private const int s_versionMajor = 1;
    private const int s_versionMinor = 0;
    private const int s_versionPatch = 0;

    public static string VersionString => $"{s_versionMajor}.{s_versionMinor}.{s_versionPatch}";

#region IComponentFactory Interface
    public string ComponentName { get { return SGLComponent.Name; } }
    public string Description { get { return SGLComponent.Description; } }
    public ComponentCategory Category { get { return ComponentCategory.Other; } }
    public string UpdateName => ComponentName;
    public string XMLURL => "";
    public string UpdateURL => "";
    public Version Version { get { return Version.Parse(VersionString); } }
    public IComponent Create(LiveSplitState state) { return new SGLComponent(state); }
#endregion
}
