using RolandK.InProcessMessaging;

namespace RolandK.MediaGallery.Messages;

[InProcessMessage]
public record MainWindowSizeChangedMessage(double Width, double Height);