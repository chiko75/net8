# Сборка IPTV Checker 2.2 в один EXE

Проект настроен для автономной публикации под Windows 10/11 x64 (.NET 8, WPF).

## Сборка

1. На Windows установите .NET 8 SDK (или Visual Studio 2022 с компонентом разработки классических приложений .NET).
2. Распакуйте архив.
3. Откройте PowerShell в корне распакованной папки.
4. Выполните:

```powershell
.\publish-single-exe.ps1
```

Или откройте `IPTVChecker22.sln` в Visual Studio и выполните публикацию проекта с профилем `win-x64`, Self-contained и Single file.

## Где будет EXE

`IPTVChecker22\bin\Release\net8.0-windows\win-x64\publish\IPTVChecker22.exe`

## Важно

- Публикация включает .NET Runtime в один файл; отдельно устанавливать .NET 8 на целевом ПК не требуется.
- Целевая архитектура — Windows x64.
- WPF и .NET могут извлекать некоторые нативные компоненты во временную папку при запуске; это штатное поведение single-file deployment.
- В текущей среде отсутствуют Windows и .NET SDK, поэтому сам EXE здесь не собран и запуском не проверен. Скрипт выполняет реальную сборку на Windows с установленным .NET 8 SDK.
