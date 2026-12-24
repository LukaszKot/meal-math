# Training Load, Readiness, Limited-Session Scheduling and Environmental Safety Rules (multi-sport athlete, Poland / Tatras / Alps)

Scope note: I searched or fetched the sources marked [verified]. Classic papers marked [not re-fetched] are cited from their standard bibliographic records. I did not re-open them in this session, so the report writer should treat their exact numbers as needing a spot-check. The research date is 2026-12-09.

---

## 1. Load metrics: TRIMP, TSS, sRPE, Garmin load, CTL/ATL/TSB, ACWR controversy and alternatives

### Takeaway
Use one internal-load currency across sports: session-RPE × minutes, which works for every modality including climbing, gym and mountaineering. Where HR or power is available, add HR-based TRIMP/hrTSS or power TSS. Track it with EWMA fitness and fatigue, week-to-week change and Foster monotony/strain. Do not use ACWR "sweet spot" bands (0.8–1.3/1.5) as injury-risk gates. The ratio is statistically compromised, and the causal claim behind it is not supported.

### Cited Findings
**Session-RPE (Foster)**
- Session load = sRPE (CR-10) × duration (min). Monotony = mean daily load ÷ SD of daily load over 7 days, with rest days counted as 0 and multiple sessions on one day summed. Strain = weekly load × monotony. In 25 experienced athletes, illnesses were associated with periods when individual load, monotony or strain thresholds were exceeded. The thresholds were **individual**, not universal. — [Foster 1998, MSSE 30(7):1164-8 via Semantic Scholar](https://www.semanticscholar.org/paper/Monitoring-training-in-athletes-with-reference-to-Foster/59629df5a87418e5653956d54bf8630a102544ae); [Tletify sRPE summary](https://www.tletify.com/en/srpe-session-rpe/)
- The commonly used "monotony > 2.0 = warning" cutoff is **not** in Foster 1998. One tool vendor openly calls it its own adjustable default. Treat it as convention or expert opinion. — [Tletify](https://www.tletify.com/en/srpe-session-rpe/)
- A review of the sRPE method's validity across sports: [Haddad et al. 2017, Front Neurosci, via ResearchGate](https://www.researchgate.net/publication/320801144_Session-RPE_Method_for_Training_Load_Monitoring_Validity_Ecological_Usefulness_and_Influencing_Factors)
- Foster et al. 2001, "A new approach to monitoring exercise training", JSCR 15(1):109-115, is the follow-up that popularised sRPE. [not re-fetched; the citation is confirmed in the search result above] — [Semantic Scholar entry, Foster 1998](https://www.semanticscholar.org/paper/Monitoring-training-in-athletes-with-reference-to-Foster/59629df5a87418e5653956d54bf8630a102544ae)

**TRIMP variants** [not re-fetched; standard formulas]
- Banister TRIMP = duration(min) × ΔHRratio × 0.64·e^(1.92·ΔHRratio) for men (0.86·e^(1.67·ΔHRratio) for women), where ΔHRratio = (HRex − HRrest)/(HRmax − HRrest). — Morton, Fitz-Clarke & Banister 1990, J Appl Physiol 69:1171 — [doi:10.1152/jappl.1990.69.3.1171](https://doi.org/10.1152/jappl.1990.69.3.1171)
- Edwards TRIMP = Σ minutes in 5 HR zones (50–60, 60–70, 70–80, 80–90, 90–100 % HRmax) × zone weight 1–5. Edwards 1993, *The Heart Rate Monitor Book* (no DOI).
- Lucia TRIMP = minutes below VT1 × 1 + minutes between VT1 and VT2 × 2 + minutes above VT2 × 3. — Lucia et al. 2003, MSSE 35(5):872-8 — [doi:10.1249/01.MSS.0000064999.82036.B4](https://doi.org/10.1249/01.MSS.0000064999.82036.B4)
- For an engine: Edwards is simplest and robust to missing lab data. Lucia needs ventilatory thresholds, but these can be approximated from LTHR. Banister is sex-specific and needs resting HR.

**TSS family** [not re-fetched]
- TSS = (sec × NP × IF)/(FTP × 3600) × 100, with IF = NP/FTP. One hour at FTP = 100. rTSS uses normalized graded pace vs threshold pace. hrTSS uses time in HR zones relative to LTHR. CTL ("fitness") = 42-day EWMA of daily TSS, ATL ("fatigue") = 7-day EWMA, TSB ("form") = CTL − ATL. — [TrainingPeaks: Estimating TSS](https://www.trainingpeaks.com/learn/articles/estimating-training-stress-score-tss/); [TrainingPeaks: What is the Performance Manager Chart](https://www.trainingpeaks.com/learn/articles/what-is-the-performance-management-chart/)
- The fitness-fatigue (impulse-response) model that CTL/ATL simplify: Morton, Fitz-Clarke & Banister 1990 (above). The time constants 42/7 are defaults, not individually fitted values.

**Garmin acute/chronic load and load focus** [verified]
- Acute load is a weighted sum of EPOC over the last several days. Chronic load is a weighted average of acute load over 28 days. Load ratio = acute/chronic. The bands are Low < 0.8, Optimal 0.8–1.4, High 1.5–1.9 and Very High ≥ 2.0, shown after 2 weeks of data. — [Garmin fēnix 8 manual, Acute Load](https://www8.garmin.com/manuals/webhelp/GUID-EECCAC99-90D6-4AB1-9A3A-EC433D3365E2/EN-US/GUID-AEDB0872-C5A1-4378-86D5-2239734B59E8.html); [Garmin Support: What is Training Load](https://support.garmin.com/en-US/?faq=SEkNpdGyhR917js0qQL3Q6)
- Sources disagree on the top of the optimal range. A third-party calculator says Garmin Support lists 0.8–1.5, while the device manuals say 0.8–1.4. — [MultiCalculators](https://multicalculators.com/garmin-training-load-planner-calculator/)
- Load Focus sorts the last ~4 weeks of EPOC-based load into **low aerobic, high aerobic and anaerobic** buckets. It needs at least 7 days of data, and its status messages are Below targets, Above targets, Balanced and a "shortage" message for each category. — [Garmin Support FAQ](https://support.garmin.com/en-US/?faq=SEkNpdGyhR917js0qQL3Q6); [Forerunner 970 manual](https://www8.garmin.com/manuals-apac/webhelp/forerunner970/EN-SG/GUID-5EC24965-C82C-4FEA-8647-313C08B6F7C7-6714.html)
- Garmin's load ratio is itself an ACWR. Its "optimal" band inherits the same criticisms listed below. (This is an inference from the definitions above.)

**ACWR controversy** [verified unless noted]
- Impellizzeri et al. 2020 (IJSPP 15(6):907-913) argue that the ratio's statistical properties make ACWR "an inaccurate metric", that it "adds noise and creates statistical artifacts", and that using it to prescribe load assumes an unproven causal effect. — [Semantic Scholar](https://www.semanticscholar.org/paper/Acute:Chronic-Workload-Ratio:-Conceptual-Issues-and-Impellizzeri-Tenan/ede5743a426fd6429d28f8505500a3f771dbcf8b); [ResearchGate](https://www.researchgate.net/publication/341936245_AcuteChronic_Workload_Ratio_Conceptual_Issues_and_Fundamental_Pitfalls)
- Impellizzeri et al. 2021 (Sports Med 51:581-592), "Time to dismiss ACWR and its underlying theory", found that an acute-to-*random* chronic workload ratio was "as" associated with injury as the real ACWR. — cited in [the same search set / GitHub summary](https://github.com/jacquescorbytuech/running-knowledge-base/blob/main/sources/impellizzeri-2020-acwr-pitfalls.md)
- Other problems: discretising the ratio into arbitrary "sweet spot" bands, no rationale for the 7- and 28-day windows, and reverse causation, because injured athletes stop training and that changes the ratio. — [Editorial: ACWR: Is There Scientific Evidence? (PMC8138569)](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC8138569/); [GitHub summary](https://github.com/jacquescorbytuech/running-knowledge-base/blob/main/sources/impellizzeri-2020-acwr-pitfalls.md)
- Lolli et al. 2019 (BJSM 53:921-922) show that the "coupled" ACWR, where the acute week is included in the chronic window, produces spurious correlation through mathematical coupling. [not re-fetched] — [doi:10.1136/bjsports-2017-098110](https://doi.org/10.1136/bjsports-2017-098110)
- The original proposal: Gabbett 2016, BJSM 50:273-280, "training–injury prevention paradox", with a 0.8–1.3 "sweet spot". [not re-fetched] — [doi:10.1136/bjsports-2015-095788](https://doi.org/10.1136/bjsports-2015-095788)
- Proposed EWMA variant: Williams et al. 2017, BJSM 51:209-210. [not re-fetched] — [doi:10.1136/bjsports-2016-096589](https://doi.org/10.1136/bjsports-2016-096589). EWMA fixes the rolling-average weighting but **not** the ratio or causal problems that Impellizzeri raises.

### Inferences
- Recommended engine design. (1) Store a sport-agnostic daily load = Σ sRPE × min, with HR/power metrics as optional per-sport channels. (2) Compute EWMA fitness (λ for ~42 d) and fatigue (~7 d) for **display and trend only**. (3) Use guardrails expressed as absolute changes rather than ratios: weekly load or longest-session change vs. the previous 2–4 weeks; monotony > ~2 sustained for ≥ 2 weeks; a strain spike above the athlete's own historical 90th percentile. Mark every threshold as heuristic and individualise it after ~8 weeks of data.
- For running specifically, a progression cap of ~10–30 %/week, or a cap on the single longest run relative to recent history, is a defensible heuristic. The evidence is observational and weak. The relevant studies are Nielsen et al. 2014, JOSPT 44(10):739, on >30 % weekly increases, and Frandsen et al. 2025, BJSM, on single-session spikes above the longest run of the previous 30 days. I did not re-verify either in this session.
- Mountaineering, hiking and climbing days produce huge sRPE × min values, for example 10 h × RPE 5 = 3000 AU. Cap or scale long low-intensity days, for example with a separate "volume" channel, so they do not swamp the fatigue model. This is a design inference with no study behind it.

### Gaps
- I found no validated cross-modality load metric for climbing or alpine days. sRPE is the pragmatic default.
- Garmin's exact acute-load weighting kernel and Load Focus targets are proprietary.
- The original source for "monotony > 2.0" is not confirmed. It may come from Foster 2001 but is unverified.

---

## 2. Readiness: HRV-guided training, Garmin Training Readiness, HRV Status, Body Battery, sleep

### Takeaway
HRV-guided training (a 7-day rolling lnRMSSD compared with a baseline band of mean ± 0.5 SD) is a defensible rule for **downgrading intensity**. Its performance benefit over a fixed plan is small and not statistically significant in meta-analysis, so it works as a fatigue-management and safety rule, not a performance booster. Treat Garmin composites as inputs, not decisions.

### Cited Findings
**HRV-guided rules** [verified]
- Javaloyes et al. 2019 (IJSPP 14(1):23-32): 8 weeks in well-trained cyclists. A 4-week baseline sets the SWC band at lnRMSSD mean ± 0.5 SD. Moderate or high-intensity sessions were prescribed only when HRV was inside the SWC. If it was outside, high intensity stopped until HRV returned. The HRV-guided group improved 40-min TT power by 7.3 %, VT2 power by 13.9 % and peak power by 5.1 %, while the traditional group showed no meaningful change. — [ResearchGate](https://www.researchgate.net/publication/325434300_Training_Prescription_Guided_by_Heart-Rate_Variability_in_Cycling); [HRV4Training blog (Altini & Javaloyes)](https://www.hrv4training.com/blog2/training-prescription-guided-by-heart-rate-variability)
- Javaloyes et al. follow-up (HRV-guided vs block periodization): decisions used a **7-day rolling average** of lnRMSSD vs SWC (mean ± 0.5 SD), and the SWC was updated after adaptation. The HRV group did ~13.6 fewer high-intensity days with similar or better outcomes. — [UMH PDF](https://dspace.umh.es/jspui/bitstream/11000/30679/1/2020%20Javaloyes%20-%20D2D%20vs%20block%20periodization%20in%20cycling.pdf)
- The 0.5 × SD SWC convention comes from Hopkins 2000. — [HRV4Training](https://www.hrv4training.com/blog2/training-prescription-guided-by-heart-rate-variability)
- Meta-analysis by Manresa-Rocamora et al. 2021 (IJERPH 18:10299): no significant difference in endurance performance between HRV-guided and predefined training (p = 0.18). Any superiority is "only by a small margin". The effect on vagal HRV was larger (SMD ≈ 0.50, per a secondary summary). — [PMC8507742](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC8507742/)
- Granero-Gallegos 2020 meta-analysis: a small positive effect on VO2max (ES ≈ 0.40), larger in amateurs than elites. Its unit-of-analysis method has been criticised. — [PMC7663087](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC7663087/)
- 2026 SWOT review (Frontiers Sports Act Living): evidence is limited by small samples and interventions of ≤ 8 weeks. Benefits show up mostly in submaximal and vagal markers rather than VO2max or performance. — [PMC13558445](https://pmc.ncbi.nlm.nih.gov/articles/PMC13558445/)
- Earlier foundational RCTs [not re-fetched]: Kiviniemi et al. 2007, Eur J Appl Physiol 101:743 ([doi:10.1007/s00421-007-0552-2](https://doi.org/10.1007/s00421-007-0552-2)), daily HRV decided whether to do a hard session or rest/easy, and VO2peak improved more in the HRV group. Vesterinen et al. 2016, MSSE 48(7):1347 ([doi:10.1249/MSS.0000000000000910](https://doi.org/10.1249/MSS.0000000000000910)), used a 7-day rolling RMSSD vs individual SWC in recreational runners and found a 10-km performance gain in the HRV group. Plews et al. 2013, Sports Med 43:773 ([doi:10.1007/s40279-013-0071-8](https://doi.org/10.1007/s40279-013-0071-8)), argued for 7-day rolling averages of lnRMSSD over single-day values.

**Garmin metrics** [verified]
- **HRV Status**: the 7-day average of overnight HRV compared with a personal baseline built over ~3 weeks. Balanced = inside the baseline range. Unbalanced = above **or** below it. Low = well below. Poor = well below the age norm. — [Garmin fēnix 7 manual](https://www8.garmin.com/manuals/webhelp/GUID-C001C335-A8EC-4A41-AB0E-BAC434259F92/EN-US/GUID-9282196F-D969-404D-B678-F48A13D8D0CB.html)
- "Unbalanced" does not separate high HRV from low HRV. — [the5krunner](https://the5krunner.com/garmin-features/physiology/hrv-status/); [Welltory](https://welltory.com/blog/what-is-hrv-status)
- **Training Readiness** (1–100) inputs: sleep score (last night), recovery time, HRV status, acute load, sleep history (3 nights) and stress history (3 days). The bands are Prime 95–100, High 75–94, Moderate 50–74, Low 25–49 and Poor 1–24. Garmin does not publish the weights. — [Garmin Venu 4 manual](https://www8.garmin.com/manuals/webhelp/GUID-2CF5620C-E585-4E0A-9CC3-9565533EEE4D/EN-US/GUID-C21BE0C8-A08E-4DA1-B6C6-2E0E2DDDB372.html)
- Body Battery is **not** an input to Training Readiness. Garmin's guidance is that a low score caused by acute load or recovery time is "expected", while one caused by sleep or stress may warrant re-evaluation. — [Rundida guide](https://rundida.com/guide/garmin-training-readiness/) (third-party)
- Body Battery (0–100) is Firstbeat's HRV/stress/activity energy estimate. I did not fetch Garmin's page this session; see [Garmin Support: Body Battery](https://support.garmin.com/en-US/?faq=VOFJAsiXut9K19k1qEn5W5) [not re-fetched].

### Inferences
Proposed daily downgrade logic. These are expert-style heuristics built from the cited rules:
1. **Primary rule (best evidence, Javaloyes/Vesterinen):** if the 7-day rolling lnRMSSD falls below baseline mean − 0.5 SD (baseline = 28–60 days), replace any planned HIT/threshold/max-strength session with Z1–Z2 endurance or technique work, or rest. Resume intensity when the value is back inside the band. Garmin "Low" maps to this. Garmin "Unbalanced-low" should trigger the same downgrade. Garmin "Unbalanced-high" should only prompt a check of context such as illness or alcohol.
2. **Secondary flags (weak evidence, composite):** Training Readiness < 25 (Poor) means downgrade one level, for example intervals become easy aerobic. With 25–49 (Low), check the driver: if it is load or recovery time, keep the plan only when that session is a planned key session; if it is sleep or stress, downgrade. Do not use Body Battery for intensity gating. At most it can be a soft UI hint.
3. Never **upgrade** intensity because readiness is high. The evidence supports holding back, not adding.
4. Require ≥ 3 weeks of data before readiness gating (Garmin's own requirement). Until then, fall back to sRPE plus a subjective wellness check.
5. Use subjective override: a self-reported illness (fever or below-the-neck symptoms) forces rest regardless of the metrics. This is clinical convention and was not researched this session.

### Gaps
- No studies validate Garmin Training Readiness or Body Battery against performance or injury outcomes. They are proprietary.
- HRV-guided evidence is mostly in cyclists and runners. Nothing covers strength, climbing or mountaineering.
- Altitude depresses HRV for reasons unrelated to training fatigue. Baselines should be paused or relabelled during altitude trips. This is an inference with no study found.

---

## 3. Scheduling with a limited weekly session budget

### Takeaway
Intensity is the variable to protect. Endurance can be maintained for up to ~15 weeks on as few as 2 sessions/week with volume cut 33–66 % if intensity is held. Strength (1RM) can be maintained with 1 session/week. With N sessions, rank them by goal specificity and proximity, and do not reschedule missed sessions by cramming them in.

### Cited Findings
- Spiering, Mujika, Sharp & Foulis 2021 (JSCR 35(5):1449-58), a narrative review of studies with > 4 weeks of reduced training. **Endurance**: maintained for up to 15 weeks with frequency down to 2 sessions/week, or volume down 33–66 % (as low as 13–26 min/session), **if intensity (exercise HR) is maintained**. Volume cut by 33 % gave full maintenance, and by 66 % partial. **Strength**: 1 session/week maintains 1RM for 8–32 weeks, while 1 session every 2 weeks gave a significant squat 1RM decline over 12 weeks. Intensity is the key variable. — [Ovid/JSCR](https://www.ovid.com/jnls/nsca-jscr/fulltext/10.1519/jsc.0000000000003964~maintaining-physical-performance-the-minimal-dose-of); [ResearchGate](https://www.researchgate.net/publication/349637321_Maintaining_Physical_Performance_The_Minimal_Dose_of_Exercise_Needed_to_Preserve_Endurance_and_Strength_Over_Time)
- Spiering's review also reports that older adults need ≥ 2 sessions/week and 2–3 sets. This comes from a secondary summary and was not verified in the full text. — [adrencoder summary](https://adrencoder.com/blog/en/strength-training-en/what-is-the-minimum-dose-of-exercise-to-maintain-physical-fitness/)
- Bickel, Cross & Bamman 2011 (MSSE 43(7):1177-87): 16 weeks of RT at 3×/week, then 32 weeks at 1/3 or 1/9 of the dose. One session/week maintained neuromuscular adaptations. In young adults (20–35), even 1/9 volume (~3 sets/week for the quadriceps) maintained strength and size, and 1/3 kept improving them. Older adults (60–75) needed more volume to keep hypertrophy. — [LWW full text](https://journals.lww.com/acsm-msse/Fulltext/2011/07000/Exercise_Dosing_to_Retain_Resistance_Training.7.aspx); [PDF](https://paulogentil.com/pdf/Exercise%20Dosing%20to%20Retain%20Resistance%20Training%20Adaptations%20in%20Young%20and%20Older%20Adults.pdf)

### Inferences
These are planner rules. They are expert-style heuristics derived from the minimum-dose evidence above. No trial tests multi-sport prioritisation directly.
- **Maintenance floors** (encode as hard constraints when a quality is "maintain" rather than "build"): endurance ≥ 2 sessions/week with at least one at or near threshold intensity, and strength ≥ 1 session/week of heavy (≥ ~80 % 1RM), low-volume work, e.g. 1–3 sets per movement.
- **Priority ladder for N sessions**, in order: (1) the goal-specific key session, such as a long mountain day or long run for a trail/sky race, or a VO2/threshold session when the goal is ≤ 8 weeks out; (2) a second goal-specific quality session; (3) the strength maintenance session; (4) the secondary sport's maintenance session; (5) easy aerobic volume. As the goal approaches (≤ 3–4 weeks), shift weight toward specificity and keep intensity while cutting volume, consistent with Spiering's "intensity is key".
- **Double-purpose sessions** for small N: hilly or uphill runs and stair or weighted-vest hikes cover both endurance and mountaineering-specific leg strength. A gym session followed by a Z2 bike or run works as a "brick". Climbing can double as upper-body strength maintenance. Place the strength work before endurance when strength is the priority, and separate the two by ≥ 6 h where possible. That last rule is from the concurrent-training literature, which was not researched this session.
- **Missed sessions**: do not stack a missed session on top of the next one. If the missed session was the week's key session, swap it into the next available slot and drop the lowest-priority one. Otherwise drop it. Re-check the guardrails from section 1 (weekly change, monotony) after any reschedule. Avoid back-to-back high-intensity days unless the plan is a deliberate block.
- When a long mountain day happens (≥ 4–6 h), count it as the key endurance session of the week and remove one quality session in the following 48 h.

### Gaps
- I found no RCTs on multi-sport priority hierarchies. The ladder above is expert opinion.
- Spiering's evidence is largely in general and military populations, not trained mountain athletes.

---

## 4. Environmental rules

### 4a. Air pollution (Polish winter smog)

#### Takeaway
For a healthy adult, Tainio's modelling says the benefits of exercise outweigh pollution harms at most realistic urban PM2.5 levels. Polish winter episodes (PM2.5 hourly > 50–100+ µg/m³) are still where it makes sense to move **high-intensity or long** sessions indoors, because ventilation rises steeply with intensity. Use the EEA EAQI or GIOŚ index, which are hourly and multi-pollutant with the worst pollutant deciding the level.

#### Cited Findings
- WHO 2021 guideline levels: PM2.5 annual 5 µg/m³ and 24 h 15. PM10 annual 15 and 24 h 45. The 24-h PM2.5 interim targets are 75/50/37.5/25, and the PM10 ones are 150/100/75/50. — [WHO AQG Table 3.24 (NCBI Bookshelf)](https://www.ncbi.nlm.nih.gov/books/NBK574591/table/ch3.tab24/)
- EEA European Air Quality Index, revised 2024, uses **hourly** PM2.5 in µg/m³: Good 0–5, Fair 6–15, Moderate 16–50, Poor 51–90, Very poor 91–140, Extremely poor > 140. The worst pollutant sets the level. The bands were anchored to the WHO interim targets. — [EEA AQI](https://airindex.eea.europa.eu/AQI/index.html); [ETC HE Report 2024/17](https://www.eionet.europa.eu/etcs/etc-he/products/etc-he-products/etc-he-reports/etc-he-report-2024-17-eeas-revision-of-the-european-air-quality-index-bands/@@download/file/ETC%20HE%20Report%202024-17_Gonzalez%20Ortiz.pdf)
- EEA health messages for the general population vs sensitive groups. Good, Fair and Moderate: "Enjoy your usual outdoor activities", with sensitive groups at Moderate told to consider reducing intense outdoor activity if they have symptoms. Extremely poor: general population "Reduce physical activities outdoors", sensitive groups "Avoid". **The Poor and Very poor wording was not verified**. It is probably "consider reducing intense activities" (general, Poor) and "consider reducing physical activities, particularly outdoors" (general, Very poor). — [EEA AQI](https://airindex.eea.europa.eu/AQI/index.html)
- The Polish GIOŚ index is hourly and based on the worst of SO₂, NO₂, PM10, PM2.5 and O₃. Its PM2.5 bands (µg/m³) are Very good 0–13, Good 13.1–35, Moderate 35.1–55, Sufficient (dostateczny) 55.1–75, Bad 75.1–110, Very bad > 110. Its PM10 bands are 0–20, 20.1–50, 50.1–80, 80.1–110, 110.1–150, > 150. These values come from intermediary sites that agree with each other. I did not see the official GIOŚ table, and the gas thresholds may have changed recently. — [warszawawiadomosci.pl](https://warszawawiadomosci.pl/jakosc-powietrza); [GIOŚ portal](https://powietrze.gios.gov.pl/)
- Polish PM10 **24-h** smog alert levels since 11 Oct 2019 (Dz.U. 2019 poz. 1931): information level 100 µg/m³ and alarm level 150 µg/m³, down from 200 and 300. — [SmogLab](https://smoglab.pl/nowe-poziomy-alarmowania-oraz-informowania-o-smogu-minister-podpisal-rozporzadzenie/); [PolsatNews](https://www.polsatnews.pl/wiadomosc/2019-10-10/zaostrzenie-przepisow-dt-alarmowania-o-smogu-zaczna-obowiazywac-od-piatku/)
- Tainio et al. 2016 (Prev Med 87:233-6) is a modelling study. At the global urban average of PM2.5 22 µg/m³, the benefits of cycling and walking outweigh pollution harms even at extreme durations. At 100 µg/m³, harms exceed benefits after ~1 h 30 min of cycling per day (or > 10 h of walking). For 30 min of daily cycling the break-even point is 160 µg/m³, and for 30 min of walking it is > 200 µg/m³. These figures are **annual average** concentrations, not daily peaks. — [PMC4893018](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC4893018/)
- A 2021 mapping review cites a 2020 follow-up finding that everyday walking and cycling were beneficial in all cities studied, and that avoiding high-pollution days did **not** produce modelled health benefits. — [PMC7816214](https://pmc.ncbi.nlm.nih.gov/articles/PMC7816214/)

#### Inferences
Proposed rules. These are expert opinion built on the sources above, because no trial-defined thresholds exist for athletes.
- Use the current hourly EAQI or GIOŚ level, plus the forecast for the session window.
- EAQI Good to Moderate (PM2.5 ≤ 50): no change.
- Poor (51–90): keep easy outdoor sessions. Move intervals and long hard sessions indoors (treadmill, trainer, gym), or schedule them for the cleanest forecast hour, typically early afternoon in winter inversions. That timing is an inference.
- Very poor (91–140), or a GIOŚ "Zły" day, or a Polish PM10 information level (≥ 100, 24 h): move all high-intensity work indoors. Limit outdoor easy work to ≤ 60 min or move it indoors too. Suggest relocating long sessions to the mountains, where the Tatras are often above the inversion. That is an inference and should be checked against local station data.
- Extremely poor (> 140), or the PM10 alarm level (≥ 150): plan indoor sessions only.
- Tainio's numbers refer to annual averages and population mortality. They do not justify "ignore smog for short runs" during acute episodes, and they do not justify forbidding exercise. Present pollution rules as **recommendations**.

#### Gaps
- I found no athlete-specific RCTs with acute-exposure thresholds by intensity.
- Official GIOŚ threshold tables and the EEA Poor/Very-poor wording are unverified.

### 4b. Heat

#### Takeaway
Use WBGT (fall back to heat index if WBGT is unavailable). The ACSM black-flag level is WBGT > 28 °C for continuous events, and ACSM says cancel training at ≥ 32.3 °C. Acclimatisation takes 1–2 weeks of ≥ 60 min/day of heat exposure.

#### Cited Findings
- ACSM 2007 position stand (Armstrong et al.), event flags by WBGT: White < 10 °C (hypothermia risk), Green < 18 °C, Yellow 18–22 °C (at-risk athletes slow down), Red 23–28 °C (at-risk athletes withdraw, others slow pace), Black > 28 °C (cancel or reschedule continuous events). For training and non-continuous activity: 30.1–32.2 °C means cancel or stop practice, and ≥ 32.3 °C means cancel exercise. — [ACSM 2007 position stand, ResearchGate](https://www.researchgate.net/publication/6355878_American_College_of_Sports_Medicine_position_stand_Exertional_heat_illness_during_training_and_competition); [Lehigh environmental table](https://lehighsports.com/documents/download/2015/9/28/ENVIRONMENTAL_CONDITIONS.pdf)
- World Athletics sets its black flag at WBGT 30 °C. — [Paris 2024 heat-risk paper](https://iris.uniroma4.it/retrieve/cef96b48-f2c1-4801-807f-9ccfc0ac2d62/860.full%20(1).pdf)
- ACSM published an updated Expert Consensus on Exertional Heat Illness in 2023 (Curr Sports Med Rep, doi 10.1249/JSR.0000000000001058) with a new heat chart. **Its thresholds were not retrieved.** — [SportsDestinations summary](https://www.sportsdestinations.com/management/health/acsm-heat-safety-guidelines-38034)
- WBGT (outdoor) = 0.7·Tnwb + 0.2·Tg + 0.1·Tdb. — [WikiSM](https://wikism.org/Wet_Bulb_Globe_Temperature)
- Racinais et al. 2015 consensus (BJSM 49:1164): heat acclimatisation needs repeated exercise-heat exposures over **1–2 weeks** (ideally 2), sessions of ≥ 60 min/day that raise core and skin temperature and cause sweating. Trained athletes adapt up to twice as fast. — [UTS PDF](https://opus.lib.uts.edu.au/bitstream/10453/36140/1/Br%20J%20Sports%20Med-2015-Racinais-bjsports-2015-094915.pdf)

#### Inferences
Proposed rules:
- WBGT 18–23: no change, apart from hydration prompts.
- WBGT 23–28: lower the intensity target by HR rather than pace, and move to cooler hours.
- WBGT 28–30: no outdoor intervals or long runs. Allow only easy sessions under 45 min in the early morning, or go indoors.
- WBGT ≥ 30: move indoors.
- For unacclimatised athletes (< 10 days of heat exposure), shift each band one step stricter.
- Pace adjustments should use HR or RPE caps rather than fixed %/°C formulas. I did not find a validated formula in this session.

#### Gaps
- The 2023 ACSM WBGT categories and a validated pace-adjustment formula were not found.

### 4c. Cold, wind chill and airways

#### Cited Findings
- Environment and Climate Change Canada wind-chill risk bands: 0 to −9 low; −10 to −27 moderate; −28 to −39 high, with frostbite possible in 10–30 min; −40 to −47 very high, 5–10 min; −48 to −54 severe, 2–5 min; ≤ −55 extreme, < 2 min. Examples: −20 °C with a 30 km/h wind gives a wind chill of −33, and −30 °C with 40 km/h gives −48. — [Canada.ca wind chill](https://www.canada.ca/en/environment-climate-change/services/weather-health/uv-index-heat-wind-chill-products.html); [temperatures.com guide](https://temperatures.com/guides/wind-chill)
- Cold air below about −15 °C causes airway drying and cooling, exercise-induced bronchoconstriction and symptoms. The literature cites existing advice not to exercise hard below −15 °C, or to cover the mouth. — [Frischhut et al. 2020, SJMSS](https://onlinelibrary.wiley.com/doi/10.1111/sms.13603)
- In a randomised crossover trial (n = 23 healthy subjects), a heat-and-moisture-exchange (HME) mask attenuated airway responses to maximal running at −15 °C. — [PMC9132816](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC9132816/). HME masks impair maximal self-paced performance. — [ResearchGate](https://www.researchgate.net/publication/350477243_A_heat_and_moisture-exchanging_mask_impairs_self-paced_maximal_running_performance_in_a_sub-zero_environment)

#### Inferences
Proposed rules:
- Air temperature ≤ −15 °C: no outdoor high-intensity sessions. Allow easy sessions with an HME mask or buff prompt.
- Wind chill ≤ −28: warn about covering exposed skin and limit continuous exposure.
- Wind chill ≤ −40: no outdoor training sessions. Mountaineering objectives get an advisory flag only.
- For alpine and Tatra summits, compute wind chill from the **summit forecast** (wind at altitude), not from the city weather.

### 4d. Thunderstorm and lightning in the mountains

#### Cited Findings
- 30-30 rule: if thunder follows lightning within 30 s (the strike is ~10 km away), seek shelter. Wait 30 min after the last thunder, and restart the clock with every new thunder. The NWS teaches the 30-min wait. Lightning can strike ~16 km (10 mi) from the storm. — [hikepod summary of NWS guidance](https://www.hikepod.com/blog/lightning-safety-hiking-when-turn-back-shelter); [outdoorboulder](https://outdoorboulder.com/thunderstorm-safety/)
- In mountains, plan to be off summits and ridges and below treeline by early afternoon on convective days. In Colorado this is called "treeline by noon". In a storm, descend from ridges, keep away from metal, spread the group 15–30 m apart, and use the lightning crouch only as a last resort. — [coloradolakes.org](https://www.coloradolakes.org/guides/colorado-lightning-safety-lake-trips); [modernnomadgear](https://modernnomadgear.com/lightning-safety-ridgeline-hikes/). These are mostly secondary or blog sources passing on NWS advice. Evidence quality: expert consensus.

#### Inferences
Proposed rules:
- If the forecast probability of thunderstorms in the target massif is above a threshold, for example "storms likely in the afternoon", the planner should require that exposed sections (ridges, via ferrata, Orla Perć-type routes, summits) are scheduled to finish before ~13:00 local time. Otherwise it should flag or reschedule.
- Heavy rain plus exposed scrambling on wet granite or limestone should also be flagged. That is an inference.
- The specific Tatra and Alps convective timing pattern is not sourced here. Use forecast data rather than a fixed clock time where possible.

### 4e. Avalanche danger (EAWS) and decision frameworks

#### Takeaway
The EAWS 5-level scale is regional and should be used for **planning-level restriction**, combined with the bulletin's avalanche problems and the aspects and elevations it flags. The app should never output "safe/go". It should filter or flag planned tours and route the final decision to a trained human, using frameworks such as Munter 3×3 and the reduction method or Stop or Go.

#### Cited Findings
- EAWS scale: 1 Low, 2 Moderate, 3 Considerable, 4 High, 5 Very high. The level is a function of snowpack stability, how frequent the weak spots are, and avalanche size, per region and time. The issued level is the highest across all avalanche problems. No problem means level 1. — [EAWS Avalanche Danger Scale](https://www.avalanches.org/standards/avalanche-danger-scale/); [EAWS matrix definitions PDF](https://www.avalanches.org/wp-content/uploads/2025/08/EAWS_matrix_definitions_EN.pdf)
- What each level means:
  - Low: triggering mainly by high additional loads on isolated extreme steep terrain; ~5 % of fatalities.
  - Moderate: "heightened avalanche conditions on specific terrain features"; triggering mainly by high loads on the indicated steep slopes.
  - Considerable: "dangerous avalanche conditions"; triggering possible by **low** additional loads on indicated steep slopes; remote triggering typical with persistent weak layers; ~50 % of fatalities.
  - High: triggering likely by low loads on many steep slopes; many large natural avalanches; ~10 % of fatalities.
  - Very high: very large or extremely large natural avalanches, even in moderately steep terrain.
  
  Sources: [EAWS scale PDF](https://www.avalanches.org/wp-content/uploads/2022/09/European_Avalanche_Danger_Scale-EAWS.pdf); [EAWS standards page](https://www.avalanches.org/standards/avalanche-danger-scale/). The fatality percentages come from a search summary of EAWS materials. Verify them before quoting.
- EAWS matrix scientific basis: Müller et al. 2025, NHESS 25:4503. — [NHESS](https://nhess.copernicus.org/articles/25/4503/2025/)
- **Munter reduction method**:
  - Hazard potential is 2, 4, 8 or 16 for Low, Moderate, Considerable and High, doubling per level. Intermediate values are allowed.
  - Residual risk = hazard potential ÷ product of reduction factors (steepness, aspect or avoided sectors, frequently skied slopes, group size and spacing). Acceptable when ≤ 1.
  - High (16) is "theoretical", because it cannot be reduced enough.
  - The elementary method allows no slopes > 39° at Moderate.
  - In an analysis of US accidents, the method would have prevented ~80 ± 4 % of them, consistent with Munter's projection of a ~4/5 reduction in Swiss fatalities.
  
  Sources: [ISSW 2004 comparing frameworks (Montana State)](https://arc.lib.montana.edu/snow-science/objects/issw-2004-502-512.pdf); [ResearchGate frameworks classification](https://www.researchgate.net/publication/336633103_Avalanche_decision-making_frameworks_Classification_and_description_of_underlying_factors); [AlpineTrek calculator](https://www.alpinetrek.co.uk/munter-reduction-method-calculator/)
- **3×3 filter (Munter)**: conditions, terrain and human factors, assessed at three scales: regional (planning at home), local (on the route) and zonal (the individual slope). — [3x3 description](https://www.oocities.org/yosemite/trails/Trails/1996/3x3.html); [Decision strategy (avalanche) wiki](https://second.wiki/wiki/entscheidungsstrategie_lawine)

#### Inferences
Proposed app restrictions. These are expert-convention heuristics based on Munter's elementary reduction method as commonly taught. **Verify the exact slope caps against SLF and Munter primary texts before shipping**:

| Bulletin level (for the planned aspect and elevation) | Planner action for ski touring, winter mountaineering or winter hiking in avalanche terrain |
|---|---|
| 1 Low | Allow. Show the bulletin and avalanche problems. Flag extreme terrain ≥ 40°. |
| 2 Moderate | Allow. Flag routes with slopes > 39° (Munter elementary cap) in the bulletin's aspects and elevations. |
| 3 Considerable | Show a warning. Recommend routes ≤ ~34° in the critical aspects/elevations, or ≤ ~30–35° overall. Require the user to confirm they have avalanche training and companions with transceiver, shovel and probe. Suggest an alternative low-angle or forest objective. |
| 4 High | Do not auto-plan avalanche terrain. Suggest non-avalanche alternatives (gym, ski-resort piste touring where permitted, a valley run). Allow a user override only with a recorded acknowledgement. |
| 5 Very high | Hard-block planning of any route through or below avalanche terrain, since runouts reach moderate terrain. |

- Use the **avalanche problem type** (new snow, wind slab, persistent weak layer, wet snow, gliding snow) and the bulletin's aspect/elevation rose. A tour is "in scope" of the danger level only if it crosses the flagged aspects and elevations. The 5 EAWS problem types come from EAWS standards and were not separately fetched this session.
- Data sources: TOPR (lawiny.topr.pl) for the Polish Tatras, HZS (laviny.sk) for the Slovak Tatras, and regional Alpine services via avalanches.org. These URLs were not verified this session.
- **Liability and UX**: present outputs as "planning information derived from the public bulletin", never as a go/no-go safety decision. Show the bulletin's issue time and validity. Fail closed: if the bulletin is missing or stale, flag the tour as "unknown danger" rather than defaulting to Low. Do not compute Munter residual risk for the user unless the app has slope-angle data and the user has confirmed training. This is design reasoning, not legal advice. **Legal liability under Polish/EU law was not researched and needs counsel.**

#### Gaps
- I did not confirm the exact Munter steepness reduction-factor table or the official SLF Graphical Reduction Method caps.
- The Stop-or-Go (Austrian Alpine Club) specifics were not retrieved.
- I found no legal analysis of app liability.

### 4f. Daylight

#### Inferences
- Compute sunrise, sunset and civil twilight (sun 6° below the horizon) for the session's start location and date using a standard solar algorithm, such as the NOAA solar calculator. Require outdoor sessions on unlit terrain to finish before sunset, with a configurable margin of e.g. 30 min. For mountain routes, require a planned turnaround time plus the estimated descent time to finish before civil dusk. Otherwise require headlamp acknowledgement.
- In December in southern Poland, daylight is only ~8 h, so weekday outdoor sessions will frequently fall in darkness. The planner should support "lit urban route" or "indoor" substitution.
- These are design inferences. The NOAA algorithm reference ([NOAA Solar Calculator](https://gml.noaa.gov/grad/solcalc/)) was not fetched this session.

#### Gaps
- I found no research on injury or accident risk from training in darkness for this population.
