# Cleanup previous contents of publish directory
Remove-Item ../publish -Recurse -Force
mkdir ../publish

# Create macOS app package (RK Media Gallery)
dotnet publish -c Release -r osx-arm64 --self-contained -o ../publish/RKMediaGallery/Contents/MacOS -p:PublishReadyToRun=true ../src/RolandK.MediaGallery/RolandK.MediaGallery.csproj
cp -r ../macos-app-template/mediagallery/* ../publish/RKMediaGallery/Contents
mv ../publish/RKMediaGallery "../publish/RolandK MediaGallery.app"

# Create macOS app package (RK Media Gallery)
dotnet publish -c Release -r osx-arm64 --self-contained -o ../publish/RKMediaGalleryConvertUtility/Contents/MacOS -p:PublishReadyToRun=true ../src/RolandK.MediaGallery.PictureConvertUtility/RolandK.MediaGallery.PictureConvertUtility.csproj
cp -r ../macos-app-template/mediagallery-convertutility/* ../publish/RKMediaGalleryConvertUtility/Contents
mv ../publish/RKMediaGalleryConvertUtility "../publish/RolandK MediaGallery ConvertUtility.app"