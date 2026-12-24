# App feature research: Garmin Connect (+ watches), GOWOD, Fitbod — what a personal cross-training planner should replicate

Research date: 2026-12-09. Scope: one multi-sport athlete (running, trail/sky running, hiking, mountaineering, climbing gym + bouldering, gym strength, cycling). "Combine features" preferred over integrating.
Note on sources: fitbod.me blog and help.fitbod.me returned HTTP 403 to direct fetch; Fitbod claims below come from search-result excerpts of those pages (URLs given) and should be spot-checked. Many Garmin algorithm details come from the5krunner (secondary) because Garmin/Firstbeat do not publish formulas.

---

## 1. Garmin Connect / Garmin watches: features and how the key algorithms work

### Takeaway
Garmin's value for this athlete lies in its physiological load/recovery model (EPOC-based acute/chronic load, load focus, Training Readiness from sleep/HRV/stress/load, Hill/Endurance Score) and its on-device course tools (PacePro, ClimbPro, race glance, Expedition mode). Its adaptive plans (Run/Cycling/Tri/Strength Coach, DSW) are mostly single-sport, and the formulas are proprietary. Connect+ (paid, since March 2025) adds mostly peripheral features (AI insights, nutrition, Trails+), not better multi-sport planning.

### Cited Findings

