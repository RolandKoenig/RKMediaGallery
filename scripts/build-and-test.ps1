# Common cleanup
dotnet clean "../RolandK.MediaGallery.core.slnf"

# Build and test
dotnet build -c Debug "../RolandK.MediaGallery.core.slnf"
dotnet test -c Debug "../RolandK.MediaGallery.core.slnf"