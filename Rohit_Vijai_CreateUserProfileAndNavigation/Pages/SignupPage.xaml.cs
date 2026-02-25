namespace Rohit_Vijai_CreateUserProfileAndNavigation.Pages
{
    public partial class SignupPage : ContentPage
    {
        private readonly SignupPageModel _model;

        public SignupPage(SignupPageModel model)
        {
            InitializeComponent();
            _model = model;
            BindingContext = _model;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _model.ClearForm();
        }
    }
}
