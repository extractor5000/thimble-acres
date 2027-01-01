using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Központi procedurális Mesh-építő Unity balkezes koordináta-rendszerhez
    /// (vertex pozíció, normál, Color32 vertex color, UV, helyes winding order — PLAN 2.1).
    /// </summary>
    public sealed class ProceduralMeshBuilder
    {
        private readonly List<Vector3> _verts = new List<Vector3>(256);
        private readonly List<Color32> _colors = new List<Color32>(256);
        private readonly List<Vector2> _uvs = new List<Vector2>(256);
        private readonly List<int> _tris = new List<int>(512);

        public void Clear()
        {
            _verts.Clear();
            _colors.Clear();
            _uvs.Clear();
            _tris.Clear();
        }

        public void AddTriangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            AddTriangle(a, b, c, color, color, color);
        }

        public void AddTriangle(Vector3 a, Vector3 b, Vector3 c, Color ca, Color cb, Color cc)
        {
            int idx = _verts.Count;
            _verts.Add(a);
            _verts.Add(b);
            _verts.Add(c);
            _colors.Add(ca);
            _colors.Add(cb);
            _colors.Add(cc);
            _uvs.Add(Vector2.zero);
            _uvs.Add(Vector2.right);
            _uvs.Add(Vector2.up);
            // Unity balkezes CW winding: (a, c, b) ha a bemenet jobbkezes CCW volt,
            // vagy direkt (a, b, c) ha a hívó CW-t ad meg.
            _tris.Add(idx);
            _tris.Add(idx + 1);
            _tris.Add(idx + 2);
        }

        public void AddQuad(Vector3 bl, Vector3 br, Vector3 tr, Vector3 tl, Color cbl, Color cbr, Color ctr, Color ctl)
        {
            AddTriangle(bl, tl, tr, cbl, ctl, ctr);
            AddTriangle(bl, tr, br, cbl, ctr, cbr);
        }

        public void AddQuad(Vector3 bl, Vector3 br, Vector3 tr, Vector3 tl, Color color)
        {
            AddQuad(bl, br, tr, tl, color, color, color, color);
        }

        public void AddBox(Vector3 center, Vector3 size, Color color)
        {
            Vector3 h = size * 0.5f;
            Vector3 p000 = center + new Vector3(-h.x, -h.y, -h.z);
            Vector3 p100 = center + new Vector3( h.x, -h.y, -h.z);
            Vector3 p110 = center + new Vector3( h.x,  h.y, -h.z);
            Vector3 p010 = center + new Vector3(-h.x,  h.y, -h.z);
            Vector3 p001 = center + new Vector3(-h.x, -h.y,  h.z);
            Vector3 p101 = center + new Vector3( h.x, -h.y,  h.z);
            Vector3 p111 = center + new Vector3( h.x,  h.y,  h.z);
            Vector3 p011 = center + new Vector3(-h.x,  h.y,  h.z);

            AddQuad(p000, p100, p110, p010, color); // Front (-Z)
            AddQuad(p101, p001, p011, p111, color); // Back (+Z)
            AddQuad(p001, p000, p010, p011, color); // Left (-X)
            AddQuad(p100, p101, p111, p110, color); // Right (+X)
            AddQuad(p010, p110, p111, p011, color); // Top (+Y)
            AddQuad(p001, p101, p100, p000, color); // Bottom (-Y)
        }

        public void AddPrismRoof(Vector3 baseCenter, float width, float depth, float height, Color color)
        {
            float hw = width * 0.5f;
            float hd = depth * 0.5f;
            Vector3 fl = baseCenter + new Vector3(-hw, 0f, -hd);
            Vector3 fr = baseCenter + new Vector3( hw, 0f, -hd);
            Vector3 bl = baseCenter + new Vector3(-hw, 0f,  hd);
            Vector3 br = baseCenter + new Vector3( hw, 0f,  hd);
            Vector3 rf = baseCenter + new Vector3(0f, height, -hd);
            Vector3 rb = baseCenter + new Vector3(0f, height,  hd);

            AddQuad(bl, fl, rf, rb, color); // Left slope
            AddQuad(fr, br, rb, rf, color); // Right slope
            AddTriangle(fl, rf, fr, color); // Front gable
            AddTriangle(br, rb, bl, color); // Back gable
        }

        public void AddCone(Vector3 baseCenter, float radius, float height, int segments, Color color)
        {
            Vector3 apex = baseCenter + Vector3.up * height;
            float step = Mathf.PI * 2f / segments;
            for (int i = 0; i < segments; i++)
            {
                float a0 = i * step;
                float a1 = (i + 1) * step;
                Vector3 p0 = baseCenter + new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
                Vector3 p1 = baseCenter + new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
                AddTriangle(p1, apex, p0, color);
            }
        }

        public void AddCylinder(Vector3 baseCenter, float radius, float height, int segments, Color color)
        {
            float step = Mathf.PI * 2f / segments;
            for (int i = 0; i < segments; i++)
            {
                float a0 = i * step;
                float a1 = (i + 1) * step;
                Vector3 b0 = baseCenter + new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
                Vector3 b1 = baseCenter + new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
                Vector3 t0 = b0 + Vector3.up * height;
                Vector3 t1 = b1 + Vector3.up * height;
                AddQuad(b1, b0, t0, t1, color);
            }
        }

        public Mesh ToMesh(string name = "ProceduralMesh")
        {
            Mesh mesh = new Mesh { name = name };
            if (_verts.Count > 65535)
            {
                mesh.indexFormat = IndexFormat.UInt32;
            }

            mesh.SetVertices(_verts);
            mesh.SetColors(_colors);
            mesh.SetUVs(0, _uvs);
            mesh.SetTriangles(_tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
