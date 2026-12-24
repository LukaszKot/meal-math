# Running and Skyrunning Periodization and Race Strategy: Rules a Planning Engine Can Encode

Scope: one recreational-to-intermediate adult who also climbs, lifts, hikes and mountaineers. Researched 2026-12-09. Evidence labels used throughout: **[RCT/MA]** = randomized trial or meta-analysis; **[OBS]** = observational or cohort data; **[EXPERT]** = coaching book or expert opinion, no direct trial; **[2nd-hand]** = figure seen only in a secondary summary, so check it against the primary paper before hard-coding it.

---

## 1. Intensity distribution models and zone systems

### Takeaway
No intensity distribution (polarized, pyramidal or threshold) has been shown to beat the others for performance when the best data are pooled. The most recent individual-participant network meta-analysis (2025, 13 studies, 348 athletes) found no significant difference. Recreational runners naturally train pyramidally. A good default for the engine is about 75–80% of running time easy (below the aerobic threshold), with the remaining 20–25% split between threshold and VO2max work. Zones should come from a measured LTHR or aerobic threshold (AeT), not from 220 minus age.

### Cited Findings
**Intensity distribution evidence**
- Rosenblat, Perrotta & Vicenzino 2019 (J Strength Cond Res 33(12):3491–3500) **[MA]**: polarized beat threshold training for time-trial performance (ES −0.66; 95% CI −1.17 to −0.15). This rests on only 3 RCTs (65 athletes) with PEDro scores of 4–5/10. Over 10 km the polarized group gained about 40 s more, and both groups improved by about 2–2.5 min. — [PubMed 29863593](https://pubmed.ncbi.nlm.nih.gov/29863593/); [ResearchGate](https://www.researchgate.net/publication/325492365_Polarized_vs_Threshold_Training_Intensity_Distribution_on_Endurance_Sport_Performance_A_Systematic_Review_and_Meta-Analysis_of_Randomized_Controlled_Trials)
- Rosenblat et al. 2025 (Sports Med 55(3):655–673), a network meta-analysis of individual participant data **[MA]**: 13 studies, 348 athletes. No significant difference between polarized and pyramidal, or between polarized and any other model, for VO2max or time-trial performance. **[2nd-hand]** A blog summary says a subgroup analysis hinted that recreational runners may respond better to pyramidal training; this is unverified. — [PDF](https://www.fisiologiadelejercicio.com/wp-content/uploads/2025/02/Which-Training-Intensity-Distribution-Intervention-will.pdf); [magic.training summary](https://magic.training/en/blog/polarized-vs-pyramidal-training)
- Silva Oliveira et al. 2024 (Sports Med) **[MA]**: polarized training was better for VO2peak only, and mainly in interventions shorter than 12 weeks. It showed no advantage on other endurance performance measures. — [PMC11329428](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC11329428/)
- Esteve-Lanao et al. 2007 (JSCR 21:943–949) **[RCT, n=12 well-trained, 35–37 min 10k runners]**: polarized group about 80/12/8 (Z1/Z2/Z3) vs threshold group about 67/25/8, over 5 months. The polarized group improved 10.4 km time by 157±13 s vs 122±7 s (p=0.03). — [speedfarm summary](https://speedfarm.ca/almanac/experimental-studies-of-training-intensity-distribution/)
- Muñoz et al. 2014 (IJSPP 9(2):265–72) **[RCT, n=30 recreational runners, 10 weeks, HR-guided]**: polarized (about 77/3/20) vs between-thresholds (about 46/35/19). Both improved 10 km time (about 5% vs 3.5%) and the **between-group difference was not significant**. Only a compliant-subset analysis favored polarized (ES 1.29). — [PubMed 23752040](https://pubmed.ncbi.nlm.nih.gov/23752040/)
- Scoping review of amateur runners (2022): of 5 studies comparing polarized with other distributions in recreational runners, 4 found no between-group difference in 2, 5 or 10 km race times. — [riics.info PDF](https://riics.info/index.php/RCMC/article/download/136/423)
- Recreational marathoners and half-marathoners (n=48, 12 weeks before their race) followed a **pyramidal** distribution regardless of race distance **[OBS]**. — [London Met repository](https://repository.londonmet.ac.uk/9883/3/The_TID_of_recreational_runners_-_v3_-_clean.pdf)
- Casado et al. 2022 (IJSPP 17(6):820–833) reviewed **elite** runners, not recreational ones: world-class runners accumulated more volume than lower-level highly trained runners. — [ResearchGate](https://www.researchgate.net/publication/359923898_Training_Periodization_Methods_Intensity_Distribution_and_Volume_in_Highly_Trained_and_Elite_Distance_Runners_A_Systematic_Review)

**Zone systems and how they map**
- **Friel run zones by % of LTHR**: Z1 <85%, Z2 85–89%, Z3 90–94%, Z4 95–99%, Z5a 100–102%, Z5b 103–106%, Z5c >106%. Field test for LTHR: a 30-min solo time trial, taking the average HR of the last 20 min. Friel advises against 220−age. — [TrainingPeaks, Friel](https://www.trainingpeaks.com/learn/articles/joe-friel-s-quick-guide-to-setting-zones/)
- **Daniels VDOT paces** **[EXPERT; percentages vary between secondary sources]**:
  - E: 59–74% VO2max, 65–79% HRmax.
  - M: 75–84% VO2max, 80–90% HRmax.
  - T: 83–88% VO2max, 88–92% HRmax. Sources range from 80% to 88% VO2max.
  - I: 95–100% VO2max, 98–100% HRmax, reps of 3–5 min.
  - R: 105–120% VO2max, reps under 2 min, recovery 2–3× the rep time.
  - [coachray.nz](https://www.coachray.nz/2023/05/03/jack-daniels-running-intensity/); [GitHub Daniels summary](https://github.com/PatrickWiloak/proper-distance-running-training-guidance/blob/main/systems/jack-daniels.md)
- **Daniels per-session volume caps** **[EXPERT]**:
  - T: up to 10% of weekly mileage in one session (minimum about 6 km, maximum about 13 km).
  - I: up to 8% of weekly mileage, maximum 10 km.
  - R: the lesser of 5% of weekly mileage or 8 km (5 mi).
  - M: at most 1:50 per session and under 20% of weekly mileage.
  - E single runs: 30–150 min.
  - These caps apply per session, not per week.
  - [coachray.nz](https://www.coachray.nz/2023/05/03/jack-daniels-running-intensity/); [cdbaca chapter 4 notes](https://cdbaca.github.io/ssg/reading-daniels-running-formula-chapter-4.html)
- **Uphill Athlete / Johnston AeT zones from an HR-drift test** **[EXPERT]**:
  - Protocol: 10–15 min warm-up, then 40–60 min at constant pace on a flat track or a treadmill at 3% grade (or ≥10% grade if hiking). Use a chest strap.
  - Drift = (2nd-half avg HR ÷ 1st-half avg HR − 1) × 100.
  - Interpretation: drift under 3.5% means retest starting 5 bpm higher; 3.5–5% means the starting HR is the AeT; over 5% means retest lower.
  - Zone setting: AeT HR is the top of Z2, and Z1 top = AeT − 10%. Retest every 4–6 months.
  - [Uphill Athlete HR drift](https://uphillathlete.com/aerobic-training/heart-rate-drift/)
- **Aerobic Deficiency Syndrome (Johnston)** **[EXPERT]**: if the gap between AeT and LT is more than 10% (by HR or pace), the athlete is "aerobically deficient" and should prioritize Z1–2 volume. A gap of 10% or less is described as balanced. — [Evoke Endurance / Johnston](https://evokeendurance.com/resources/aerobic-deficiency-syndrome-ads/); [RMI](https://www.rmiguides.com/blog/2019/05/30/mountaineering_training_aerobic_deficiency_syndrome)

### Inferences
- Engine default: a pyramidal or "80/20 by time" distribution. Count intensity by **time in zone**, not by session count. A plan with 3 runs a week cannot hit 80/20 by sessions if one session is a hard workout; by time it can.
- **Anchor everything to LTHR** (Friel) **or AeT** (drift test). Map between systems approximately:
  - Daniels E ≈ Friel Z1–Z2 ≈ below AeT.
  - Daniels M ≈ upper Z2 to Z3.
  - Daniels T ≈ Z4 to Z5a (about 95–102% LTHR).
  - Daniels I ≈ Z5b.
  - Daniels R ≈ Z5c or pace-only.
  - This mapping is my synthesis, not a published table.
- Prefer pace or power for I and R work, since HR lags in short reps. Prefer HR, RPE or AeT drift for trail and vert work.
- Store Daniels' per-session caps (10/8/5%) as hard limits on workout generation.

### Gaps
- I found no validated conversion table between %HRmax, %LTHR and VDOT zones. Mappings vary between individuals.
- I did not retrieve Matt Fitzgerald's 80/20 zone definitions or the source text for the "80/20 Running" plans.
- I did not verify the 2025 network meta-analysis' recreational-runner subgroup finding in the paper itself.

---

## 2. Plan structures: Daniels, Pfitzinger, Hansons, 80/20; progression, long runs, taper

### Takeaway
Marathon plans are typically 18 weeks long, with 2 quality sessions plus a long run each week. Long runs are capped at about 25–30% of weekly volume or about 2.5 h. The "10% rule" is not evidence-based: an RCT found no benefit, and a cohort study flags risk only for increases over 30%. Taper for about 2 weeks (8–14 days), cutting volume 41–60% while keeping intensity and frequency.

### Cited Findings
**Plan structures** **[EXPERT]**
- **Hansons**:
  - 18-week Beginner and Advanced plans, 6 days a week.
  - 3 "Something of Substance" sessions: a speed or strength session (Tue), a marathon-pace tempo (Thu, building from 5 to 10 mi), and a long run every other weekend.
  - Long run capped at 16 mi for all plans and at 25–30% of weekly mileage.
  - Advanced peaks at about 62 mi/week. The rationale is "cumulative fatigue."
  - [pheidi.training](https://pheidi.training/articles/hansons-vs-pfitzinger-marathon-plan/); [RunningAHEAD forum](https://www.runningahead.com/forums/topic/ab5076f2b6f14efeb5a96aa3599a4bd6)
- **Pfitzinger 18/55**:
  - 18 weeks, peak of about 55 mi/week, 5–6 run days.
  - Longest run 20 mi.
  - A midweek medium-long run plus the weekend long run, often with marathon-pace segments, and lactate-threshold tempos.
  - Tune-up races are included.
  - [thesteadysplit](https://thesteadysplit.com/training/pfitzinger-advanced-marathoning-explained/); [42cal comparison](https://www.42cal.com/blog/marathon-training-plans-compared-beginner-to-advanced)
- **Daniels**: an E single run should be no more than 25–30% of weekly mileage for runners doing 40 mi/week or less, and 30–150 min long. — [coachray.nz](https://www.coachray.nz/2023/05/03/jack-daniels-running-intensity/)

**Weekly progression (the "10% rule")**
- Buist et al. 2008 (GRONORUN, Am J Sports Med 36:33–9) **[RCT, n=532 novices]**: a 13-week program built on the 10% rule vs a standard 8-week program gave **20.8% vs 20.3% injury**, i.e. no difference. Actual progression was about 10.5% vs 23.7% per week. — [aerisperformance summary](https://aerisperformance.substack.com/p/the-classic-10-mileage-rule-is-probably); [medstarsportphysio](https://medstarsportphysio.ca/journal/returning-to-running-after-time-off)
- Nielsen et al. 2014 (DANO-RUN, JOSPT 44(10):739–47) **[OBS, n=874 novices, 202 injuries]**: overall injury rates did not differ significantly between progressions of under 10%, 10–30% and over 30%. However, increasing distance by **more than 30% over 2 weeks** was associated with more distance-related injuries such as patellofemoral pain and ITBS. — [Semantic Scholar](https://www.semanticscholar.org/paper/Excessive-progression-in-weekly-running-distance-of-Nielsen-Parner/c3335334b7ed2154e492d852921d54ecf6e5e97e)
- *Training for the Uphill Athlete* **[EXPERT]**: increase distance, vert and time by 10% or less per week, except after a recovery week (when a bigger step is allowed). Never increase distance, vert and intensity in the same week. Uphill Athlete's Everest article is more conservative, at about 3–5% per week. — [Matt Hart book notes](https://bymatthart.com/uphill); [Uphill Athlete Everest](https://uphillathlete.com/mountaineering/fit-to-climb-everest/)

**Taper**
- Bosquet et al. 2007 (MSSE 39(8):1358–65) **[MA]**: "A 2-wk taper during which training volume is exponentially reduced by 41–60% seems to be the most efficient strategy." Volume should be reduced by shortening sessions, while **intensity and frequency are maintained**. A taper of 8–14 days sits at the borderline between shedding fatigue and detraining. The data were mostly from swimmers, cyclists and track runners (n≈439), not marathoners. — [ResearchGate](https://www.researchgate.net/publication/6078671_Effects_of_Tapering_on_Performance)
- **[2nd-hand]** The often-quoted effect size of 0.72 for a 41–60% cut, and the claim that cuts under 41% give smaller gains, come from secondary sites. The claimed average improvement (2.2% vs 1.96%) is inconsistent between those sites. — [Runners Connect](https://runnersconnect.net/boston-marathon-taper/)
- Spilsbury et al. 2019 (APNM 44(7):783–790) **[RCT, 1500 m]**: in the final taper interval session, raising intensity (to 115% of race speed) improved 1500 m performance (about 10.1 s). This was tested for middle distance only. — [PubMed 30608885](https://pubmed.ncbi.nlm.nih.gov/30608885/)

### Inferences
Suggested engine rules:
- **Progression.** Default to 5–10% per week in total run volume. Hard-cap any rolling 2-week increase at 30% (Nielsen). Never raise volume, vert and intensity in the same week (Uphill Athlete).
- **Long run.** Cap at the smallest of:
  - 30% of weekly volume,
  - about 2.5 h for road marathon training (Daniels' 150 min),
  - 16–20 mi (Hansons / Pfitzinger).
- **Quality.** 2 quality sessions a week plus the long run is the common structure.
- **Plan length.** Default 18 weeks for a marathon. Half-marathon length was not researched (see Gaps).
- **Taper.** 14 days for a marathon and about 7–10 days for a half (the shorter half taper is my inference). Cut volume by about 40–60% exponentially, shortening sessions rather than dropping them. Keep one short race-pace session.

### Gaps
- I did not retrieve primary data on the Pfitzinger and Daniels taper lengths (Pfitzinger is commonly said to use 3 weeks) or on half-marathon plan lengths.
- I did not retrieve Fitzgerald 80/20 plan specifics.
- No trial-level evidence was found for marathon-specific taper length. Bosquet's data are mostly from swimmers, cyclists and track runners.

---

## 3. Deload and recovery-week patterns

### Takeaway
3:1 and 2:1 loading-to-recovery patterns are coaching convention. I found no trial evidence comparing them.

### Cited Findings
- Uphill Athlete treats recovery weeks as built-in resets, after which a larger load step is allowed. — [Matt Hart book notes](https://bymatthart.com/uphill)
- In Hansons plans the long run falls every other week, which gives an alternating hard/easier weekend pattern. — [pheidi.training](https://pheidi.training/articles/hansons-vs-pfitzinger-marathon-plan/)

### Inferences
Suggested engine defaults **[EXPERT/inference]**:
- Use 3:1 (3 build weeks, 1 recovery week) for younger or lower-load athletes.
- Use 2:1 when the athlete is over about 40, or when climbing and mountaineering loads stack with running.
- In a recovery week, cut volume by about 20–40% (an assumption; no source) and keep a little intensity.
- For a multi-sport athlete, compute the deload trigger from **combined load across sports**, not from running alone.

### Gaps
- No peer-reviewed comparison of 3:1 vs 2:1 mesocycles was found. Recovery-week reduction percentages are unsourced. Flag them as expert opinion only.

---

## 4. Trail and skyrunning specifics: vert progression, uphill/downhill, power hiking, poles, GAP, flat-city training

### Takeaway
Progress weekly vert using the same ≤10%-per-week logic as distance. Build toward a weekly vert of about 90–100% of the race's vert for long events and more than 100% for short ones. On grades above about 28% (about 16°), power hiking is metabolically cheaper than running. Downhill (eccentric) exposure gives a repeated-bout protection lasting up to about 6 weeks. Athletes in flat areas can substitute steep treadmills, stair machines, tall buildings and weighted step-ups and step-downs.

### Cited Findings
**Vert volume and progression**
- **Uphill Athlete Big Vert plan** **[EXPERT]**: weekly distance and vert start at about 50% of the race's largest single-day total. They progress to about 90–100% of that figure for long events and more than 100% for shorter events. The plan assumes the runner already handles 50–80 km weeks. — [Uphill Athlete Big Vert](https://uphillathlete.com/mike-foote-big-vert-ultra-run-training-plan/)
- **CTS / Koop** **[EXPERT]**: progress by climbing density (vert per distance), e.g. 100 ft/mi → 120 → no more than 150 ft/mi in consecutive weeks. The target is a training week that matches the event's total gain and loss. — [CTS trainright](https://trainright.com/training-to-run-uphill-faster/)
- **Higher Running** **[EXPERT]**: example density of a 50k with 8,000 ft of gain is about 250 ft/mi. — [higherrunning](https://higherrunning.substack.com/p/training-considerations-for-mountain)
- **Uphill Athlete skimo vert benchmarks** **[EXPERT]**: first- or second-season athletes build from about 1,500 to 3,000 m/week. Experienced athletes start near 2,000–2,200 m/week. — [Uphill Athlete skiing](https://uphillathlete.com/skiing/how-to-train-for-skiing/)

**Power hiking vs running (physiology)**
- Giovanelli, Ortiz, Henninger & Kram 2016 (J Appl Physiol) **[lab, n=15 mountain runners]**:
  - At a fixed vertical speed of 0.35 m/s, walking was cheaper than running above 15.8° (about 28% grade), by about 6–9%.
  - Metabolic cost was lowest at 20.4–35° (optimum about 30°).
  - [ResearchGate](https://www.researchgate.net/publication/284729239_Energetics_of_vertical_kilometer_foot_races_Is_steeper_cheaper)
- Ortiz, Giovanelli & Kram 2017 (Eur J Appl Physiol 117:1869–76) **[lab]**: at 30° (about 58% grade), walking was cheaper than running at 0.3–0.7 m/s (9.2% less at 0.7 m/s). The two were equal at 0.8 m/s. Most vertical-kilometer racers should walk. — [Springer](https://link.springer.com/article/10.1007/s00421-017-3677-y)
- Minetti et al. 2002 (J Appl Physiol) **[lab]**: energy cost per vertical metre is lowest (about 45 J·kg⁻¹·m⁻¹) at gradients of 0.20–0.40. Above ±0.15 gradient, locomotion is essentially pure positive or negative work. This energy-cost-vs-gradient curve is the physiological basis for grade-adjusted pace models. — [J Appl Physiol](https://journals.physiology.org/doi/full/10.1152/japplphysiol.01177.2001)

**Downhill and eccentric conditioning (DOMS protection)**
- Repeated-bout effect for downhill running **[experimental]**: a prior downhill bout reduced soreness, CK and myoglobin when the second bout came up to **6 weeks** later, but not at 9 weeks. A prior 30-min downhill run's protection disappeared by 9 weeks when there was no eccentric work in between. — [Downhill running narrative review, PMC7674385](https://pmc.ncbi.nlm.nih.gov/articles/PMC7674385/)
- Theodorou et al. 2026 (Scand J Med Sci Sports, knee extensors): the effect was clear at 3 and 6 weeks, partly present at 9 weeks, and practically gone by 12 weeks. — [PMC13674372](https://pmc.ncbi.nlm.nih.gov/articles/PMC13674372)
- Eston et al. 1996: isokinetic eccentric exercise protected against damage from a later downhill run, so gym eccentric work transfers. Naval Health Research Center: 2 downhill bouts 1 week apart reduced later damage symptoms; do eccentric training at least 3 weeks before the target event. — [JSSM crossover review](https://www.jssm.org/jssm-01-80.xml%3EFulltext); [DTIC NHRC report](https://apps.dtic.mil/sti/tr/pdf/ADA294492.pdf)

**Flat-city substitutes and muscular endurance** **[EXPERT]**
- Uphill Athlete:
  - Flat-area athletes can train for mountain objectives using tall-building staircases, stair machines, uphill treadmill workouts, box step-ups, single-leg strength and weighted pack carries.
  - Muscular endurance needs **steep** terrain where the muscles, not the heart, are the limiter.
  - Box step-ups train the concentric (uphill) demand and step-downs the eccentric (downhill) demand.
  - A falling HR during loaded climbs signals local muscle fatigue, not recovery.
  - [Uphill Athlete ME](https://uphillathlete.com/strength-training/muscular-endurance-for-mountain-athletes/); [Uphill Athlete FAQ](https://uphillathlete.com/faq/#treadmill)
- Uphill Athlete trekking pack-load progression:
  - Weeks 1–4: bodyweight only.
  - Weeks 5–6: +5% body weight.
  - Weeks 7–8: +10% body weight.
  - Weeks 9–10: +15–20% body weight.
  - Two strength sessions a week in base.
  - [Uphill Athlete trekking](https://uphillathlete.com/trekking/training-for-trekking-and-hiking/)

### Inferences
- **Hike/run switch.** Default to "hike" on grades of about 25–30% or more. Let the athlete calibrate, because the crossover depends on speed (Ortiz 2017).
- **Downhill exposure.** Schedule some descent at least every 2–4 weeks so the repeated-bout protection, which lasts about 6 weeks, never lapses. Start downhill or step-down exposure 6 or more weeks before a race with large descents, and add a final reminder bout no later than about 10–14 days before the race (the timing is my inference).
- **Vert progression.** Apply the ≤10%-per-week rule to vert separately from distance, and never raise both in the same week. In flat cities, count stair and treadmill-incline gain toward weekly vert.
- **Cross-training credit.** For this athlete, hiking and mountaineering days count as aerobic Z1–2 volume and vert. Weighted step-ups count as muscular-endurance work.

### Gaps
- I did not retrieve evidence on poles (metabolic or performance effect) or on how Strava's or Garmin's GAP algorithms work.
- I found no ISF or ITRA training guidance. Those bodies publish race classifications, not training rules.
- Uphill Athlete's exact gym ME protocol (sets, reps, step heights, incline %) was not found.

---

## 5. Race strategy, pacing, fueling, hydration, heat, prediction

### Takeaway
- **Pacing.** Even or slightly negative splits (within about 2–5%) correlate with faster marathons. About 92% of major-marathon runners positive-split, and about 28% of men and 17% of women "hit the wall."
- **Fueling.** About 30 g/h of carbohydrate for 1–2 h efforts, up to 60 g/h, and up to 90 g/h of glucose plus fructose for efforts of 2–2.5 h or more. The 120 g/h evidence is limited to cyclists.
- **Hydration.** Keep body-mass loss under about 2% and avoid weight gain.
- **Heat.** Slow down progressively as WBGT or temperature plus dew point rises.
- **Prediction.** Riegel's formula underestimates recreational marathon times by about 10 min. Use models that include training volume.

### Cited Findings
**Pacing** **[OBS]**
- Smyth 2021 (PLOS ONE), more than 4 million records:
  - Hitting the wall (at least 25% slower than one's own 5–20 km pace, for at least 5 km after 20 km) happened to 28% of men and 17% of women. It cost about 31.5 min for men and 33 min for women.
  - About 92% of runners in six majors (2009–19) ran a positive split.
  - [PMC8133477](https://pmc.ncbi.nlm.nih.gov/articles/PMC8133477/)
- Smyth (World Athletics):
  - Even splits (within 2%) and negative splits correlate with faster times. The fastest Chicago runners varied by less than 5% between halves.
  - Among those who hit the wall in Chicago, 50% ran their first 5 km as their fastest segment.
  - Men are about 3–4× more likely than women to hit the wall.
  - [World Athletics](https://worldathletics.org/spikes/news/barry-smyth-recreational-runner-analysis)
- Smyth & Muniz-Pumares: running the first half above about 94% of critical speed was associated with slowing by more than 25%. The average early pace was about 87.6% of critical speed. — [buenavida summary](https://buenavida.run/research/marathon-wall-common-fast-start-risk/)

**Fueling**
- Jeukendrup **[position/review]**:
  - Under 30 min: no carbohydrate needed.
  - 30–60 min: a mouth rinse or small amounts.
  - 1–2 h: about 30 g/h, rising to 60 g/h.
  - 2–2.5 h or more: up to 90 g/h of multiple transportable carbohydrates (glucose:fructose about 2:1). A single source such as glucose oxidizes at only about 60 g/h at most.
  - The threshold for the 90 g/h tier is 2 h in GSSI SSE #178 vs 2.5 h in SSE #108.
  - [mysportscience](https://www.mysportscience.com/post/2015/05/27/recommendations-for-carb-intake-during-exercise); [GSSI SSE #108](https://www.gssiweb.org/docs/default-source/sse-docs/sse-108-jeukendrup.pdf); [GSSI SSE #178](https://www.gssiweb.org/docs/default-source/sse-docs/jeukendrup_sse_178.pdf?sfvrsn=2)
- Burke, Hawley, Wong & Jeukendrup 2011: 30–60 g/h for longer sports, and up to 90 g/h for events over 2.5 h. The 2007 ACSM guidance was 30–60 g/h. — [J Sports Sci](https://www.tandfonline.com/doi/full/10.1080/02640414.2011.585473)
- **Gut training** **[EXPERT, provisional]**: training with a high carbohydrate intake about once a week may improve tolerance within 6–10 weeks. Jeukendrup calls this provisional. — [GSSI SSE #178](https://www.gssiweb.org/docs/default-source/sse-docs/jeukendrup_sse_178.pdf?sfvrsn=2)
- **120 g/h** — Podlogar et al. 2022 (EJAP 122:2393–2401) **[lab, n=11 male cyclists]**:
  - 120 g/h at a fructose:maltodextrin ratio of 0.8:1 raised exogenous oxidation (1.51 vs 1.29 g/min) but **did not spare more endogenous carbohydrate** than 90 g/h.
  - Oxidation efficiency fell from about 86% to about 76%.
  - Performance was not measured.
  - Hearris 2022 found 120 g/h tolerable. All of this is cycling data.
  - [TORQ summary](https://www.torqfitness.co.uk/news/understanding-glucose-fructose-ratios); [EndureIQ](https://www.endureiq.com/blog/ultra-high-carbohydrate-120g-carbs-per-hour)

**Hydration and sodium**
- ACSM 2007 (Sawka et al.): limit body-mass loss to under 2% and avoid weight gain. Sodium of 20–30 mEq/L (about 460–690 mg per litre of fluid). Sweat sodium varies roughly 10-fold between people (about 200 to over 2,000 mg/L). — [JSSM 2015 citing ACSM](https://www.jssm.org/volume14/iss1/cap/jssm-14-172.pdf); [athletedata](https://www.athletedata.health/guides/sweat-rate-and-hydration)
- **Contested.** The widely quoted "300–600 mg/h" ACSM figure could not be traced to the primary source; it appears on industry sites such as LMNT. Formula for personal loss: sweat rate (L/h) × sweat [Na] (mg/L). A 900 mg/h salt supplement did not change sweat rate or heat strain (JSSM 2015). — [LMNT](https://science.drinklmnt.com/electrolytes/how-to-build-sodium-protocol-endurance-running); [JSSM 2015](https://www.jssm.org/volume14/iss1/cap/jssm-14-172.pdf)

**Heat**
- Ely et al. 2007 (MSSE 39(3):487–93) **[OBS, 7 marathons]**: performance slows progressively as WBGT rises from 5 to 25 °C. Slower runners are affected more. Best times came at WBGT 5–10 °C. — [Semantic Scholar](https://www.semanticscholar.org/paper/Impact-of-weather-on-marathon-running-performance.-Ely-Cheuvront/eaf8c5e6fe80576cd0b9be0bd2ee63a613c9d764)
- **[2nd-hand]** Per 5 °C rise in WBGT: the top 3 finishers slowed about 0.9%, while the 300th place slowed about 3.2%. Runners finishing around 3 h slowed nearly 8% (about 14 min) in the hottest conditions. — [runningstrong](https://runningstrong.com/temperature/)
- Montain, Ely & Cheuvront 2007: the optimum is WBGT 7.5–15 °C (air temperature 10–17.5 °C). Performance falls about 0.3–0.4% per °C of WBGT outside that range. — [ResearchGate](https://www.researchgate.net/publication/6363532_Marathon_Performance_in_Thermally_Stressing_Conditions)
- **Temperature + dew point (°F) chart** **[EXPERT heuristic, attributed to Maximum Performance Running]**. — [RunMastery](https://runmastery.co/tools/heat-pace-calculator/); [Flow Motion Running](https://flowmotionrunning.com/2025/06/24/dew-point-humidity-temperature-what-do-they-all-mean/)

  | Temp + dew point (°F) | Slow pace by |
  |---|---|
  | ≤100 | 0% |
  | 101–110 | 0–0.5% |
  | 111–120 | 0.5–1% |
  | 121–130 | 1–2% |
  | 131–140 | 2–3% |
  | 141–150 | 3–4.5% |
  | 151–160 | 4.5–6% |
  | 161–170 | 6–8% |
  | 171–180 | 8–10% |
  | >180 | No hard running |

**Race prediction**
- Vickers & Vertosick 2016 (BMC Sports Sci Med Rehabil 8:26) **[OBS, internet survey]**:
  - Riegel's formula (T2 = T1 × (D2/D1)^1.06–1.07) was well calibrated up to the half marathon.
  - It **underestimated marathon time by a median of about 10 min**.
  - Models that add weekly mileage did better (mean squared error 208–228 vs 381).
  - The sample size is reported inconsistently across secondary sites (2,303 runners vs 304 runners). Verify against the paper.
  - [runpacelab](https://www.runpacelab.com/guides/riegel-formula-accuracy/); [gradescale](https://gradescale.fit/tools/race-predictor)
- Riegel's own exponent was about 1.08 for elites and 1.05–1.06 for men aged 40–70. — [gradescale](https://gradescale.fit/tools/race-predictor)

### Inferences
Suggested engine rules:
- **Marathon pacing.** Target even splits within ±2%. Alert if the first 5 km is more than 2–3% faster than goal pace.
- **Trail pacing.** Pace by HR or RPE plus grade-based hike/run rules (Section 4), not by flat pace.
- **Fueling plan by expected duration.**
  - Under 1 h: 0 g/h.
  - 1–2 h: 30–60 g/h.
  - Over 2–2.5 h: 60–90 g/h of glucose+fructose.
  - Offer 90–120 g/h only as an opt-in for gut-trained athletes. Its performance evidence in runners is absent.
- **Gut training.** Schedule 1 fueled long run per week in the 6–10 weeks before the race.
- **Hydration.** Have the athlete do a pre/post weigh-in to get sweat rate. Target under 2% body-mass loss and never a weight gain.
- **Heat.** Apply the temp + dew point table to E, M and T paces, or switch to HR-based guidance. Add a stronger penalty for slower runners (Ely).
- **Marathon prediction.** Use Riegel with an exponent of about 1.08 or more for recreational runners, or add a mileage term. Never present the 1.06 prediction as the goal.

### Gaps
- I did not retrieve a published ClimbPro-like segment-pacing algorithm.
- I did not retrieve sodium-per-hour evidence for ultra or trail races beyond the above.
- I did not find specific gut-training RCTs (e.g. Cox 2010, Costa 2017).
- I did not retrieve the VDOT equation itself (Daniels & Gilbert).
- Data on heat acclimatization protocols were not collected.

---

## 6. Minimum effective dose with 2–3 runs a week

### Takeaway
Fitness can be maintained for up to about 15 weeks with as few as 2 sessions a week, or with 33–66% less volume, **as long as intensity is kept**. Reducing intensity loses VO2max and endurance. When time is short, keep a hard (threshold or interval) session first, then the long run. The ordering of the long run is expert inference.

### Cited Findings
- Spiering et al. 2021 (JSCR), reviewing Hickson's studies **[review of small trials]**:
  - Cutting from 6 to 4 or 2 sessions a week for 15 weeks, at 40 min per session and about 90–100% HRmax, fully maintained VO2max and short-term endurance.
  - Cutting session duration by 33–66% (to 13–26 min) at 6 sessions a week also maintained them.
  - **Any reduction in intensity** failed to maintain VO2max and long-term endurance.
  - Frequencies below 2 sessions a week were not tested.
  - [Spiering 2021 PDF](http://be-research-papers.s3.amazonaws.com/Diploma+lecture+research+papers/Lecture+8+Strength/Spiering-2021-Maintaining+Physical+Performance.pdf)
- "Reduced training volume and intensity maintain aerobic capacity but not performance in distance runners": cutting volume by 66%, frequency by 50% and intensity to below 70% VO2max for 4 weeks kept VO2max but **not 5 km performance**. Intensity matters for keeping race performance. The authors are possibly Houmard et al. (unverified). — [ResearchGate](https://www.researchgate.net/publication/14757853_Reduced_Training_Volume_and_Intensity_Maintain_Aerobic_Capacity_but_not_Performance_in_Distance_Runners)
- Bosquet 2007 makes the same point for tapers: keep intensity and frequency, and cut volume. — [ResearchGate](https://www.researchgate.net/publication/6078671_Effects_of_Tapering_on_Performance)

### Inferences
Session priority when only 2–3 runs a week are possible:
1. One quality session (threshold or VO2max intervals) to protect intensity.
2. A long or aerobic run. Hiking or mountaineering days can partly substitute for aerobic volume, though not for running-specific impact tolerance.
3. Easy or strides, as optional extras.

Maintenance mode for an athlete in a climbing-focused block: 2 runs a week, one of them containing about 15–25 min of Z4–5 work, is evidence-consistent with Hickson-type data. This extrapolates from small, older trials, many of them in cycling or mixed exercise.

### Gaps
- There are no runner-specific RCTs on maintaining performance at 2 vs 3 runs a week while doing concurrent climbing or strength work.
- I found no direct evidence on whether to keep the long run or the quality session first; the ranking above is inference.
- I did not retrieve detraining timelines (e.g. Mujika & Padilla) in this pass.
