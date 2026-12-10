using System.Runtime.InteropServices;
using FFXIVClientStructs.FFXIV.Client.UI;

namespace ScrollableTabs;

[StructLayout(LayoutKind.Explicit, Size = 0x418)]
public struct CustomAddonBait
{
    [FieldOffset(0x358)] public TabController TabController;
}
