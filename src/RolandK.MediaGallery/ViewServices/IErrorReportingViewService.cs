using System;
using System.Threading.Tasks;
using RolandK.AvaloniaExtensions.ViewServices.Base;

namespace RolandK.MediaGallery.ViewServices;

public interface IErrorReportingViewService : IViewService
{
    Task ShowErrorDialogAsync(Exception exception);
}