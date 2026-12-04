using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Física simple de "huesos con resorte" para faldas, capas, colas, etc. Ponelo en el personaje
/// (o en cualquier objeto) y arrastrá a "Raices" el PRIMER hueso de cada cadena (Falda_Adelante_1,
/// Falda_Atras_1, ...). Cada cadena sigue hacia abajo por sus hijos sola.
/// Los huesos se atrasan cuando el personaje se mueve o gira y vuelven a su pose con rebote.
/// Las esferas de "Colisionadores" (ej. los muslos) empujan la falda para que no la atraviesen.
/// </summary>
[DefaultExecutionOrder(1000)] // después del Animator
public class FaldaFisica : MonoBehaviour
{
    [Tooltip("Primer hueso de cada cadena (el pegado a Hips).")]
    public Transform[] raices;

    [Header("Resorte")]
    [Range(0f, 1f)] [Tooltip("Cuánto vuelve a su pose. Alto = tieso. Bajo = suelto.")]
    public float rigidez = 0.15f;
    [Range(0f, 1f)] [Tooltip("Cuánto frena el movimiento. Alto = sin rebote.")]
    public float amortiguacion = 0.2f;
    [Tooltip("Gravedad extra (m/s²). 0 = solo vuelve a su pose.")]
    public float gravedad = 2f;
    [Tooltip("Largo de la punta del último hueso (si no tiene hijo), en proporción a su padre.")]
    public float largoPuntaFinal = 0.8f;

    [Header("Colisión (opcional)")]
    [Tooltip("Huesos que empujan la falda, ej. LeftUpLeg, LeftLeg, RightUpLeg, RightLeg. Cada uno es una CÁPSULA desde el hueso hasta su primer hijo.")]
    public Transform[] colisionadores;
    [Tooltip("Radio de las cápsulas de colisión (m).")]
    public float radioColisionador = 0.12f;
    [Tooltip("Radio de cada punta de la falda (m).")]
    public float radioPunta = 0.03f;

    public bool dibujarGizmos = true;

    private class Nodo
    {
        public Transform hueso;
        public Quaternion rotLocalReposo;
        public Vector3 puntaLocal;   // punta en el espacio del hueso
        public float largo;
        public Vector3 actual, anterior;
    }

    private readonly List<Nodo> nodos = new List<Nodo>();

    void Start() => Armar();

    [ContextMenu("Rearmar")]
    public void Armar()
    {
        nodos.Clear();
        if (raices == null) return;
        foreach (Transform raiz in raices)
        {
            Transform t = raiz;
            Vector3 ultimaPuntaLocal = Vector3.down * 0.1f;
            while (t != null)
            {
                Transform hijo = t.childCount > 0 ? t.GetChild(0) : null;
                Vector3 puntaLocal = hijo != null ? hijo.localPosition : ultimaPuntaLocal * largoPuntaFinal;
                if (puntaLocal.sqrMagnitude < 1e-8f) break;
                Vector3 mundo = t.TransformPoint(puntaLocal);
                nodos.Add(new Nodo
                {
                    hueso = t,
                    rotLocalReposo = t.localRotation,
                    puntaLocal = puntaLocal,
                    largo = (mundo - t.position).magnitude,
                    actual = mundo,
                    anterior = mundo,
                });
                ultimaPuntaLocal = puntaLocal;
                t = hijo;
            }
        }
    }

    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
        if (dt <= 0f) return;

        foreach (Nodo n in nodos)
        {
            if (n.hueso == null) continue;
            n.hueso.localRotation = n.rotLocalReposo; // pose de reposo (o la que dejó el Animator)
            Vector3 origen = n.hueso.position;
            Vector3 reposo = n.hueso.TransformPoint(n.puntaLocal);

            // Teletransporte o salto enorme: no arrastrar la falda por todo el mapa.
            if ((n.actual - reposo).sqrMagnitude > n.largo * n.largo * 25f) { n.actual = n.anterior = reposo; }

            Vector3 vel = (n.actual - n.anterior) * (1f - amortiguacion);
            Vector3 sig = n.actual + vel
                        + (reposo - n.actual) * rigidez
                        + Vector3.down * gravedad * dt * dt;

            // Colisiones con cápsulas (muslos/piernas).
            if (colisionadores != null)
                foreach (Transform c in colisionadores)
                {
                    if (c == null) continue;
                    Vector3 a = c.position;
                    Vector3 b = c.childCount > 0 ? c.GetChild(0).position : a;
                    Vector3 p = PuntoMasCercano(a, b, sig);
                    float r = radioColisionador + radioPunta;
                    Vector3 d = sig - p;
                    if (d.sqrMagnitude < r * r && d.sqrMagnitude > 1e-8f) sig = p + d.normalized * r;
                }

            // Mantener el largo del hueso.
            Vector3 dir = sig - origen;
            if (dir.sqrMagnitude < 1e-8f) dir = reposo - origen;
            sig = origen + dir.normalized * n.largo;

            n.anterior = n.actual;
            n.actual = sig;

            n.hueso.rotation = Quaternion.FromToRotation(reposo - origen, sig - origen) * n.hueso.rotation;
        }
    }

    private static Vector3 PuntoMasCercano(Vector3 a, Vector3 b, Vector3 p)
    {
        Vector3 ab = b - a;
        float l = ab.sqrMagnitude;
        if (l < 1e-8f) return a;
        return a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / l);
    }

    void OnDrawGizmosSelected()
    {
        if (!dibujarGizmos || colisionadores == null) return;
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
        foreach (Transform c in colisionadores)
        {
            if (c == null) continue;
            Vector3 b = c.childCount > 0 ? c.GetChild(0).position : c.position;
            Gizmos.DrawWireSphere(c.position, radioColisionador);
            Gizmos.DrawWireSphere(b, radioColisionador);
            Gizmos.DrawLine(c.position, b);
        }
    }
}
