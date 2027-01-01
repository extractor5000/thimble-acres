using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World.Makett
{
    /// <summary>
    /// Procedurális makett-generátorok (MakettHouses, MakettFlora, MakettEntities, MakettCraft)
    /// 100%-ban C# kódból, külső 3D assetek nélkül (PLAN 2.3).
    /// </summary>
    public static class MakettHouses
    {
        public static GameObject EpitsEpulet(
            WorldResourcePool pool,
            Material litMat,
            FarmMap map,
            string nev,
            CsempePoz poz,
            int szelesseg,
            int melyseg,
            Color falSzin,
            Color tetoSzin,
            float falMagassag)
        {
            VilagPoz kp = poz.VilagKozepe;
            float cx = (float)kp.X + (szelesseg - 1) * 0.5f;
            float cz = (float)kp.Z + (melyseg - 1) * 0.5f;
            float cy = (float)map.Magassag(cx, cz);

            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            float w = szelesseg * 0.88f;
            float d = melyseg * 0.88f;

            // Alapzat + fal + nyeregtető
            mb.AddBox(new Vector3(0f, 0.08f, 0f), new Vector3(w + 0.14f, 0.16f, d + 0.14f), new Color(0.45f, 0.43f, 0.40f));
            mb.AddBox(new Vector3(0f, 0.16f + falMagassag * 0.5f, 0f), new Vector3(w, falMagassag, d), falSzin);
            mb.AddPrismRoof(new Vector3(0f, 0.16f + falMagassag, 0f), w + 0.24f, d + 0.20f, falMagassag * 0.55f, tetoSzin);

            GameObject go = new GameObject(nev);
            go.transform.position = new Vector3(cx, cy, cz);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mf.sharedMesh = pool.RegisztralMesh(mb.ToMesh($"Makett_{nev}"));
            mr.sharedMaterial = litMat;
            return go;
        }
    }

    public static class MakettFlora
    {
        public static GameObject EpitsFa(WorldResourcePool pool, Material foliageMat, Vector3 poz, Evszak evszak, float sk)
        {
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            Color torzs = new Color(0.40f, 0.27f, 0.16f);
            Color lomb = ArtDirection.LombSzin(evszak);

            mb.AddCylinder(Vector3.zero, 0.09f * sk, 0.55f * sk, 6, torzs);
            mb.AddCone(new Vector3(0f, 0.45f * sk, 0f), 0.48f * sk, 0.85f * sk, 7, lomb);
            mb.AddCone(new Vector3(0f, 0.90f * sk, 0f), 0.36f * sk, 0.65f * sk, 7, Color.Lerp(lomb, Color.white, 0.08f));

            GameObject go = new GameObject("Fa");
            go.transform.position = poz;
            MeshFilter mf = go.AddComponent<MeshFilter>();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mf.sharedMesh = pool.RegisztralMesh(mb.ToMesh("Makett_Fa"));
            mr.sharedMaterial = foliageMat;
            return go;
        }
    }

    public static class MakettEntities
    {
        public static GameObject EpitsGep(WorldResourcePool pool, Material litMat, GepTipus tipus, Vector3 poz)
        {
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            Color test = tipus == GepTipus.Kombajn ? new Color(0.84f, 0.62f, 0.12f) : new Color(0.76f, 0.18f, 0.14f);
            Color kabin = new Color(0.22f, 0.26f, 0.30f);
            Color kerek = new Color(0.14f, 0.14f, 0.14f);

            mb.AddBox(new Vector3(0f, 0.28f, 0f), new Vector3(0.46f, 0.28f, 0.72f), test);
            mb.AddBox(new Vector3(0f, 0.54f, -0.08f), new Vector3(0.36f, 0.28f, 0.34f), kabin);
            mb.AddBox(new Vector3(-0.26f, 0.16f,  0.22f), new Vector3(0.10f, 0.22f, 0.22f), kerek);
            mb.AddBox(new Vector3( 0.26f, 0.16f,  0.22f), new Vector3(0.10f, 0.22f, 0.22f), kerek);
            mb.AddBox(new Vector3(-0.28f, 0.20f, -0.20f), new Vector3(0.12f, 0.30f, 0.30f), kerek);
            mb.AddBox(new Vector3( 0.28f, 0.20f, -0.20f), new Vector3(0.12f, 0.30f, 0.30f), kerek);

            GameObject go = new GameObject($"Gep_{tipus}");
            go.transform.position = poz;
            MeshFilter mf = go.AddComponent<MeshFilter>();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mf.sharedMesh = pool.RegisztralMesh(mb.ToMesh($"Makett_{tipus}"));
            mr.sharedMaterial = litMat;
            return go;
        }
    }

    public static class MakettCraft
    {
        public static GameObject EpitsMuhely(WorldResourcePool pool, Material litMat, FarmMap map, string nev, CsempePoz poz)
        {
            return MakettHouses.EpitsEpulet(
                pool,
                litMat,
                map,
                nev,
                poz,
                2,
                2,
                new Color(0.76f, 0.66f, 0.52f),
                new Color(0.50f, 0.26f, 0.16f),
                1.0f);
        }
    }
}
