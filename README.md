# Adventure2 — ARCHIVE, as found

**Status: archived exactly as recovered. Not converted to a modern Unity.**

## Provenance

Recovered from Adam Bailey's Box account (`Unity Projects/Adventure2`) on
2026-11-26 and uploaded file-for-file. Every file's SHA was verified against
the downloaded copy after the push. The first commit in this repo is the
project exactly as it sat in Box; this README arrived in a later commit and
is one of only two files here that aren't original (the other is
`.gitignore`).

## Dating

Unity 4.x era, by the project's own evidence: UnityScript (`.js`) files —
discontinued in 2018 — Visual Studio 2008-format solution files, and no
`ProjectVersion.txt`, which this era of Unity didn't write.

## What it appears to be

A first-person adventure prototype, and the developed sibling of
`Adventure`: its own C# scripts at the Assets root — `PlayerMain.cs`,
`PlayerInput.cs`, `Inventory.cs`, `EndZone.cs`, `SayNorth.cs` — plus
Models, Prefabs, and one scene. An inventory system, a win condition,
and room-and-direction navigation (`SayNorth`): an adventure game
finding its shape.

139 files, ~10 MB.

## What was left behind

Regenerable bulk was not archived: `Library/`, `obj/`, and the ReSharper
cache folder. The `.csproj` and `.sln` files ARE committed, deliberately —
they're part of the as-found state.

## Conversion

Not attempted. Opening this in a modern Unity would auto-upgrade the
project format, but the UnityScript files would need rewriting in C#
by hand. That is a separate project, for another day.
