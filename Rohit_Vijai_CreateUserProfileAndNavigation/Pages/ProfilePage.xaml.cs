namespace Rohit_Vijai_CreateUserProfileAndNavigation.Pages
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage(ProfilePageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}
