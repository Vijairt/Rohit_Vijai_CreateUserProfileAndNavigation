using CommunityToolkit.Mvvm.Input;
using Rohit_Vijai_CreateUserProfileAndNavigation.Models;

namespace Rohit_Vijai_CreateUserProfileAndNavigation.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}