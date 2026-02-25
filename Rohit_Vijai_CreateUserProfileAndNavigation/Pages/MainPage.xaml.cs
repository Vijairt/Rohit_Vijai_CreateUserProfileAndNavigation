using Rohit_Vijai_CreateUserProfileAndNavigation.Models;
using Rohit_Vijai_CreateUserProfileAndNavigation.PageModels;

namespace Rohit_Vijai_CreateUserProfileAndNavigation.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}