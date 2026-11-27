using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// SOLO DEBUG. Dibuja en el Game los NODOS COLGANTES que calcula WorldGenerator.NodosDeIsla para
/// la isla donde está la cámara: cubo amarillo = centro del nodo; barra verde = rama al mismo
/// nivel; naranja = tramo a 45°; celeste = bajada vertical del zigzag; roja =
/// rama rota (cortada en el aire); cubo blanco = punta de llegada. Se redibuja al cambiar de isla.
/// Lo agrega solo el WorldGenerator; se apaga con su toggle dibujarPuentesIsla.
/// </summary>
public class DebugPuentesIsla : MonoBehaviour
{
    private static readonly Color ColorNivel = new Color(0.25f, 1f, 0.3f);
    private static readonly Color ColorDesnivel = new Color(1f, 0.55f, 0.1f);
    private static readonly Color ColorRota = new Color(1f, 0.15f, 0.15f);
    private static readonly Color ColorVertical = new Color(0.1f, 0.8f, 1f);
    private static readonly Color ColorCentro = new Color(1f, 0.9f, 0.1f);
    private static readonly Color ColorPunta = Color.white;

    private WorldGenerator wg;
    private readonly List<GameObject> marcas = new List<GameObject>();
    private Vector3Int regionDibujada;
    private bool hayDibujo;
    private Material material;

    void Awake() => wg = GetComponent<WorldGenerator>();

    void Update()
    {
        Camera cam = Camera.main;
        if (wg == null || cam == null || !wg.dibujarPuentesIsla) { Limpiar(); return; }

        Vector3Int region = wg.RegionDeMundo(cam.transform.position);
        if (hayDibujo && region == regionDibujada) return;

        Limpiar();
        regionDibujada = region;
        hayDibujo = true;

        List<WorldGenerator.NodoIsla> nodos = wg.NodosDeIsla(region);
        const float alto = 1.5f; // un poco sobre el piso, para que se vea
        var resumen = new List<string>();
        foreach (WorldGenerator.NodoIsla n in nodos)
        {
            Vector3 centro = wg.CeldaACentroMundoPiso(n.centro) + Vector3.up * alto;
            Crear(centro, Vector3.one * 6f, Quaternion.identity, ColorCentro, $"Nodo {n.centro}");

            int rotas = 0;
            foreach (WorldGenerator.RamaNodo r in n.ramas)
            {
                if (r.rota)
                {
                    rotas++;
                    Barra(centro, wg.CeldaACentroMundoPiso(r.fin) + Vector3.up * alto, ColorRota, $"Rama rota {n.centro} → {r.fin}");
                    continue;
                }

                // Recorrido por tramos: plano (verde), 45° (naranja) o vertical del zigzag (celeste).
                List<Vector3Int> pts = wg.RecorridoRama(n.centro, r);
                for (int i = 1; i < pts.Count; i++)
                {
                    Vector3Int a = pts[i - 1], b = pts[i];
                    bool vertical = a.x == b.x && a.z == b.z;
                    bool diagonal = !vertical && a.y != b.y;
                    Color col = vertical ? ColorVertical : diagonal ? ColorDesnivel : ColorNivel;
                    string tipo = vertical ? "Vertical" : diagonal ? "45°" : "Plano";
                    Barra(wg.CeldaACentroMundoPiso(a) + Vector3.up * alto, wg.CeldaACentroMundoPiso(b) + Vector3.up * alto, col,
                          $"{tipo} {a} → {b}{(r.zigzag ? " (zigzag)" : "")}");
                }
                Vector3 punta = wg.CeldaACentroMundoPiso(r.fin) + Vector3.up * alto;
                Crear(punta, Vector3.one * 4f, Quaternion.identity, ColorPunta, $"Punta {r.fin}");
            }
            resumen.Add($"{n.centro}: {n.completas} ramas{(rotas > 0 ? $" + {rotas} rotas" : "")}, a pie ~{n.caminoCeldas} celdas");
        }

        string detalle = resumen.Count > 0 ? " · " + string.Join(" | ", resumen) : "";
        Debug.Log($"[Puentes] isla {region}: {nodos.Count} nodos{detalle}\n    {wg.DiagnosticoPuentesIsla(region)}");
    }

    private void Barra(Vector3 a, Vector3 b, Color color, string nombre)
    {
        Vector3 eje = b - a;
        if (eje.sqrMagnitude < 0.01f) return;
        Crear((a + b) * 0.5f, new Vector3(3f, 0.8f, eje.magnitude), Quaternion.LookRotation(eje, Mathf.Abs(eje.normalized.y) > 0.99f ? Vector3.forward : Vector3.up), color, nombre);
    }

    private void Crear(Vector3 pos, Vector3 escala, Quaternion rot, Color color, string nombre)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(go.GetComponent<Collider>());
        go.name = nombre;
        go.transform.SetPositionAndRotation(pos, rot);
        go.transform.localScale = escala;

        Renderer r = go.GetComponent<Renderer>();
        if (material == null)
        {
            Shader sh = Shader.Find("HDRP/Unlit") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            material = new Material(sh);
        }
        var bloque = new MaterialPropertyBlock();
        bloque.SetColor("_UnlitColor", color);
        bloque.SetColor("_BaseColor", color);
        bloque.SetColor("_Color", color);
        r.SetPropertyBlock(bloque);
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        marcas.Add(go);
    }

    private void Limpiar()
    {
        foreach (GameObject go in marcas) if (go != null) Destroy(go);
        marcas.Clear();
        hayDibujo = false;
    }

    void OnDisable() => Limpiar();
}
