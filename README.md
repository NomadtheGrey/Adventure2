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

## What it is

A first-person adventure toolbox — one main scene and a ring of mechanic
experiments around a working core:

- `Inventory.cs` is real and finished-feeling: a list of carried items
  cycled with the mouse scroll wheel.
- Around it, prefab-sized experiments, each in its own folder: a `Portal`
  (collision detection in place — its success message is "Yay, I was hit
  by something!"), a `Ladder`, a `Magnet`, a flickering `Torch`, a
  disappearing sphere, opening gates, and ceilings that hide and show
  as you move between rooms.
- `SayNorth.cs` drives an in-world TextMesh signpost that reads NORTH —
  a compass marker standing in the scene itself.
- Some pieces are still shells (`PlayerMain.cs` is an empty template),
  which is the honest state of a toolbox mid-assembly.

139 files, ~10 MB.

## What was left behind

Regenerable bulk was not archived: `Library/`, `obj/`, and the ReSharper
cache folder. The `.csproj` and `.sln` files ARE committed, deliberately —
they're part of the as-found state.

## Conversion

Not attempted. Opening this in a modern Unity would auto-upgrade the
project format, but the UnityScript files would need rewriting in C#
by hand. That is a separate project, for another day.
