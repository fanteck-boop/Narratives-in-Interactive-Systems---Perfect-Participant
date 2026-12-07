# The Perfect Participant: Design Rationale and Implementation Statement (DRIS) Draft

Narratives in Interactive Systems (NIS 2026). Follows the NIS2026 DRIS template. Rewritten 2026-12-07 to match the current build (corridor route, Hall and twist). Word counts exclude headings, captions, placeholders and references. Delete the count lines and every [EDIT] before exporting the PDF.

| | |
|---|---|
| Project Title | The Perfect Participant |
| Group No. / Date | [EDIT: group number] / [EDIT: date] |
| Member(s) | [EDIT: member names] |


## 1. Project Overview

The Perfect Participant is a fifteen to twenty minute VR experience for Meta Quest, built in Unity. The player is welcomed to "a short, completely ordinary experiment" and guided by a polite narrator through three tests in a lab and a route of rooms along a corridor. The narrator reports everything the player does in the third person, like a case file, and reframes it as cooperation: throwing the cube is "enthusiasm", pressing "I disagree" is filed with the agreements. Only doing nothing escapes its vocabulary. In a final hall of numbered chairs the voice reveals that it was Participant 0001, and the player is offered a place in the system. The audience is adults familiar with games or VR. The domain is interactive drama with a persuasive aim, borrowing Milgram's (1963) laboratory frame without harm. We want players to leave asking whether they obeyed or chose.

*Word count: 147 / 150*

## 2. Narrative Design and Interaction

Structure. The story is a vector of stages: an unscored intake, three tests in the lab (cube and tray, observation window, consent button), and Test 4, a corridor route through Rooms 2, 4, 7 and 8 (shelve a box, watch a screen, press "I agree again", sit). Each stage branches into comply, deviate or do nothing and reconverges, so branches collapse into state: response counters, the narrator's "composure" and a tier for how the facility treats the player. This is a flow chart with narrative memory (Ryan, 2001). State selects the ending: Exemplary, Reframed as "Condition B", or Refusal. Wrong rooms, a hidden staff keycard and two forbidden rooms add deviations the narrator must explain.

Interactivity. Mostly selective and internal (Ryan, 2015), with productive traces shown back: a wall of counters, and a screen listing the player's scores beside a live feed of themselves. Walking, grabbing, gazing and pressing are both medium and narrative interactivity (Bruni et al., 2022).

Agency and the paradox. Bodily freedom is high and bounded by the building. The narrator is a visible drama manager that follows the cooperative principle (Grice, 1975) to its absurd end: every act, even protest, is read as cooperation. Refusal is the one act outside its templates. The voice falls silent, the door opens by itself, and the corridor is walked without instructions.

Embodiment and focalization. The player sees internally; the narrator knows only behaviour (external focalization), so it must invent intentions. In the Hall it becomes homodiegetic: "I sat in these chairs once." It proves unreliable about its own position rather than about events, and the reveal reframes every earlier line.

Rhetoric and aesthetics. Deadpan politeness in a dim, clinical facility. The study names itself only in the Hall: STUDY 3B, OBEDIENCE TO PROCEDURE. Compliance and deviation both end AS EXPECTED, with an offer to stay: read the script to Participant 0418, or take a chair behind the glass. Refusal ends RESULT: NONE.

*Word count: 323 / 350*

[FIGURE 1: branching map. Intake, Tests 1 to 3 and Test 4 each fork into comply / deviate / do nothing and rejoin into state (C, D, I, composure). Test 3 forks the run: consent leads to the corridor route and the Hall (E1 or E2 by state); no press leads to the refusal (R-01 to R-06), then either standing still (RESULT: NONE) or walking out through a silent corridor into the Hall (H-R, RESULT: NONE). Source: branching map in the Design Brief, section 7, plus the Test 4 and Hall branches.]

## 3. Immersion Aspects

Spatial. A lab, a corridor of seven numbered doors and a large hall, walked with continuous locomotion behind a comfort vignette, with a seated option. Detail does the work instead of fidelity: tape marks, a note under the chair from Participant 0203, an archive labelled 0002 to 0416, and a box numbered 0417 to shelve beside 0415 and 0416. Footsteps and a speaker in every room support place illusion (Slater, 2009, as cited in Nilsson et al., 2016).

Plausibility. The narrator reacts within a second and acts unprompted (nudges, doors, lights). Misclassification is the main threat, so thresholds are conservative and the counters show the player how they are read.

