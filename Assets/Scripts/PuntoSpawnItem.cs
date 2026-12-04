using UnityEngine;

/// <summary>
/// Marcador para poner DENTRO de un prefab (mueble, estante, locker, etc.): define qué items
/// pueden aparecer en ese punto exacto. El WorldGenerator lo encuentra al instanciar el prefab
/// y hace el roll usando el Random.State YA SEMBRADO de la celda — así el resultado es
/// determinista por semilla, igual que el resto de la generación procedural.
///
/// Uso: agregá este componente a un GameObject hijo del prefab (donde querés que "aparezca" el
/// item), completá `itemsPosibles` con los prefabs candidatos y su probabilidad, y listo — no
/// hace falta tocar WorldGenerator.cs para cada mueble nuevo.
/// </summary>
public class PuntoSpawnItem : MonoBehaviour
{
    [System.Serializable]
    public class ItemPosible
    {
        public GameObject prefab;
        [Range(0f, 1f)] public float probabilidad = 0.5f;
    }

    [Tooltip("Items candidatos para este punto. Se evalúan en orden y el PRIMERO que pase su probabilidad es el elegido (no se acumulan varios).")]
    public ItemPosible[] itemsPosibles;

    [Range(0f, 1f)]
    [Tooltip("Probabilidad de que este punto genere ALGO. Si falla, el punto queda vacío aunque itemsPosibles tenga candidatos.")]
    public float probabilidadSpawn = 1f;

    [Header("Orientación (opcional)")]
    [Tooltip("El objeto que sale mira hacia el CENTRO del padre de este punto (ej. la silla hacia su mesa), ignorando la rotación del punto. Apagado = usa la rotación del punto, como siempre.")]
    public bool mirarAlCentro = false;
    [Tooltip("Solo con Mirar Al Centro. Corrección (grados) si el modelo no mira por su +Z: si quedan de espaldas a la mesa, poné 180.")]
    public float yawBase = 0f;
    [Tooltip("Solo con Mirar Al Centro. Giro extra al azar, hasta este ángulo para cada lado, DESPUÉS de apuntar al centro.")]
    [Range(0f, 45f)] public float giroAlAzar = 15f;
    [Tooltip("Giro al azar en Y (grados, para cada lado) sobre la rotación del punto. 180 = cualquier dirección. 0 = sale tal cual. Determinista por semilla. (Con Mirar Al Centro se usa Giro Al Azar en vez de esto.)")]
    [Range(0f, 180f)] public float giroLibreY = 0f;

    [Header("Piso (opcional)")]
    [Tooltip("ON = la BASE del objeto (lo más bajo de su malla) queda a la altura de este punto, sin importar dónde tenga el pivote el modelo. Poné el empty sobre el piso y el objeto queda apoyado: ni hundido ni flotando.")]
    public bool pegarAlPiso = false;

    [Header("Grupo Excluyente (opcional)")]
    [Tooltip("Vacío (default) = este punto es TOTALMENTE independiente de los demás.\n\nCada nombre es un LUGAR que el objeto ocupa. Un punto puede ocupar varios separados por comas: en el palet la caja grande pide 'E1, E2, E3, E4', el montón de tubos 'E1, E2' y cada barril el suyo ('E1'). Se evalúan de mayor a menor Prioridad (entre iguales, al azar): un punto solo tira sus dados si TODOS sus lugares siguen libres, y si spawnea los ocupa.")]
    public string grupoExclusivo = "";

    [Tooltip("Solo importa si tiene Grupo Excluyente. Mayor número = se evalúa ANTES. El objeto grande que quiere prioridad va con un número alto; los que ceden el lugar se quedan en 0.")]
    public int prioridad = 0;
}
