Нужен .NET SDK 10. Команды для PowerShell, из папки, где лежит `M3BasicGame.slnx`:

```powershell
dotnet publish M3BasicGame/Platforms/DesktopGL -c Release -r win-x64 --self-contained -p:DebugType=none -o publish/M3BasicGame-win-x64
Compress-Archive -Path publish/M3BasicGame-win-x64 -DestinationPath publish/M3BasicGame-win-x64.zip -Force
```

Результат: `publish/M3BasicGame-win-x64.zip`. Для запуска распакуйте архив целиком и откройте
`M3BasicGame.exe`. Устанавливать .NET не требуется.

- Сборка работает только на 64-разрядной Windows.
- Папки `Content` и `Settings` должны лежать рядом с exe. Файлы в `Settings` можно менять без пересборки.
- Exe не подписан: если появится окно SmartScreen, нажмите «Подробнее» → «Выполнить в любом случае».