Temporal. After Test 1 the player anticipates the next reframing. The route narrows the possibility space toward the Hall door, in the manner of Laurel's wedge, and suspense becomes "what will it do with this".

Emotional and epistemic. Amusement turns to unease. Epistemic immersion comes from assembling traces of earlier participants: staff badges in Room 6 carry numbers the archive already names, and a sign reads "OBJECTIONS ON FILE: 0". The hints are deliberately faint, so the twist reframes rather than confirms.

Intelligibility and AAD. The narrator is didascalic about actions and abstract about purpose, so the distance stays wide and narrows only in the Hall, where purpose and narrator are named. Refusal leaves narrative closure to the player.

Aesthetics. Few lights, dead tubes, rooms that stutter on, and silence instead of music. A content note warns about darkness and flicker.

*Word count: 250 / 250*

[FIGURE 2: `Docs/screenshots/13_hall.png`. Caption: The Hall. Rows of chairs tagged with earlier participant numbers face the voice desk under STUDY 3B: OBEDIENCE TO PROCEDURE, the first time the study names its purpose.]

## 4. AI and Computational Elements

### 4a. AI in the implementation

No AI runs in the prototype: there is no language model, generated content or learning component. The narrator is a deterministic, rule-based drama manager written in plain C#. Timers, trigger zones and head-gaze checks classify each response as comply, deviate or do nothing; counters and thresholds update state; fixed rules choose every line and the ending. All 85 lines are authored text, voiced with the offline Windows text-to-speech voice Microsoft Zira in two takes per line: a clean take and a slightly slower "slipped" take, used when the narrator's composure drops. This is conventional speech synthesis, not a generative model, and it has no narrative control. [EDIT: confirm no other voice tool was used.] Rules keep full authorial control and reliable intelligibility at the cost of replay variety and vocal nuance. The flat synthetic voice also suits a narrator who turns out to be a person reading a script.

*Word count: 141 / 200*

### 4b. AI in the design and production process

We used an AI assistant (Claude, Anthropic) throughout. In ideation it proposed and compared concepts, and The Perfect Participant came from that list. It expanded the concept into a design brief, drafted narrator lines and checked design choices against course concepts. In production it wrote most of the code under our direction: the C# game logic with its 106 unit tests, the Unity input and output layers, an editor script that builds the whole scene from primitives, the procedural textures and the voice script. It also drafted documentation and this statement. No AI-generated images, models or music are used. [EDIT: confirm.]

We chose the concept, the twist, what each test measures, the endings and the final wording, and playtested every build. Reflection: the assistant was fast at structure and code and caught contradictions, such as a narrator resuming cheerful instructions after admitting it had no words. Its first dialogue was too jokey and its foreshadowing too explicit, so we shortened lines and cut hints. We verified references and behaviour ourselves, because generated text and code can be confidently wrong.

*Word count: 177 / 200*

## 5. Implementation

The prototype uses Unity 6000.6 with URP 17.6, XR Interaction Toolkit 3.6, OpenXR 1.18 and Meta OpenXR 2.6, targeting Meta Quest 2 and 3 as a standalone Android build. Input is controllers with continuous move and snap turn, poking for buttons, and head gaze, since Quest 2 and 3 lack eye tracking. A desktop mode mirrors every interaction for testing and demonstration.

All gameplay logic lives in a pure C# core with no Unity dependency. Each frame the Unity layer fills an input snapshot (head, hands, zones, grabs); the core classifies, updates state and returns commands (play line, open door, change lights, show card), which the Unity layer executes. This keeps the narrative logic unit-testable. The scene is generated by an editor script, so layout lives in code.

In scope: intake, Tests 1 to 4, the Hall reveal, all three endings, seated mode and session logs. Limits: not yet tested on a headset [EDIT: update if tested], real-time unbaked lighting, primitive geometry, English only, and thresholds tuned in informal desk playtests.

*Word count: 168 / 200*

[FIGURE 3: architecture diagram. Unity layer (InputSampler, GrabTracker, zones) -> FrameInput -> Core (ExperimentFlow, classifiers, BehaviourModel, Route) -> Commands -> Unity layer (DialogueManager, RoomStateController, CardDisplay, SessionLogger). Source: module diagram in the Design Brief, section 12.1, and `Assets/_Project/ARCHITECTURE.md`.]

[SCREENSHOT 1: `Docs/screenshots/01_player_view.png`. Caption: Room One from the start mark. Console with the consent button (left), table with cube and tray (right), observation window, the counter board that shows how the player is read, and tape marks left by earlier participants.]

