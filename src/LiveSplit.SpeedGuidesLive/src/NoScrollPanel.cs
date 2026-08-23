using System.Drawing;
using System.Windows.Forms;

namespace LiveSplit.SpeedGuidesLive;

public class NoScrollPanel : Panel
{
    public NoScrollPanel() : base()
    {

    }

    protected override Point ScrollToControl(Control activeControl)
    {
        return AutoScrollPosition;
    }
}
