using System;
using ThimbleAcres.Sim;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ThimbleAcres.Unity.World
{
    /// <summary>Csempe-kijelölő sík-raycasttal és procedurális kijelölő-kerettel.</summary>
    public sealed class TilePicker : MonoBehaviour
    {
        public CsempePoz? AktualisCsempe { get; private set; }
        public event Action<CsempePoz> OnCsempeKattintas;

        private GameObject _keret;

        private void Awake()
        {
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            Color col = new Color(1.0f, 0.92f, 0.35f);
            mb.AddBox(new Vector3(0f, 0.06f, -0.47f), new Vector3(1.0f, 0.04f, 0.06f), col);
            mb.AddBox(new Vector3(0f, 0.06f,  0.47f), new Vector3(1.0f, 0.04f, 0.06f), col);
            mb.AddBox(new Vector3(-0.47f, 0.06f, 0f), new Vector3(0.06f, 0.04f, 0.94f), col);
            mb.AddBox(new Vector3( 0.47f, 0.06f, 0f), new Vector3(0.06f, 0.04f, 0.94f), col);

            _keret = new GameObject("TileSelectionFrame");
            _keret.transform.SetParent(transform, false);
            _keret.AddComponent<MeshFilter>().sharedMesh = mb.ToMesh("SelectionFrame");
            Shader sh = Shader.Find("ThimbleAcres/URP/VertexColorLit") ?? Shader.Find("Universal Render Pipeline/Lit");
            _keret.AddComponent<MeshRenderer>().sharedMaterial = new Material(sh);
            _keret.SetActive(false);
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Camera cam = Camera.main;
            if (mouse == null || cam == null) return;

            Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
            Plane ground = new Plane(Vector3.up, Vector3.zero);
            if (!ground.Raycast(ray, out float enter))
            {
                AktualisCsempe = null;
                _keret.SetActive(false);
                return;
            }

            Vector3 hit = ray.GetPoint(enter);
            int ci = Mathf.FloorToInt(hit.x + FarmMap.Fel);
            int cj = Mathf.FloorToInt(hit.z + FarmMap.Fel);
            CsempePoz poz = new CsempePoz(ci, cj);
            if (!poz.BelulVan)
            {
                AktualisCsempe = null;
                _keret.SetActive(false);
                return;
            }

            AktualisCsempe = poz;
            VilagPoz wp = poz.VilagKozepe;
            _keret.SetActive(true);
            _keret.transform.position = new Vector3((float)wp.X, 0.15f, (float)wp.Z);

            if (mouse.leftButton.wasPressedThisFrame)
            {
                OnCsempeKattintas?.Invoke(poz);
            }
        }
    }
}
