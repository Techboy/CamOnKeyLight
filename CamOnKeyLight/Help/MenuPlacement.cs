using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace CamOnKeyLight
{
    public static class MenuPlacement
    {
        public static void Open(Button button)
        {
            ContextMenu? menu = button.ContextMenu;
            if (menu == null)
                return;

            // IsOpen with no target puts the popup at the virtual-screen origin,
            // which is the top-left of the primary monitor even when the button
            // is on another screen. Bottom follows the button's window, so the
            // menu stays on that monitor and uses that monitor's DPI.
            menu.PlacementTarget = button;
            menu.Placement = PlacementMode.Bottom;
            menu.IsOpen = true;
        }
    }
}
