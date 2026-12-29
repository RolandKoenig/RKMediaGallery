using System.Collections.Generic;

namespace RolandK.MediaGallery.Services.RecentlyOpened;

internal class RecentlyOpenedModel
{
    public List<RecentlyOpenedFileModel> Files { get; set; } = new();
}