# Petty

<img src="./Petty.ico" alt="Petty's orange pixel cat face" width="64" height="64">

Petty is a tiny animated pixel cat for the Windows taskbar. She spends most of her time blinking, flicking her tail, grooming, stretching, or napping. Between idle animations she walks a short distance along the top edge of the taskbar.

## Controls

- **Left-click** Petty to pet her. She responds with pixel hearts.
- **Right-click** Petty to open the menu. **Start with Windows** toggles autostart for your Windows account. **Exit** closes Petty.

## Build and run

Use Windows with the main taskbar at the bottom of the screen and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/ktn1zz/Petty.git
cd Petty
dotnet build -c Release
.\bin\Release\net10.0-windows\Petty.exe
```

Petty is written in C# with Windows Forms. The pixel sprites are drawn in code.

## License

[MIT](LICENSE)
