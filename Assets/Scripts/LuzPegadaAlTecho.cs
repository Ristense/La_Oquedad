using System.Collections;
using UnityEngine;

/// <summary>
/// Cuelga una luz del techo REAL del pasillo. Lo agrega el WorldGenerator a cada luz de techo:
/// cuando la celda se activa, tira un raycast hacia arriba desde el medio del pasillo y mueve la
/// luz para que la PUNTA de arriba de su modelo toque el techo con el que chocó. Así da igual dónde
/// tenga el pivote el prefab y da igual la forma del techo (plano, aristas curvas, sacado alto).
///
/// Se hace al activarse y no al generar porque al generar las paredes y techos de la celda están
/// desactivados (los prende la burbuja) y un raycast no choca con colliders apagados.
/// </summary>
public class LuzPegadaAlTecho : MonoBehaviour
{
    [Tooltip("Altura (Y de mundo) desde donde se busca el techo hacia arriba: dentro del pasillo, por debajo del techo.")]
    public float alturaDesde;
    [Tooltip("Altura (Y de mundo) hasta donde se busca. Si no hay techo antes, la luz se queda donde la puso el generador.")]
    public float alturaHasta;
    [Tooltip("Capas que cuentan como techo.")]
    public LayerMask capasTecho = ~0;

    // Hay celdas vecinas (el techo de un sacado alto es de la celda de arriba) que la burbuja puede
    // prender unos frames después: se reintenta un rato antes de rendirse.
    private const int Intentos = 30;

    private IEnumerator Start()
    {
        for (int i = 0; i < Intentos; i++)
        {
            yield return new WaitForFixedUpdate();
            if (Pegar()) yield break;
        }
    }

    private bool Pegar()
    {
        Vector3 p = transform.position;
        Vector3 desde = new Vector3(p.x, alturaDesde, p.z);
        float distancia = alturaHasta - alturaDesde;
        if (distancia <= 0f) return false;

        // El más cercano que sea "techo": se ignoran triggers, objetos sueltos con Rigidbody
        // (barriles, items) y la propia luz.
        RaycastHit[] hits = Physics.RaycastAll(desde, Vector3.up, distancia, capasTecho, QueryTriggerInteraction.Ignore);
        float masCerca = float.MaxValue;
        foreach (RaycastHit h in hits)
        {
            if (h.rigidbody != null) continue;
            if (h.collider.transform.IsChildOf(transform)) continue;
            if (h.distance < masCerca) masCerca = h.distance;
        }
        if (masCerca == float.MaxValue) return false;

        // Cuánto sobresale el modelo por encima de su pivote (con pivote en la base, todo el largo).
        float arribaDelPivote = 0f;
        bool hayRenderer = false;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            float alto = r.bounds.max.y - p.y;
            if (!hayRenderer || alto > arribaDelPivote) arribaDelPivote = alto;
            hayRenderer = true;
        }

        float techoY = desde.y + masCerca;
        transform.position = new Vector3(p.x, techoY - arribaDelPivote, p.z);
        return true;
    }
}
