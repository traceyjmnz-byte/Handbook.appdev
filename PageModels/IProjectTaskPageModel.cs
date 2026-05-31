using CommunityToolkit.Mvvm.Input;
using Handbook.appdev.Models;

namespace Handbook.appdev.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}