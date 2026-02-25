using Syncfusion.Maui.Toolkit.Charts;

namespace Rohit_Vijai_CreateUserProfileAndNavigation.Pages.Controls
{
    public class LegendExt : ChartLegend
    {
        protected override double GetMaximumSizeCoefficient()
        {
            return 0.5;
        }
    }
}
