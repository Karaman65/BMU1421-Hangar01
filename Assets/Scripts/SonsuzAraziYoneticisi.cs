using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public class SonsuzAraziYoneticisi : MonoBehaviour
{
    [Serializable] public class AraziTile { public Terrain terrain; public Vector2Int koordinat; }
    [Serializable] public class UfukTile { public MeshFilter filtre; public Vector2Int koordinat; }
    [SerializeField] private Transform ucak;
    [SerializeField, Min(100)] private float tileSize = 1200f;
    [SerializeField, Range(1, 1)] private int gridRadius = 1;
    [SerializeField] private Vector3 pistMerkezi;
    [SerializeField] private float zeminY;
    [SerializeField] private AraziTile[] tiles = Array.Empty<AraziTile>();
    [SerializeField] private UfukTile[] ufuk = Array.Empty<UfukTile>();
    [SerializeField] private int aktifTileSayisi;
    [SerializeField] private Vector2Int currentCenterTile;
    private bool hazir;
    private TerrainData[] kaynakVeriler;
    private Mesh[] kaynakMeshler;
    public int AktifTileSayisi => aktifTileSayisi;
    public Vector2Int CurrentCenterTile => currentCenterTile;
    public float TileSize => tileSize;
    public AraziTile[] Tiles => tiles;

    public void Kur(Transform hedef, Vector3 pist, float taban, AraziTile[] arazi, UfukTile[] uzak)
    {
        ucak = hedef; pistMerkezi = pist; zeminY = taban;
        tileSize = 1200f; gridRadius = 1; tiles = arazi; ufuk = uzak;
        Yenile(Koordinat(ucak.position), true);
    }
    private void Awake()
    {
        // Runtime streaming must never write into persistent TerrainData/mesh assets.
        kaynakVeriler = new TerrainData[tiles.Length];
        for (int i = 0; i < tiles.Length; i++)
        {
            var t = tiles[i].terrain;
            kaynakVeriler[i] = t.terrainData;
            t.terrainData = Instantiate(t.terrainData);
            t.GetComponent<TerrainCollider>().terrainData = t.terrainData;
        }
        kaynakMeshler = new Mesh[ufuk.Length];
        for (int i = 0; i < ufuk.Length; i++)
        {
            kaynakMeshler[i] = ufuk[i].filtre.sharedMesh;
            ufuk[i].filtre.sharedMesh = Instantiate(kaynakMeshler[i]);
        }
        if (ucak != null) Yenile(Koordinat(ucak.position), true);
    }
    private void Update()
    {
        if (ucak == null) return;
        Vector2Int merkez = Koordinat(ucak.position);
        if (!hazir || merkez != currentCenterTile) Yenile(merkez, false);
    }
    private Vector2Int Koordinat(Vector3 p) => new Vector2Int(Mathf.FloorToInt(p.x / tileSize), Mathf.FloorToInt(p.z / tileSize));
    public float Yukseklik(float x, float z)
    {
        float distance = Vector2.Distance(new Vector2(x, z), new Vector2(pistMerkezi.x, pistMerkezi.z));
        float blend = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(330, 570, distance));
        float noise = .72f * Mathf.PerlinNoise(x / 950f + 31, z / 950f + 67)
            + .28f * Mathf.PerlinNoise(x / 340f + 83, z / 340f + 19);
        return zeminY + blend * (20 + 195 * noise);
    }
    public void Yenile(Vector2Int merkez, bool hepsi)
    {
        var gereken = new HashSet<Vector2Int>();
        for (int z = -gridRadius; z <= gridRadius; z++)
            for (int x = -gridRadius; x <= gridRadius; x++) gereken.Add(merkez + new Vector2Int(x, z));
        var kullanilan = new HashSet<Vector2Int>();
        var bos = new Queue<AraziTile>();
        foreach (var tile in tiles)
            if (!hepsi && gereken.Contains(tile.koordinat) && kullanilan.Add(tile.koordinat)) { }
            else bos.Enqueue(tile);
        foreach (var coord in gereken)
            if (!kullanilan.Contains(coord)) AraziYaz(bos.Dequeue(), coord);
        foreach (var tile in tiles)
            tile.terrain.SetNeighbors(Bul(tile.koordinat + Vector2Int.left), Bul(tile.koordinat + Vector2Int.up),
                Bul(tile.koordinat + Vector2Int.right), Bul(tile.koordinat + Vector2Int.down));
        // Low-detail visual ring hides the closest 3x3 edge in atmospheric fog.
        var ring = new HashSet<Vector2Int>();
        for (int z = -2; z <= 2; z++) for (int x = -2; x <= 2; x++)
            if (Mathf.Abs(x) == 2 || Mathf.Abs(z) == 2) ring.Add(merkez + new Vector2Int(x, z));
        var retained = new HashSet<Vector2Int>();
        var free = new Queue<UfukTile>();
        foreach (var tile in ufuk)
            if (!hepsi && ring.Contains(tile.koordinat) && retained.Add(tile.koordinat)) { }
            else free.Enqueue(tile);
        foreach (var coord in ring) if (!retained.Contains(coord)) UfukYaz(free.Dequeue(), coord);
        currentCenterTile = merkez; aktifTileSayisi = tiles.Length; hazir = true;
    }
    private Terrain Bul(Vector2Int coord)
    {
        foreach (var tile in tiles) if (tile.koordinat == coord) return tile.terrain;
        return null;
    }
    private void AraziYaz(AraziTile tile, Vector2Int coord)
    {
        var data = tile.terrain.terrainData;
        int res = data.heightmapResolution;
        var heights = new float[res, res];
        float ox = coord.x * tileSize, oz = coord.y * tileSize;
        for (int z = 0; z < res; z++) for (int x = 0; x < res; x++)
            heights[z, x] = (Yukseklik(ox + x * tileSize / (res - 1), oz + z * tileSize / (res - 1)) - zeminY) / data.size.y;
        data.SetHeights(0, 0, heights);
        tile.terrain.transform.position = new Vector3(ox, zeminY, oz);
        tile.terrain.Flush(); tile.koordinat = coord;
    }
    private void UfukYaz(UfukTile tile, Vector2Int coord)
    {
        const int res = 33;
        var vertices = new List<Vector3>(); var uv = new List<Vector2>(); var indices = new List<int>();
        float ox = coord.x * tileSize, oz = coord.y * tileSize;
        for (int z = 0; z < res; z++) for (int x = 0; x < res; x++)
        {
            float px = x * tileSize / (res - 1), pz = z * tileSize / (res - 1);
            vertices.Add(new Vector3(px, Yukseklik(ox + px, oz + pz) - zeminY, pz));
            uv.Add(new Vector2((ox + px) / 40, (oz + pz) / 40));
            if (x < res - 1 && z < res - 1)
            {
                int a = z * res + x;
                indices.AddRange(new[] { a, a + res, a + 1, a + 1, a + res, a + res + 1 });
            }
        }
        // Downward skirts cover small near/far LOD interpolation differences.
        for (int edge = 0; edge < 4; edge++) for (int i = 0; i < res - 1; i++)
        {
            int a = edge == 0 ? i : edge == 1 ? (res - 1) * res + i : edge == 2 ? i * res : i * res + res - 1;
            int b = a + (edge < 2 ? 1 : res), v = vertices.Count;
            vertices.Add(vertices[a] - Vector3.up * 60); vertices.Add(vertices[b] - Vector3.up * 60);
            uv.Add(uv[a]); uv.Add(uv[b]);
            indices.AddRange(new[] { a, b, v, b, v + 1, v, a, v, b, b, v, v + 1 });
        }
        var mesh = tile.filtre.sharedMesh; mesh.Clear();
        mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetTriangles(indices, 0);
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        tile.filtre.transform.position = new Vector3(ox, zeminY, oz); tile.koordinat = coord;
    }
    private void OnDestroy()
    {
        if (kaynakVeriler != null) for (int i = 0; i < tiles.Length; i++)
        {
            var terrain = tiles[i].terrain; if (terrain == null) continue;
            var runtime = terrain.terrainData;
            terrain.terrainData = kaynakVeriler[i];
            terrain.GetComponent<TerrainCollider>().terrainData = kaynakVeriler[i];
            Destroy(runtime);
        }
        if (kaynakMeshler != null) for (int i = 0; i < ufuk.Length; i++)
        {
            var filter = ufuk[i].filtre; if (filter == null) continue;
            var runtime = filter.sharedMesh; filter.sharedMesh = kaynakMeshler[i]; Destroy(runtime);
        }
    }
}
