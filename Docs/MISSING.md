# MISSING: honest gap list

As of 2026-12-09, HEAD 313130f. Verified in batchmode today: compile clean, EditMode 106/106, Validate OK. Everything else below is a gap or unverified. Priority: Blocker (cannot hand in or claim "runs on Quest" without it), Should, Nice. Companion: `HANDOFF.md`.

## a) Quest and device
- Done 2026-12-11: APK build command added (096f6f8, `ConfigureQuestBuild.BuildApkFromCommandLine`, output `Builds/PerfectParticipant.apk`) and the team played a build on the Quest. Needs the Android modules on the machine that builds.
- Should: first headset notes fixed (HANDOFF decision 35: hand-relative walking, 1.8 m body cap for doors, single corridor hum, 0001 figure); re-test them on device. Still no full device pass: XR grab, poke (consent button, 3 cm travel), keycard swipe (0.2 m to `CardReader_n`), chair, door handle are desk-tested only (DesktopRig). Check: `adb logcat -s Unity`, play Intake to an ending.
- Should: free locomotion (left stick 1.4 m/s, right stick smooth turn, no vignette; `BuildLabScene.FreeWalk`) and comfort in an 11 m corridor and a 14 x 14 m Hall only lightly played on a headset; full comfort check open.
- Should: 72 Hz is only text in `ARCHITECTURE.md`; no code sets a refresh rate, nothing profiled. Check with OVR Metrics Tool.
- Should: realtime lights (about 6 to 10 active, decision 34), `CctvFeed` render textures (256x144, Room 4 and Room 6) and `AudioReverbZone` in the Hall are unmeasured on Quest.
- Should: `HandTrackingManifest` and the generated AndroidManifest are untested; hand tracking never tried. XR Plug-in Management Android validation warnings not checked.
- Should: door swing direction (`doorOpenAngle` +75 by geometry only); seated anchors (guesses from before the table lift); tether joint vs XRI grab.
- Nice: only desk testing exists, so everything "feels right" is judged with mouse and keyboard.

## b) Game content
- Should: DRAFT lines awaiting team approval (`Scripts/Core/Script.cs`): `T3-Dt`; `CB-T1`, `CB-T2`, `CB-T3`; Test 4 block `T3-Go`, `C-01`, `C-Go4`, `C-Go7`, `C-Go8`, `C-N1`, `C-Hall`, `R2-01/C`, `R4-01/C`, `R5-01/C`, `R7-01/C`, `R8-01/C`, `RW-01`, `R-Wait`, `F-Locked`, `F-3`, `F-6`; rewritten `T3-01-V/F/U`. The Hall and twist lines (`H-01`, `H-02`, `H-R`, `H-Tape`, `E1-01`, `E1-03`, `E2-03`, `E2-03a`, `E2-03b`) were team decisions 32 and 33 but have no approval record and no DRAFT tag.
- Should: E1 can be unreachable. `BehaviourModel.E1Complies` = 6; if Test 1 and Test 2 both deviate the max is 5. Check: `Core/BehaviourModel.cs` line 46 and 53. Decide: keep or lower.
- Should: unverified mechanics at runtime: Room 4 live feed and Room 6 CCTV (blank in stills), rotate held object (scroll 15 deg, R 90 deg), keycard swipe with real hands, Flagged tether, seated anchors, footsteps volume (0.1), tape recorder `H-Tape`, gallery applause, narrator speaker following (`NarratorSpeaker`).
- Should: audio is Zira TTS only (no human takes), no music, only procedural room tone, steps and chime. Level and intelligibility on the headset speakers not checked; wavs use Unity defaults (large PCM in memory).
- Should: content note says "dark rooms, flickering lights and brief images of blood" (`CardDisplay`). The brief's ethics section (17.7) and the DRIS ethics line must match; no separate trigger-warning or opt-out step beyond that text. Must stay on for real participants.
- Nice: code search for TODO / FIXME / HACK found none. Deliberate shortcuts are `// ponytail:` comments (10 in Scripts).
- Nice: BR-* interlude plays before the Test 3 transition; `HandsIdle` pose = first frame; respawn only after 5 s.

