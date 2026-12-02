# Petty

<img src="Petty.ico" alt="Petty’s orange pixel cat icon" width="64" height="64">

Petty puts a tiny pixel animal on your Windows taskbar. Choose from ten animals with their own walk cycles, idle animations, and special actions. Each pet starts at a random spot along the taskbar and alternates between short walks and rests.

## Choose a pet

Right-click your pet and select **Choose pet**. Hover over a tile or focus it with the keyboard to preview its walk. Select a tile to switch animals. Petty remembers your choice the next time it starts.

<img src="docs/images/pet-picker.png" alt="Petty’s dark animal picker with all ten pixel pets" width="350" height="413">

## Controls

| Control | What it does |
| --- | --- |
| Left-click the pet | Pet the animal and see its reaction with pixel hearts. |
| Hold the left mouse button and drag | Pick the animal up. Release it to let it fall back to the taskbar and land with a puff of dust. |
| Right-click the pet | Open the control panel. It follows the animal as it moves and holds still while you press a control. |
| **Pet**, **Stretch**, **Nap**, or **Groom** | Play that animal’s version of the selected animation. |
| **Small**, **Medium**, or **Large** | Resize the pet immediately. |
| **Start with Windows** | Toggle automatic startup for your Windows account. |
| **Quit Petty** | Close the app. |

Pick the named special action in the panel to play it. If the pet is in the air, the action starts after landing.

Use **Back** or **Esc** to return from the pet picker. Press **Esc** in the control panel or click outside it to dismiss it. **Alt+Tab** switches to Petty, which also has an icon in the taskbar.

## Pets and special actions

| Pet | Special action | What you’ll see |
| --- | --- | --- |
| Petty the cat | **Tail flick** | Petty swishes her tail. |
| Penguin | **Belly slide** | The penguin drops onto its belly and slides forward. |
| Capybara | **Balance an orange** | The capybara steadies an orange on its head. |
| Axolotl | **Bubble trail** | A trail of bubbles rises past the axolotl’s gills. |
| Red panda | **Tail snuggle** | The red panda curls up with its striped tail. |
| Frog | **Catch a fly** | The frog flicks out its tongue to catch a fly. |
| Duckling | **Splash** | The duckling dips down in a ripple and splashes water. |
| Otter | **Pebble juggle** | The otter rolls onto its back and tosses a pebble. |
| Hedgehog | **Curl and roll** | The hedgehog curls into a ball and rolls forward. |
| Fox | **Snow pounce** | The fox crouches, jumps, and dives into a puff of snow. |

![Frames from all ten pets, showing idle, walking, stretching, grooming, napping, petting, falling, and special actions](docs/images/pet-animation-frames.png)

## Build and run

Use Windows with the main taskbar at the bottom of the screen and install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Run these commands from the directory containing `Petty.csproj`.

```powershell
dotnet build -c Release
.\bin\Release\net10.0-windows\Petty.exe
```

## Source layout

- [Program.cs](Program.cs) manages the taskbar window, movement, dragging, and saved pet selection.
- [PetMenu.cs](PetMenu.cs) implements the native Windows Forms control panel and pet picker.
- [PetArt.cs](PetArt.cs) draws the original orange cat.
- [Pets/](Pets/) contains the nine other animals, their animation frames, and the shared pixel renderer. [PetCatalog.cs](Pets/PetCatalog.cs) lists the available pets.

## License

[MIT](LICENSE)