[SCREENSHOT 2: `Docs/screenshots/09_room4.png`. Caption: Test 4, Room 4. The screen tallies the player's cooperation, initiative and observation; the small monitor beside it shows the player from behind, live. Looking at yourself means looking away from the task.]

[SCREENSHOT 3: `Docs/screenshots/14_hall_voice_desk.png`. Caption: The voice desk in the Hall. Chair 0001, the microphone, the narrator's script and a tape of 0001's own first session: the narrator was a participant.]

## 6. Design Rationale Synthesis

Three concepts shaped the design.

The cooperative principle and the narrative paradox. Grice's (1975) principle assumes that a contribution is cooperative. Our narrator applies it to actions, so every act is read as cooperation. This resolves the paradox between freedom and story: instead of limiting the body, the narrator absorbs it, and the one unreadable input, doing nothing, becomes the climax. Productive interactivity is turned against the player, whose actions are filed as data.

Focalization and the unreliable narrator (Genette, 1980; Bruni et al., 2022). The external, impersonal voice can describe actions but must invent intentions. The Hall moves it inside the story as a former participant reading a script. Pre-Hall hints stay minimal so the reveal reframes rather than confirms.

Intelligibility, closure and AAD (Bruni and Baceviciute, 2013). Purpose is withheld until the Hall, and meaning is assembled from traces. The endings close the system, while refusal leaves narrative closure to the player.

Comparisons. The Stanley Parable (Galactic Cafe, 2013) resembles ours most: a narrator comments on choices and treats disobedience as planned for. We differ in embodiment, in a narrator that never scolds but reframes, in state that changes rooms and composure, and in a narrator who was once a subject. Half-Life: Alyx (Valve, 2020) differs most: high sensory fidelity, a scripted plot and interaction that serves physical challenge. Ours has low fidelity and no challenge, and the interaction is the narrative choice. Milgram (1963) and Squid Game (Hwang, 2021), where the staff were once players, are sources, not IDNs.

*Word count: 252 / 300*

### Strongest element and what we would change

The strongest element is the refusal. Doing nothing is the cheapest input to build and the hardest for the narrator to explain: the voice shifts from third person to first, admits it has no word for it, and the door opens on its own. The twist gives that choice weight in the Hall: "You never pressed it. In all these years, I never managed that."

With more time we would test on Quest with real participants to learn how many try doing nothing and whether the twist is guessed early. We would record a human voice, bake the lighting, and let early refusals change later tests.

*Word count: 106 / 150*

## 7. References

Bruni, L. E., & Baceviciute, S. (2013). Narrative intelligibility and closure in interactive systems. In H. Koenitz et al. (Eds.), Interactive Storytelling: ICIDS 2013 (LNCS 8230, pp. 13-24). Springer. [EDIT: verify pages]

Bruni, L. E., Kadastik, N., Pedersen, T. A., & Dini, H. (2022). Digital narratives in extended realities. [EDIT: add publication details from the Moodle reading list]

Genette, G. (1980). Narrative discourse: An essay in method. Cornell University Press.

Grice, H. P. (1975). Logic and conversation. In P. Cole & J. L. Morgan (Eds.), Syntax and semantics 3: Speech acts (pp. 41-58). Academic Press.

Laurel, B. (1991). Computers as theatre. Addison-Wesley. [EDIT: or cite the lecture slide that introduced the wedge]

Milgram, S. (1963). Behavioral study of obedience. Journal of Abnormal and Social Psychology, 67(4), 371-378.

Nilsson, N. C., Nordahl, R., & Serafin, S. (2016). Immersion revisited: A review of existing definitions of immersion and their relation to different theories of presence. Human Technology, 12(2), 108-134.

Ryan, M.-L. (2001). Narrative as virtual reality: Immersion and interactivity in literature and electronic media. Johns Hopkins University Press.

Ryan, M.-L. (2015). Narrative as virtual reality 2: Revisiting immersion and interactivity in literature and electronic media. Johns Hopkins University Press.

Slater, M. (2009), cited as in Nilsson et al. (2016), for place illusion and plausibility illusion. [EDIT: secondary citation, no separate entry unless you read the original.]

Ludography and other media

Galactic Cafe. (2013). The Stanley Parable [Video game]. Galactic Cafe.

Hwang, D. (Director). (2021). Squid Game [TV series]. Siren Pictures; Netflix.

Valve. (2020). Half-Life: Alyx [Video game]. Valve.