**Load / readiness model (Firstbeat-derived)**
- Garmin's training algorithms come from Firstbeat Analytics (acquired 2020). They use HR, HRV, pace, power and activity history — [the5krunner training features](https://the5krunner.com/garmin-features/training/)
- Training Load is a rolling 7-day total in arbitrary units, computed from EPOC (excess post-exercise oxygen consumption) estimated from heart rate. It feeds Training Status and Training Readiness — [the5krunner](https://the5krunner.com/garmin-features/training/)
- Acute Load is a weighted sum of EPOC over the last "several" days, with recent sessions weighted more. Garmin publishes neither the weighting nor the window (often described as 7 days). Acute is compared with chronic load to give a ratio, with bands Low <0.8, Optimal 0.8–1.4, High 1.5–1.9, Very High ≥2.0 — [the5krunner Training Load](https://the5krunner.com/garmin-features/training/training-load/)
- The ratio bands are not validated as injury thresholds — [the5krunner](https://the5krunner.com/garmin-features/training/)
- Load Focus splits load into low aerobic, high aerobic and anaerobic buckets to show whether the mix suits the goal — [the5krunner](https://the5krunner.com/garmin-features/training/)
- Training Effect is a per-activity score from 0.0 to 5.0 for aerobic and anaerobic systems, plus a "Primary Benefit" label (7 options) — [the5krunner](https://the5krunner.com/garmin-features/training/)
- Recovery Time is the hours until you are ready for another hard session, based on EPOC from the latest activity — [the5krunner](https://the5krunner.com/garmin-features/training/)
- Training Status shows whether you are building, maintaining or losing fitness, from the VO2max trend over recent weeks. It updates after qualifying outdoor activities — [the5krunner](https://the5krunner.com/garmin-features/training/)
- Training Readiness is a 1–100 score built from six inputs: last night's sleep score, recovery time, HRV status, acute load, 3-night sleep history and 3-day stress history. Without overnight wear, only recovery time, acute load and stress contribute. Acute load and recovery time keep the score suppressed for 24–72 h after big efforts regardless of sleep — [the5krunner Training Readiness](https://the5krunner.com/garmin-features/training/training-readiness/)
- Device limits: Training Readiness and Training Status are absent on the Vivoactive 6. Running Tolerance is exclusive to the Forerunner 970 — [the5krunner](https://the5krunner.com/garmin-features/training/)

**Daily Suggested Workouts (DSW)**
- DSW suggests a running or cycling session each day (type, target intensity, approximate duration). It is generated each morning from Training Readiness, Training Status and load-focus distribution. Garmin's Cycling Coach description adds VO2max, recovery time and recent workouts. When readiness is low it shifts toward recovery, and it withholds high intensity when the acute:chronic ratio is excessive. The loop is: workout → Training Effect → Load/Status → next DSW. On Edge it needs a week of HR + power data — [the5krunner DSW](https://the5krunner.com/garmin-features/training/daily-suggested-workouts/)
- DSW is only on current-generation devices — [the5krunner](https://the5krunner.com/garmin-features/training/)

**Performance scores**
- Hill Score: "current capacity for uphill running based on training history and a VO2 max estimate from the last two months". It detects uphill segments of ≥2% grade in outdoor running, walking or hiking (older Fenix 7 wording: running only). It has Hill Endurance and Hill Strength sub-scores. Bands: 95–100 Elite, 85–94 Expert, 70–84 Skilled, 50–69 Trained, 25–49 Challenger, 1–24 Recreational — [Garmin Enduro 3 manual](https://www8.garmin.com/manuals/webhelp/GUID-7AD1A592-9044-4D84-9688-7B5209F85BFF/EN-US/GUID-A805A45B-D4A6-468B-A2E4-77325B876F52.html); [Fenix 7 manual](https://www8.garmin.com/manuals/webhelp/GUID-C001C335-A8EC-4A41-AB0E-BAC434259F92/EN-US/GUID-A805A45B-D4A6-468B-A2E4-77325B876F52.html)
- Hill Endurance is driven by longer, gradual climbs and Hill Strength by short, steep ones — [Wareable](https://www.wareable.com/garmin/garmin-hill-score-explained-which-watches). Recent activities weigh most and the weighting is unpublished. It is only on flagship and FR 900-series watches — [the5krunner Hill Score](https://the5krunner.com/garmin-features/performance/hill-score/)
- Endurance Score: "overall endurance based on all recorded activities with heart rate data". It gives recommendations and shows the top contributing sports — [Venu X1 manual (ManualsLib)](https://www.manualslib.com/manual/4017195/Garmin-Venu-X1.html?page=78). Per the5krunner, it starts from VO2max plus 2–3 months of history and the latest 2 weeks, with the longest activities weighted specially. It has 7 age/sex-adjusted bands — [the5krunner Endurance Score](https://the5krunner.com/garmin-features/performance/endurance-score/)

**Course / race tools**
- Primary race glance (fēnix 8): races added to the Garmin Connect calendar (within 365 days) show a countdown, goal or predicted time (running only) and weather. Historical weather shows immediately and the forecast about 14 days out. Depending on course data it can show elevation, a map and a PacePro plan — [fēnix 8 manual PDF](https://www8.garmin.com/manuals/webhelp/GUID-EECCAC99-90D6-4AB1-9A3A-EC433D3365E2/EN-US/fenix_8_Series_OM_EN-US.pdf)
- PacePro: a custom pace band by distance+pace or distance+time, which can be elevation-optimised for a known course. It is created on the watch from a course or in Connect (Training & Planning > PacePro) — [Forerunner 970 manual](https://static.garmin.com/pumac/forerunner970_OM_EN-SG.pdf); [the5krunner race-day tools](https://the5krunner.com/2025/10/17/garmin-race-day-masterclass-my-7-best-training-racing-tools/)
- ClimbPro: shows upcoming climbs on a course (gradient, distance, elevation gain), colour-coded by category, with alerts and an option for descents in running — [Quatix 7 manual](https://www8.garmin.com/manuals/webhelp/GUID-6D76A13F-2195-4287-9B0C-2124AECF9717/EN-US/Quatix_7_OM_EN-US.pdf); [fēnix 8 manual](https://www8.garmin.com/manuals/webhelp/GUID-EECCAC99-90D6-4AB1-9A3A-EC433D3365E2/EN-US/fenix_8_Series_OM_EN-US.pdf)
- Expedition activity: for multi-day trips. It enters a low-power mode with an hourly GPS track point, turns sensors and phone connection off, and allows manual track points — [fēnix 8 manual](https://www8.garmin.com/manuals/webhelp/GUID-EECCAC99-90D6-4AB1-9A3A-EC433D3365E2/EN-US/fenix_8_Series_OM_EN-US.pdf)

**Climbing**
- Bouldering activity: you pick a grading system (remembered for later sessions), set a grade per problem, use LAP to end each problem and mark it Completed/Attempted/Discard, and a rest timer runs between problems — [Fenix 7 manual: Bouldering](https://www8.garmin.com/manuals-apac/webhelp/fenix7series/EN-SG/GUID-CD22CDA0-057B-4343-ABC6-EA0D80CBD4C9-5819.html)
- Climb Indoor: route statistics, grade, buttons locked while climbing, auto rest timer on return to the ground, Completed/Attempted plus number of falls. On fēnix 8 it is under Activities > Gym > Climb Indoor — [fēnix 8 manual: Indoor Climbing](https://www8.garmin.com/manuals/webhelp/GUID-EECCAC99-90D6-4AB1-9A3A-EC433D3365E2/EN-US/GUID-D67857E8-04FB-44CA-9D58-B77AB8D50F83.html)
- Bouldering logs one split per climb. Garmin has no usable public API for this data, so a community project scrapes per-climb splits via a logged-in browser script. Roped climbing uses YDS grades — [GitHub tulerpetontidae/bouldering](https://github.com/tulerpetontidae/bouldering)
- The Connect IQ app "Climbing Place" records outdoor, indoor, bouldering and via ferrata, uses the barometer to detect routes, offers UIAA/French/YDS/Font/ferrata grades and keeps its own logbook — [Garmin Connect IQ store](https://apps.garmin.com/en-US/apps/8b9d37e7-cb78-4d2b-ad6b-83f81c9edc32)

**Garmin Coach / plans**
- Adaptive programs: Run Coach (newer adaptive engine, Sept 2024), Cycling Coach, Triathlon Coach and Fitness/Strength Coach. Run Coach runs 6–52 weeks for 5K/10K/HM/M/custom distances up to 1,000 miles, ends on the race date, offers optional supplemental strength and HR or pace targets, and has no manual rescheduling (it adapts automatically). Expert plans (Jeff/Greg/Amy) cover 5K–HM over 6–26 weeks — [Garmin Running Plans FAQ](https://support.garmin.com/en-US/?faq=IkvWNeIoSd48GIYCjkhlo7); [Garmin Rumors](https://garminrumors.com/garmin-expands-garmin-coach-with-adaptive-running-cycling-and-strength-training-plans/)
- Strength Coach plans adapt to progress and available equipment, with goals and target muscles — [Garmin Rumors](https://garminrumors.com/garmin-expands-garmin-coach-with-adaptive-running-cycling-and-strength-training-plans/)
- A Sept 2026 update added run/walk and lower-volume options to Run Coach. A Q3 2026 update added Quick Workout, fall detection and "OK Garmin" voice control, free in Connect — [geekblog (secondary, lower reliability)](https://geekblog.net/smartwatch/garmin-q3-2026-update-fall-detection-voice-control/)
- No dedicated trail/ultra Garmin Coach plan was found. One review lists ultra plans as "Not documented by Garmin" — [runningworkout.fr review](https://www.runningworkout.fr/garmin-coach-ou-coach-ia?lang=en)

**Garmin Connect+ (paid; $6.99/mo or $69.99/yr; launched 27 Mar 2025)**
- Launch bundle: Active Intelligence (AI prompts at wake, post-workout and evening, using sleep/HRV/load/stress), Performance Dashboard (custom metric charts), Live Activity (indoor workouts mirrored to the phone; during strength you can edit auto-detected reps and exercises on the phone), LiveTrack SMS and public profile, extra Coach videos, badges — [the5krunner Connect+ review, Apr 2026](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/)
- Later additions: Trails/Trails+ (22 May 2025; database free, Trails+ paid), 3D Maps (18 Nov 2025), Connect Rundown (3 Dec 2025), nutrition tracking (5 Jan 2026, CES: food DB, barcode, AI photo recognition, adaptive calorie/macro targets, wrist widget) — [the5krunner](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/); [Garmin newsroom Jan 2026](https://www.garmin.com/en-PH/newsroom/press-release/news-2026-jan-garmin-connect/); [Engadget](https://www.engadget.com/wearables/garmin-food-tracking-feature-connect-plus-ces-2026-043231948.html)
- Gear tracking revamp (Feb 2026) is free to all, with a shoe/bike database — [the5krunner](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/); [Garmin Feb 2026 update PDF](https://www8.garmin.com/wearables/PDF/WearablesSoftwareUpdate/2026/February2026.pdf)
- Live Activity for outdoor workouts, subscribers only, Sept 2026 — [the5krunner CIRQA/Connect+ growth, Oct 2026](https://the5krunner.com/2026/10/28/garmin-connect-plus-cirqa-growth/)
- CIRQA screenless band (launched July 2026, ~$199). Garmin Coach Strength & Fitness workouts and any structured workouts on CIRQA require Connect+. Choosing bicep placement disables strength rep counting. Strength sessions were not auto-detected in testing. DC Rainmaker called it "the buggiest launch of a Garmin product in years" — [DC Rainmaker CIRQA review, Aug 2026](https://www.dcrainmaker.com/2026/08/garmin-cirqa-in-depth-review-one-month-later-expectations-reality.html); [Garmin forum quote](https://forums.garmin.com/sports-fitness/healthandwellness/f/cirqa-band/442552/dc-rainmaker-cirqa-review-this-is-by-far-the-buggiest-launch-of-a-garmin-product-in-years)
- Roadmap (unconfirmed): an April 2026 Garmin survey named 8 neuromuscular features including a Neuromuscular Readiness Score, Acute Strength Load and Muscle Map for Recovery. A Feb 2026 "Muscle Battery" trademark was filed — [the5krunner](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/)
- The reviewer's verdict: Connect+ is "not worth it" for most. Active Intelligence mostly restates existing insights. Garmin's API restriction stopped Hevy from pushing strength sessions to Connect — [the5krunner](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/)

### Inferences
- Garmin's strength and climbing sessions get HR-based EPOC load but no muscle-specific or finger/forearm load. Strength load inside Garmin is therefore physiologically crude, which the 2026 "Acute Strength Load / Muscle Map" survey implicitly confirms as a gap.
- DSW and Run Coach plan only running or cycling. Hikes, climbs and gym sessions affect them only through total load and readiness, not through sport-specific scheduling. A multi-sport planner must add cross-sport scheduling on top.
- Garmin's acute:chronic load model and readiness inputs are well enough described to approximate (EWMA of a TRIMP/EPOC proxy plus HRV/sleep z-scores). The exact Firstbeat formulas are not replicable and do not need to be.
- Since Garmin restricts its API, a "combine features" approach of computing your own metrics from exported FIT files is more robust than depending on Garmin's computed metrics.

### Gaps
- Body Battery, HRV Status (baseline/7-day mechanics), Sleep Coach and Race Predictor internals were not fetched this session. No cited details are given here, so a follow-up is needed using Garmin manual pages for the HRV status baseline and Body Battery.
- Strength rep-counting accuracy on watches (as opposed to CIRQA) and workout builder/calendar sync specifics are not cited here (the existence of the Connect calendar is implied by the race glance manual).
- Whether Garmin's "Running Tolerance" (FR970) covers trail-specific impact is unknown.
- No confirmation of 2026 Garmin Coach hybrid/strength-plus-run plans beyond Run Coach's optional strength add-on.
- Whether Active Intelligence gained deeper planning capabilities in late 2026 was not found.

---

## 2. GOWOD: features, assessment, personalisation, integrations

### Takeaway
GOWOD is a mobility app built around a free ~15-minute whole-body assessment. The assessment produces a global score plus per-zone scores (shoulders, overhead, thorax, hips, posterior chain, ankles). Premium routines (Daily, Activate, Recover, sport Essentials) then auto-adapt to the latest assessment, the chosen sports and the available time. The concept is easy to replicate. The value is the assessment → per-zone weakness → routine mapping, plus an exercise video library.

### Cited Findings
- Free assessment takes under 15 minutes, tests the whole body and gives a global score (example 63%). The dashboard zones are Shoulders, Overhead, Thorax, Hips, Postchain and Ankles — [GOWOD climbing page](https://www.gowod.app/sports/climbing)
- A 2026 third-party review describes 10 movements in about 15 minutes with a score per body area — [feelingbetter.io Pliability vs GOWOD review](https://feelingbetter.io/pliability-review/)
- Routines are generated from the assessment to target weaknesses, and Premium routines adapt automatically to the most recent assessment. Daily routines are sized to available time. "Activate" pre-session protocols target the body zones used in your workout. "Recover" protocols are 8 or 12 minutes. The free library has 300+ videos by movement type, equipment and zone — [GOWOD climbing page](https://www.gowod.app/sports/climbing)
- Covers 50+ sports (CrossFit, Running, Triathlon, Hyrox, Trail Running, Climbing, etc.) with per-sport mobility levels and stats comparison — [GOWOD sports](https://www.gowod.app/sports); [App Store](https://apps.apple.com/us/app/gowod-mobility-stretching/id1227834875)
- The trail running page targets ankles, hips, calves and quads — [GOWOD trail running](https://www.gowod.app/sports/trail-running)
- The climbing page is generic ("climbing-specific movements"; Readiness/Performance/Recovery/Prevention) with no specific routines described — [GOWOD climbing](https://www.gowod.app/sports/climbing)
- App Store (v5.13.0, late 2026): intensity selection for daily protocols, new sport Essentials (skiing, rugby, powerlifting, water sports), monthly progress and goals, challenges and reminders. Integrations: Apple Health (fixed duplicate sync), Apple Watch app (watchOS 10.3+), Garmin "tracking more stable" (v5.6.0). Price is $13.99/mo or $124.99/yr — [App Store listing](https://apps.apple.com/us/app/gowod-mobility-stretching/id1227834875)
- Mobility sessions can be logged to Strava — [search excerpt of App Store/GOWOD materials](https://apps.apple.com/gb/app/gowod-mobility-stretching/id1227834875?uo=2) (not shown on the US listing fetch; treat as unconfirmed)
- Marketing claim: daily Premium users gain 18% mobility in 60 days (company figure, unverified) — [App Store GB](https://apps.apple.com/gb/app/gowod-mobility-stretching/id1227834875?uo=2)
- Complaints: you cannot exclude painful or unwanted movements, the assessment has no "can't get into the pose" option, exercises are too advanced even on easy, some find it expensive or basic, and there are recurring stability fixes — [App Store](https://apps.apple.com/us/app/gowod-mobility-stretching/id1227834875); [App Store GB](https://apps.apple.com/gb/app/gowod-mobility-stretching/id1227834875?uo=2)

### Inferences
- GOWOD does not appear to read training load from Garmin or Health to decide which zones need recovery work. "Activate" uses the workout type the user selects. A custom app could tie mobility selection to the actual logged sessions (e.g. after a long descent run, emphasise quads/hips/ankles; after bouldering, shoulders/thorax/overhead/wrists).
- Forearm, wrist and finger mobility (key for climbers) are not among the listed scored zones.

### Gaps
- The exact 10 test movements and the scoring scale were not published on the pages fetched.
- No data export (CSV) was found. Whether GOWOD reads anything from Garmin (as opposed to writing sessions to it) is unclear.
- No independent validation of the mobility score was found.

---

## 3. Fitbod: workout generation algorithm, logging, integrations, export

### Takeaway
Fitbod generates each strength session from four things: (a) a per-muscle-group recovery percentage (0–100%) that decays back to 100% within 7 days and is driven by volume, intensity and recency of logged sets, (b) a per-exercise estimated 1RM/1SM with automatic progressive overload and periodic "Max Effort" recalibration, (c) a gym equipment profile, and (d) a split, duration and weekly set target (10–20 sets per muscle per week). It imports outside cardio via Apple Health, Health Connect, Fitbit and Strava, but does not use HRV/sleep, and has no native Garmin integration. CSV export exists.

### Cited Findings
- Each muscle group gets a 0–100% recovery score from recent training history. All logged exercises hitting a muscle are summed into its fatigue %. Muscles return to 100% after 7 days of rest. Fitbod also suggests 48–72 h between sessions for the same muscle — [Fitbod blog: muscle recovery](https://fitbod.me/blog/muscle-recovery/); [Fitbod help: how Fitbod knows muscles are recovering](https://help.fitbod.me/hc/en-us/articles/43492170863895-How-does-Fitbod-know-my-muscles-are-still-recovering) (search excerpts; direct fetch 403)
- Fatigue is weighted by set heaviness and set count (volume, intensity, recency) — [Fitbod algorithm blog](https://fitbod.me/blog/fitbod-algorithm/); [fitnesstoolsreviewed](https://fitnesstoolsreviewed.com/app-reviews/fitbod-review-is-the-ai-gym-app-worth-it/)
- Exercises are scored by the recovery of the muscles they use. Partially recovered muscles can still be trained with lighter or alternate movements. Recovery rules apply to main muscle groups, while accessories get 1–2 exercises regardless. The app follows a user split (e.g. PPL), or in Recovery-Focused mode picks the freshest muscles. The weekly target is 10–20 working sets per muscle group (citing Schoenfeld 2017) — [Fitbod algorithm blog](https://fitbod.me/blog/fitbod-algorithm/)
- Outside workouts from Apple Health, Health Connect, Fitbit and Strava update muscle recovery (e.g. a run). Users can manually override a muscle's recovery % — [Fitbod help/blog excerpts](https://help.fitbod.me/hc/en-us/sections/360001078993-Understanding-Fitbod-How-It-Works)
- The number of tracked muscle groups is reported as 14 or 16 by third parties (conflicting) — [fitnesstoolsreviewed](https://fitnesstoolsreviewed.com/app-reviews/fitbod-review-is-the-ai-gym-app-worth-it/); [aitoolsbakery](https://aitoolsbakery.com/blog/fitbod-review/)
- It is rules-based and does not read HRV, sleep or recovery data from wearables — [aitoolsbakery review 2026](https://aitoolsbakery.com/blog/fitbod-review/)
- Estimated Strength (projected 1RM) per exercise is recalculated every session and can decay if an exercise isn't logged. Progressive overload comes from gradually increasing resistance, scheduled Max Effort Days to recalibrate, new exercises to beat plateaus, and easing weights after breaks. Bodyweight exercises use "1SM" — [Fitbod help: How Fitbod works](https://help.fitbod.me/hc/en-us/sections/360001078993-Understanding-Fitbod-How-It-Works); [Fitbod progressive overload blog](https://fitbod.me/blog/what-is-progressive-overload-and-how-fitbod-builds-it-into-every-workout-automatically/)
- The load-increase decision uses performance history, recovery score, RIR (reps in reserve) feedback, e1RM and Strength Score trends — [Fitbod blog: when to lift heavier](https://fitbod.me/blog/how-fitbods-ai-knows-exactly-when-you-should-lift-heavier-and-when-to-recover/)
- Strength Score covers total strength across major muscle groups from logged lifts using "proven 1RM formulas", broken down per muscle (mStrength) to show imbalances — [Fitbod on X](https://x.com/FitbodApp/status/1986529117387317582)
- The exact 1RM formula is not disclosed. Fitbod's example (2×10 at 20 lb gives 27.6 lb) does not match plain Epley or Brzycki (both about 26.7 lb), which suggests a proprietary adjustment (my calculation). Marketing claims: e1RM accurate to ±2.8 lb, and an 8.2% vs 1.9% e1RM gain over 6 weeks (Fitbod 2025 State of Strength Report, unverified) — [search excerpts of Fitbod help/blog](https://fitbod.me/blog/what-is-progressive-overload-and-how-fitbod-builds-it-into-every-workout-automatically/)
- Gym Profiles: per-location equipment lists, each with its own duration. Duration is settable from 1 min to 4 h (or 15–90 min presets plus custom in the newer "My Plan"). Duration drives exercise count and Weekly Set Targets. Quick Edits regenerate a 15/30/45/60/90-min workout or change equipment for one session only. Limited equipment leads to repeated exercises — [Fitbod blog: gym profile](https://fitbod.me/blog/your-gym-profile/); [Fitbod help: My Plan](https://help.fitbod.me/hc/en-us/articles/34336407191191-My-Plan)
- Plan preferences cover warm-ups/cooldowns, cardio, exercise variability and supersets/circuits — [Fitbod help: My Plan](https://help.fitbod.me/hc/en-us/articles/34336407191191-My-Plan)
- No native Garmin integration. A community tool (Garmin-Fitbod-Sync) uploads a Fitbod CSV export (Settings → Export Data) to Garmin as strength activities — [GitHub Garmin-Fitbod-Sync](https://github.com/xsparkmatrix/Garmin-Fitbod-Sync)
- Strava: connect under Connected Apps (one help page says iOS only), and Fitbod pushes exercises, reps and weights. Imported Strava activities must be Public to be visible to Fitbod. The sync is not retroactive — [Fitbod help: Integrations](https://help.fitbod.me/hc/en-us/sections/35305345636375-Integrations); [Fitbod iOS Integrations](https://fitbod.zendesk.com/hc/en-us/sections/31810606936983-iOS-Integrations)
- Apple Watch app and Apple Health/Fitness sync are supported — [Fitbod iOS Integrations](https://fitbod.zendesk.com/hc/en-us/sections/31810606936983-iOS-Integrations)
- In TechRadar's review, a run imported via Strava was counted in Fitbod — [TechRadar](https://www.techradar.com/health-fitness/fitbod-app-review)

### Inferences
- Fitbod's recovery model is muscle-volume based. A run or ride imported from Strava/Health presumably maps to a generic leg-fatigue bump. Nothing found shows that it scales by distance, vertical gain or eccentric descent load, so trail/skyrunning leg damage is likely underestimated. Climbing (pulling, finger/forearm load) is likely not modelled as back/biceps/forearm fatigue unless logged manually. This is inference; Fitbod's import mapping is not documented in the sources found.
- It has no concept of upcoming key sessions (race, long mountain day), so it may schedule heavy legs before a long run. This is a structural limitation because it only looks backwards at recovery.
- Strava "Public" visibility is a privacy friction for importing outside activity.

### Gaps
- No primary documentation found on how imported cardio is converted into per-muscle fatigue.
- No Reddit or user evidence was collected this session on runners' leg-fatigue complaints. This was planned but not reached within the tool-call budget.
- Android Garmin support or a Wear OS app was not verified.
- The CSV export column schema was not verified (the GitHub tool implies exercise, sets, reps and weight per workout).

---

## 4. What each app does NOT do well for a multi-sport athlete

### Takeaway
None of the three has a joint model of the user's week across sports. Garmin knows cardiovascular load but not muscle, finger or mobility state. Fitbod knows muscle fatigue but not physiological readiness or upcoming endurance key sessions. GOWOD knows mobility but not training load. Each also locks data in (Garmin API restrictions, Fitbod has no Garmin integration, GOWOD has no export).

### Cited Findings
- Garmin Coach and DSW plan only running or cycling (plus tri) — [the5krunner DSW](https://the5krunner.com/garmin-features/training/daily-suggested-workouts/); [Garmin Running Plans](https://support.garmin.com/en-US/?faq=IkvWNeIoSd48GIYCjkhlo7)
- No trail, ultra or mountain plan is documented — [runningworkout.fr](https://www.runningworkout.fr/garmin-coach-ou-coach-ia?lang=en)
- Run Coach does not allow manual rescheduling — [Garmin Running Plans FAQ](https://support.garmin.com/en-US/?faq=IkvWNeIoSd48GIYCjkhlo7)
- Garmin metric formulas and weightings are unpublished, and load-ratio bands are unvalidated as injury thresholds — [the5krunner](https://the5krunner.com/garmin-features/training/)
- Garmin's strength-specific load and muscle recovery are still only at the survey stage — [the5krunner](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/)
- Garmin has no public API for climbing per-route data — [GitHub bouldering](https://github.com/tulerpetontidae/bouldering)
- Garmin blocked a third-party strength app (Hevy) from writing to Connect — [the5krunner](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/)
- Fitbod does not use HRV or sleep — [aitoolsbakery](https://aitoolsbakery.com/blog/fitbod-review/)
- Fitbod has no native Garmin integration — [GitHub Garmin-Fitbod-Sync](https://github.com/xsparkmatrix/Garmin-Fitbod-Sync)
- GOWOD cannot exclude movements and its assessment cannot handle "can't get into the pose" — [App Store](https://apps.apple.com/us/app/gowod-mobility-stretching/id1227834875)

### Inferences
- The athlete's sports produce loads that none of the apps model well: finger/forearm load (climbing), eccentric quad load on descents (sky/trail, hiking), multi-day low-intensity volume (mountaineering, which Garmin's Expedition mode records at low resolution), and the interference between heavy lower-body strength and key run/mountain days.

### Gaps
- No user-review corpus was collected on Garmin multi-sport complaints (e.g. Training Status "Unproductive" after climbing-heavy weeks). The status mechanics suggest this is likely, but it is not cited.

---

## 5. Recommendation: prioritized features to replicate (with rationale)

### Takeaway
Build a single weekly planner on a unified load model: cardio load from HR, muscle/region fatigue from sets and sport-specific mappings, and readiness from HRV/sleep. Replicate Fitbod's recovery-map + e1RM progression and GOWOD's assessment-driven mobility, both fed by every sport. Leave Garmin's sensor-heavy features (PacePro, ClimbPro, Expedition, rep counting, HRV capture) on the watch and import FIT data instead of re-implementing them.

### Cited Findings (basis for the recommendations)
- Acute:chronic EPOC load and load-focus buckets are documented at band level — [the5krunner](https://the5krunner.com/garmin-features/training/training-load/)
- Readiness inputs are documented — [the5krunner](https://the5krunner.com/garmin-features/training/training-readiness/)
- The Fitbod recovery %, 7-day reset, 10–20 sets/week targets and gym profiles are documented — [Fitbod algorithm blog](https://fitbod.me/blog/fitbod-algorithm/); [Fitbod gym profile](https://fitbod.me/blog/your-gym-profile/)
- The GOWOD zones and routine types are documented — [GOWOD](https://www.gowod.app/sports/climbing)
- Garmin bouldering/indoor laps carry grade and send status per climb, extractable from activity splits — [Fenix 7 manual](https://www8.garmin.com/manuals-apac/webhelp/fenix7series/EN-SG/GUID-CD22CDA0-057B-4343-ABC6-EA0D80CBD4C9-5819.html); [GitHub bouldering](https://github.com/tulerpetontidae/bouldering)

### Inferences (prioritized recommendation, my judgement)
1. **Unified training calendar with race/goal events and phases (MUST).** This replicates the Garmin race calendar/primary race glance and Coach's race-date-anchored plan, but multi-sport (e.g. a skyrace, an alpine objective, a bouldering grade goal). It is the foundation everything else schedules against, and Garmin is single-sport here.
2. **Cross-sport load model (MUST).** Use a per-session load (HR-based TRIMP as an EPOC proxy, or sRPE × duration for climbing/strength) plus 7-day acute vs 28-day chronic EWMA and a ratio with Garmin-like bands (0.8–1.4). Add load-focus buckets (low aerobic/high aerobic/anaerobic) plus non-cardio buckets (strength, climbing/finger, eccentric/vertical). This replaces the opaque Garmin metrics with transparent, tunable ones.
3. **Per-region fatigue/recovery map fed by ALL sports (MUST, the key differentiator).** This is Fitbod's 0–100% muscle recovery, extended so that running and hiking add leg fatigue scaled by distance and vertical gain (more for descent), climbing adds forearm/finger, back and shoulder fatigue scaled by volume and grade, and cycling adds quad fatigue. Use time-based recovery (Fitbod: full recovery ≤7 days) and allow manual override, as Fitbod does. This addresses Fitbod's biggest multi-sport blind spot.
4. **Strength session generator (SHOULD).** Use Fitbod-style e1RM per exercise (Epley/Brzycki plus RIR), progressive overload, weekly set targets per muscle (10–20, scaled down in endurance build phases), gym/equipment profiles, and duration-based sizing. Add one rule Fitbod lacks: look ahead and avoid heavy lower-body work within ~48 h before a key run/mountain session.
5. **Daily readiness score (SHOULD).** Combine HRV vs personal baseline, sleep, acute load and recent recovery demands (as Garmin's six inputs do), imported from Garmin/Health exports. Use it to swap intensity, as Garmin's DSW does when readiness is low.
6. **Mobility assessment + zone scores + auto-selected routines (SHOULD).** Use GOWOD-style self-test zones (shoulders, overhead, thorax, hips, posterior chain, ankles) plus wrists/fingers for climbing. Auto-pick Activate/Recover routines based on the day's planned or completed sessions. Allow excluding movements and "can't do" in tests, which fixes GOWOD's top complaints.
7. **Climbing log analytics (SHOULD).** Import Garmin bouldering/indoor-climb splits (grade, sent/attempted, falls) and track volume by grade and hardest sends. Garmin itself offers little analysis, and there is no public API.
8. **Endurance/hill capacity trend (COULD).** A simple Hill-Score analogue would track vertical m/h on ≥2% grade climbs and climbing HR efficiency over 2 months. It is useful for skyrunning and mountaineering prep, and Garmin's version is opaque.
9. **Export of structured workouts to the watch (COULD, integrate rather than replicate).** PacePro, ClimbPro, Expedition mode, rep counting and HRV/sleep capture are sensor/on-device features. Keep using the watch and push workouts/courses to it rather than rebuilding them.
10. **Skip:** AI "insight" text à la Active Intelligence (reviewed as thin), nutrition tracking, badges/challenges, Trails+/3D maps.

### Gaps
- Feasibility of pushing structured workouts into Garmin Connect from a personal app (Garmin Training API access policy in 2026) was not researched. This is an architecture question for the integration research.
- Evidence-based coefficients for climbing finger load or eccentric descent damage were not researched here. They are needed from the sports-science research stream before item 3 can be specified.
