# Week 4 / First Sortie

Open `Assets/Generated/Rota4/Rota4.unity` in Unity 6000.3.22f1.

This is the realistic Rota4 experience. Rota2/Rota3/FlightGame and shared flight
controllers are preserved. No original/reference composite is used as a static
screen overlay: gauges, needles, throttle, compass, markers and panels are separate.

W/S throttle, Shift fast throttle increase, Down Arrow nose up, Up Arrow nose down,
A/D banked turn, Q/E manual roll, Space brake. Photography is automatic inside the
three 60x180x60 m reconnaissance volumes, once per target, 100 points each.
Return to the runway and remain below 8 m/s for 1.5 seconds: +30 landing points
and +40 when undamaged. Maximum successful sortie score is 370.

Countdown baseline was 150 s; the current scene uses 240 s after automated physics
route tests. Last 10 seconds are red. Timeout and crash stop movement and scoring,
retain photo points, and show a failure/restart panel. Success shows a breakdown.
A separate career wallet survives scene restarts; 1110 points unlock Hurricane
once. A new sortie resets mission score, objectives, clock and physics.

Idempotent incremental setup: Hangar 01 > Rota4 > Hafta 4 Eksiklerini Tamamla.
Do not run the older full scene builder just to play the saved scene.

Rota4-only quality: render scale 1.15, MSAA 4x, no FXAA/TAA/DOF/motion blur;
1920x1080 canvas, bilinear uncompressed UI, trilinear anisotropic world textures.
The source frame is only 380x213; missing source detail cannot be restored by import
settings. The briefing's coastal picture is displayed at native size.

See `Assets/Belgeler/HAFTA4_SON_KONTROL.md` for actual test statuses and limitations,
`DENGELEME_NOTU.md` for measured results, and `ASSET-LISANS.md` for provenance gaps.
Automated Play Mode physics trials and controlled fixtures are not human playtesting.
Backups are preserved locally but excluded from the submission archive.