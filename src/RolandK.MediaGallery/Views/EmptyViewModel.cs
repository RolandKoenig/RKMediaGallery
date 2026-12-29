using Avalonia.Controls;
using RolandK.MediaGallery.Controls;
using RolandK.MediaGallery.Util;

namespace RolandK.MediaGallery.Views;

public class EmptyViewModel(string title) : OwnViewModelBase, INavigationTarget
{
    public static readonly EmptyViewModel EmptyViewModelInstance = new("");
    
    public string Title { get; } = title;

    public Control CreateViewInstance()
    {
        return new EmptyView();
    }
}