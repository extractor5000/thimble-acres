using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World.Makett
{
    /// <summary>
    /// Részletgazdag, élethű procedurális makett-generátorok (ablakok, ajtók, keretek,
    /// tetőcserepek, kémény, rétegezett fák, részletes traktor) — 100%-ban C# kódból.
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
            float alapH = 0.18f;
            float tetoBaseY = alapH + falMagassag;
            float tetoH = falMagassag * 0.58f;

            // 1. Kő alapzat + lépcsőfok
            Color koSzin = new Color(0.46f, 0.44f, 0.41f);
            Color koSotet = new Color(0.36f, 0.34f, 0.32f);
            mb.AddBox(new Vector3(0f, alapH * 0.5f, 0f), new Vector3(w + 0.16f, alapH, d + 0.16f), koSzin);
            mb.AddBox(new Vector3(0f, 0.06f, -d * 0.5f - 0.14f), new Vector3(0.56f, 0.12f, 0.24f), koSotet);

            // 2. Fő falak + sarokgerendák
            mb.AddBox(new Vector3(0f, alapH + falMagassag * 0.5f, 0f), new Vector3(w, falMagassag, d), falSzin);
            Color gerenda = new Color(0.38f, 0.25f, 0.14f);
            float hw = w * 0.5f;
            float hd = d * 0.5f;
            mb.AddBox(new Vector3(-hw, alapH + falMagassag * 0.5f, -hd), new Vector3(0.08f, falMagassag, 0.08f), gerenda);
            mb.AddBox(new Vector3( hw, alapH + falMagassag * 0.5f, -hd), new Vector3(0.08f, falMagassag, 0.08f), gerenda);
            mb.AddBox(new Vector3(-hw, alapH + falMagassag * 0.5f,  hd), new Vector3(0.08f, falMagassag, 0.08f), gerenda);
            mb.AddBox(new Vector3( hw, alapH + falMagassag * 0.5f,  hd), new Vector3(0.08f, falMagassag, 0.08f), gerenda);

            // 3. Bejárati ajtó (elülső -Z falon): keret, falap, kilincs
            float ajtoH = Mathf.Min(0.72f, falMagassag * 0.68f);
            float ajtoW = 0.42f;
            float ajtoY = alapH + ajtoH * 0.5f;
            mb.AddBox(new Vector3(0f, ajtoY, -hd - 0.015f), new Vector3(ajtoW + 0.08f, ajtoH + 0.06f, 0.04f), gerenda);
            mb.AddBox(new Vector3(0f, ajtoY, -hd - 0.025f), new Vector3(ajtoW, ajtoH, 0.03f), new Color(0.48f, 0.30f, 0.16f));
            mb.AddBox(new Vector3(ajtoW * 0.32f, ajtoY - 0.02f, -hd - 0.045f), new Vector3(0.05f, 0.05f, 0.03f), new Color(0.85f, 0.72f, 0.25f));

            // 4. Ablakok (elöl az ajtó mellett + hátul + két oldalt): keret, üveg, párkány, osztóléc
            Color keretSzin = new Color(0.92f, 0.90f, 0.86f);
            Color uvegSzin = new Color(0.46f, 0.68f, 0.82f);
            Color spaletta = new Color(0.28f, 0.46f, 0.30f);
            float ablakY = alapH + falMagassag * 0.56f;

            void AddWindowZ(float wx, float wz, float dirZ)
            {
                mb.AddBox(new Vector3(wx, ablakY, wz + dirZ * 0.015f), new Vector3(0.38f, 0.38f, 0.04f), keretSzin);
                mb.AddBox(new Vector3(wx, ablakY, wz + dirZ * 0.028f), new Vector3(0.30f, 0.30f, 0.02f), uvegSzin);
                mb.AddBox(new Vector3(wx, ablakY, wz + dirZ * 0.036f), new Vector3(0.30f, 0.03f, 0.02f), keretSzin);
                mb.AddBox(new Vector3(wx, ablakY, wz + dirZ * 0.036f), new Vector3(0.03f, 0.30f, 0.02f), keretSzin);
                mb.AddBox(new Vector3(wx, ablakY - 0.20f, wz + dirZ * 0.035f), new Vector3(0.44f, 0.04f, 0.07f), gerenda);
                mb.AddBox(new Vector3(wx - 0.24f, ablakY, wz + dirZ * 0.02f), new Vector3(0.10f, 0.36f, 0.03f), spaletta);
                mb.AddBox(new Vector3(wx + 0.24f, ablakY, wz + dirZ * 0.02f), new Vector3(0.10f, 0.36f, 0.03f), spaletta);
            }

            void AddWindowX(float wx, float wz, float dirX)
            {
                mb.AddBox(new Vector3(wx + dirX * 0.015f, ablakY, wz), new Vector3(0.04f, 0.38f, 0.38f), keretSzin);
                mb.AddBox(new Vector3(wx + dirX * 0.028f, ablakY, wz), new Vector3(0.02f, 0.30f, 0.30f), uvegSzin);
                mb.AddBox(new Vector3(wx + dirX * 0.036f, ablakY, wz), new Vector3(0.02f, 0.03f, 0.30f), keretSzin);
                mb.AddBox(new Vector3(wx + dirX * 0.036f, ablakY, wz), new Vector3(0.02f, 0.30f, 0.03f), keretSzin);
                mb.AddBox(new Vector3(wx + dirX * 0.035f, ablakY - 0.20f, wz), new Vector3(0.07f, 0.04f, 0.44f), gerenda);
            }

            if (w >= 1.6f)
            {
                AddWindowZ(-w * 0.30f, -hd, -1f);
                AddWindowZ( w * 0.30f, -hd, -1f);
                AddWindowZ(-w * 0.26f,  hd,  1f);
                AddWindowZ( w * 0.26f,  hd,  1f);
            }
            else
            {
                AddWindowZ(0f, hd, 1f);
            }

            AddWindowX(-hw, 0f, -1f);
            AddWindowX( hw, 0f,  1f);

            // 5. Nyeregtető + rétegezett cserépsorok + gerinccserép
            float rw = w + 0.30f;
            float rd = d + 0.26f;
            mb.AddPrismRoof(new Vector3(0f, tetoBaseY, 0f), rw, rd, tetoH, tetoSzin);

            int sorok = 5;
            float halfRw = rw * 0.5f;
            for (int s = 0; s < sorok; s++)
            {
                float t0 = (float)s / sorok;
                float t1 = (float)(s + 1) / sorok;
                float tm = (t0 + t1) * 0.5f;
                float y = tetoBaseY + tm * tetoH + 0.025f;
                float xOff = (1f - tm) * halfRw;
                Color cserepSzin = (s % 2 == 0)
                    ? Color.Lerp(tetoSzin, Color.black, 0.12f)
                    : Color.Lerp(tetoSzin, new Color(0.95f, 0.65f, 0.35f), 0.12f);

                // Bal és jobb tetősík cserépsor-lépcsője
                mb.AddBox(new Vector3(-xOff, y, 0f), new Vector3(halfRw / sorok + 0.06f, 0.055f, rd + 0.03f), cserepSzin);
                mb.AddBox(new Vector3( xOff, y, 0f), new Vector3(halfRw / sorok + 0.06f, 0.055f, rd + 0.03f), cserepSzin);
            }

            // Gerinccserép a tető tetején
            mb.AddBox(new Vector3(0f, tetoBaseY + tetoH + 0.04f, 0f), new Vector3(0.14f, 0.09f, rd + 0.06f), Color.Lerp(tetoSzin, Color.black, 0.22f));

            // 6. Téglakémény (főépülethez / nagyobb házakhoz)
            if (falMagassag >= 1.1f)
            {
                Color tegla = new Color(0.58f, 0.26f, 0.20f);
                mb.AddBox(new Vector3(w * 0.22f, tetoBaseY + tetoH * 0.85f, d * 0.16f), new Vector3(0.24f, 0.62f, 0.24f), tegla);
                mb.AddBox(new Vector3(w * 0.22f, tetoBaseY + tetoH * 0.85f + 0.33f, d * 0.16f), new Vector3(0.30f, 0.06f, 0.30f), koSotet);
            }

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
            Color torzs = new Color(0.38f, 0.25f, 0.14f);
            Color lomb = ArtDirection.LombSzin(evszak);
            Color lombVilagos = Color.Lerp(lomb, new Color(0.95f, 0.96f, 0.78f), 0.14f);
            Color lombSotet = Color.Lerp(lomb, Color.black, 0.16f);

            // Gyökér + törzs
            mb.AddCylinder(Vector3.zero, 0.13f * sk, 0.16f * sk, 6, Color.Lerp(torzs, Color.black, 0.15f));
            mb.AddCylinder(new Vector3(0f, 0.14f * sk, 0f), 0.085f * sk, 0.52f * sk, 6, torzs);

            // 4 rétegezett, enyhén eltolt lombkorona-szint a természetes sziluettért
            mb.AddCone(new Vector3(0f, 0.46f * sk, 0f), 0.54f * sk, 0.65f * sk, 7, lombSotet);
            mb.AddCone(new Vector3(0.05f * sk, 0.76f * sk, -0.04f * sk), 0.45f * sk, 0.62f * sk, 7, lomb);
            mb.AddCone(new Vector3(-0.04f * sk, 1.06f * sk, 0.03f * sk), 0.34f * sk, 0.56f * sk, 7, lombVilagos);
            mb.AddCone(new Vector3(0f, 1.34f * sk, 0f), 0.20f * sk, 0.38f * sk, 6, lombVilagos);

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
            Color kabin = new Color(0.24f, 0.28f, 0.32f);
            Color uveg = new Color(0.55f, 0.78f, 0.90f);
            Color kerek = new Color(0.14f, 0.14f, 0.14f);
            Color felni = new Color(0.88f, 0.74f, 0.22f);

            // Alváz + motorháztető + kipufogó + fényszórók
            mb.AddBox(new Vector3(0f, 0.28f, 0f), new Vector3(0.46f, 0.28f, 0.74f), test);
            mb.AddCylinder(new Vector3(0.14f, 0.42f, 0.22f), 0.03f, 0.32f, 6, new Color(0.20f, 0.20f, 0.22f));
            mb.AddBox(new Vector3(-0.14f, 0.30f, 0.38f), new Vector3(0.08f, 0.08f, 0.04f), new Color(1.0f, 0.95f, 0.65f));
            mb.AddBox(new Vector3( 0.14f, 0.30f, 0.38f), new Vector3(0.08f, 0.08f, 0.04f), new Color(1.0f, 0.95f, 0.65f));

            // Kabin + ablaküveg + tető
            mb.AddBox(new Vector3(0f, 0.56f, -0.10f), new Vector3(0.38f, 0.30f, 0.36f), kabin);
            mb.AddBox(new Vector3(0f, 0.58f, -0.10f), new Vector3(0.40f, 0.18f, 0.30f), uveg);
            mb.AddBox(new Vector3(0f, 0.73f, -0.10f), new Vector3(0.42f, 0.05f, 0.40f), test);

            // Kerekek + felnik
            mb.AddBox(new Vector3(-0.26f, 0.16f,  0.22f), new Vector3(0.11f, 0.22f, 0.22f), kerek);
            mb.AddBox(new Vector3( 0.26f, 0.16f,  0.22f), new Vector3(0.11f, 0.22f, 0.22f), kerek);
            mb.AddBox(new Vector3(-0.28f, 0.20f, -0.20f), new Vector3(0.13f, 0.32f, 0.32f), kerek);
            mb.AddBox(new Vector3( 0.28f, 0.20f, -0.20f), new Vector3(0.13f, 0.32f, 0.32f), kerek);
            mb.AddBox(new Vector3(-0.35f, 0.20f, -0.20f), new Vector3(0.02f, 0.14f, 0.14f), felni);
            mb.AddBox(new Vector3( 0.35f, 0.20f, -0.20f), new Vector3(0.02f, 0.14f, 0.14f), felni);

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
