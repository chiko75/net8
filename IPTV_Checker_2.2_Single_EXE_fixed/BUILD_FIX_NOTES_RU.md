Исправления ошибок компиляции IPTV Checker 2.2

1. Services/M3uPlaylist.cs: добавлен using System.IO для StringReader.
2. MainWindow.xaml.cs: для TextEntryWindow задан Owner = this, затем вызывается ShowDialog() без аргументов.
3. MainWindow.xaml.cs: переменная прогресса объявлена через IProgress<IptvChannel>, чтобы был доступен Report().

Сборку нужно выполнить в Windows с установленным .NET SDK. После запуска publish-single-exe.ps1 успешный результат должен находиться в:
IPTVChecker22\bin\Release\net8.0-windows\win-x64\publish\IPTVChecker22.exe

Эта поставка исправляет три ошибки, показанные в журнале пользователя. Фактическая компиляция в Windows в этой среде не выполнялась.
