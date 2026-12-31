# Asset provenance and licensing / Rota4

Audit completion date: 2026-10-17; implementation began 2026-10-16 (Europe/Istanbul).

## Known facts and missing facts

The ten source PNGs were supplied by the user in `C:/Users/acer/Desktop/Hangar01/Week04References`. Their source was found on 2026-12-31: all ten are pixel-for-pixel identical to the sample interface images in the course's Week 4 sheet (compared on that date).

- **Kaynak:** BMU1421 Hafta 4 föyü, örnek arayüz görselleri (`assets/img/ui/`): https://api.davut.tech/public/courses/fall/BMU1421/hafta-04-mekanikler-donguler-ve-sistem-tasarim/4.Hafta/index.html
- **Yapımcı:** Dr. Öğr. Üyesi Davut Arı (üretken görsel modeli, föydeki Prompt 01–10)
- **Lisans:** ders materyali; föyde ayrı lisans yazmıyor, yalnız ders kapsamında kullanıldı
- **Değişiklik:** arka plan temizlendi ve kırpıldı

The sheet does not name the image model or the generation date. No CC license or commercial redistribution permission is assumed.

Known adaptation tools: Unity 6000.3.22f1, C# `Rota4ExperienceBuilder.Sprite` for cropping/background-alpha cleanup, and `Rota4ReconClaritySetup` for import settings. Those adaptations already existed before this audit; their exact original dates are not documented. On 2026-10-16, `Rota4FinalSetup` imported an unchanged copy of the coastal PNG for a native-sized briefing panel. No image generator was used for this task.

Known user adaptation instruction (NOT an original image-generation prompt): "Use the individual reference images to build the actual Unity Rota4 interface ... separate functional HUD elements with animated needles, throttle, compass, mission counters, and target markers." Current instruction: preserve existing graphics, verify all ten categories, maintain transparency and separate moving elements. The original generation prompts are Prompt 01–10 in the Week 4 sheet, in the same order as the rows below.

Paths below are relative to `Assets/Generated/Rota4/Experience/`. Original PNG copies are in `SourceArt/`.

| Required category | Original source file | Adapted asset | Functional scene connection |
|---|---|---|---|
| Cockpit frame | 01_Cockpit_Frame.png | Art/Frame.png | Week4Cockpit/CockpitFrame |
| Gauge faces | 02_Gauge_Face.png | Art/Dial.png | Speed and Altitude gauges |
| Separate needle | 03_Gauge_Needle.png | Art/Needle.png | SortieHUD.speedNeedle and altitudeNeedle |
| Throttle plate | 04_Throttle_Plate.png | Art/ThrottlePlate.png | ThrottlePlate |
| Separate knob | 05_Throttle_Knob.png | Art/ThrottleKnob.png | SortieHUD.throttleKnob |
| Compass strip | 06_Compass_Strip.png | Art/Compass.png | SortieHUD.compassTape |
| Target atlas | 07_Target_Markers_Atlas.png | Art/Target.png, Arrow.png, CameraIcon.png, Label.png | Target markers, four edge-direction arrows, camera label |
| Four button states | 08_Button_States_Atlas.png | Art/ButtonNormal.png, ButtonHover.png, ButtonPressed.png, ButtonDisabled.png | Restart and briefing SpriteSwap buttons |
| Debrief sheet | 09_Score_Sheet.png | Art/Clipboard.png | MissionClipboard, SortieComplete, CrashClipboard |
| Coastal menu background | 10_Coastal_Airfield_Background.png | Art/CoastalBriefing.png | Week4Briefing/CoastalAirfield |

## Quality and additional sources

- The combined concept is not used as a static gameplay overlay. The playable scene contains real Terrain and 3D objects.
- Original frame resolution is only 380x213. Full-HD softness cannot be recovered from missing source detail. The coastal menu image is displayed at native size, not enlarged into a full-screen blur.
- Cockpit sprites use uncompressed bilinear filtering without mipmaps; moving needles and throttle remain separate. World texture filtering is trilinear with anisotropy.
- Terrain, runway, scenery and colored materials come from existing procedural project Editor scripts, including Rota4ExperienceBuilder. No stock assets were downloaded for this task. No separate open-source license for these project-generated assets was found.
- Nu.D.36 uçak modeli (Bölüm 1) · bu projede Blender betiğiyle üretildi (blender/create_nu_d36.py) · kendi çalışmamız. (Nu_D36.fbx was made in this project with that Blender script and is our own work; the script is in the `blender` folder next to `Week04References`.)
- LegacyRuntime.ttf is a Unity built-in font resource. Unity/package assets remain subject to their own package licenses; this document does not relicense them.

Provenance of the ten images was completed on 2026-12-31 (see above). The image model's name and the generation date are not given in the sheet.

## Source SHA-256

- 01_Cockpit_Frame.png: F62513DAC0E4A4EC2EBC578A94E4BFB8552BA9EC902FE59B2449D2EF64507C71
- 02_Gauge_Face.png: E5C10A3A81E9C42B79895991E056854F4EFF4275EFA9F599FB72730FAA43693F
- 03_Gauge_Needle.png: 77027D8F474EF76E47B85D86454AF457A7B60E11A3D4AE19DDD2FAE7B95AC17F
- 04_Throttle_Plate.png: D0C8437DF17B08471B29E77572DDE7F2CF9DA79A17AACC842997EE7AB48A0B79
- 05_Throttle_Knob.png: 9A918E8C14BE19128050DFF02E64198815C6B6C1E716EBD5332EC05E9E323DD8
- 06_Compass_Strip.png: 877F2C1B7F5A37A87BA10662E91EB2D6843A1B3E81A062B9D8E209EF92A3EF26
- 07_Target_Markers_Atlas.png: 8914BD85FD98C5FFFE6034D9EB2A099B68907F254BEF568705B102A278BD39B1
- 08_Button_States_Atlas.png: 5C3C4B13BCBE28E213EAE8F6C0D941D01EAB581CCB46375FCE414660AE26D7E8
- 09_Score_Sheet.png: A26941952E326A6485939B905E7D0F900F44526AD5604A1CCD4BF47E6F7AFF41
- 10_Coastal_Airfield_Background.png: 0760D4F753CA6D2131F2A8124FB4B52CE78ECC881C2064E2E2694053BA148344