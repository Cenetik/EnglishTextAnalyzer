@echo off
echo Building English Text Analyzer...

:: Очистка предыдущих сборок
if exist "bin\Release" rmdir /s /q "bin\Release"
if exist "publish" rmdir /s /q "publish"

:: Сборка в Release конфигурации
dotnet build --configuration Release --no-restore

if %ERRORLEVEL% NEQ 0 (
    echo Build failed!
    pause
    exit /b 1
)

:: Публикация для Windows x64
echo Publishing for Windows x64...
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output "publish\win-x64" /p:PublishSingleFile=true /p:PublishTrimmed=true

:: Публикация для Windows x86
echo Publishing for Windows x86...
dotnet publish --configuration Release --runtime win-x86 --self-contained true --output "publish\win-x86" /p:PublishSingleFile=true /p:PublishTrimmed=true

:: Копирование конфигурационных файлов
copy "appsettings.json" "publish\win-x64\"
copy "translators.json" "publish\win-x64\"
copy "appsettings.json" "publish\win-x86\"
copy "translators.json" "publish\win-x86\"

echo Build completed successfully!
echo Files are in the 'publish' folder.
pause
