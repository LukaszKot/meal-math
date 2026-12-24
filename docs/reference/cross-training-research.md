# Protect intensity, budget tissues, gate everything else

A personal cross-training planner for a runner-climber-mountaineer should be built as a **single weekly scheduler over one sport-agnostic internal-load currency (session-RPE × minutes)**, with separate "tissue channels" for the loads that no commercial app models: finger/forearm stress, eccentric descent and vertical gain, running impact, and heavy lower-body strength. The scheduler then applies three kinds of rules. Hard constraints come from the few strong findings: intensity must be protected when volume falls, strength holds at 1 heavy session a week, taper cuts volume about 41–60% over roughly 2 weeks, and strength and endurance work for the same tissue need 6–24 h between them. Soft defaults come from coaching convention: 80/20 time-in-zone, 3:1 or 2:1 mesocycles, Uphill Athlete's aerobic-base gate and 3–5% weekly ramps for expeditions. Environmental and medical gates come from guidelines: WMS ascent rates, EAWS danger levels, EEA/GIOŚ air-quality bands, ACSM heat flags, and pain-monitored return-to-run ladders. Commercial apps each model one slice of the athlete. Garmin models cardiovascular load and readiness but plans only running or cycling. Fitbod models per-muscle fatigue but ignores HRV, sleep and upcoming key sessions. GOWOD models mobility but not load. The differentiating feature to build is a per-region fatigue map fed by every sport, with a look-ahead that protects key sessions. On data, the free Garmin Personal API (relaunched October 2026) is **read-only and pull-only**: it covers HRV, sleep, Body Battery, VO2max and original FIT files, but not training readiness or load, and it cannot push workouts. The practical workaround for getting planned sessions onto the watch is **intervals.icu's API, which relays planned workouts to the Garmin Connect calendar**. Most numeric thresholds in this report are expert opinion or clinic protocol, not trial-derived. The engine should expose every threshold as a tunable parameter tagged with its evidence grade, and should individualise thresholds after about 8 weeks of data.

Evidence grades used throughout: **[A]** = meta-analysis, RCT or formal clinical guideline; **[B]** = observational data, small or older trials, lab physiology, or single-institution clinical protocols; **[C]** = coaching books, practitioner or expert opinion; **[D]** = design inference made for this app, with no direct source. Claims seen only in secondary summaries are flagged as such.

## One load currency, four tissue channels, and readiness that only ever downgrades

