@echo off
echo Building SchoolWhatsApp...
dotnet restore SchoolWhatsApp.sln
dotnet build SchoolWhatsApp.sln -c Release
dotnet publish src/SchoolWhatsApp.Presentation/SchoolWhatsApp.Presentation.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish/SchoolWhatsApp
dotnet publish tools/LicenseGenerator/LicenseGenerator.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish/LicenseGenerator
echo Build complete!
pause
