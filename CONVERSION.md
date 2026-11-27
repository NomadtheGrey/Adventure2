# Conversion log

Status: **in progress** - Unity 5.6 hop done locally 2026-11-27; Unity 6 compile fixes below.

The as-found Unity 4.x project lives in `old/` (also tagged `as-found` at
the commit that holds it in its original layout). The modern transcription
will be built at this repository root: a fresh current-Unity project whose
assets and scripts are transcribed from `old/` as needed.

Rules of the transcription:

- `old/` is never edited. It is the reference, not a workspace.
- Nothing is copied blindly: each asset or script that crosses over is
  noted here, with anything that was dropped or rewritten and why.
- Done means: opens with zero console errors, the main scene plays,
  and a build runs.

## Log

- 2026-11-27 - Opened in Unity 5.6 (format upgrade, hop 1), then Unity 6.
  Unity 6 stopped in Safe Mode with 5 compile errors, all in stock
  Standard Assets scripts (none in the project's own code):
  - `ActivateTrigger.cs`: `GameObject.active` assignments (removed API)
    replaced with `SetActive(true/false)`.
  - `MeshCombineUtility.cs`: triangle-strip path removed - the Mesh
    triangle-strip API no longer exists in Unity. `Combine()` now always
    uses its triangle path, which produces the same combined mesh;
    `generateStrips` is accepted and ignored. File kept (rather than
    deleted with its caller `CombineChildren.cs`) because this archive
    has no .meta files, so scene/prefab usage cannot be ruled out from
    the repo alone.
  Status after fixes: awaiting pull + recompile check in the editor.

- 2026-11-27 (later) - Fixes confirmed in Adam's "Updated to Unity 6"
  push (031c792): both scripts carried the fixes in. Unity's own API
  Updater also modernized `targetGameObject.animation.Play()` to
  `GetComponent<Animation>().Play()` in ActivateTrigger during the hops.

- 2026-11-27 (later still) - Second error layer, the removed component
  shortcuts (`collider`, `rigidbody`, `renderer` as built-in properties,
  deleted in Unity 5): replaced with `GetComponent<...>()` in Item.cs,
  Ladder.cs, Inventory.cs (project code) and CombineChildren.cs,
  MouseLook.cs (Standard Assets). Swept project-wide in one pass rather
  than error-by-error. Note, observed not fixed: Item.OnCollisionEnter
  adds the item's OWN gameObject to CollidedObjects twice - that was the
  original behaviour and stays until Adam rules on it.

- 2026-11-27 (layer 3) - CombineChildren.cs: the string-based
  GetComponent/AddComponent overloads (removed from Unity) replaced
  with the generic forms. These were in the same file as the layer-2
  fixes and should have been caught in the same pass - the whole file
  has since been read end to end; nothing else in it uses a removed API.
