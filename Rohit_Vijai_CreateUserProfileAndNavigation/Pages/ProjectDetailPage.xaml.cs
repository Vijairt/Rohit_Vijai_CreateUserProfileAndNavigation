using Rohit_Vijai_CreateUserProfileAndNavigation.Models;

namespace Rohit_Vijai_CreateUserProfileAndNavigation.Pages
{
    public partial class ProjectDetailPage : ContentPage
    {
        public ProjectDetailPage(ProjectDetailPageModel model)
        {
            InitializeComponent();

            BindingContext = model;
        }
    }
}
