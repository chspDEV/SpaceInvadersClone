# Space Invaders Clone

A Space Invaders clone built with **MonoGame** and **C#**.

![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-blue)
![Language](https://img.shields.io/badge/language-C%23-239120)
![Framework](https://img.shields.io/badge/framework-MonoGame-critical)
![License](https://img.shields.io/badge/license-MIT-green)

---

## About

A faithful recreation of the classic 1978 Taito arcade game. The player controls a laser cannon at the bottom of the screen, shooting down waves of descending aliens before they reach the ground.

Built as a learning project to explore game development fundamentals with MonoGame.

---

## Gameplay

- Move the cannon left and right
- Shoot projectiles to destroy alien invaders
- Aliens descend in formation and accelerate as their numbers decrease
- Survive all waves without letting the aliens reach the bottom

---

## Controls

| Key | Action |
|---|---|
| `←` / `→` Arrow Keys | Move cannon |
| `Space` | Shoot |
| `Escape` | Quit |

---

## Requirements

- [.NET 6 SDK](https://dotnet.microsoft.com/download) or later
- [MonoGame 3.8+](https://www.monogame.net/downloads/)

---

## Getting Started

```bash
# Clone the repository
git clone https://github.com/chspDEV/SpaceInvadersClone.git
cd SpaceInvadersClone

# Restore dependencies and run
dotnet run --project SpaceInvadersClone
```

Or open `SpaceInvadersClone.sln` in **Rider**, **Visual Studio**, or **VS Code** and run from there.

---

## Project Structure

```
SpaceInvadersClone/
├── SpaceInvadersClone/     # Main game project
│   ├── Content/            # Assets (sprites, sounds, fonts)
│   └── ...                 # Game source files
├── SpaceInvadersClone.sln  # Solution file
└── LICENSE
```

---

## Built With

- [MonoGame](https://www.monogame.net/) — cross-platform game framework
- [C#](https://learn.microsoft.com/en-us/dotnet/csharp/) — primary language
- [Rider](https://www.jetbrains.com/rider/) — IDE

---

## License

MIT License — see [LICENSE](LICENSE) for details.

© 2026 Carlos Henrique de Souza Pinto
