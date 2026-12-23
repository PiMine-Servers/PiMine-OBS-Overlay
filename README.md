# PiMine OBS Overlay (Gorilla Tag)

A lightweight, **100% read-only** BepInEx mod for Gorilla Tag streamers and content creators. It automatically exports live lobby details to separate `.txt` files inside a `Gorilla Tag/PiMineOBS/` folder so you can add, move, and style each element directly inside **OBS Studio** (using Text GDI+ sources with "Read from file").

**Created by:** PiMine / PiMine Servers (YouTube)

---

## Features (Output Files)
All files are automatically generated and updated inside `Gorilla Tag/PiMineOBS/`:
* `roomcode.txt` — Current room code (or `NOT IN ROOM`)
* `privacy.txt` — Lobby status (`PUBLIC` or `PRIVATE`)
* `players.txt` — Live player count (e.g. `4/10`)
* `gamemode.txt` — Active game mode (`INFECTION`, `SUPER INFECTION`, `CASUAL`, `HUNT`, `PAINTBRAWL`)
* `ping.txt` — Live Photon ping in ms (updates once per second)
* `session_time.txt` — Live stopwatch for how long you've been in the current lobby
* `watermark.txt` — Mod credit (`Made by PiMine / PiMine Servers`)

## Safety & Transparency
* **100% Read-Only:** This mod only reads Photon room properties and writes local `.txt` files.
* **No Gameplay Changes:** It does **not** reference `Assembly-CSharp.dll` or `UnityEngine.PhysicsModule.dll`, and contains zero movement, cosmetic, or network-modifying code.

## Installation
1. Make sure you have **BepInEx** installed for Gorilla Tag.
2. Download `PiMineOBS.dll` from the **Releases** tab.
3. Place `PiMineOBS.dll` into `Gorilla Tag/BepInEx/plugins/`.
4. Launch Gorilla Tag once to generate the `Gorilla Tag/PiMineOBS/` folder.
5. In **OBS Studio**, add a **Text (GDI+)** source, check **Read from file**, and select whichever `.txt` file you want to display.

## Credits
Created by **PiMine / PiMine Servers** on YouTube.

## Disclaimer
This product is not affiliated with Another Axiom Inc. or its videogames Gorilla Tag and Orion Drift and is not endorsed or otherwise sponsored by Another Axiom. Portions of the materials contained herein are property of Another Axiom. ©2021 Another Axiom Inc.