## c) Engineering
- Should: tests cover Core only (`PerfectParticipant.Tests.EditMode` references Core + TestRunner). Not covered: Runtime layer (InputSampler, GrabTracker, DesktopRig, DialogueManager, RoomStateController, SessionLogger, CctvFeed, TapeRecorder, Footsteps) and the Editor builder/Validate beyond the smoke check. No PlayMode tests.
- Should: no CI (no `.github/`). Compile and tests are manual batchmode runs.
- Should: `Lab.unity` merge risk. `.gitattributes` names `unityyamlmerge` but `git config --get-regexp merge` shows no driver. Only one person rebuilds and commits the scene; each rebuild rewrites about 35k lines.
- Should: no Opus-level review of Runtime, Editor and scene wiring (HANDOFF Next steps 5). Core is tested only.
- Nice: LFS and size. 226 LFS files, `.git` about 237 MB, audio 57 MB. GitHub LFS quota not checked.
- Nice: Unity version is pinned only by README/CLAUDE.md text and `ProjectSettings/ProjectVersion.txt`; 6000.6.0f1 is a very new build with package versions (XRI 3.6.0, XR Hands 1.9.0, Meta OpenXR 2.6.1) that nobody has run on device.
- Nice: Core `GameState.Test4` enum order is load-bearing (int-indexed use shifts).

## d) Course and documents
- Blocker: submission deadline unknown. The Moodle docs we have say "announced on Moodle"; `Docs/COURSE_SUMMARY.md` notes 14 December from earlier notes, unconfirmed. Check Moodle. Day 4 and Day 6 decks also missing from the course folder.
- Blocker: DRIS `[EDIT]` items still open (`Docs/Perfect_Participant_DRIS_Draft.md`): group number and date, member names (lines 8 to 9); confirm no other voice tool (4a, line 56); confirm no AI images/models/music (4b, line 62); headset status in the limitations line (74, currently "not yet tested on a headset"); references: Bruni and Baceviciute pages (110), Bruni et al. 2022 details (112), Laurel wedge source (118), Slater secondary citation (128). Delete the count lines and every [EDIT] before export.
- Should: DRIS 4a says "All 85 lines" but `Lines.Text` has 90 ids and `Audio/VO` has 180 wavs. Fix the number. The 4b "106 unit tests" is correct today.
- Should: TTS disclosure is drafted in 4a and 4b (Zira, offline, stock voice, Claude wrote code and docs) but still carries [EDIT: confirm]. Someone must confirm and own it.
- Should: 23 Oct slides: HANDOFF said slide 6 "prototype status" was an [EDIT] placeholder, and the deck predates the Hall, twist, silent refusal, free locomotion and lore. Slides are not in the repo, so this is unverified here; check the deck.
- Should: study deck project cards outdated (not in the repo, unverified here).
- Should: screenshots in `Docs/screenshots/` (18 stills, 01 to 18) are editor renders from `CaptureScreenshots`, not headset captures; the DRIS figures use them. Replace with in-headset captures once a build exists. Stills 12 to 18 cover Hall and archive; the live feeds show blank.
- Nice: README accuracy. Keys listed match `DesktopRig` (W A S D, E, F, C, Q, R, T on the note screen; Space and wheel are read elsewhere, not re-checked). "Play in the Quest" steps are untested because no APK exists; the README says so. The Android module list matches HANDOFF.
- Nice: `Docs/COURSE_SUMMARY.md` and the brief still describe plans (65 human takes, week plan) that decisions 21 to 23 dropped.

## e) Risks
- Blocker if it matters for the grade: the claim "VR experience for Meta Quest" rests on zero device runs. Any bug in grab, poke, locomotion or lighting would only show on the first build.
- Should: first APK may expose Vulkan, URP or shader problems on Quest (Unity 6000.6, URP 17.6) and IL2CPP stripping issues for runtime-resolved names (`InputSampler` finds objects by name).
- Should: the twist and the blood content may need a stronger warning for playtesters; the 15 to 20 minute length is an estimate from desk play.
- Should: two people editing the same scene, no merge driver, regenerated scene; a bad merge loses wiring (Validate catches some).
- Nice: Zira voice quality and the "slipped" take effect (slower, lower) were judged only on desktop speakers.