The foundation is a daily load number that every sport can produce. **Session-RPE (CR-10 rating about 30 min after the session × minutes) is valid and reliable across sports** and agrees with heart-rate load in cycling and basketball ([Foster et al. 2001](https://www.researchgate.net/publication/11645805_A_New_Approach_to_Monitoring_Exercise_Training); [Haddad et al. 2017](https://pmc.ncbi.nlm.nih.gov/articles/PMC5673663/)) [A/B]. Its test–retest reliability is r = 0.88 against 0.98 for HR methods ([validity/reliability study](https://www.researchgate.net/publication/279439907_Validity_and_reliability_of_the_session_RPE_method_for_monitoring_exercise_training_intensity)). It has been validated in high-intensity functional training ([PMC6162408](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC6162408/)) and, in one study, in sport climbing, where forearm-local RPE tracked Edwards TRIMP ([climbing sRPE validation](https://www.researchgate.net/publication/390413878_Monitoring_training_load_in_climbing_a_validation_of_the_Session_RPE_method)) [B]. Where HR or power exists, the engine can compute TRIMP or TSS as a secondary per-sport channel. Edwards TRIMP needs only HRmax and five zone weights. Lucia TRIMP needs ventilatory thresholds ([Lucia 2003](https://doi.org/10.1249/01.MSS.0000064999.82036.B4)), and Banister needs resting HR and sex-specific constants ([Morton, Fitz-Clarke & Banister 1990](https://doi.org/10.1152/jappl.1990.69.3.1171)). The TSS family and the 42-day CTL / 7-day ATL / TSB = CTL − ATL convention are documented by [TrainingPeaks](https://www.trainingpeaks.com/learn/articles/what-is-the-performance-management-chart/). The 42/7 time constants are defaults, not fitted values.

sRPE has two blind spots that matter for this athlete. **It does not capture local finger load**, which accumulates across the week regardless of how hard the session felt ([Boulder Trainer](http://boulder-trainer.com/blog/rpe-in-climbing/), weak). **It inflates long, low-intensity mountain days**: a 10-hour day at RPE 5 is 3,000 AU, enough to swamp a fatigue model calibrated on 60-minute runs. Neither problem has a published solution. The engine therefore needs side channels that run alongside sRPE, plus a cap or down-weighting rule for low-RPE hours [D].

The acute:chronic workload ratio should not be used as an injury gate. **Impellizzeri and colleagues showed that ACWR is statistically compromised and that a ratio built on *random* chronic loads was "as" associated with injury as the real one** ([Impellizzeri 2020](https://www.semanticscholar.org/paper/Acute:Chronic-Workload-Ratio:-Conceptual-Issues-and-Impellizzeri-Tenan/ede5743a426fd6429d28f8505500a3f771dbcf8b); [editorial, PMC8138569](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC8138569/)). Mathematical coupling in the original formulation produces spurious correlation ([Lolli 2019](https://doi.org/10.1136/bjsports-2017-098110)). The EWMA variant ([Williams 2017](https://doi.org/10.1136/bjsports-2016-096589)) fixes the weighting but not the causal problem. Garmin's own load ratio bands (Low < 0.8, Optimal 0.8–1.4, High 1.5–1.9, Very High ≥ 2.0) are an ACWR and inherit the same weakness ([Garmin fēnix 8 manual](https://www8.garmin.com/manuals/webhelp/GUID-EECCAC99-90D6-4AB1-9A3A-EC433D3365E2/EN-US/GUID-AEDB0872-C5A1-4378-86D5-2239734B59E8.html)). The recommended alternative is absolute-change guardrails. Running progression is the best-supported case. **A 10%-rule RCT in 532 novices found 20.8% vs 20.3% injury, i.e. no benefit** ([Buist 2008 summary](https://aerisperformance.substack.com/p/the-classic-10-mileage-rule-is-probably)). In 874 novices, only **increases over 30% across 2 weeks** were associated with distance-related injuries such as patellofemoral pain and ITBS ([Nielsen 2014](https://www.semanticscholar.org/paper/Excessive-progression-in-weekly-running-distance-of-Nielsen-Parner/c3335334b7ed2154e492d852921d54ecf6e5e97e)) [B].

Foster's monotony (weekly mean ÷ SD of daily load, rest days counted as 0) and strain (weekly load × monotony) are useful. In Foster's own data, however, illness was linked to exceeding **individual** thresholds, and **the popular "monotony > 2.0" cutoff is a vendor default, not Foster's finding** ([Foster 1998](https://www.semanticscholar.org/paper/Monitoring-training-in-athletes-with-reference-to-Foster/59629df5a87418e5653956d54bf8630a102544ae); [Tletify](https://www.tletify.com/en/srpe-session-rpe/)).

| Load-model parameter | Default | Grade |
|---|---|---|
| Universal session load | sRPE (CR-10) × minutes, AU | A/B |
| Optional per-sport channel | Edwards TRIMP from FIT HR; rTSS/hrTSS where thresholds are known | B |
| Fitness / fatigue display | EWMA 42 d / 7 d; **display and trend only, never a gate** | B (model), D (use) |
| Weekly guardrail | Total load change vs. mean of previous 2–4 weeks; flag > +30% over 2 weeks for running km | B |
| Monotony / strain | Warn when monotony > 2 for ≥ 2 consecutive weeks or strain > personal 90th percentile; individualise after ~8 weeks | C/D |
| Finger channel | Count of high-intensity finger sessions (hangboard, limit bouldering, campus); ARC and easy rope volume excluded | C/D |
| Leg-eccentric channel | Descent metres + downhill running time; separate weekly vert counter for ascent | D |
| Impact channel | Running km (road vs trail tagged) | B |
| Heavy lower-body flag | Session contains squat, deadlift or step-up work at ≥ ~80% 1RM, or a loaded ME carry | D |
| Long mountain day | Count once as the week's key endurance session; down-weight hours at RPE ≤ 3 (e.g. × 0.5) so that day does not swamp the 7-day fatigue average | D |

Readiness should work as a one-way valve. The best-supported rule comes from Javaloyes and colleagues. They used a **7-day rolling lnRMSSD compared with a baseline band of mean ± 0.5 SD**, and moderate or high intensity was prescribed only when HRV sat inside the band. Their HRV-guided cyclists improved 40-min time-trial power by 7.3% ([Javaloyes 2019](https://www.researchgate.net/publication/325434300_Training_Prescription_Guided_by_Heart-Rate_Variability_in_Cycling)). In the follow-up, the HRV group did about 13.6 fewer high-intensity days with similar or better outcomes ([Javaloyes follow-up PDF](https://dspace.umh.es/jspui/bitstream/11000/30679/1/2020%20Javaloyes%20-%20D2D%20vs%20block%20periodization%20in%20cycling.pdf)). The pooled evidence is more sober. **A 2021 meta-analysis found no significant performance difference between HRV-guided and fixed plans (p = 0.18)** ([Manresa-Rocamora 2021](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC8507742/)), and a 2026 review says the benefits show mostly in submaximal and vagal markers ([PMC13558445](https://pmc.ncbi.nlm.nih.gov/articles/PMC13558445/)). The engine should therefore use HRV to *hold back* intensity, never to add it.

Garmin's HRV Status is the same idea: a 7-day overnight average compared with a roughly 3-week baseline ([Garmin manual](https://www8.garmin.com/manuals/webhelp/GUID-C001C335-A8EC-4A41-AB0E-BAC434259F92/EN-US/GUID-9282196F-D969-404D-B678-F48A13D8D0CB.html)). Its "Unbalanced" label does not distinguish high from low HRV ([the5krunner](https://the5krunner.com/garmin-features/physiology/hrv-status/)), so the engine should recompute the direction from raw HRV values. Training Readiness combines sleep score, recovery time, HRV status, acute load, 3-night sleep history and 3-day stress, with unpublished weights ([Garmin Venu 4 manual](https://www8.garmin.com/manuals/webhelp/GUID-2CF5620C-E585-4E0A-9CC3-9565533EEE4D/EN-US/GUID-C21BE0C8-A08E-4DA1-B6C6-2E0E2DDDB372.html)). It is not validated against performance or injury. The proposed daily logic is as follows. If the 7-day lnRMSSD is below baseline − 0.5 SD (baseline 28–60 days), replace HIT, threshold and max-strength sessions with Z1–2 endurance, technique work or rest [A/B]. "Unbalanced-high" HRV only prompts a context check for illness or alcohol [D]. Readiness < 25 downgrades the session one level. Readiness of 25–49 downgrades only when the driver is sleep or stress rather than planned load [D]. Body Battery is a UI hint at most. Gating waits for ≥ 3 weeks of data. **HRV baselines must be paused during altitude trips**, because hypoxia depresses HRV for reasons unrelated to training fatigue [D].

## Concurrent periodization: running is the spine, mountain and climbing blocks attach to it

### Zones and intensity distribution
No intensity distribution reliably beats another. **An individual-participant network meta-analysis (13 studies, 348 athletes) found no significant difference between polarized, pyramidal and threshold models** for VO2max or time-trial performance ([Rosenblat 2025](https://www.fisiologiadelejercicio.com/wp-content/uploads/2025/02/Which-Training-Intensity-Distribution-Intervention-will.pdf)) [A]. Polarized training's earlier edge rested on 3 low-quality RCTs ([Rosenblat 2019](https://pubmed.ncbi.nlm.nih.gov/29863593/)). In recreational runners, the between-group difference was not significant ([Muñoz 2014](https://pubmed.ncbi.nlm.nih.gov/23752040/)). Recreational marathoners naturally train pyramidally ([London Met](https://repository.londonmet.ac.uk/9883/3/The_TID_of_recreational_runners_-_v3_-_clean.pdf)) [B].

The engine default should be **about 75–80% of endurance *time* below the aerobic threshold**, with the rest split between threshold and VO2max work. Counting by time rather than session count matters: with 3 runs a week, one hard session makes the split 67/33 by session count, while the time split can still be 80/20 [D].

Zones should be anchored to a measured threshold, never to 220 − age. Friel's LTHR zones use a 30-min solo time trial, taking the average HR of the last 20 min. The zones are Z1 < 85%, Z2 85–89%, Z3 90–94%, Z4 95–99%, Z5a 100–102%, Z5b 103–106% and Z5c > 106% ([TrainingPeaks/Friel](https://www.trainingpeaks.com/learn/articles/joe-friel-s-quick-guide-to-setting-zones/)) [C]. For the mountain sports, Uphill Athlete's heart-rate drift test is the better anchor. After a 10–15 min warm-up, the athlete holds a constant pace for 40–60 min on a treadmill at 3% grade (or 10% if hiking). Drift = (2nd-half avg HR ÷ 1st-half avg HR − 1) × 100. A drift of 3.5–5% means the starting HR is the AeT, which becomes the top of Z2. Under 3.5% means retest about 5 bpm higher, and over 5% means retest lower. The top of Z1 is AeT − 10%, and the test is repeated every 4–6 months ([Uphill Athlete](https://uphillathlete.com/aerobic-training/heart-rate-drift/)) [C].

Uphill Athlete's "10% test" decides whether intensity is unlocked: an AeT more than 10% below AnT means "aerobic deficiency" and a Z2-only base. **The rule is a coaching construct with no peer-reviewed validation, and Seiler has challenged it** ([UA](https://uphillathlete.com/aerobic-training/when-to-add-intensity-training/); [Seiler interview](https://uphillathlete.com/aerobic-training/dr-stephen-seiler-on-intensity-rest-and-the-mountain-athlete/)). Two incompatible formulas also circulate: a ratio form (AnT/AeT > 1.10) and a percent-of-AnT form ([UA DIY AnT test](https://uphillathlete.com/aerobic-training/diy-anaerobic-test/)). The app should pick one, label it [C], and use it as a soft gate for adding ME and high intensity in mountaineering blocks rather than as a hard lock. Daniels' per-session caps, by contrast, are worth hard-coding as generation limits: T ≤ 10% of weekly volume, I ≤ 8% (max 10 km), R ≤ the lesser of 5% or 8 km, M ≤ 1:50 and < 20%, and easy runs of 30–150 min ([coachray.nz](https://www.coachray.nz/2023/05/03/jack-daniels-running-intensity/)) [C].

### Running blocks toward the half and full marathon
The common marathon structure is **18 weeks, 2 quality sessions plus a long run per week**. Hansons caps the long run at 16 mi and 25–30% of weekly mileage ([pheidi.training](https://pheidi.training/articles/hansons-vs-pfitzinger-marathon-plan/)). Pfitzinger 18/55 peaks at about 55 mi/week with a 20-mile long run ([thesteadysplit](https://thesteadysplit.com/training/pfitzinger-advanced-marathoning-explained/)) [C].

Taper is one of the few areas with meta-analytic support: **about 2 weeks, cutting volume 41–60% exponentially while holding intensity and frequency** ([Bosquet 2007](https://www.researchgate.net/publication/6078671_Effects_of_Tapering_on_Performance)) [A]. Those data come mostly from swimmers, cyclists and track runners, not marathoners. The half-marathon taper of 7–10 days is an inference [D].

When time is short, intensity is the variable to protect. **Endurance holds for up to 15 weeks at 2 sessions a week, or with volume cut 33–66%, if exercise intensity is maintained; any intensity reduction loses VO2max** ([Spiering 2021](https://www.researchgate.net/publication/349637321_Maintaining_Physical_Performance_The_Minimal_Dose_of_Exercise_Needed_to_Preserve_Endurance_and_Strength_Over_Time)) [B, a review of small trials]. A runner study that cut volume, frequency and intensity together kept VO2max but lost 5 km performance ([ResearchGate](https://www.researchgate.net/publication/14757853_Reduced_Training_Volume_and_Intensity_Maintain_Aerobic_Capacity_but_not_Performance_in_Distance_Runners)). During a climbing- or expedition-focused block, the running "maintain" mode is therefore 2 runs per week, one of which contains 15–25 min at Z4–5 [B/D].

For race day, the engine can encode four rules:
- **Pacing.** Even splits within about 2%. In more than 4 million marathon records, about 92% of runners positive-split and 28% of men and 17% of women "hit the wall" ([Smyth 2021](https://pmc.ncbi.nlm.nih.gov/articles/PMC8133477/)) [B].
- **Fuelling.** About 30–60 g/h of carbohydrate for 1–2 h efforts, and up to 90 g/h of glucose plus fructose beyond 2–2.5 h ([Jeukendrup, GSSI SSE #178](https://www.gssiweb.org/docs/default-source/sse-docs/jeukendrup_sse_178.pdf?sfvrsn=2)) [A/B]. 120 g/h should be opt-in only: the evidence comes from 11 cyclists and shows no extra glycogen sparing ([EndureIQ summary of Podlogar 2022](https://www.endureiq.com/blog/ultra-high-carbohydrate-120g-carbs-per-hour)).
- **Heat.** Optimal marathon conditions are WBGT 7.5–15 °C, with about 0.3–0.4% slowing per °C outside that range ([Montain, Ely & Cheuvront 2007](https://www.researchgate.net/publication/6363532_Marathon_Performance_in_Thermally_Stressing_Conditions)) [B].
- **Prediction.** Riegel's formula underestimates recreational marathon times by a median of about 10 min, while models that include weekly mileage do better ([runpacelab summary of Vickers & Vertosick 2016](https://www.runpacelab.com/guides/riegel-formula-accuracy/)) [B]. Use an exponent of 1.08 or more, or a mileage term.

### Trail and skyrunning
Vertical gain is its own progression variable. Uphill Athlete's Big Vert plan starts weekly distance and vert at about 50% of the race's biggest single day and builds to 90–100% of it for long events, or more than 100% for short ones ([UA Big Vert](https://uphillathlete.com/mike-foote-big-vert-ultra-run-training-plan/)) [C]. The engine should apply a ≤ 10%/week rule to vert separately from distance, and **never raise distance, vert and intensity in the same week** ([Uphill Athlete via book notes](https://bymatthart.com/uphill)) [C].

Power hiking has lab support. **Above about 15.8° (28% grade), walking is 6–9% cheaper than running at the same vertical speed** ([Giovanelli 2016](https://www.researchgate.net/publication/284729239_Energetics_of_vertical_kilometer_foot_races_Is_steeper_cheaper)). At 30°, walking is cheaper at speeds up to 0.7 m/s ([Ortiz 2017](https://link.springer.com/article/10.1007/s00421-017-3677-y)) [B]. A default hike/run switch at 25–30% grade, calibrated by the athlete, follows from this.

Downhill conditioning has a usable time constant. **The repeated-bout effect protects against descent-induced muscle damage for about 6 weeks and is largely gone by 9–12 weeks** ([downhill review, PMC7674385](https://pmc.ncbi.nlm.nih.gov/articles/PMC7674385/); [Theodorou 2026](https://pmc.ncbi.nlm.nih.gov/articles/PMC13674372)) [B]. Gym eccentric work transfers ([JSSM crossover review](https://www.jssm.org/jssm-01-80.xml%3EFulltext)). The engine should schedule a descent or step-down stimulus at least every 2–4 weeks, start it 6 or more weeks before a descent-heavy race, and place a reminder bout about 10–14 days out [D].

For a flat Polish city, stair machines, steep treadmills, tall-building stairs and weighted step-ups count toward weekly vert ([UA muscular endurance](https://uphillathlete.com/strength-training/muscular-endurance-for-mountain-athletes/)) [C].

### Winter alpinism and Himalayan expeditions
Uphill Athlete's expedition model translates into a template that counts back from departure (D) [C]:
- **Length and volume.** Roughly **24 weeks for an 8000 m peak**, ramping from about 7 to more than 15 h/week at **3–5% per week** ([UA Everest](https://uphillathlete.com/mountaineering/fit-to-climb-everest/)). The Adventure Consultants/UA plan is three 8-week blocks with the taper in week 24 ([TrainingPeaks](https://www.trainingpeaks.com/training-plans/other/tp-91780/adventure-consultants-uphill-athlete-24-week-mountaineering-plan)).
- **Muscular-endurance block.** One ME session a week, 6–10 sessions over 6–8 weeks: loaded uphill carries on 30–100% grades, starting at 5–10% of bodyweight and progressing toward 10–30% and the expedition pack weight. Progress weight *or* vertical, never both, and follow each session with ≥ 3 easy days ([UA ME](https://uphillathlete.com/aerobic-training/vertical-beast-mode-what-is-muscular-endurance-why-it-is-important-for-any-alpinist-or-mountaineer-and-how-do-you-train-it/)).
- **Specific period.** Back-to-back long days, often in boots ([UA podcast](https://uphillathlete.com/podcast/training-for-mountaineering-climbing-specific-period/)).
- **Taper.** Cut time about 50% from the heaviest recent week. One week is enough for a 2–3 day climb, and the taper can be skipped when long travel and the approach act as one ([UA](https://uphillathlete.com/mountaineering/training-for-mountaineering/)).

Winter hut tours and ski touring follow the same logic. Repeated submaximal days with little recovery are the key ability, and ME is dropped 2 weeks before departure ([UA skiing](https://uphillathlete.com/skiing/how-to-train-for-skiing/); [UA forum](https://uphillathlete.com/forums/topic/tapering/)).

Altitude adds a guideline-backed validator. **Above 3000 m, sleeping altitude should rise by no more than about 500 m/day, with a no-gain day every 3–4 days; gradual ascent is a strong recommendation, and hypoxic tents are recommended against** ([WMS 2024 via ResearchGate](https://www.researchgate.net/publication/374636575_Wilderness_Medical_Society_Clinical_Practice_Guidelines_for_the_Prevention_Diagnosis_and_Treatment_of_Acute_Altitude_Illness_2024_Update); [IJERPH 2025 appraisal](https://pmc.ncbi.nlm.nih.gov/articles/PMC11855094/)) [A]. The 500 m figure was checked only through secondary summaries. Expect measurable muscle and aerobic loss after 3 or more weeks above 3000 m ([MDPI JFMK 2025](https://www.mdpi.com/2411-5142/10/2/143)) [B]. A post-expedition block of 2–4 weeks of easy Z1, with no key race within 4–6 weeks, is inference from weak sources [C/D].

### Climbing
Structured finger training should wait. Lattice's paid plans require 18+, V4/6B or 6b+ within 12 months, and a 10 s bodyweight hang on a 20 mm edge ([Lattice](https://latticetraining.com/product/fingerboard-training-plan/)) [C]. In a small RCT in advanced climbers, max hangs with added weight followed by minimum-edge hangs were the best strength protocol ([López-Rivera & González-Badillo 2019](https://www.semanticscholar.org/paper/Comparison-of-the-Effects-of-Three-Hangboard-and-on-L%C3%B3pez-Rivera-Gonz%C3%A1lez-Badillo/87e899cd292c94fdb5ccc5200f6fb5e585926bc7)) [B]. The engine rule is **at most 2 high-intensity finger sessions per week, at least 48 h apart**, with limit bouldering counted as a finger session ([GripLab](https://griplab.ch/the-ultimate-crimp-strength-training-guide-for-climbers/), weak, citing tendon collagen-synthesis timing) [C].

Hörst's 4-3-2-1 cycle gives a usable climbing mesocycle: 4 weeks technique and endurance, 3 strength and power, 2 power-endurance, 1 rest. Add antagonist and shoulder work twice a week ([Hörst podcast](https://trainingforclimbing.libsyn.com/2018)) [C]. Hörst's "≤ 4 training days per week" cap was written for climbing-focused athletes and does not apply here.

### Strength and the interference effect
Strength work pays off for runners. **Heavy, explosive and plyometric training improves running economy by about 2–8%** ([Blagrove 2018](https://link.springer.com/article/10.1007/s40279-017-0835-7)) [A], with high loads more effective at faster speeds ([2023 MA](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC11052887/)). Build with 2 sessions/week of 4–10RM for 2–3 sets over 8–12 weeks, then maintain with 1 heavy, low-volume session a week ([Rønnestad & Mujika review](https://www.researchgate.net/profile/Bent-Ronnestad/publication/255692648_Optimizing_strength_training_for_running_and_cycling_endurance_performance_A_review/links/605af5cfa6fdccbfea00aa0e/Optimizing-strength-training-for-running-and-cycling-endurance-performance-A-review.pdf?origin=publication_detail)). **Once every 2 weeks is not enough to maintain** ([Rønnestad 2011](https://www.researchgate.net/publication/51601921_Effects_of_In-Season_Strength_Maintenance_Training_Frequency_in_Professional_Soccer_Players); [Spiering 2021](https://www.researchgate.net/publication/349637321_Maintaining_Physical_Performance_The_Minimal_Dose_of_Exercise_Needed_to_Preserve_Endurance_and_Strength_Over_Time)) [B]. One session a week maintained neuromuscular gains for 32 weeks in young adults, although older adults needed more volume to keep hypertrophy ([Bickel 2011](https://journals.lww.com/acsm-msse/Fulltext/2011/07000/Exercise_Dosing_to_Retain_Resistance_Training.7.aspx)) [B].

The interference effect is smaller than folklore holds. **A 43-study meta-analysis found no interference with hypertrophy or maximal strength; only explosive strength suffered, mainly when both qualities were trained in the same session** ([Schumann 2022](https://www.researchgate.net/publication/351760648_An_updated_systematic_review_and_meta-analysis_on_the_compatibility_of_concurrent_aerobic_and_strength_training_for_skeletal_muscle_size_and_function)) [A]. An older analysis found that running interfered and cycling did not, with interference scaling with endurance frequency and duration ([Wilson 2012](https://journals.lww.com/nsca-jscr/fulltext/2012/08000/concurrent_training__a_meta_analysis_examining.35.aspx)) [A]. That makes **cycling the natural endurance substitute whenever leg strength or injury protection is the priority**. A rugby trial found 24 h between strength and HIIT superior to 6 h, and 6 h superior to 0 h ([Robineau 2016](https://www.semanticscholar.org/paper/Specific-Training-Effects-of-Concurrent-Aerobic-and-Robineau-Babault/745aa1a9c8ec56a8815895fe71b4cd5feeea9722)) [B]. Leg conflicts (running, ME, squats) and finger conflicts (hangboard, limit bouldering) are the ones to police. Climbing on an easy-run day causes little local interference, although that is untested [D].

### The weekly scheduler's constraint set
The rules above combine into one constraint table. Hard constraints block a plan. Soft constraints are penalties in the optimiser.

| Rule | Type | Value | Grade |
|---|---|---|---|
| Endurance maintenance floor | Hard (when goal = maintain) | ≥ 2 sessions/week, one at threshold or VO2 intensity | B |
| Strength maintenance floor | Hard | ≥ 1 heavy (≥ ~80% 1RM) lower-body session/week; gap never > 14 days outside planned breaks | B |
| Strength build | Soft | 2 sessions/week, 4–10RM, 2–3 sets, 8–12 weeks | A/B |
| Same-day strength + endurance | Hard | ≥ 6 h apart; prefer ~24 h when strength or power is the goal | B |
| Key-session protection | Hard | No heavy lower-body strength, ME carry or big-vert day within 48 h *before* a long run, threshold session, race or summit day | C |
| Running progression | Soft / hard cap | +5–10%/week default; hard cap +30% over 2 weeks | B |
| Vert progression | Soft | ≤ 10%/week, never in the same week as a distance or intensity rise | C |
| Expedition ramp | Soft | 3–5%/week total hours | C |
| Long run | Hard | ≤ min(30% of weekly run volume, 150 min road, 20 mi) | C |
| Quality per week | Soft | 2 quality sessions + long run in build | C |
| Daniels session caps | Hard | T ≤ 10%, I ≤ 8%, R ≤ 5% of weekly volume | C |
| Finger intensity | Hard | ≤ 2 high-intensity finger sessions/week, ≥ 48 h apart; hangboard locked until readiness criteria met | C |
| ME sessions | Hard | ≤ 1/week, followed by ≥ 3 easy days; only after aerobic gate | C |
| Downhill exposure | Soft | Descent stimulus every 2–4 weeks; start ≥ 6 weeks pre-race | B/D |
| Mesocycle | Soft | 3:1 default; 2:1 if age > ~40 or mountain + running loads stack; recovery week −20–40% volume (unsourced) | C/D |
| Deload trigger | Soft | Computed from combined load across all sports, not running alone | D |
| Long mountain day | Rule | Counts as the key endurance session; remove one quality session in the next 48 h | C/D |
| Coach session | Hard | Fixed, non-movable appointment counted as one weekly strength session | D |
| Missed session | Rule | Never stack; if it was the key session, move it to the next legal slot and drop the lowest-priority session; otherwise drop it | C/D |
| Priority ladder (N slots) | Rule | (1) goal-specific key session, (2) second goal-specific quality session, (3) strength maintenance, (4) secondary sport maintenance, (5) easy volume | C/D |

Two goal templates illustrate how the same rules produce different weeks. A **marathon build** in its last 18 weeks runs 2 quality sessions + 1 long run + 1–2 easy runs, 1–2 strength sessions (dropping to 1 in the last 6–8 weeks), and 1–2 climbing sessions limited to technique and endurance, with hangboarding paused in the taper. An **expedition block** counts back 24 weeks: base with Z1–2 hiking and running plus 2 strength sessions, then an ME block from week −16 to −9, then back-to-back days from week −8 to −2, then a 50% taper. During the expedition block, running drops to the 2-session maintenance floor.

When goals overlap, the engine resolves them with the priority ladder and the proximity rule: within 3–4 weeks of a goal, shift slots toward specificity and cut volume but not intensity [C/D]. No trial has tested multi-sport priority hierarchies, so this ladder is explicitly expert-grade.

## Copy Fitbod's muscle map, GOWOD's assessment loop and Garmin's readiness inputs, then join them

**None of the three apps has a joint model of the athlete's week.** Garmin's Daily Suggested Workouts and Coach plans schedule only running and cycling (plus triathlon). Hikes, climbs and gym sessions influence them only through total load and readiness ([the5krunner DSW](https://the5krunner.com/garmin-features/training/daily-suggested-workouts/); [Garmin Running Plans FAQ](https://support.garmin.com/en-US/?faq=IkvWNeIoSd48GIYCjkhlo7)). Run Coach does not allow manual rescheduling, and no trail, ultra or mountain plan is documented ([runningworkout.fr](https://www.runningworkout.fr/garmin-coach-ou-coach-ia?lang=en)).

Garmin's strength and climbing sessions earn HR-based EPOC load but no muscle or finger load. A 2026 Garmin survey floated "Acute Strength Load" and a "Muscle Map for Recovery", which effectively concedes the gap ([the5krunner Connect+ review](https://the5krunner.com/2026/04/20/garmin-connect-plus-review/)). The same reviewer judged the paid Connect+ (since March 2025) "not worth it" for most users, because its AI insights mostly restate existing metrics.

Garmin's on-watch climbing logs are richer than its analysis. Bouldering records a grade and Completed/Attempted per problem ([Fenix 7 manual](https://www8.garmin.com/manuals-apac/webhelp/fenix7series/EN-SG/GUID-CD22CDA0-057B-4343-ABC6-EA0D80CBD4C9-5819.html)), and Climb Indoor adds falls ([fēnix 8 manual](https://www8.garmin.com/manuals/webhelp/GUID-EECCAC99-90D6-4AB1-9A3A-EC433D3365E2/EN-US/GUID-D67857E8-04FB-44CA-9D58-B77AB8D50F83.html)). There is no public API for this per-climb data. A community project scrapes the splits instead ([GitHub bouldering](https://github.com/tulerpetontidae/bouldering)), and the same data should be recoverable from lap messages in the FIT file [D].

Fitbod's generator has four parts:
- **A 0–100% recovery score per muscle group.** Fatigue is weighted by volume, intensity and recency, and the score returns to 100% within 7 days.
- **An estimated 1RM per exercise,** with automatic overload and periodic "Max Effort" recalibration.
- **Gym equipment profiles.**
- **A split and duration with a 10–20 working-sets-per-muscle-per-week target.**

([Fitbod algorithm blog](https://fitbod.me/blog/fitbod-algorithm/); [Fitbod muscle recovery](https://fitbod.me/blog/muscle-recovery/); [Fitbod gym profile](https://fitbod.me/blog/your-gym-profile/).) These Fitbod pages returned HTTP 403 to direct fetch, so the claims rest on search excerpts.

Fitbod imports outside workouts from Apple Health, Health Connect, Fitbit and Strava, but **does not use HRV or sleep** ([aitoolsbakery](https://aitoolsbakery.com/blog/fitbod-review/)) and has no native Garmin integration ([Garmin-Fitbod-Sync](https://github.com/xsparkmatrix/Garmin-Fitbod-Sync)). Its structural flaw for this athlete is that it looks only backwards. **It has no concept of tomorrow's long run**, so it can schedule heavy legs into the 48 h before a key session. There is also no evidence that it scales imported run fatigue by vertical gain or descent [D].

GOWOD's value is a closed loop. A free assessment of about 15 minutes produces per-zone scores (shoulders, overhead, thorax, hips, posterior chain, ankles), and routines (Daily, Activate, Recover in 8 or 12 min) auto-adapt to the latest assessment, the chosen sports and the time available ([GOWOD climbing page](https://www.gowod.app/sports/climbing)). Its top user complaints are that painful movements cannot be excluded and that the assessment has no "can't get into the pose" option ([App Store](https://apps.apple.com/us/app/gowod-mobility-stretching/id1227834875)). Forearm, wrist and finger zones are absent, and GOWOD does not choose recovery zones from actual training load [D].

| Priority | Feature to build | Borrowed from | What to add for this athlete |
|---|---|---|---|
| Must | Multi-sport calendar with goal events (race, summit, grade goal) and back-planned phases | Garmin race calendar / Coach race-date anchoring | Several concurrent goals with priorities |
| Must | Cross-sport load model with buckets (low aerobic, high aerobic, anaerobic) | Garmin Load Focus | Non-cardio buckets: strength, finger, eccentric/vert, impact; ratios shown, not gated |
| Must | Per-region fatigue map fed by every sport, with manual override | Fitbod recovery % | Running and hiking scale leg fatigue by km and descent; climbing adds forearm, finger, back and shoulder fatigue; cycling adds quads; **look-ahead protection of key sessions** |
| Should | Strength generator: e1RM (Epley/Brzycki + RIR), overload, 10–20 sets/muscle/week scaled down in endurance build, equipment profiles, duration sizing | Fitbod | 48 h key-session rule; coach session as fixed slot |
| Should | Daily readiness that downgrades only | Garmin Training Readiness / DSW | Transparent inputs (HRV z-score, sleep, load); altitude pause |
| Should | Mobility self-test and auto-selected routines | GOWOD | Wrist and finger zones; exclude-movement and "can't do" options; routine selected from logged sessions (descent run → quads, hips, ankles; bouldering → shoulders, thorax, wrists) |
| Should | Climbing log analytics by grade, send rate and falls | Garmin bouldering/indoor-climb splits | Finger-session counter feeding the 2/week cap |
| Could | Hill capacity trend (vertical m/h on ≥ 2% grade climbs; HR efficiency over 2 months) | Garmin Hill Score | Transparent formula |
| Integrate, don't rebuild | PacePro, ClimbPro, Expedition mode, rep counting, HRV and sleep capture | Garmin watch | Push workouts and courses; import FIT |
| Skip | AI insight text, nutrition tracking, badges, 3D maps | Connect+ | Thin value per reviews |

The fatigue-map coefficients (how much finger fatigue one V5 session produces, or how much quad damage 1,000 m of descent produces) have **no evidence base** in these notes. They must start as user-tunable defaults [D].

## Garmin reads, intervals.icu writes, open bulletins fill the mountain gap

### Garmin Connect Developer Program
Garmin closed new API applications around March 2026 and **reopened on 21 October 2026 with Personal, Starter and Enterprise tiers** ([DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html)).

The **Personal tier** is the one for this app. The athlete creates a key in Garmin Connect account settings, with a lifetime of 30, 90 or 180 days or 1 year. The key is exchanged for a JWT access token valid for 24 h, with no refresh tokens, and the tier is "not intended for commercial applications serving multiple end users" ([Garmin Personal FAQ](https://developer.garmin.com/gc-developer-program/personal/personal-faq/)), confirmed against Garmin's own documentation. Garmin's official Apache-2.0 Python client documents **26 GET endpoints and no write methods** ([garmin/connect-personal-api-python](https://github.com/garmin/connect-personal-api-python)). They include:
- daily stress, sleep and sleep summaries;
- **Body Battery**;
- **HRV (single day and range)**;
- **VO2max**;
- HR zones;
- **SpO2/altitude acclimation**;
- activity list and detail;
- **original FIT download**.

**Training readiness, training status, acute/chronic load and race predictions are absent.** The engine has to compute its own load from FIT HR streams, which the load-model design above already assumes. Rate limits are not published. One unresolved question is whether the FIT files delivered via the API are stripped of proprietary fields such as recovery time ([DC Rainmaker comments](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html)).

Writing is reserved for the **Starter** tier (free up to 1,000 users): the Training API for structured workouts and the Courses API for routes. Starter is push-delivery only, with no backfill ([the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/)). It is not confirmed that an individual can register as a Starter "organization".

One licence issue matters for any LLM feature. A commenter quotes a Garmin clause banning the use of device data to build "AI models, AI systems, or AI-generated knowledge bases" ([DC Rainmaker comments](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html)). That quote is unverified and should be read in the actual licence before any Garmin data reaches a model.

### Getting the plan onto the watch: intervals.icu as a relay
The workaround that keeps the app on the Personal tier is intervals.icu:
- It issues a **personal API key** and exposes **`POST /api/v1/athlete/{id}/events`** to create planned workouts ([intervals.icu forum: API access](https://forum.intervals.icu/t/api-access-to-intervals-icu/609)).
- With its Garmin connection active and **"Upload planned workouts"** enabled, intervals.icu **pushes planned workouts to the Garmin Connect calendar for roughly the next 7 days**, from where they sync to the watch ([intervals.icu forum: Upload planned workouts](https://forum.intervals.icu/t/upload-planned-workouts-to-garmin-connect/1521?page=10); [garmin.vaw.be walkthrough](https://garmin.vaw.be/en/community/day-84-import-training-plan-to-garmin)).

The architecture becomes: the .NET backend generates the week, then a nightly job upserts the next 7–10 days of sessions to intervals.icu events, and intervals.icu relays them to Garmin. Two points are **unverified**: intervals.icu's own terms on AI use, and whether a workout description posted via the API is parsed into structured steps without first being opened in the intervals.icu web UI. The second needs a spike test before the design commits. The fallbacks are the FIT route and a Connect IQ app.

### FIT, Connect IQ, HealthKit and the strength/mobility apps
Garmin's official C# FIT SDK (NuGet `Garmin.FIT.Sdk`, namespace `Dynastream.Fit`) both **decodes and encodes** FIT files, and the FIT Cookbook has C# recipes for Workout and Course files ([NuGet](https://www.nuget.org/packages/Garmin.FIT.Sdk); [FIT encoding cookbook](https://developer.garmin.com/fit/articles/cookbook/encoding_activity_files.html)). The backend can therefore parse activities for TRIMP, vert, descent and climbing laps, and it can emit workout FIT files as a USB fallback. Copying workout files to `GARMIN/NewFiles` is common practice but was not verified, and it needs a desktop because iOS cannot mount the watch. Connect IQ (Monkey C) is free and sideloadable ([Garmin Connect IQ](https://developer.garmin.com/connect-iq/)). A small widget could fetch today's session through the phone, but it would not create native structured workouts [D].

**HealthKit has no server API.** The iOS app must read samples and upload them ([sahha](https://sahha.ai/blog/can-a-web-app-read-apple-health/)). Garmin writes workouts, HR, resting HR, sleep and energy to Health, but **not HRV Status, Body Battery, Training Readiness or (reportedly) VO2max** ([Constant](https://trainconstant.com/blog/garmin-apple-health); [Nori](https://nori.ai/integrations/apple-health-and-garmin)). The resulting division of labour:
- **Garmin Personal API (server pull):** recovery metrics and FIT files.
- **HealthKit (on-device):** Fitbod and GOWOD sessions, which reach Health as workouts ([Fitbod Help: Integrations](https://help.fitbod.me/hc/en-us/sections/35305345636375-Integrations); [GOWOD App Store](https://apps.apple.com/gb/app/gowod/id1227834875)).
- **Deduplication** by time window and source.

Neither Fitbod nor GOWOD has a public API. Fitbod's iOS CSV export (`WorkoutExport.csv`: date, exercise, sets, reps, weight in kg) is the only route to set-level strength data ([fitbod-report parser](https://github.com/rhnfzl/fitbod-report)). That argues for **replicating the strength generator in-app rather than integrating Fitbod**, consistent with the "combine features" preference.

**Strava is a poor aggregator now.** Since 1 June 2026, API use requires a paid subscription, and Policy §5.3 bans use "in connection with ... any AI Application", including RAG and context-window ingestion ([sahha](https://sahha.ai/blog/strava-api-changes-2026/); [TechRepublic](https://www.techrepublic.com/article/news-strava-api-scraping-crackdown/)).

### Weather, air quality, avalanche
| Need | Source | Terms that matter | Grade of confirmation |
|---|---|---|---|
| Forecast, sunrise/sunset | Open-Meteo | Free for non-commercial use (a private app with no ads or subscription qualifies); 10k calls/day, 600/min; CC BY 4.0 ([terms](https://open-meteo.com/en/terms)) | Primary |
| Forecast (backup) | MET Norway api.met.no | Identifying User-Agent; < 20 req/s; ≤ 4-decimal coordinates; honour `Expires` ([ToS](https://api.met.no/doc/TermsOfService)) | Primary |
| AQ forecast | Open-Meteo Air Quality | `european_aqi`, `pm2_5`, `pm10`, pollen; CAMS 11 km, about 4-day forecast ([docs](https://open-meteo.com/en/docs/air-quality-api)) | Primary |
| AQ measured (Poland) | GIOŚ `api.gios.gov.pl/pjp-api/v1` | Free, no key, hourly with 1–2 h lag; ToS asks for ≤ 2 downloads/hour ([GIOŚ API](https://powietrze.gios.gov.pl/pjp/content/api)) | Primary |
| AQ dense sensors | Airly | API key and tiered limits ([Airly](https://airly.org/en/solutions/airly-api/)) | Secondary |
| Avalanche, Alps | Euregio CAAML v6 JSON (`static.avalanche.report/bulletins/latest/EUREGIO_{lang}_CAAMLv6.json`, CC BY 4.0); SLF `aws.slf.ch/api/bulletin/caaml`; Météo-France BRA (API key, proprietary XML) ([avalanche.report open data](https://avalanche.report/more/open-data); [SLF](https://www.slf.ch/en/services-and-products/slf-data-service/); [c2corg](https://github.com/c2corg/v6_api/issues/2681)) | Primary / secondary |
| Avalanche, Tatras | TOPR: officially only HTML, PDF and a JS widget (`lawiny.topr.pl/getwidget`); third-party projects use EAWS feeds `static.avalanche.report/eaws_bulletins/{date}/{date}-PL-12.json` and `-SK` ([TOPR widget](https://lawiny.topr.pl/getwidget); [cragcast PR](https://github.com/Allan-Nava/cragcast/pull/60)) | Widget primary; PL-12 feed **unverified** |
| Calendar | Google Calendar API v3, or iCal (RFC 5545) feeds; EventKit on iOS ([Google Calendar API](https://developers.google.com/calendar/api/guides/overview)) | Not researched in depth |

A single .NET CAAML v6 parser, with classes generated from the [caaml.org schemas](http://caaml.org/Schemas/BulletinEAWS/), would cover both the Alps and, if the PL-12 feed proves reliable, the Tatras. The TOPR widget scrape is the fallback [D].

## Environmental gates should fail closed and never say "safe"

Environmental rules have to be explicit. The Tatras, Polish winter smog and December daylight are the conditions this athlete actually trains in.

**Air quality.** Tainio's modelling shows that exercise benefits outweigh pollution harms at typical urban PM2.5 levels. Even at 100 µg/m³, harm exceeds benefit only after about 90 minutes of daily cycling, though these figures are annual averages ([Tainio 2016](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC4893018/)) [B]. Acute Polish episodes still justify moving *intense* or *long* work indoors, because ventilation rises with intensity [D]. The EEA index uses hourly PM2.5 bands: Good 0–5, Fair 6–15, Moderate 16–50, Poor 51–90, Very poor 91–140, Extremely poor > 140 ([EEA AQI](https://airindex.eea.europa.eu/AQI/index.html)) [A, official]. Polish PM10 24-h alerts trigger at 100 (information) and 150 µg/m³ (alarm) ([SmogLab](https://smoglab.pl/nowe-poziomy-alarmowania-oraz-informowania-o-smogu-minister-podpisal-rozporzadzenie/)).

**Heat.** ACSM 2007 flags are Red at WBGT 23–28 °C, Black above 28 °C, and cancel training at ≥ 32.3 °C ([ACSM 2007](https://www.researchgate.net/publication/6355878_American_College_of_Sports_Medicine_position_stand_Exertional_heat_illness_during_training_and_competition)) [A]. Acclimatisation needs 1–2 weeks of ≥ 60 min/day of heat exposure ([Racinais 2015](https://opus.lib.uts.edu.au/bitstream/10453/36140/1/Br%20J%20Sports%20Med-2015-Racinais-bjsports-2015-094915.pdf)) [A/consensus]. ACSM's 2023 thresholds were not retrieved.

**Cold.** Hard exercise below about −15 °C causes airway cooling and bronchoconstriction ([Frischhut 2020](https://onlinelibrary.wiley.com/doi/10.1111/sms.13603)). Heat-and-moisture-exchange masks attenuate the airway response ([PMC9132816](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC9132816/)) [B]. Canada's wind-chill bands put frostbite at 10–30 min from −28 and 5–10 min from −40 ([Canada.ca](https://www.canada.ca/en/environment-climate-change/services/weather-health/uv-index-heat-wind-chill-products.html)) [A, official].

**Avalanche.** The EAWS scale has 5 levels, and level 3 ("Considerable") is where human triggering by **low** additional loads becomes possible ([EAWS](https://www.avalanches.org/standards/avalanche-danger-scale/)) [A, official standard]. Munter's reduction method assigns hazard potentials 2/4/8/16. In an analysis of US accidents it would have prevented about 80% of them ([ISSW 2004](https://arc.lib.montana.edu/snow-science/objects/issw-2004-502-512.pdf)) [B].

| Condition | Planner action | Grade |
|---|---|---|
| EAQI ≤ Moderate (PM2.5 ≤ 50) | No change | A (bands) / D (action) |
| EAQI Poor (51–90) | Easy sessions stay outside; intervals and long hard sessions move indoors or to the cleanest forecast hour | D |
| EAQI Very poor (91–140), GIOŚ "Zły", or PM10 ≥ 100 (24 h) | All intensity indoors; outdoor easy ≤ 60 min; suggest relocating to the mountains (often above the inversion, to be checked against station data) | D |
| EAQI Extremely poor (> 140) or PM10 ≥ 150 | Indoor-only plan (a recommendation, not a block) | D |
| WBGT 23–28 °C | Switch targets from pace to HR; move to cooler hours | A/D |
| WBGT 28–30 °C | No outdoor intervals or long runs; easy < 45 min early morning only | A/D |
| WBGT ≥ 30 °C | Indoors | A/D |
| Unacclimatised (< 10 days heat exposure) | Every heat band one step stricter | D |
| Air ≤ −15 °C | No outdoor high intensity; easy sessions get a mask/buff prompt | B/D |
| Wind chill ≤ −28 / ≤ −40 (from the **summit** forecast for mountain days) | Cover-skin warning / no outdoor training (mountain objectives get an advisory flag only) | A/D |
| Convective storms forecast | Exposed sections (ridges, Orla Perć-type routes, summits) must finish by ~13:00 local, else flag; 30-30 lightning rule in UI ([NWS via hikepod](https://www.hikepod.com/blog/lightning-safety-hiking-when-turn-back-shelter)) | C/D |
| Daylight | Turnaround + descent must finish before civil dusk, or require headlamp acknowledgement; offer lit-urban or indoor substitutes in December (~8 h daylight) | D |
| EAWS 1–2 for route aspect and elevation | Allow; flag slopes > 39° at level 2 | C (Munter) |
| EAWS 3 | Warn; recommend ≤ ~30–35° terrain in critical aspects; require confirmed training and kit; offer a low-angle alternative | C |
| EAWS 4 | Do not auto-plan avalanche terrain; override only with recorded acknowledgement | C/D |
| EAWS 5 | Hard block for routes through or below avalanche terrain | C/D |
| Bulletin missing or stale | "Unknown danger", **never default to Low** | D |
| Altitude itinerary > 3000 m | Flag nights with > 500 m sleeping gain or > 4 days without a no-gain day | A |

Two caveats apply to this table. The slope caps should be checked against SLF and Munter primary texts before shipping. And **legal liability under Polish/EU law for avalanche guidance was not researched and needs counsel**. The output should always read as "planning information derived from the public bulletin", with the bulletin's issue time shown.

## Injury handling: a gated continuum, with clinicians holding the keys

Ardern's 2016 consensus models return to sport as a continuum from **return to participation, to return to sport, to return to performance**, re-applying Shrier's StARRT framework (tissue health → tissue stress → risk tolerance) at each step ([Ardern 2016](https://ifspt.org/wp-content/uploads/2025/05/2016-Consensus-statement-on-return.pdf)) [Consensus]. That maps directly onto four app stages:
- **0 Protect:** clinician-led.
- **1 Participation:** cycling, modified sport.
- **2 Sport:** target sport at reduced load.
- **3 Performance:** full training, races and summits.

Each transition shows the context, such as an upcoming expedition or remote terrain, but leaves the risk decision with the athlete and the clinician [D].

The session-level engine is a pain state machine built on Silbernagel's model. In an RCT, **Achilles patients who kept running under a ≤ 5/10 pain rule did as well at 12 months as those who rested for 6 weeks** ([Silbernagel 2007](https://www.researchgate.net/publication/6497499_Continued_Sports_Activity_Using_a_Pain-Monitoring_Model_During_Rehabilitation_in_Patients_With_Achilles_Tendinopathy_A_Randomized_Controlled_Study)) [A, tendinopathy only]. Two Silbernagel sources disagree on the next-morning rule: "≤ 5" in one ([McKenzie handout](https://www.mckenzieinstituteusa.org/forms/SYLLABUS_Tendinopathy%20and%20Sport%20KGS%20handout.pdf)), and "must subside by the next morning" in the other ([JOSPT infographic](https://www.jospt.org/pb-assets/jospt-site/New%20Files/infographicJOSPT_Achilles_Silbernagel_Updated_v1.0.4-1702943797997.pdf)). The stricter version should be the default.

**Bone is different.** Bone stress injuries should be pain-free, not "≤ 5/10", before progressing. Progression follows symptoms rather than performance, and **volume rises before speed** ([Warden, Edwards & Willy 2021](https://www.jospt.org/doi/10.2519/jospt.2021.9982)) [B/consensus].

The return-to-run ladder comes from the OSU Wexner protocol [B, clinic protocol] ([OSU PDF](https://wexnermedical.osu.edu/-/media/files/wexnermedical/patient-care/healthcare-services/sports-medicine/education/medical-professionals/other/basic-return-to-running-guideline.pdf)):
- **Start gate:** pain-free 30-min walk with normal gait; tolerance of 200–250 hop contacts; ≥ 80% strength symmetry.
- **Walk-run ladder:** walk 4/run 1, walk 3/run 2, walk 2/run 3, walk 1/run 4 (3–6 reps each), then 30 min continuous.
- **Advancement:** one rest day between run days; advance only after 6 reps with no increase in pain or swelling.
- **Ramp:** +10–30% weekly volume; add speed and hills at **50–60% of pre-injury volume**; resume normal training at **75–80%**.

Cross-training keeps the engine intact while the chassis heals. **Matched-intensity cycling or deep-water running maintained 2-mile and 5 km performance and VO2max over 4–6 weeks** in small trials ([Eyestone 1993](https://pubmed.ncbi.nlm.nih.gov/8427367/); [Wilber 1996](https://www.researchgate.net/publication/12069879_Deep_Water_Running_An_Effective_Non-Weightbearing_Exercise_for_the_Maintenance_of_Land-Based_Running_Performance)) [B]. Complete cessation costs **4–14% of VO2max within 4 weeks**, while strength holds for about 3–4 weeks ([PMC7593778 citing Mujika & Padilla](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC7593778/)) [B]. Matching *intensity* is what makes the substitution work, in line with the minimum-dose evidence. Cycling therefore has to carry threshold and VO2 sessions, not just easy spins.

Cross-training does not preserve bone and tendon tolerance to running impact, so **the running ramp starts low even when aerobic fitness is intact** [D].

| Injury / state | Engine rule | Grade |
|---|---|---|
| Generic running pain, session level | GREEN (≤ 2 during, baseline by morning) → progress; AMBER (3–5, or above baseline next morning) → repeat step; RED (> 5, worsening during run, limp, sharp pain, morning stiffness up) → regress one step + 48 h off impact; 2 RED sessions in 7 days → suggest physio | A (≤ 5 ceiling) / C (bands) |
| Week-on-week trend | Pain or stiffness rising week to week → hold progression | A (tendon) |
| Return-to-run start | 30 min pain-free walk + hop tolerance + calf-raise symmetry (20–25 single-leg raises; clinics vary) | B/C |
| Walk-run ladder | OSU 5 phases, alternate days, advance after 6 clean reps | B |
| Post-ladder ramp | +10% default, +30% cap; hills/speed at 50–60% of pre-injury volume; normal plan at 75–80% | B |
| Ramp length | Time to 75–80% of volume ≥ time off running; layoffs < 2 weeks may skip the ladder if pain-free | D |
| Bone stress, low-risk site (posteromedial tibia, fibula, MT 2–4 shaft…) | Walk-run once 5 days pain-free and hops pain-free; pain-free (not ≤ 5) progression; pack hiking and descents count as bone load | B |
| Bone stress, high-risk site (femoral neck, anterior tibia, navicular, 5th MT, sesamoids…) | Locked until clinician clearance; plan horizon ~20 weeks; >90% return to sport overall ([Hoenig 2023](https://www.researchgate.net/publication/367662462_Return_to_sport_following_low-risk_and_high-risk_bone_stress_injuries_a_systematic_review_and_meta-analysis); [Warden 2014](https://www.jospt.org/doi/10.2519/jospt.2014.5334)) | A/B |
| Achilles tendinopathy | Keep running under the pain model; no forced rest | A |
| Lateral ankle sprain | Functional support (brace) 4–6 weeks over immobilisation ([Vuurberg 2018](https://www.mygcphysio.com.au/wp-content/uploads/2019/08/Ankle-sprains-consensus-statement-2018.pdf)); cycling and no-fall climbing early; trail and technical terrain last | A |
| Hamstring strain | Clinician grade; intramuscular-tendon ("c") injuries take longer and recur more ([Shamji](https://pmc.ncbi.nlm.nih.gov/articles/PMC8112435/)); stage high-speed running → training → play | B |
| Finger pulley (Schöffl grade, clinician-entered) | I: full climbing ~6 weeks; II: ~10 days splint, full 6–8 weeks; III: no climbing 4–6 weeks, full ~3 months; IV: surgical, return from ~6 months ([Climbing Doctor](https://theclimbingdoctor.com/pulley-injuries-explained-part-2/)); crimping and hangboard blocked until the full milestone; tape reminder 3 months (I–II) / 6 months (III), though taping evidence is very low ([BMC 2022](https://link.springer.com/10.1186/s13102-022-00539-6)) | B/C |
| Climber's elbow | Reduce rather than rest; return after 2–4 weeks of strength work, easy vertical first, 1–2 months to previous level ([Hörst](https://trainingforclimbing.com/treating-climbers-elbow-medial-epicondylitis/)) | C |
| PFP, ITBS, MTSS, plantar heel pain | Generic pain-monitored ladder; injury-specific modifiers **not sourced** | D |
| Illness | Fever, systemic or below-neck symptoms → no training (hard rule). The "neck check" lacks support and a 2022 review recommends abandoning it (seen only second-hand, [Kalaku](https://kalaku.com/should-you-train-when-sick-neck-rule/)) | C |
| Post-viral return | Elliott GRTP: ≥ 10 days rest + 7 days symptom-free; stages of 15 min < 70% HRmax → 30 → 45 → 60 min < 80% HRmax; full return no earlier than day 17; any symptom → previous stage after ≥ 24 h symptom-free ([BJSM infographic](https://kyma.org/wp-content/uploads/2021/08/BJSM-Infographic-RTP-in-athletes-with-COVID-1.pdf); [PMC8530426](https://pmc.ncbi.nlm.nih.gov/articles/PMC8530426/)); no altitude objective until complete | Consensus / D |
| Hard-stop alerts | Saddle anaesthesia or new bladder/bowel dysfunction → emergency ([CFPC 2019](https://www.cfpc.ca/CFPC/media/Resources/Pain-Management/Low_Back_Pain_Guidelines_Oct19.pdf)); chest pain, palpitations or syncope → urgent care; bony pain at night or on walking → suspected BSI, stop impact; finger pop or bowstringing → clinician | A/C |

To run these rules, the minimum dataset per session is:
- pain during, after and next morning (0–10);
- location and side;
- morning-stiffness minutes, swelling, and altered gait;
- hop-test pass, calf-raise counts and pain-free walk minutes;
- clinician diagnosis, grade, `cleared_for` (walk, run, climb, crimp) and date;
- illness symptoms and resting HR.

The app should automate progress, hold and regress decisions, ladder advancement, volume ramps, cycling substitution and reminders. Diagnosis, grading, BSI clearance, cardiac clearance and red-flag triage stay clinician-only.

## Conclusion

Very few of the planning engine's parameters are trial-tested. The ones that are describe what *not* to do: don't let intensity lapse when volume falls, don't drop strength below once a week, don't read meaning into acute:chronic ratios, don't rest a tendinopathy to zero, and don't climb more than about 500 m of sleeping altitude a day. Almost everything that gives a multi-sport week its shape is expert opinion or design inference. That includes the 80/20 split, the 10% test, ME blocks, 3:1 cycles, finger-session caps, the fatigue-map coefficients and the environmental cutoffs. The right architecture is therefore a **constraint solver with evidence-tagged, user-tunable parameters** that logs its own outcomes. After a season, the single athlete's data (HRV response, pain scores against vert and descent, finger sessions against niggles) is the only way to individualise the many [C]/[D] defaults. No literature will supply those numbers for this sport mix.

On the product side, the competitive gap is clear and buildable. The missing pieces are a look-ahead fatigue map spanning legs, fingers and the cardiovascular system, joined with a readiness valve and environmental gates. Data access is the binding constraint, not algorithms. Garmin's free Personal tier gives enough to compute everything, but it cannot write. The intervals.icu relay solves delivery to the watch at the cost of a third-party dependency. And the AI-use clauses in Garmin's licence (unverified) and Strava's policy (reported) could limit any future LLM coaching layer more than any technical issue.

**Open questions to resolve before build:**
- Confirm the Garmin Personal API licence wording on AI use, and whether Personal FIT downloads are stripped of proprietary fields.
- Spike-test intervals.icu event descriptions being parsed into structured Garmin steps via the API alone, and read its terms on AI use.
- Verify that `PL-12` CAAML feeds map to the TOPR Tatras bulletin.
- Check the Munter/SLF slope caps against primary texts and get legal advice on avalanche-related output.
- Set fatigue-map coefficients for finger load and descent damage, which have no evidence base and need user calibration.
