using System.Drawing;
using System.Windows.Forms;

namespace PirateParrot.App
{
    /// <summary>Панель с прокруткой без «доезда» к активному контролу: WinForms сам подкручивает AutoScroll-панель
    /// при смене фокуса/возврате к окну, из-за чего длинные настройки прыгали вверх-вниз.</summary>
    public class CrtScrollPanel : Panel
    {
        protected override Point ScrollToControl(Control activeControl)
        {
            return DisplayRectangle.Location;
        }
    }
}
