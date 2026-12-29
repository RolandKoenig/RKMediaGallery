using RolandK.MediaGallery.PictureConvertUtility.ViewService;
using RolandK.AvaloniaExtensions.Mvvm.Controls;

namespace RolandK.MediaGallery.PictureConvertUtility;

public partial class MainWindow : MvvmWindow
{
    public MainWindow()
    {
        InitializeComponent();
        
        this.ViewServices.Add(new ProgressViewService(
            this.CtrlMainContent,
            this.CtrlProgressText,
            this.CtrlProgressBar));
    }
}