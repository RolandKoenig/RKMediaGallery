using RolandK.AvaloniaExtensions.ViewServices.Base;

namespace RolandK.MediaGallery.ViewServices;

internal class MainWindowHeightProviderViewService(MainWindow mainWindow) : ViewServiceBase, IMainWindowHeightProviderViewService
{
    public double Height => mainWindow.Height;
}