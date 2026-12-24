# Integrations and Data Sources for a Personal Cross-Training Planning App (.NET/Azure, iOS Swift, React; single user, Poland / Tatras / Alps), as of Dec 2026

Labels: **[V]** means checked against a primary or official source in this session. **[R]** means reported by secondary sources (DC Rainmaker, the5krunner, blogs, third-party GitHub). **[I]** means inferred or from background knowledge and not checked this session.

## Garmin Connect Developer Program (Oct 2026 relaunch): Personal / Starter / Enterprise; endpoints; write capability; push vs pull; limits

### Takeaway
The Personal API key is free, created instantly, and is **read-only and pull-only**. It exposes 26 documented GET endpoints, including activities and the original FIT download. Writing structured workouts (Training API) and courses (Courses API) requires the **Starter** business tier, which is free up to 1,000 users and is push-delivery. The official Personal API docs and client show **no** training status, training readiness, training load, or race prediction endpoints.

### Cited Findings
**Program and tiers**
- Garmin closed new Connect API applications around March 2026 after a flood of AI-built apps. It reopened on 21 Oct 2026 with three tiers: Personal, Starter/Startup, and Enterprise [R]. — [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html); [Hackster](https://www.hackster.io/news/garmin-reopens-its-connect-developer-program-for-fitness-wearable-data-with-new-business-tiers-8d657d04723b)
- **Personal:** one person, own data. Includes the Activity API (JSON summaries plus full .FIT), the Health API (JSON), and the Women's Health API (JSON). Golf is not included [R]. — [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html); [the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/)
- **Starter/Startup:** up to 1,000 users. Adds the **Courses API** (push routes/courses to Garmin Connect for display on devices) and the **Training API** (push structured workouts to devices). Approval is described as near-instant, though apps carry an "unverified" label until reviewed and new user connections may be limited [R]. — [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html); [the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/)
- **Enterprise:** everything in Starter plus the Golf API, historical backfill, tech support, and more than 1,000 users. $1,000 entry fee credited against negotiated per-MAU fees. Billing starts 1 Apr 2027 [R]. Garmin itself does not publish prices [R]. — [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html); [aifitnessapi summary](https://aifitnessapi.com/pricing/garmin-api-pricing)
- No tier lets third parties push completed activities into Garmin Connect, apart from strategic partners such as Zwift, TrainerRoad and Peloton [R]. — [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html)
- Delivery model per the5krunner's table: **Personal = pull only. Starter = push only**, meaning Garmin sends data via webhook/push and there is no backfill [R]. — [the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/)
- Connect IQ (on-watch apps) is a separate program, is unaffected, and stays free [R]. — [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html)

**Personal API auth and terms**
- You create the key on Garmin Connect web (account settings → personal API key) without any application. Key lifetime options are 30, 90, or 180 days, or 1 year. Garmin emails about a week before expiry. Keys can be deleted at any time, which kills all tokens [V]. — [Garmin Personal FAQ](https://developer.garmin.com/gc-developer-program/personal/personal-faq/)
- The key is exchanged for an access token valid for **24 h** or until the key expires. There are **no refresh tokens**, so you re-request from the token endpoint [V]. — [Garmin Personal FAQ](https://developer.garmin.com/gc-developer-program/personal/personal-faq/)
- The token is a JWT, and the client reads `exp`. Requests use a Bearer header. An early-revoked token returns 401 [V]. — [garmin/connect-personal-api-python](https://github.com/garmin/connect-personal-api-python)
- "Not intended for commercial applications serving multiple end users" [V]. — [Garmin Personal FAQ](https://developer.garmin.com/gc-developer-program/personal/personal-faq/)
- A reader comment says the token scopes include `CONNECT_READ` and `PERSONAL_API_FITNESS_READ` [unverified comment]. — [the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/)
- Rate limits: **not stated** in the FAQ, the client README, DC Rainmaker, or the5krunner [V that they are absent]. — [FAQ](https://developer.garmin.com/gc-developer-program/personal/personal-faq/); [GitHub](https://github.com/garmin/connect-personal-api-python)
- Swagger docs: developer.garmin.com/gc-developer-program/personal/swagger-docs/. The page body did not render through the fetch tool, so the base host and token endpoint URL were not captured. — [Swagger page](https://developer.garmin.com/gc-developer-program/personal/swagger-docs/)
- License terms (from DC Rainmaker's comments): licensees may not pass Garmin content downstream, and sublicensing needs written permission [R]. A commenter quotes a clause prohibiting creating or maintaining "AI models, AI systems, or AI-generated knowledge bases" with Garmin device-sourced data [unverified comment, important for any LLM-coach feature]. — [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html)

**Personal API endpoints (all GET, from the official client; Apache-2.0)** [V] — [garmin/connect-personal-api-python](https://github.com/garmin/connect-personal-api-python)
1. `/usersummary-service/stats/stress/daily/{start}/{end}`: daily stress
2. `/usersummary-service/stats/steps/daily/{start}/{end}`: steps
3. `/usersummary-service/stats/hydration/daily/{start}/{end}`: hydration
4. `/goal-service/goal/user/effective/weightgoal/{start}/{end}`: weight goals
5. `/weight-service/weight/range/{start}/{end}?includeAll=true`: weight measurements
6. `/nutrition-service/food/logs/{date}`: food logs
7. `/userprofile-service/userprofile/settings`: profile settings
8. `/sleep-service/sleep/dailySleep?date=`: sleep (one day)
9. `/sleep-service/sleep/dailySleepSummariesByDate?startDate&endDate`: sleep summaries
10. `/wellness-service/wellness/bodyBattery/reports/daily?startDate&endDate[&chunks]`: **Body Battery**
11. `/usersummary-service/v2/dailysummaries?startDate&endDate`: daily summaries
12. `/wellness-service/wellness/dailyHeartRate?date=`: daily HR (incl. resting HR, [I])
13. `/hrv-service/hrv/{date}`: **HRV** (one day)
14. `/hrv-service/hrv/daily/{start}/{end}`: HRV summaries
15. `/metrics-service/metrics/maxmet/daily/{start}/{end}[?sport]`: **VO2max**
16. `/biometric-service/heartRateZones/v2`: HR zones
17. `/periodichealth-service/menstrualcycle/summary/{date}`
18. `/periodichealth-service/menstrualcycle/dayview/{date}`
19. `/fitnessage-service/fitnessage/v2/{date}`: fitness age
20. `/wellness-service/wellness/daily/spo2acclimation/{date}`: **SpO2 / altitude acclimation** (useful for Alps)
21. `/wellnessactivity-service/activity/summary/range/{start}/{end}`: wellness activity summaries
22. `/activitylist-service/activities/search/activities?start&limit[&filters]`: activity list
23. `/activity-service/activity/activityTypes/simple`: activity types (client caches 48 h)
24. `/activity-service/activity/{id}`: activity detail
25. `/activity-service/activity/{id}/workouts`: workouts linked to an activity
26. `/download-service/files/activity/{id}`: **original FIT download (ZIP bytes)**
- The client also has a generic `get(path, params)` for other Personal API GETs. It has no POST/PUT/upload methods [V]. — [GitHub](https://github.com/garmin/connect-personal-api-python)
- **Training status, training readiness, acute/chronic training load, and race predictions are not among the documented endpoints** [V, absence in client list]. The5krunner also doesn't mention them [V]. — [GitHub](https://github.com/garmin/connect-personal-api-python); [the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/)
- FIT stripping: Garmin removes undocumented or proprietary fields (VO2max, recovery time, performance condition) from FIT files delivered via the sync API. Manual or script downloads from Garmin Connect are reportedly complete. It is unclear whether the Personal `download-service` returns the full or stripped file [R, conflicting]. — [DC Rainmaker + comments](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html); [the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/)

### Inferences
- For a single owner, the plan is to **pull** via the Personal key from a .NET scheduled job (Container Apps Job or cron) and re-mint the JWT daily. The key itself has to be manually rotated at most yearly, so store it in Key Vault and set an expiry alert.
- Pushing planned workouts to the watch needs either a **Starter** registration (an "organization" with 1 user; eligibility for an individual is unclear) or **FIT workout files** sideloaded or imported by other means (see FIT section).
- Training readiness/status/load are not exposed. Compute them yourself (e.g., TRIMP/ATL/CTL from HR streams in FIT files) or check the Swagger docs for undocumented paths.
- The AI clause, if accurate, creates legal risk for any feature that sends Garmin data to an LLM.

### Gaps
- Swagger page content (host, token endpoint URL, full path list) and rate limits were not retrieved.
- Training/Courses API request formats (JSON workout schema) and webhook (push/ping) payload specs for Starter were not retrieved.
- Whether an individual can register as a Starter "organization" is not confirmed.
- Whether Personal FIT downloads are stripped is unresolved.
- Garmin's own primary statement on free pricing for Personal/Starter: secondary sources say Garmin hasn't published prices.

## FIT format / FIT SDK (.NET) and Connect IQ

### Takeaway
Garmin's official C# FIT SDK (NuGet `Garmin.FIT.Sdk`) both decodes and encodes FIT. You can parse activities in the .NET backend and generate Workout FIT files. Connect IQ data fields and apps in Monkey C are free to build and sideload.

### Cited Findings
- C# SDK: github.com/garmin/fit-csharp-sdk, NuGet `Garmin.FIT.Sdk` (v21.222.0 listed, targets .NET 5+, namespace `Dynastream.Fit`). The C/C++/C#/Java/JS/ObjC/Swift SDKs decode **and encode**. Python decodes only [R from search summary of official pages]. — [NuGet](https://www.nuget.org/packages/Garmin.FIT.Sdk); [GitHub](https://github.com/garmin/fit-csharp-sdk); [Get the SDK](https://developer.garmin.com/fit/get-the-sdk/)
- The FIT Cookbook has C# recipes for encoding Activity, **Workout**, and Course files. Encode flow: `new Encode(ProtocolVersion.V20)` → `Open` → `FileIdMesg` (type Workout) → Workout + WorkoutStep messages → `Close` (writes size and CRC). — [Encoding Activity Files](https://developer.garmin.com/fit/articles/cookbook/encoding_activity_files.html); [FIT overview](https://developer.garmin.com/fit/overview/)
- Third-party `Fluent.Garmin` (.NET 8) wraps the SDK with a workout builder (repeats; HR/speed/power/cadence targets) [R]. — [NuGet Fluent.Garmin](https://www.nuget.org/packages/Fluent.Garmin/)
- Swift FIT SDK exists, so the iOS app could also encode or decode [R]. — [Get the SDK](https://developer.garmin.com/fit/get-the-sdk/)
- Connect IQ: the SDK, simulator, and store submission are free. Uses Monkey C with the VS Code extension `garmin.monkey-c`. Build with `monkeyc ... -o x.prg -y developer_key.der`. For private use, copy the .prg to `Garmin/Apps/` over USB. SDK 9.x in 2026 [R]. — [Garmin Connect IQ](https://developer.garmin.com/connect-iq/); [tutorial](https://cyclingarchives.com/garmin-connect-iq-data-field-tutorial-12-steps/); [samples](https://github.com/douglasr/connectiq-samples)
- Gotcha: the Positioning permission is needed, otherwise currentLocation is null on a real watch. Per-app-type memory limits apply [R]. — [garmin-connectiq-skill](https://github.com/tristandb/garmin-connectiq-skill)

### Inferences
- [I] Workout FIT files copied over USB to `GARMIN/NewFiles` are imported as workouts on many Garmin watches. This is a common practice, not verified this session. iOS cannot USB-mount the watch, so this needs a desktop.
- [I] A Connect IQ app could fetch today's planned session from the backend via `Communications.makeWebRequest` (through the phone). This is an alternative to the Training API for showing the plan on-wrist, but it would not create native structured workouts.

### Gaps
- USB `NewFiles` import behaviour on current watches was not verified.
- Garmin ToS for Connect IQ apps calling a private backend was not checked.

## Fitbod

### Takeaway
Fitbod has no public API. Data comes out via an in-app CSV export (iOS) and Apple Health workout write. Direct Garmin/Strava sync was not confirmed.

### Cited Findings
- Official help center (Integrations): Apple Health **write: Workouts** (saves Fitbod workouts) and **read: Workouts** (imports compatible Health workouts). A Health sync is not a full set-by-set history [R via search summary of help center]. — [Fitbod Help: Integrations](https://help.fitbod.me/hc/en-us/sections/35305345636375-Integrations)
- CSV export (iOS): Log tab → gear → "Export Workout Data" → `WorkoutExport.csv`. Contains date, exercise, sets/reps/weight (kg regardless of setting), warm-ups, cardio time/distance, and timed holds. This is not documented in Fitbod's own help center. Android requires a support request [R]. — [heavymuscle import guide](https://heavymuscle.app/en/import/); [fitbod-report (CSV parser)](https://github.com/rhnfzl/fitbod-report); [openGym DATA_IMPORTS](https://github.com/DuarteSantos8/openGym/blob/main/docs/DATA_IMPORTS.md)
- No public API found in any result [V absence].

### Inferences
- [I] Strength data path: periodic manual CSV upload to the backend (parse sets/reps/weight for volume load), plus HealthKit for workout timing, duration, and energy.

### Gaps
- Fitbod → Strava and Fitbod → Garmin direct integrations were not confirmed. The help center's integrations list was not fully read.
- The exact HealthKit fields Fitbod writes (energy, HR, workout activity type) are unknown.

## GOWOD

### Takeaway
GOWOD (Mobility First Group) has an Apple Health integration that writes activities. No API or data export was found.

### Cited Findings
- The App Store notes mention an "optimized" Apple Health integration and a fix for duplicate syncing of Apple Watch activities to Apple Health, which implies it writes workouts [R]. — [App Store GOWOD](https://apps.apple.com/gb/app/gowod/id1227834875)
- No CSV or export feature or public API was found [V absence in search].

### Inferences
- [I] Read GOWOD mobility sessions from HealthKit (filter by source bundle) as completed-session evidence.

### Gaps
- Which HealthKit types GOWOD writes (workout type, duration, energy) is unknown. The GOWOD help center was not found.

## Apple HealthKit as on-device aggregator

### Takeaway
HealthKit is iOS-only and on-device, with no server API. The iOS app must read samples and upload them to the .NET backend. Garmin Connect writes workouts, HR, resting HR, sleep, and energy to Health, but **not** HRV Status, Body Battery, training readiness, or (reportedly) VO2max. So Garmin's Personal API is the better source for recovery metrics.

### Cited Findings
- There is no remote API. Data leaves the device only via the app on the phone or the manual "Export All Health Data" (export.zip / export.xml) [R]. — [sahha: web app & Apple Health](https://sahha.ai/blog/can-a-web-app-read-apple-health/); [Wellness Project export guide](https://wellnessproject.ai/guides/export-apple-health-data)
- Garmin → Health (one-way): workouts, HR, resting HR, sleep, active energy. **No HRV Status**, Body Battery, or Training Readiness. GPS routes are disputed (Apptizo/Kovr say yes; Nori/Constant say no). Sleep stages are disputed. Initial backfill is about 2 weeks. All sources are third-party, with no Garmin support page found [R]. — [Constant: Garmin HRV](https://trainconstant.com/blog/garmin-apple-health); [Nori](https://nori.ai/integrations/apple-health-and-garmin); [Kovr](https://kovrapp.com/blog/wearables-apple-health-what-syncs/); [Apptizo](https://apptizo.com/posts/garmin-strava-apple-health-whoop-sync-guide.html)
- VO2max from Garmin is not listed as synced by any source [R]. — [Nori](https://nori.ai/integrations/apple-health-and-garmin)
- Background delivery: `HKHealthStore.enableBackgroundDelivery(for:frequency:)` plus `HKObserverQuery`. Requires the `com.apple.developer.healthkit.background-delivery` entitlement. Frequencies are immediate/hourly/daily/weekly, with some types capped. Data is unreadable while the device is locked [I: Apple doc page did not render; from background knowledge]. — [Apple docs](https://developer.apple.com/documentation/healthkit/hkhealthstore/enablebackgrounddelivery(for:frequency:withcompletion:))

### Inferences
- Recommended split: Garmin Personal API (server-side pull) for HRV, Body Battery, VO2max, sleep, and FIT files. HealthKit (iOS) for Fitbod/GOWOD workouts and anything else that only lands in Health. Deduplicate by time window and source.

### Gaps
- Apple's background delivery frequency caps per type were not verified this session.

## Strava API as alternative aggregator

### Takeaway
Since 1 Jun 2026, Strava API use requires a paid Strava subscription. The policy bans using Strava API data with any AI application, including RAG or putting it in an LLM context window. This makes it unattractive compared with the free Garmin Personal API.

### Cited Findings
- New API Agreement and Policy effective 1 Jun 2026. Standard-tier developers need a Strava subscription ($11.99/mo or $79.99/yr US). There is no separate API fee "currently". Capacity is 1 athlete by default and 10 without review [R]. — [appsforstrava](https://appsforstrava.com/blog/strava-developer-program-changes-2026); [sahha](https://sahha.ai/blog/strava-api-changes-2026/); primary: [strava.com/legal/api](https://www.strava.com/legal/api), [strava.com/legal/api_policy](https://www.strava.com/legal/api_policy) (not fetched)
- The Nov 2024 agreement limited display of a user's data to that user and banned AI model use. The 2026 Policy §5.3 bans use "in connection with the development, training, evaluation, or operation of any AI Application", including RAG and "ingestion into a context window", and bans your own MCP over Strava data. Strava's own MCP (subscriber) is the exception [R]. — [sahha](https://sahha.ai/blog/strava-api-changes-2026/); [TechRepublic](https://www.techrepublic.com/article/news-strava-api-scraping-crackdown/); [intervals.icu forum](https://forum.intervals.icu/t/strava-api-update-new-terms-subs-required-for-api-access/130240)
- Three club endpoints were removed on 1 Sep 2026 [R]. — [appsforstrava](https://appsforstrava.com/blog/strava-developer-program-changes-2026)

### Inferences
- Skip Strava unless no AI features are planned. Garmin is the primary source anyway.

### Gaps
- Primary Strava legal pages were not fetched directly.

## Weather: Open-Meteo, MET Norway, IMGW

### Takeaway
Open-Meteo's free tier is non-commercial only, CC BY 4.0, with limits of 10k/day, 5k/h, 600/min, and 300k/month. A personal app with no subscription or ads qualifies. MET Norway (api.met.no) is free with CC BY 4.0, requires a User-Agent, has a <20 req/s limit, and needs caching.

### Cited Findings
- Open-Meteo free: non-commercial per Creative Commons. Private, no-ads, no-subscription apps and home automation qualify. Limits are <10,000/day, 5,000/h, 600/min, and 300,000/month per IP/app. Licence is CC BY 4.0. Paid plans (Standard 1M/mo, Professional 5M, Enterprise 50M+) allow commercial use [V]. — [Open-Meteo Terms](https://open-meteo.com/en/terms)
- MET Norway: needs an identifying User-Agent (app + contact). Keep traffic under 20 req/s total. Truncate coordinates to 4 decimals (5+ returns 403). Respect `Expires` and use `If-Modified-Since`. HTTPS and gzip required. CC BY 4.0 [V]. — [api.met.no ToS](https://api.met.no/doc/TermsOfService)
- [I] Open-Meteo forecast offers daily `sunrise`/`sunset`, which covers the sunrise/sunset need. Alternatively compute locally with a NOAA solar algorithm. — [Open-Meteo docs](https://open-meteo.com/en/docs)

### Gaps
- IMGW-PIB public data API (danepubliczne.imgw.pl) was not researched this session.
- Open-Meteo commercial prices were not captured.

## Air quality: Open-Meteo AQ, GIOŚ, Airly

### Takeaway
Open-Meteo Air Quality gives a European AQI plus PM2.5/PM10/pollen forecast (CAMS Europe, 11 km, about 4 days). GIOŚ gives free, keyless official Polish station measurements and index, but is not a forecast. Airly needs an API key, with tiered limits.

### Cited Findings
- Open-Meteo AQ: `https://air-quality-api.open-meteo.com/v1/air-quality`. Variables include `european_aqi` (max of the PM2.5/PM10/NO2/O3/SO2 sub-indices), `pm2_5`, `pm10`, and pollen (alder, birch, grass, mugwort, olive, ragweed; Europe, seasonal). CAMS Europe is 0.1° (~11 km), hourly, with a 4-day forecast (5–7 days with global model). The page is inconsistent on updates (24 h vs twice daily) [V]. — [Open-Meteo AQ docs](https://open-meteo.com/en/docs/air-quality-api)
- GIOŚ `api.gios.gov.pl/pjp-api/v1`: free, no key, JSON-LD, hourly. Current data and index allow 1,500 req/min. Archive and metadata endpoints allow 2 req/min. ToS says download no more than twice per hour. Data lags 1–2 h. The new `dane.gios.gov.pl` API platform (8 APIs, July 2026) has global shared limits of 6,000/min [R]. — [GIOŚ API page](https://powietrze.gios.gov.pl/pjp/content/api); [GIOŚ ToS](https://powietrze.gios.gov.pl/pjp/content/terms_of_service?lang=en); [Gladys integration doc](https://gladysassistant.com/docs/integrations/external/gios/); [WIOŚ notice](https://kielce.wios.gov.pl/gios-informuje-o-zmianach-z-korzystania-z-danych-gios-o-jakosci-powietrza-za-posrednictwem-uslug-api-sprawdz-wazne-zmiany/)
- Airly: API key required, rate limited. Tiers run from 10K to 1M+ calls/month, free and paid, with commercial and non-commercial use. 13,000+ sensors plus EEA/GIOŚ reference data [R]. — [Airly API](https://airly.org/en/solutions/airly-api/)

### Gaps
- Airly's exact free-tier limits (historically about 100/day, [I]) and pricing were not verified.

## Avalanche bulletins: EAWS / CAAMLv6 / Euregio / SLF / Météo-France / TOPR / HZS

### Takeaway
The Alps are well covered by machine-readable CAAML v6 JSON/XML (Euregio, SLF, AINEVA, Bavaria) and Météo-France XML (key required). The Polish Tatras (TOPR) have only HTML, PDF, and a JS widget officially. However, third-party projects fetch CAAML v6 feeds for **PL-12** and **SK** via the EAWS aggregation at static.avalanche.report (unverified).

### Cited Findings
- Euregio (Tirol/South Tyrol/Trentino): latest bulletin at `https://static.avalanche.report/bulletins/latest/EUREGIO_{lang}_CAAMLv6.json` (and `.xml`). Languages are de/it/en/fr/es/ca/oc. Licence is CC BY 4.0, which does not cover other EAWS members' bulletins shown aggregated. Date archive at `/bulletins/YYYY-MM-DD/` [V via search summary of official page]. — [avalanche.report Open Data](https://avalanche.report/more/open-data); [lawinen-warnung.eu Open Data](https://lawinen-warnung.eu/more/open-data)
- EAWS aggregated per-region feeds: `static.avalanche.report/eaws_bulletins/{date}/{date}-{REGION}.json` (CAAML v6), used for CZ, **SK**, **PL-12**, AT-04/05/07, and IT-25. A 404 off-season is normal. Not in official docs [R, third-party]. — [cragcast PR](https://github.com/Allan-Nava/cragcast/pull/60); [powdog issue](https://github.com/adamchrabaszcz/powdog/issues/185)
- CAAML v6 EAWS Bulletin schemas (XSD and JSON Schema) and examples are at caaml.org [R]. — [CAAML.org](http://caaml.org/Schemas/BulletinEAWS/)
- pyAvaCore (Python, GPL) parses many EAWS services into unified JSON [R]. — [pyAvaCore](https://github.com/fridlmue/pyAvaCore)
- SLF (Switzerland): `https://aws.slf.ch/api/bulletin/caaml` (e.g., `/caaml/{lang}/json`), public with no auth. PDFs at `/api/bulletin/document/full/{lang}?activeAt=...`. Warning regions as GeoJSON/KML at `/api/warningregion/` [R]. — [SLF data service](https://www.slf.ch/en/services-and-products/slf-data-service/); [c2corg PR](https://github.com/c2corg/v6_api/pull/2689); [snowdesk pipeline](https://github.com/hugorodgerbrown/snowdesk-data-pipeline)
- Météo-France BRA: DPBRA API on portail-api.meteofrance.fr, **API key** required. Proprietary XML (not CAAML), updated at least daily. Regions FR-01…FR-74 match EAWS IDs. Archive since 2016 on donneespubliques. c2corg converts it to CAAML v6 [R]. — [c2corg issue](https://github.com/c2corg/v6_api/issues/2681); [c2corg PR](https://github.com/c2corg/v6_api/pull/2687)
- AINEVA (Italy): `bollettini.aineva.it/albina_files/latest/…`. Bavaria: `static.lawinen-warnung.eu/bulletins/latest/…` [R]. — [c2corg PR](https://github.com/c2corg/v6_api/pull/2689)
- TOPR (Polish Tatras): no official JSON or CAAML found. Machine-reachable sources are `lawiny.topr.pl/getwidget` (JS `document.write` HTML with danger level, trend, and validity), `lawiny.topr.pl/viewpdf`, and the HTML page. TOPR uses the 5-level EAWS scale and cooperates with EAWS. GOPR covers other Polish ranges at lawiny.gopr.pl [V for endpoints existing]. — [TOPR widget](https://lawiny.topr.pl/getwidget); [TOPR bulletin](http://lawiny.topr.pl/?task=view&id=2); [GOPR](https://lawiny.gopr.pl/)

### Inferences
- [I] PL-12 is likely the EAWS region code for the Polish Tatras (TOPR) and SK the Slovak HZS feed. If so, one CAAML v6 parser in .NET (generate classes from the JSON Schema) covers the Tatras and the Alps. Fall back to scraping the TOPR widget.
- [I] HZS (Slovak Mountain Rescue, laviny.sk) is not separately verified. Use the SK feed above.

### Gaps
- No official confirmation of the static.avalanche.report/eaws_bulletins path or the PL-12 = TOPR mapping.
- The HZS laviny.sk own API was not researched.
- avalanches.org (EAWS) region GeoJSON (eaws-regions repo) was not fetched.

## Calendar integration (Google Calendar / iCal)

### Takeaway
Not researched with live sources this session. Standard options are listed below as inferences.

### Inferences
- [I] Google Calendar API v3 (OAuth 2.0, `events.list`/`insert`, push via `events.watch` webhooks to an HTTPS endpoint, renewed periodically) suits reading coach and gym slots from the owner's calendar and writing planned sessions. — [Google Calendar API](https://developers.google.com/calendar/api/guides/overview)
- [I] Simpler read-only path: subscribe to a calendar's secret iCal (RFC 5545 .ics) URL and poll it from .NET (e.g., the Ical.Net library). Simpler write path: publish an .ics feed from the backend that iOS, Google, and Outlook subscribe to. Subscribed-feed refresh in Google Calendar is slow (hours). — [RFC 5545](https://datatracker.ietf.org/doc/html/rfc5545)
- [I] On iOS, EventKit can read and write device calendars directly.

### Gaps
- Google API quotas, the watch-channel expiry, and Ical.Net's current version were not verified this session.
