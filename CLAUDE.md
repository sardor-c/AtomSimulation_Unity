# AtomSimulation Unity course: notes for Claude Code sessions

This repo is **the course**: the user rebuilds the AtomSimulation project (hydrogen atom: Bohr 2D model, quantum
orbitals as GPU particles, ray-marched volume, UI Toolkit panel) step by step to learn **Unity, math and physics**.
Claude works here in **tutor mode**, the same way as in `C:\dev\OPENGL_SIMULATIONS\opengl_fluid_sim_scratch`
(read that repo's `CLAUDE.md` and `docs/` when in doubt about style). This file is the source of truth and the
cross-machine memory (it travels through GitHub).

## The user

- Writes in Uzbek; all lessons and answers in Uzbek. Keep technical terms in English (GameObject, shader, compute
  buffer, wave function), explained in Uzbek.
- **Knows almost no math or physics (the user's own words).** Explain every math and physics concept from zero,
  however basic (vector, sin/cos, radian, force, energy, probability, integral as a sum): an everyday example,
  small numbers worked by hand, then where it is in the code. No unexplained notation; avoid Greek letters and
  calculus symbols, or introduce each one in words first.
- Learning Unity from scratch. **Editor = VS Code** (said 2026-12-06; on 2026-12-26 they confirmed the lessons should
  say so too: 00–04 were rewritten, all new lessons use VS Code, never Rider). VS Code with the Unity, C# and C# Dev Kit
  extensions is installed on this PC.
- Windows PC (RTX 3060, i5-12400F, 165 Hz monitor) and a MacBook (used in the OpenGL course). **On 2026-11-26 the
  user said they want to continue this course on the MacBook** (see "macOS" below). Answered 2026-11-28: the Mac is
  a **MacBook Pro with M1 Pro** (Apple silicon; that model has a 120 Hz ProMotion display, not measured). **All
  Claude sessions stay on this Windows PC**; on the Mac the user only does `git pull` and builds the project there.
- Wants the geometry and the origin of every number explained on the spot: on 2026-11-28 they asked for a full
  explanation of where lesson 01's FOV numbers (0.577 etc.) come from, which the lesson had deferred to lesson 09
  ("hozir jadval yetadi"). Don't defer such explanations; if a number appears in a lesson, derive it there.

## Tutor mode

1. **The user does 100% of the project work themselves**: every editor action (scenes, GameObjects, materials,
   settings), every script, shader, asmdef, `.gitignore`, git commands. Claude writes only:
   - lessons: `docs/NN-topic.md` (Uzbek), listed in `docs/README.md` (table of contents);
   - YouTube video scripts: `docs/video/` (user's request 2026-12-06, see "YouTube video scripts" below);
   - this `CLAUDE.md`.
   Do NOT create or edit `Assets/`, `Packages/`, `ProjectSettings/`. Exception, on the user's request: Claude created
   the empty project itself on 2026-11-22 (`unity projects create AtomSimulation_Scratch --template 3d --no-cloud`,
   Unity 6000.6.9f1; URP blank template + Pipeline package, Cinemachine, Run In Background).
2. **Lesson format (same as the OpenGL course):** a step-by-step guide, not "all theory, then all code". Each step =
   theory for that step → only that step's code/editor actions and exactly where they go (new files whole, changes
   as ```diff blocks with context lines) → "Ishga tushirib ko'ring" (Play, what you should see). The project
   compiles and runs after every step. After each step a collapsed `<details>` block holds the full changed file.
   End: "nima buzilsa nima bo'ladi" table (measured), optional experiments (few), glossary (Lug'at), next lesson.
   Few tasks, no graded exercises. Chat reply = short summary + link to the lesson file.
3. **Verify every code sample in a scratch copy, never in the project** (recipe below). Every intermediate step
   must compile with 0 errors/warnings; measure the claims written in the lesson.
4. One lesson at a time. Wait until the user says it is done; review their work if asked (read their files; to run
   it, copy the project to the scratchpad — their GUI Editor locks the original), explain mistakes, then go on.
5. Prove claims by running things, not by assertion. Build/compile problems: help when the user is stuck.
6. At session start: `git status -sb`, `git log --oneline -3` (once the user has set up git in lesson 00).
   After each lesson remind them to commit and push.

## Verification recipe (worked on 2026-11-22, again with 6000.6.11f1 on 2026-11-28)

```
robocopy C:\dev\UNITY\AtomSimulation_Scratch <scratchpad>\<name> /E /XD Temp Logs .git     (~1.1 GB, 1-2 min)
"C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe" -batchmode -projectPath <copy> -logFile <log>
    (run in background, NO -quit: stays resident and serves the Pipeline API)
unity status --until-ready --project-path <copy>
unity recompile --project-path <copy> --format json            (compile errors/warnings)
unity command script eval '<C#>' --project-path <copy>          (build scenes, read state)
unity command editor.playmode start|stop --project-path <copy>
unity command console status / console get -- --since <cursor> --tail 100000 --level error
```
Shut the batch Editor down at the end of the session (it holds a license seat).

Pitfalls of this recipe:
- The scratchpad path is long: URP's `TraceRenderingLayerMask.urtshader` fails to import (`DirectoryNotFoundException`,
  260-char path limit). Harmless for our checks; the user's short project path doesn't have it.
- Batch mode has no window focus, so the Input System disables the keyboard. To simulate keys:
  `InputSystem.settings.backgroundBehavior = IgnoreFocus`, `editorInputBehaviorInPlayMode =
  AllDeviceInputAlwaysGoesToGameView`, `InputSystem.AddDevice<Keyboard>()`, then per key press in one eval:
  `EnableDevice(kb)` + `QueueStateEvent(kb, new KeyboardState(Key.UpArrow))`, and release in the next eval.
- The console keeps the last 2000 entries; an exception thrown every frame pushes earlier entries out.
- The batch Editor opens with no scene: `EditorSceneManager.OpenScene("Assets/AtomSim/Scenes/AtomSimulation.unity")`
  first, otherwise `Camera.main` is null. Long C# goes through `unity command script eval --file <path.cs>`
  (`--internals true` for internal Editor APIs).
- Looking at the result (2026-11-28): in Play mode, `cam.targetTexture = rt; cam.Render();` works in URP batch mode
  (dx12), post-processing included. For a PNG use an sRGB ARGB32 RT and force alpha to 255 before `EncodeToPNG`
  (the background colour has alpha 0, the PNG would look white). For raw HDR values use an ARGBHalf linear RT with
  `renderPostProcessing = false`. Compute sample pixels with `WorldToViewportPoint` while `targetTexture` is still
  set (otherwise the aspect is the batch screen's). PIL (Python 3.11, `py -3`) is installed for crops/side-by-sides.
  Volume changes made from eval show up only after one extra render; `component.active = false` did not take
  effect, overriding the parameter did.
- MSAA in RT renders (measured 2026-12-02, URP 17.6 `GetIntermediateTexturesMSAA`): a camera with a
  `targetTexture` uses `targetTexture.antiAliasing`, one without (the Game view) uses `asset.msaaSampleCount`. So in
  eval renders set `rt.antiAliasing = n`; changing only the asset changed nothing. `QualitySettings.antiAliasing`
  stayed 0 after a scripted asset change. `editor.playmode start` prints nothing on success; check with
  `Application.isPlaying`. Shut the batch Editor down with `unity close <copy>`.
- Deleting a `.meta` locally does NOT break references: Unity re-creates it with the same GUID from `Library`.
  A changed GUID (what a fresh clone without the `.meta` gets) does: component shows as missing,
  `The referenced script (Unknown) on this Behaviour is missing!`.

## macOS (written 2026-11-26 on the Windows PC — NOTHING here is tested on a Mac yet)

- The user's guide for the move is `docs/00b-macbookga-kochish.md` (commit WIP + push, Hub, Editor 6000.6.9f1 via
  `unityhub://6000.6.9f1/8c45277fb9c5`, clone into `~/dev/UNITY/AtomSimulation_Scratch`, Rider via
  `Unity → Settings... → External Tools`, checks). When the user reports what really happened on the Mac, correct
  that guide and replace this section's guesses with measured facts. Known so far (from git, 2026-11-28): the Mac
  installed **6000.6.11f1**, not the 6000.6.9f1 the guide names, and the project opened and was upgraded to it
  (`79ddcfb`); lesson 01 was finished there. The user has not reported other details of the move.
- **Workflow (decided 2026-11-28):** Claude sessions run only on the Windows PC (verification recipe above, reference
  project `../AtomSimulation` available here). The user does the lesson work on the Mac and pushes from there.
  Claude's docs/CLAUDE.md changes are committed and pushed from the Windows PC (by the user), then pulled on the Mac.
  Both machines commit to `main`, so: at session start `git fetch`; if `origin/main` is ahead, ask the user to
  `git pull` here before Claude edits docs (otherwise the docs commit diverges). To review the user's Mac work
  without pulling, read it with `git show origin/main:<path>`; to run it, pull first, then copy to the scratchpad.
- Claude cannot run the user's Mac build, so Mac-only results in lessons are expectations until the user reports
  them (same rule as the OpenGL course). Write shortcuts as "Ctrl+S (Mac: Cmd+S)" and menu paths for both
  (`Edit → Preferences...` on Windows, `Unity → Settings...` on macOS). Numbers measured here (165 Hz `dt`, FPS)
  differ on the Mac: say so where a lesson quotes them.
- Expected differences that matter later: graphics API is Metal (no geometry shaders; compute shaders are
  supported), display 60/120 Hz so measured `dt`/FPS numbers differ, Scene-view navigation on a trackpad,
  `Cmd+Delete` / `Return` instead of `Delete` / `F2` in the Hierarchy, lesson 16 build is a `.app`, not `.exe`.
  Verify each on the Mac before stating it as fact in a lesson.

## Project facts (checked 2026-11-22)

- **Unity 6000.6.11f1 since `79ddcfb`** (the Mac install upgraded the project from 6000.6.9f1; same commit moved
  Cinemachine to 6.6.0, Pipeline 1.0.1, deleted `Assets/TutorialInfo` and `Readme.asset`, added `Assets/AtomSim.meta`).
  The Windows PC has both 6000.6.9f1 and 6000.6.11f1 (installed by Claude on 2026-11-28 with the user's OK, via
  `unity install 6000.6.11f1 --changeset 34837772f4f8 --yes --no-child-modules`, 3.8 GB). Graphics API here: dx12.
- URP 17.6.0, Input System 1.20.1 (**Active Input Handling = Input System only**: the old
  `UnityEngine.Input` throws `InvalidOperationException ... switched active Input handling to Input System package`).
- Enter Play Mode Options enabled with **domain reload disabled** (`m_EnterPlayModeOptions: 1`): static fields keep
  their values between Play sessions. Matters as soon as a lesson uses mutable statics.
- Quality: PC and Mobile levels, each with its own URP asset (`Assets/Settings/PC_RPAsset`, `Mobile_RPAsset`).
  `vSyncCount: 0`.
- Scene templates in URP: Basic (URP) = Main Camera at (0, 1, -10), FOV 60, Skybox background + Directional Light.
- Editor menus (6000.6): `Assets/Create/Scripting/MonoBehaviour Script`, `Assets/Create/Material`,
  `Assets/Create/Shader/URP Unlit Shader`, `Assets/Create/Shader/Compute Shader`,
  `Assets/Create/Scripting/Assembly Definition`, `Assets/Create/Testing/Tests Assembly Folder`, `File/Build Profiles`,
  `Edit/Preferences...` → External Tools, `Window/General/Test Runner`, `Window/Analysis/Profiler`.
- Folder sizes after create: Library 986 MB / 22 085 files; Assets 220 KB, ProjectSettings 117 KB, Packages 20 KB.
- Color space Linear. `PC_RPAsset`: HDR on, its own Volume Profile = `Assets/Settings/SampleSceneProfile` (Bloom
  threshold 1 / intensity 0.25, Tonemapping Neutral, Vignette 0.2): it applies as soon as the camera's Post
  Processing is on, even without a Volume; a scene Volume overrides only the ticked fields (measured 2026-11-28).
- Measured 2026-11-28: a material Color property **with `[HDR]` is passed to the shader without the sRGB→linear
  conversion**, without `[HDR]` it is converted (grey 0.5 → 0.214). LineRenderer vertex colours are converted too.
  So switching a Lit material (`_BaseColor` stored as sRGB) to a shader with `[HDR] _BaseColor` makes the colour
  pastel; lesson 02's Glow therefore uses a plain `_BaseColor` + separate `_Intensity` float.
- Thin lines vs Game view size (measured 2026-12-02): camera at -55, FOV 60 shows 63.5 units, so 1 unit =
  H / 63.5 px. Lines under 1 px break up without MSAA (0.06-wide orbits: 0% gaps at 1080 px, 2–10% at 720,
  17–23% at 540); MSAA 4x gives 0% at all sizes; FXAA/SMAA leave the gaps unchanged. The editor uses the PC quality
  level (`m_CurrentQuality: 1`), i.e. `PC_RPAsset`; MSAA there was Disabled until lesson 02 step 5. Saving
  `PC_RPAsset` also adds 4 new serialized fields (asset written by an older URP). Game view "Low Resolution Aspect
  Ratios" defaults to `pixelsPerPoint <= 1` (read from IL of `GameViewSizes.DefaultLowResolutionSettingForStandalone`),
  so it is off by default on Retina.
- Menus (6000.6.11): `Assets/Create/Shader/URP Unlit Shader`, `Assets/Create/Rendering/Volume Profile`,
  `GameObject/Volume/Global Volume`, `GameObject/3D Object/Quad`; Volume `Add Override → Post-processing → Bloom /
  Tonemapping / Vignette`; Camera `Rendering → Post Processing`. Built-in Quad: 4 verts at (±0.5, ±0.5, 0), uv 0..1,
  tris 0,3,1 / 3,0,2, normal −z. Sphere: 515 verts, 768 tris.

## Reference implementation (`../AtomSimulation/`, on the Windows PC)

Written by Claude. Use it to check physics/values and to compare when the user is stuck — never copy it wholesale.
It is **not a git repo** (checked 2026-11-26; Assets + Packages + ProjectSettings = 5.3 MB). Claude sessions run on
the Windows PC (decided 2026-11-28), so it is always at hand; the Mac copy suggested in `docs/00b` is optional.
Do not write lessons 02+ from memory: read the matching reference files first.
Map (final file → lesson where it is built):
- `Runtime/Bohr/BohrAtom2D.cs` → 01 (ElectronOrbit, simplified), 02 (lines/glow), 03–05.
- `Runtime/Physics/Hydrogen.cs` → 03 (EnergyEv), 04 (wavelength), 06–07 (Radial, Laguerre, Legendre, Theta, Phi).
- `Runtime/Physics/OrbitalTables.cs` → 08. `Tests/Editor/HydrogenTests.cs` → 03, 06–08.
- `Runtime/Camera/OrbitCamera.cs`, `Runtime/AtomSimController.cs` → 09 (controller grows later).
- `Runtime/Rendering/OrbitalGpuData.cs`, `Shaders/OrbitalParticles.compute`, `OrbitalCommon.hlsl` → 10.
- `Rendering/OrbitalParticleRenderer.cs`, `Shaders/OrbitalParticles.shader` → 11; Flow kernel, phase colours → 12.
- `Rendering/OrbitalVolumeRenderer.cs`, `Shaders/OrbitalVolume.shader` → 13.
- `UI/*` (UXML, USS, TSS, AtomSimUI, SpectrumView) → 14–15. `Shaders/AdditiveLine.shader`, `Glow.shader` → 02.
- `Editor/AtomSimSceneBuilder.cs` builds the scene from code; in the course the user builds the scene by hand
  (teaches the Editor). Values to match: camera FOV 45, background (0.006, 0.008, 0.016), Bloom threshold 0.85 /
  intensity 1.1 / scatter 0.72, Tonemapping Neutral, Vignette 0.28 / 0.45, panel reference 1920x1080 match 1.

## Course plan (draft — adjust with the user, record changes here)

Part I — Unity basics
- 00 Muhit va loyiha: Unity Hub, Editor/Player, project folders, .meta/GUID, packages, editor windows, Rider,
  own scene (Basic URP), solid background, Git + Unity .gitignore + GitHub.
- 01 Birinchi skript: GameObject/Component/Transform, parent/local coords, URP Lit materials, MonoBehaviour
  lifecycle, Debug.Log, deltaTime, SerializeField, Input System. Math: 3D coords, vector, radian, pi, sin/cos,
  Pythagoras, angular speed, period, arc length, FOV (frustum, similar triangles, tangent, aspect ratio, inverse:
  distance = half-height / tan(FOV/2)). Physics: what an atom is, charge, circular motion needs a force,
  why the planetary model fails (foreshadow).
- 02 Yorug'lik chizamiz (written 2026-11-28): orbits as LineRenderers created in code (for loop, array, ?:),
  AdditiveLine and Glow shaders, built-in Quad instead of spheres (Mesh Filter → Quad, mesh/UV explained; no mesh
  from code), HDR via `_Intensity` 4, Bloom/Tonemapping/Vignette in a Global Volume. Math: polygon error
  r(1−cos(π/N)), colour as numbers and adding light, UV ×2−1, length, smoothstep, pow.
Part II — Bohr model (2D)
- 03 Bor atomi (written 2026-12-03): scientific notation, force, centripetal requirement, Coulomb (inverse square),
  electron speed/period from real SI numbers, kinetic/potential/total energy, eV, −13.6 derived, Bohr rule
  m·v·r = n·hbar checked for n = 1, 2, 3, E_n = −13.6/n², r ∝ n², `Hydrogen.cs`, asmdefs, first EditMode tests,
  rename to `BohrAtom2D` (GUID), angular speed ∝ 1/n³, smoothing with Lerp + half-life (0.5^(dt/h), not exp).
- 04 Foton (written 2026-12-05): wave/wavelength/frequency/speed, sin as a frozen wave, light as EM wave, c, nm,
  spectrum + UV/IR, Planck/Einstein, E = h·f = hc/λ, 1239.84 eV·nm derived, transition table, Balmer lines,
  `Hydrogen.HcEvNm/GapEv/PhotonWavelengthNm/PhotonEnergyEv`, mouse → ScreenPointToRay → plane z = 0 (worked by
  hand), normalize, nested class, List/foreach, pooling (SetActive), wave packet (envelope × sin, (−y, x)),
  colour stops + InverseLerp/Color.Lerp, absorption with 0.03 eV tolerance, right-click laser (Inspector λ).
- 05 Nurlanish va spektr (written 2026-12-26): spontaneous emission, cascade, Random.Range, half-life, log2 as "how many
  halvings", mean vs half-life, law of large numbers, series, 4 visible Balmer lines, events, struct, Dictionary,
  `SpectrumStrip`, de Broglie wavelength worked by hand (one wave on orbit 1), standing wave.
Part III — quantum atom
- 06 To'lqin funksiyasi: probability, |psi|^2, 1s, normalisation as a sum (trapezoid), spherical coords, radial part
  (Laguerre), tests (norm, mean radius, nodes).
- 07 Orbital shakllari: n/l/m rules, Legendre, Theta/Phi, real vs complex, s/p/d/f, Density, tests.
- 08 Bulut nuqtalari: histogram, CDF, inverse CDF sampling, OrbitalTables, CPU points mesh, sampler tests.
- 09 3D kamera: OrbitCamera (spherical coords, quaternion, smoothing, log zoom, pan), AtomSimController (modes, keys).
  FOV/tan/frustum are already taught in 01 §5.4: refer back, don't re-teach.
Part IV — GPU
- 10 Compute shader: threads/groups, GraphicsBuffer, Dispatch, PCG random, data textures, Generate kernel.
- 11 Zarrachalarni chizish: RenderPrimitives, SV_VertexID, view-space billboards, additive blend, fire ramp, gamma,
  MaterialPropertyBlock, sphere impostors.
- 12 Faza va oqim: complex numbers as arrows, e^{i m phi}, phase colours (hue), probability current m/rho^2,
  rotation, Flow kernel, cutaway.
- 13 Hajmiy ko'rinish: ray marching, ray-sphere (quadratic), absorption/transmittance, jitter.
Part V — UI and wrap-up
- 14 UI Toolkit: UXML/USS/TSS, PanelSettings, UIDocument, binding to the controller, pointer-over-UI, FPS.
- 15 Bor paneli va spektr: level list, Painter2D SpectrumView, transition events.
- 16 Yakun: standalone build, all tests, Profiler, next ideas.

## YouTube video scripts (started 2026-12-06)

The user wants to publish the course as a YouTube video series: they film themselves (face camera) and the MacBook
screen separately, then edit. Claude writes the scripts in `docs/video/` (the user asked for a separate folder in
`docs`): `README.md` (episode table, how to read a script, one-time Mac recording setup, editing rules, Shorts
ideas) and one file per lesson, `NN-<same slug as the lesson>.md`. Decisions:

- One script per lesson, split into parts A, B, C, ... of 8–20 min; each part works as a separate video or as a
  chapter of one long video (the user has not chosen). Each part = numbered beats with **KADR** (KAMERA / EKRAN /
  EKRAN + KAMERA / GRAFIKA / QO'L = props filmed from above), **AMAL**, **MATN** (spoken Uzbek, "siz" to the viewer,
  numbers/formulas/definitions must stay exact, `<ekrandagi son>` placeholders where the Mac shows its own value),
  **MONTAJ**, rough duration. Each file ends with a graphics list (`G0N-k`, with the lesson section it comes from)
  and a YouTube block (title, description, chapters, thumbnail idea).
- Content comes from the verified lessons, nothing new is claimed; Claude-only parts (reviews of the user's work,
  "men o'lchadim" voice, `CLAUDE.md`/`docs`/`com.unity.pipeline`) are left out. Mac first: Cmd shortcuts,
  `Unity → Settings...`, Windows differences said in one sentence where they matter.
- The video is recorded in a **new project** `~/dev/YouTube/AtomSimulation` (Unity Hub → New project → Universal 3D,
  6000.6.11f1) with its own GitHub repo `AtomSimulation` for viewers, one commit per video (`Video NN: ...`). The
  course project is not touched. `.editorconfig` is copied in before video 01; all video code is K&R (video 01
  converts lesson 01's Allman code; same code otherwise).
- Video 01 hand-worked examples use 60 Hz (dt 0.0167, angle 1.0 → 1.04, (2.025, 3.450)) and 120 Hz instead of
  165 Hz; FPS table 60/120/500 (144/288/1200 rad/s, 23/46/191 turns). Video 01 reorders lesson 01 step 5: part D ends
  with "n = 5 leaves the screen" at camera −30, part E (FOV) derives and sets −55; the frustum side view comes first
  in E. Video 02 does not repeat code (identical to the lesson, already K&R): beats point to lesson sections; adds
  optional "break it" demos taken from the lesson's measured table (no material → magenta, missing `;` → shader
  error on the next line, `uv` without `×2−1` → quarter circle).
- Not verified anywhere: the Unity Hub "New project" window on the Mac (template name, Unity Cloud / Version Control
  toggles, button names: video 00 B1 tells the user to read them off a dry run), Hierarchy rename/delete keys on the
  Mac, whether a Hub-created 6000.6.11 Universal 3D project has MSAA Disabled and the same Enter Play Mode setting as
  the course project had at creation (video 02 prep and video 00 B7 say to look).
- **Videos use VS Code, not Rider** (the user said on 2026-12-06 that VS Code is their editor). Facts used, read from
  `com.unity.ide.visualstudio` 2.0.28 source and Microsoft's "Unity Development with VS Code" page: package
  "Visual Studio Editor" (≥ 2.0.20; the old "Visual Studio Code Editor" package is unmaintained), VS Code extension
  "Unity" by Microsoft (`visualstudiotoolsforunity.vstuc`, pulls in C# + C# Dev Kit), External Tools → Visual Studio
  Code → Regenerate project files, Assets → Open C# Project; Unity writes `<Project>.slnx` + `.csproj` and a
  `.vscode/` folder (`settings.json` hides `*.meta`, scenes, `.mat`/`.asset`, `Library/` etc. via `files.exclude`;
  `launch.json` "Attach to Unity"; `extensions.json`). Video 00 `.gitignore` narration covers `.vscode`, `*.csproj`,
  `*.slnx`. Hedged in the scripts (dry run decides): .NET SDK / sign-in prompts of C# Dev Kit, the Solution Explorer
  view, analyzer UNT0033 "Incorrect message case" showing on `void update()` (video 01 B6; drop the sentence if
  nothing shows), `.shader` highlighting (video 02 prep: maybe plain text, a ShaderLab/HLSL extension is optional),
  Format Document Shift+Option+F applying `.editorconfig` braces.

## Progress

Update this at the end of every session.

- 2026-11-22: Course started. Claude created the empty Unity project (see Tutor mode 1). Lessons 00 and 01 written.
  Lesson 01 code verified in a scratch copy: all 4 intermediate states compile with 0 errors/warnings; in Play mode
  radius stays 4.0000 and the angle follows 2.4 * t (offset 0.047 rad = first frame's deltaTime); Up/Down change n
  with clamp 1..6 (radius 4..24) and log `Orbita: n = 2, radius = 8`; unassigned `m_Electron` gives
  `UnassignedReferenceException` every frame; `Input.GetKeyDown` gives the InvalidOperationException above.
  Not checked by Claude (no GUI): the look of the scene, colours, actual FPS/deltaTime in the user's Editor.
  Measured surprise: in Unity 6.6 a MonoBehaviour whose class name differs from its file name still attaches and
  survives a scene save/reload (lesson 01 says so; don't teach the old "must match or it fails" rule).
  The user called the result "ajoyib ish" and asked to continue the course in new sessions until it is finished.
  Session ended with lessons 00 and 01 written, the user had not started lesson 00 yet; git not initialised yet
  (the user does `git init` in lesson 00, step 6).
- 2026-11-26 (Windows PC): The user said they want to continue on the MacBook. State found: lesson 00 done and
  pushed (`100fa0d`, remote `https://github.com/sardor-c/AtomSimulation_Unity.git`, branch `main`); lesson 01 in
  progress and **uncommitted**: materials `Nucleus`/`Electron`, scene objects `Atom` → `Nucleus`, `Electron` at
  local (4, 0, 0), camera (0, 0, -30), `ElectronOrbit.cs` at the end of step 4 (`m_Radius`, `m_AngularSpeed`,
  `m_Electron` assigned in the scene); step 5 (keyboard, `m_LevelSpacing`) not started. Differences from the
  lesson's step-4 file, all harmless and not yet discussed with the user (no review was asked): class is not
  `sealed`, unused `using System;`, the step-2 `Debug.Log` lines were kept (one in `Start`, one **every frame** in
  `Update`, so the Console floods), position is set before the angle is advanced.
  Written this session: `docs/00b-macbookga-kochish.md` (move guide), README row 00b and 00 → bajarildi, this file.
  Measured: `git mv Assets/AtomSIm Assets/AtomSim` fails on Windows (git 2.45.1, `Invalid argument`); the two-step
  rename through `AtomSim_tmp` plus `git mv` of the folder's `.meta` works and shows as renames.
  Not done by Claude: the WIP commit and push (the user does git), anything on the Mac.
- 2026-11-28 (Windows PC): The user (project already open on the Mac, at lesson 01 step 5) asked to explain FOV in
  §5.4: what it is, how it is computed, the geometry. Rewrote §5.4 of `docs/01-birinchi-skript.md` (view angle,
  Camera Inspector fields, frustum, side-view diagram, similar triangles, tan from the 3.2 unit circle, formula
  `half-height = distance × tan(FOV/2)`, aspect ratio and horizontal FOV 91.5° at 16:9, when the n = 5 electron
  leaves the screen at distance 30 (60°–120° and 240°–300°), inverse: distance ≥ 24.5 / 0.577 = 42.4, why 55);
  5.6 got steps 7 (camera z = -30 in Play to test the prediction) and 8 (frustum gizmo, side view via Scene Gizmo);
  experiment 4 (FOV 30 / 90); glossary rows. Unity was NOT run this session (the user said another Claude session
  was using Unity on this PC): camera values (FOV 60 Vertical, Near 0.3, Far 1000) were read from the scene file,
  Inspector labels and the 179° slider limit from `com.unity.render-pipelines.core` `CameraUI.Drawers.cs`,
  "16:9 Aspect" from the `{0}:{1} Aspect` string in `UnityEditor.CoreModule.dll`, numbers computed in Python.
  Not verified anywhere: the frustum gizmo / Scene Gizmo side-view steps and trackpad zoom on the Mac.
  Found: `Assets/AtomSim.meta` is missing in git and on the Windows disk (lost in the AtomSIm → AtomSim rename in
  `85d4b40`); Unity will create it with a new GUID on whichever machine opens the project first. Told the user to
  commit it from the Mac and to `git pull` on Windows before opening Unity there.
- 2026-11-28, later (Windows PC; another session had meanwhile added `.editorconfig` for K&R braces): the user
  finished lesson 01 on the Mac (`79ddcfb` install to mac, `1d3d723` braces, `2daf9c2` complete 01; the user committed
  `Assets/AtomSim.meta` from the Mac). Their final `ElectronOrbit.cs` works; only nits: unused
  `using System.Reflection.Metadata;` and two `Debug.Log` in `Start` (lesson 02 step 1 replaces the whole file).
  Installed 6000.6.11f1 here (see Project facts). Wrote `docs/02-yoruglik-chizamiz.md`, README 01 → bajarildi,
  02 → yozildi. Verified in a scratch copy with 6000.6.11f1, every step: C# 0 errors / 0 warnings, both shaders
  compile without messages; Play-mode renders looked at (PNG) for every step; keyboard simulation moves the
  highlighted orbit; all "nima buzilsa" rows measured (null line material → magenta; missing `;` → `Shader error in
  'AtomSim/AdditiveLine': syntax error: unexpected token 'return' at ...(41) (on dx12)` + magenta; no `Blend One
  One` → black square around the electron hiding the orbit line and nucleus glow; `uv` not remapped → quarter
  circle in the corner; `i <= OrbitPoints` → `LineRenderer.SetPosition index out of bounds!` per orbit;
  `m_Orbits[level]` → `IndexOutOfRangeException`, orbits stay white; Post Processing off → clipped (1, 1, 0.6)).
  Values chosen by looking at renders (differ from the reference): Nucleus Quad scale 6, Electron 3, orbit widths
  0.06 / 0.12 (step 1: 0.1), Intensity 4 on both glow materials. HDR centre of the nucleus measured 6.25.
  Checker `check02.py` (scratchpad): every code block equals the verified step files; the three diffs apply to the
  step-1 file and give the `<details>` file. Not checked by Claude: anything on the Mac (Metal compile, look at
  Retina resolution, `Cmd+Delete`), the Inspector GUI itself (materials/volume were set through code that does
  what the Inspector does).
- 2026-12-02 (Windows PC; the user's GUI Editor was open on the project here): the user finished lesson 02 on the Mac
  (`aec5aa6`, `2722fed`, `560aee4`), said everything worked as expected, except that on the Retina screen the orbit
  lines looked "biroz uzuq-uzuq, sifatsiz rasmdek". Review of their files: matches the lesson; nits told to the user:
  shader file named `AdditeLine.shader` (shader name inside is correct, so it works; rename in Unity if wanted),
  `private` only on `Update`. Global Volume sits at (1.6, 0.3, 0), harmless. Measured the cause in a scratch copy
  (see Project facts "Thin lines"): sub-pixel line width, not the Mac itself. Added lesson 02 **step 5 "Uzuq
  chiziqlar: MSAA"** (pixel-centre rule worked by hand, px-per-unit table, measured gap table, MSAA samples worked
  by hand, why FXAA/SMAA don't help, `PC_RPAsset → Quality → Anti Aliasing (MSAA) → 4x`, File → Save Project), plus
  rows in the step table, "nima buzilsa", Git (separate commit, extra serialized fields) and glossary. README 02 →
  bajarildi (5-qadam keyin qo'shildi). Not verified: Inspector GUI path (labels read from URP source), toggling
  MSAA during Play in a real Game view (follows from the source: the asset is read every frame), anything on the
  Mac (Low Resolution Aspect Ratios / Scale checks are hedged in the lesson). The user's Game view size on the Mac
  is unknown.

- 2026-12-03 (Windows PC; the user's GUI Editor was open on the project here): the user said lesson 02 is done.
  git: HEAD = origin/main = `70becc3` (the docs commit for 02 step 5); **no `Enable MSAA 4x` commit**, the repo's
  `PC_RPAsset` still has `m_MSAA: 1` (lesson 03 tells the user to commit it, or do step 5 first). Nothing of the
  user's lesson-02 files changed since the 2026-12-02 review. Wrote `docs/03-bor-atomi.md`, README 03 → yozildi.
  Lesson 03 = 4 steps: (1) force/Coulomb/energy/eV/Bohr rule worked with real SI numbers, `Runtime/Physics/Hydrogen.cs`
  (`RydbergEv`, `BohrRadiusNm`, `EnergyEv`, `OrbitRadiusNm`), `SetLevel` logs `Orbita: n = 1, E = -13.61 eV, haqiqiy
  radius = 0.053 nm` and `Start` calls `SetLevel(m_Level)`; (2) `Runtime/AtomSim.Runtime.asmdef` via Inspector
  (Unity.InputSystem ref, Root Namespace AtomSim), `Tests/Editor/AtomSim.Tests.asmdef` typed as JSON
  (`references: AtomSim.Runtime`, `optionalUnityReferences: TestAssemblies`, `includePlatforms: Editor`, the form of
  Unity 6.6's own `NewEditModeTestAssembly` template), `HydrogenTests.cs` (4 TestCases + 3 tests = 7); (3) rename
  `ElectronOrbit.cs` → `BohrAtom2D.cs` in the Project window (GUID `28e8e5b1...` kept), angular speed
  `m_AngularSpeed / n³`; (4) `m_VisualRadius` eased with half-life `m_RadiusHalfLife = 0.1` via
  `t = 1 − 0.5^(dt / halfLife)` (equivalent to the reference's `1 − exp(−8 dt)`, chosen because halving is easier to
  explain than e), `RadiusOf(level)`. All verified in a scratch copy (6000.6.11f1): every step 0 errors/0 warnings;
  Play logs as written; 7 tests pass; ω measured 2.400 / 0.300 / ≈0.011 rad/s at n = 1/2/6; radius curve at
  targetFrameRate 60 and 165 both within 0.008 of 8 − 4·0.5^(t/0.1); half-life 0 → instant; scene component keeps
  all fields after asmdef move and rename. "Nima buzilsa" rows measured (missing InputSystem ref CS0234; missing
  Runtime ref in tests CS0234 'Physics'; `/ n` → 4/7 fail; `1 / (n * n)` integer division → 5/7 fail, compiler
  silent; outside-Unity rename → .meta warning + Missing component; constant `Lerp(…, 0.1f)` → per-frame sequence
  identical at 60/165 fps; no `m_VisualRadius` init → electron glides out of the nucleus). Experiment 1
  (`level * level * m_LevelSpacing / MaxLevel`, no CS0414 warning unlike a formula without `m_LevelSpacing`) rendered
  and looked at; experiment 2 test passes. `git` shows the rename as `R` for both `.cs` and `.meta` (checked in a temp
  repo with the user's `ElectronOrbit.cs`). Facts learned: Test Runner tabs are EditMode/PlayMode/Player
  (`TestRunnerWindow.cs`); asmdef Inspector labels Name / Root Namespace / Assembly Definition References / Use GUIDs
  (read via reflection); `Create → Scripting → Assembly Definition` sets `name` = typed file name; `Empty C# Script`
  creates `public class X { }` without namespace; the batch Editor's culture is en-US (Mac culture unknown, lesson
  hedges a possible decimal comma). Not checked by Claude: the Inspector clicks themselves (asmdef `+`/⊙/Apply), the
  Test Runner GUI tree layout, F2/Return rename shortcut on the Mac, anything on the Mac.
- 2026-12-05 (Windows PC; the user's GUI Editor was open on the project here, and lesson 03 was evidently done on
  this PC: Editor started 19:48, commits `2129d1f`, `a5147dd` the same day): the user said lesson 03 is done
  ("hammasini yakunladim"). git: HEAD = origin/main = `a5147dd`, clean. Review: `BohrAtom2D.cs` identical to the
  lesson (CRLF only), GUID kept, scene `m_Script` unchanged; tests = the lesson's 7 (experiment-2 test not added);
  `Hydrogen.cs` has **`public static double`** instead of `const` for `RydbergEv`/`BohrRadiusNm` + comment typos
  (lesson 04 explains why const matters: CS0131 measured, domain reload keeps statics; step 1 replaces the file).
  Still **no MSAA commit** (`m_MSAA: 1`); lesson 04 reminds again. Wrote `docs/04-foton.md`, README 03 → bajarildi,
  04 → yozildi. Lesson 04 = 4 steps: (1) light/photon theory, `Hydrogen` gets `HcEvNm` 1239.841984, `GapEv(lower,
  upper)`, `PhotonWavelengthNm(eV)`, `PhotonEnergyEv(nm)`; `SetLevel` logs `n = 2 ga chiqish uchun foton: 10.20 eV,
  121.5 nm`; tests `GapPhoton_HasKnownWavelength` (3 TestCases) + `PhotonEnergy_AndWavelength_AreInverse` → 11;
  (2) left click → `ScreenToAtomPlane` (ScreenPointToRay + plane z of `Atom`, InverseTransformPoint), nested
  `sealed class Photon {Line, Position, Direction, EnergyEv, Alive}`, `List<Photon>` pool (`SetActive`), line drawn
  once in local space, transform moved each frame, speed 20, length 5, dies beyond 100; new material
  `Materials/Photon.mat` (Ctrl+D of OrbitLine, Intensity 3) in field `m_PhotonMaterial`; (3) `DrawPhoton`: 100 points,
  `0.45 × sin(π s/5) × sin(2π s/λd)`, side `(−y, x)`, λd = Clamp(nm/500, 0.4, 2.5); `WavelengthToColor` = 9 colour
  stops (`s_SpectrumNm`/`s_SpectrumColors`) + InverseLerp/Color.Lerp, UV (0.55, 0.35, 1), IR (0.3, 0.03, 0.03) (first
  try (0.55, 0.06, 0.06) looked like 656 red at Intensity 3); (4) `Checked` flag, `TryAbsorb` loops all upper levels
  with `Math.Abs(diff) < 0.03` eV, right click = laser `m_LaserWavelengthNm` 500. Verified in a scratch copy
  (6000.6.11f1), mouse/keys simulated (`InputSystem.AddDevice<Mouse>`, `MouseState.WithButton`), renders 1920×1080
  MSAA 1: every step 0 errors/0 warnings, 11 tests pass; click (1500, 900) → (31.75, 21.17); top-centre ray origin
  (0, 0.173, −54.7) dir (0, 0.5, 0.866) t 63.16 → y 31.75; 0.5 s → 10 units; pool reuse; absorption after ~1.7 s;
  laser: 646/666 absorbed, 645/667 pass at n = 2; 486/434/410 → n = 4/5/6; 121.5 → 2, 102.6 → 3 at n = 1; colours
  rendered and looked at. All "nima buzilsa" rows measured (no material → magenta, silent; `from.normalized` → flies
  away; `-from` → shape 190.8 units, centre in 3 frames; no transform update → frozen line but still absorbed;
  `ray.direction` without t → clicks ignored; int division → straight line; no positionCount → 98×
  `LineRenderer.SetPosition index out of bounds!` per photon; `==` → laser 656.1 passes; no `Checked` → 24 logs at
  60 Hz; no `Checked = false` → reused photon passes silently). Experiments measured (tolerance 0.3: 500 nm at n = 2
  → 4, 1500 nm at n = 3 → 4; 80 nm passes). Laser default 500 applies to the existing scene component (field
  missing in YAML → initializer). `Edit/Duplicate` via ExecuteMenuItem did nothing in batch mode, so the
  `OrbitLine 1` duplicate name is hedged. Checker `check04.py` (scratchpad): the 20 diffs apply in order to the
  lesson-03 file/tests and give the verified step files. Not checked: Game view clicks in a real window (focus,
  Retina coordinates), right click / secondary click on the Mac, Inspector GUI.
- 2026-12-06 (Windows PC): git clean at `22a2e3e` (04 written). The user did not report lesson 04; instead they asked
  for YouTube video scripts for the course "up to lesson 02" (taken as 00, 01 and 02), to be stored in a separate
  folder in `docs`. Wrote `docs/video/README.md`, `00-muhit-va-loyiha.md` (3 parts, ~35–40 min),
  `01-birinchi-skript.md` (5 parts, ~75–85 min), `02-yoruglik-chizamiz.md` (5 parts, ~75–85 min) and a link in
  `docs/README.md`; decisions in "YouTube video scripts". Unity was not run (scripts reuse verified lesson facts;
  the 60/120 Hz numbers were computed in Python). Found: `ProjectSettings/EditorSettings.asset` has
  `m_EnterPlayModeOptions: 3` (domain **and** scene reload off, "Do not reload Domain or Scene") since the user's
  `85d4b40`; it was 1 at project creation. Lesson 00 still says "Reload Scene only"; matters once a lesson relies on
  scene reload. Not committed (the user commits docs).
  Later the same day the user said they use **VS Code**, not Rider: all Rider places in `docs/video/` were rewritten
  for VS Code (video 00 part C now "VS Code, o'z sahnamiz va GitHub", C1–C12 with a new C2 for the extension; see
  "YouTube video scripts" for the facts and hedges). Lessons 00–04 were not changed (the user was asked).
- 2026-12-26 (Windows PC): the user is **still doing lesson 04** but asked for lesson 05 in advance, and for lessons
  00–04 to say VS Code. State found: HEAD = origin/main = `72c0c89` ("04, frag1"); `BohrAtom2D.cs`/`Hydrogen.cs`/tests are
  still lesson 03's (no lesson-04 code yet), `const` restored in `Hydrogen.cs`, `PC_RPAsset` now `m_MSAA: 4`; the user made
  their own practice script `Runtime/Bohr/WaveDraver.cs` (sic) + `Scenes/Wave.unity`, a sine in a LineRenderer, correct.
  Done: Rider → VS Code in docs 00, 00b, 01–04, README and the three video headers (lesson 00 step 4 rewritten; the
  package's `files.exclude` hides `.meta/.unity/.mat/.asset/ProjectSettings` in the Explorer, so scenes are opened with
  File → Open File); the const/MSAA notes in 04 marked as fixed. Wrote `docs/05-nurlanish-va-spektr.md` (4 steps), README
  05 → yozildi. Verified in a scratch copy (6000.6.11f1): every step 0 errors/0 warnings, tests 11/16/21; Play measured:
  timer mean 1.443 s, >1 s 0.500, >2 s 0.250, >3 s 0.125 (50 000 samples); laser 93.7 nm pumps 1 → 6; 60 cascades give
  exactly the 4 Balmer lines at x −16.75/−14.17/−8.54/9.85; waves for n = 1, 2, 3, 6 and the +0.3 misfit rendered and
  looked at; second Play starts clean although domain and scene reload are off. All "nima buzilsa" rows measured.
  The lesson's diffs replayed on the lesson-04 file give the verified files. Not checked: Inspector clicks, the VS Code
  UI steps (breakpoint/Attach to Unity, New File, prompts), anything on the Mac.

Decisions so far:
- The folder was renamed to **`Assets/AtomSim`** in `85d4b40` (was `Assets/AtomSIm`); `Assets/AtomSim.meta` was
  committed from the Mac in `79ddcfb`.
- Folder layout follows the reference: `Assets/AtomSim/{Scenes, Materials, Shaders, Runtime/{Bohr, Physics, Camera,
  Rendering}, UI, Tests/Editor}`; namespace `AtomSim.*`; Unity's own C# style (`m_` private fields, `s_` statics,
  `sealed` components, `[SerializeField]` private fields instead of public ones).
- **Brace style = Java/K&R** (user's request 2026-11-28): `{` at the end of the line. Claude added `.editorconfig`
  at the repo root (standard `csharp_new_line_before_*` + `resharper_csharp_*_braces = end_of_line`); the user
  applies it in Rider with Reformat Code. Write all C# in lessons from 02 on in this style (lessons 00–01 use Allman).
- Scene `Assets/AtomSim/Scenes/AtomSimulation.unity` from the Basic (URP) template, camera at (0, 0, -30) in 01
  (-55 once n goes up to 6), background Solid Color (0.006, 0.008, 0.016).
- Lesson 01 script `Runtime/Bohr/ElectronOrbit.cs` (fields `m_Electron`, `m_LevelSpacing` 4, `m_AngularSpeed` 2.4,
  Up/Down arrows for n); lessons 02–03 grow it into `BohrAtom2D`. Asmdefs come in lesson 03 with the first tests.
- After lesson 02: `ElectronOrbit` also has `m_LineMaterial`, `m_OrbitColor` (0.45, 0.5, 0.62, 0.35),
  `m_CurrentOrbitColor` (0.25, 0.75, 1, 0.9), `readonly LineRenderer[] m_Orbits`, `CreateOrbit(level)` (160 points,
  loop, local space), `UpdateOrbitColors()` (called in `Start` and `SetLevel`). Scene objects `Nucleus`/`Electron`
  stay (scene-built, referenced by the script) but use the built-in Quad + `AtomSim/Glow` materials (shader switched
  on the lesson-01 materials, `_BaseColor` kept). `Directional Light` deleted. `Global Volume` with
  `Assets/AtomSim/Settings/AtomSimVolumeProfile.asset`. Shaders: `Assets/AtomSim/Shaders/{AdditiveLine, Glow}.shader`
  (K&R braces, `Vert`/`Frag`, `Attributes`/`Varyings`, `input`/`output` names). The reference creates glow objects
  in code; the course keeps them in the scene.
- Lesson 03 decided: `BohrAtom2D` keeps using the scene-built `Nucleus`/`Electron` (no code-created glows, no
  `Assign`, no `Awake` material copies). After lesson 03 the script is `Runtime/Bohr/BohrAtom2D.cs` (GUID
  `28e8e5b19942f3549be0a2681ad89201`, same as the old `ElectronOrbit.cs`), fields as after 02 plus
  `m_RadiusHalfLife` 0.1, private `m_VisualRadius`, `RadiusOf(level) => level * m_LevelSpacing`, `MaxLevel` is a
  private `const` (the reference makes it `public const` for the UI: change when lesson 14/15 needs it).
  `Hydrogen` (`AtomSim.Physics`, static, double) has `RydbergEv` 13.605693122994, `BohrRadiusNm` 0.0529177 (not in the
  reference), `EnergyEv`, `OrbitRadiusNm` (not in the reference). Asmdefs: `AtomSim.Runtime` (GUID ref to
  Unity.InputSystem) and `AtomSim.Tests` (short JSON form, see Progress). Tests live in
  `Tests/Editor/HydrogenTests.cs`; later lessons add their tests there.
- Lesson 04 decided (differs from the reference): Up/Down arrows stay (testing aid until 05's emission); left click
  fires the n → n+1 photon (logs and refuses at n = 6, the reference fires a random photon), right click fires the
  Inspector laser (the reference has no laser; randomness is left for 05); photons are absorbed when
  `|pos| <= m_VisualRadius`, checked once; wave pattern has **no phase animation** (moves with the packet, like light
  in vacuum; the reference animates `Phase`); photon shape drawn once at spawn, transform moved per frame;
  `Photon.mat` is a scene-assigned material (the reference makes `m_BrightLine` copies in `Awake`).
  `WavelengthToColor` is a private static in `BohrAtom2D` (make it public or move it when lesson 15's SpectrumView
  needs it); `MaxLevel` still private. `Hydrogen` names: `GapEv`, `PhotonWavelengthNm`, `PhotonEnergyEv` (not in the
  reference; the reference's `TransitionWavelengthNm(upper, lower)` can come in 05 for emission series).
- Lesson 05 decided (differs from the reference): decay time = `−halfLife × log2(u)` in `Hydrogen.DecayTime(halfLife, u)`
  (pure, testable; field `m_DecayHalfLife` 1, no +0.25 offset; the reference uses ln and a mean lifetime), `Random` =
  `UnityEngine.Random` alias; lower level uniform (said to be a simplification). `SpawnPhoton(from, direction, energyEv,
  emitted)`, emitted photons get `Checked = true` and start `PhotonLength` ahead so the tail ends at the electron.
  `Transition` event with `readonly struct PhotonEvent {Upper, Lower, Emitted, WavelengthNm}` (own file).
  `WavelengthColor.FromNm` (`AtomSim.Physics`) replaced `WavelengthToColor`. `Hydrogen` also has
  `TransitionWavelengthNm(upper, lower)` and `SeriesName(lower)`. New scene object `Spectrum` at (0, −30.5, 0) with
  `SpectrumStrip` (world-space lines, 380–750 nm; lesson 15 can replace it with the panel). Wave: `m_Wave`, 360 points,
  amplitude 0.7, `OrbitLine` material. Up/Down arrows stay; `MaxLevel` still private.
- `PC_RPAsset` MSAA 4x (lesson 02 step 5, 2026-12-02) so thin lines stay continuous in small Game views. The
  reference uses MSAA off + FXAA on the camera instead; the course does not follow it there (FXAA measured useless
  for the gaps). Keep later thin geometry (photon wave packets, standing waves) in mind: MSAA covers it.

## Next session: start here

0. Lessons 04 and 05 are both written; the user was in the middle of 04 on 2026-12-26. Ask where they are. Don't write 06
   until 05 is done unless they ask. Second track: YouTube scripts (00–02 written in `docs/video/`); write 03 only when
   asked, ask for dry-run findings (Hub window, Mac keys, lengths, UNT0033, shader colours, C# Dev Kit prompts).
1. Run `git fetch`, `git status -sb`, `git log --oneline -5`. Expect the user's docs commit for lesson 05 / VS Code and
   their lesson-04 commit. If `origin/main` is ahead, ask the user to `git pull` here before editing docs.
2. Review on request. Lesson 04: `BohrAtom2D.cs` against 04's step-4 file, 11 tests, `Photon.mat` (`_Intensity` 3),
   `m_PhotonMaterial` assigned; ask whether clicks land where the photon starts (Retina) and the right click works.
   Lesson 05: against 05's step-4 file, 21 tests, `Spectrum` object with its three fields.
3. Then 06 To'lqin funksiyasi (see the plan): read the reference `Hydrogen.cs` radial parts and `HydrogenTests.cs` first.
   Check `Get-CimInstance Win32_Process` for running Unity Editors before starting a batch one.
4. Harness traps (2026-12-26): a changed, unsaved scene makes `test run` hang forever in batch mode (save dialog), so
   reopen the scene first; never run two commands against one Editor at once; `bash` started from Python is not Git Bash
   (copy files in Python); put a timeout on every command and keep each run under a minute.
   The scratchpad (step files, breakage scripts, checker) is temporary and may be gone.
   Re-create as needed. Lesson checker = substitute `@@FILE step/file@@` placeholders in a source .md with verified
   step files, extract code blocks (also indented ones), apply every ```diff block in order to the previous step's
   file and compare. Input simulation that worked in batch Play mode: `InputSystem.settings.backgroundBehavior =
   IgnoreFocus`, `editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView` (set before entering Play),
   `Mouse.current ?? InputSystem.AddDevice<Mouse>()`, `QueueStateEvent(mouse, new MouseState { position = p
   }.WithButton(MouseButton.Left, true))`, release two frames later; with `cam.targetTexture` = 1920×1080 RT set,
   `ScreenPointToRay` uses the RT size, so pixel coordinates are RT pixels. `script eval` code may `await` a helper
   that waits until `Time.frameCount` advanced; `Application.targetFrameRate = 60` makes frames regular. Private
   fields are read/set via reflection (`GetField("m_Level", NonPublic | Instance)`). Breakage harness: copy the step
   file with one replacement, `recompile`, enter Play, run a scenario, count console messages. The Bash tool turned
   `'\\n'` inside a heredoc into `'\n'`: use `chr(92)` in Python instead. `unity command test run --mode editor`
   runs EditMode tests. After `unity recompile` the Pipeline server may be briefly gone: `unity status
   --until-ready` and retry.
5. Keep this section current: rewrite it at the end of every session so the next one knows where to start.
