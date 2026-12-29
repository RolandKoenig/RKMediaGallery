using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RolandK.MediaGallery.Controls;
using RolandK.MediaGallery.Services;
using RolandK.MediaGallery.Util;
using RolandK.AvaloniaExtensions.ViewServices;

namespace RolandK.MediaGallery.Views;

public partial class HomeViewModel : OwnViewModelBase, INavigationTarget
{
    public static readonly HomeViewModel EmptyViewModel = new();
    
    [ObservableProperty]
    private string _mediaDirectory = string.Empty;

    [ObservableProperty]
    private bool _hasRecentlyOpened;

    private bool _isFirstNavigation = true;
    
    public string Title { get; } = "Home";
    
    public Control CreateViewInstance()
    {
        return new HomeView();
    }
    
    [RelayCommand]
    private async Task SelectMediaDirectoryAndStartAsync()
    {
        var srvOpenDirectoryDialog = this.GetViewService<IOpenDirectoryViewService>();

        var directory = await srvOpenDirectoryDialog.ShowOpenDirectoryDialogAsync(
            "Select Media Directory");
        if (string.IsNullOrEmpty(directory))
        {
            return;
        }

        await NavigateToDirectoryAsync(directory);
    }

    private async Task NavigateToDirectoryAsync(string directory)
    {
        var srvNavigation = this.GetViewService<INavigationViewService>();
        base.GetService(out IRecentlyOpenedFilesService srvRecentlyOpened);

        await srvRecentlyOpened.AddOpenedFileAsync(directory);
        this.MediaDirectory = directory;
        
        var viewModel = ViewController.GetViewModelVorDirectory(directory);
        srvNavigation.NavigateTo(viewModel);
    }

    protected override async void OnAssociatedViewChanged(object? associatedView)
    {
        base.OnAssociatedViewChanged(associatedView);
        
        if ((associatedView != null) &&
            (_isFirstNavigation == true))
        {
            _isFirstNavigation = false;
            await this.NavigateToRecentlyOpenedDirectory();
        }

        if (associatedView != null)
        {
            base.GetService(out IRecentlyOpenedFilesService srvRecentlyOpened);
            this.HasRecentlyOpened = !string.IsNullOrEmpty(
                await srvRecentlyOpened.TryGetLastOpenedFileAsync());
        }
    }

    [RelayCommand(CanExecute = nameof(HasRecentlyOpened))]
    private async Task NavigateToRecentlyOpenedDirectory()
    {
        base.GetService(out IRecentlyOpenedFilesService srvRecentlyOpened);

        var recentlyOpenedFiles = await srvRecentlyOpened.GetAllRecentlyOpenedFilesAsync();
        if (recentlyOpenedFiles.Count > 0)
        {
            await NavigateToDirectoryAsync(recentlyOpenedFiles[0]);
        }
    }
}