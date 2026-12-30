# H7 grafik kaynak ve üretim kaydı

Tarih03.11.2026. Araç Unity6000.3.22f1 Editor C# API; ilgili üretici Assets/Editor/Rota7SanatKurucu.cs.
Generatif bitmap/harici fotoğraf servisi kullanılmadı. Prompt yok: aşağıdaki matematiksel kurallar kodda kayıtlı.

| Yol (Assets/Generated/Rota7/Art/) | Gerçek üretim/provenans |
|---|---|
|BridgeStone.png|256x256 C#Texture2D;32px taş sırası/64px kaydırmalı derz;Mathf.PerlinNoise renk değişimi. Özgün prosedürel üretim.|
|ArchedSpan.asset|18 bölümlü dışa uzatılmış kemer;200x20x60m zarf;metre tabanlı UV.|
|FadingCone.asset|32 segmentiki halka/seam;66vertex64tri;UV(0..1).|
|IsikHuzmesi.mat|Assets/Shaders/IsikHuzmesi.shader;özgünHLSL URP eklemeli UVsolma.|
|Fener.controller,FenerDonus.anim,Karartma.anim|AnimatorController/AnimationUtility;Yandi bool;8s doğrusal4anahtar,.5s geçiş.|
|Stars.asset|Seed142107,180 düşük maliyetli quad;3400m yarıçap.|
|BridgeStone,Cliff,LighthouseLens,Stars,Tracer materyalleri|UnityURP Lit/Unlit +kod renkleri;harici doku yok.|
|NightVolume.asset|Yerel URP17.3profil;Bloom,ColorAdjustments,Vignette,FilmGrain.|
|NightTracer.prefab|Projedeki gerçek Mermi prefabından ayrıH7 varyantı;TrailRenderer.22s.|

Köprü tozu ve su PS üreticisi Rota7SanatEfekt.cs;mevcut Rota5/VFX/SmokeAlpha.mat yeniden kullanılır. Önceki Hurricane/kokpit/VFX kaynak kayıtları Assets/Belgeler/ASSET-LISANS.md veHURRICANE_OZGUN_MODEL.md içinde;bilinmeyen harici lisans geçmişi burada onaylanmaz.
Model öğretmenin özgün Hurricane dosyası olarak sunulmaz. Yeni kaynaklar yerel kod üretimidir; harici lisans/üretici geçmişi uydurulmadı.
