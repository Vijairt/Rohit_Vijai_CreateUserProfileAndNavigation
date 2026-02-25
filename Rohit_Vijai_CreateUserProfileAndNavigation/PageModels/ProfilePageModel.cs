using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Rohit_Vijai_CreateUserProfileAndNavigation.PageModels
{
    [QueryProperty(nameof(Username), "username")]
    [QueryProperty(nameof(Email), "email")]
    public partial class ProfilePageModel : ObservableObject
    {
        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [RelayCommand]
        private async Task SignOutAsync()
        {
            await Shell.Current.GoToAsync("//signup");
        }
    }
}
