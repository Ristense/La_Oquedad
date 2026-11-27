using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    [Tooltip("Probabilidad de que aparezca un objeto (0 a 1). Ejemplo: 0.2 es 20%.")]
    [Range(0f, 1f)]
    public float probabilidadSpawn = 0.2f;

    [Tooltip("Lista de prefabs que pueden aparecer aquí (tuberías, chatarra, etc).")]
    public GameObject[] itemsPosibles;

    [Tooltip("ON = el objeto toma la rotación de este empty (sumada a la rotación propia del prefab). OFF = sale con la rotación del prefab tal cual, sin importar cómo esté girado el empty.")]
    public bool seguirRotacion = true;

    void Start()
    {
        // Generar una semilla única basada en la posición física en el mundo para evitar que todos los spawners
        // elijan el mismo item y para que el loot sea persistente si el chunk se recarga.
        // OJO: antes se multiplicaba la posición en float y se redondeaba. Con coordenadas de más de
        // ~30 m el resultado se pasaba del rango de int y TODOS los spawners quedaban con la misma
        // semilla: o salían todos, o no salía ninguno (semilla 7 = ninguno). Ahora se redondea primero
        // (a decímetros) y el hash se hace en enteros, donde el desborde solo mezcla los bits.
        Vector3 p = transform.position;
        int seed;
        unchecked
        {
            seed = Mathf.RoundToInt(p.x * 10f) * 73856093
                 ^ Mathf.RoundToInt(p.y * 10f) * 19349663
                 ^ Mathf.RoundToInt(p.z * 10f) * 83492791;
        }
        Random.State estadoViejo = Random.state;
        Random.InitState(seed);

        // 1. Tirar los dados para ver si tenemos suerte
        GameObject prefabElegido = null;
        if (Random.value <= probabilidadSpawn && itemsPosibles != null && itemsPosibles.Length > 0)
            // 2. Elegir un prefab aleatorio de la lista
            prefabElegido = itemsPosibles[Random.Range(0, itemsPosibles.Length)];

        if (prefabElegido == null && itemsPosibles != null && itemsPosibles.Length > 0 && System.Array.TrueForAll(itemsPosibles, x => x == null))
            Debug.LogWarning($"[ItemSpawner] '{name}' tiene la lista Items Posibles con casillas vacías (None): no puede spawnear nada.", this);

        if (prefabElegido != null)
        {
            // 3. Instanciar el item exactamente en la posición y rotación de este punto vacío
            // Lo hacemos hijo del mismo padre (la pared) para mantener todo ordenado
            Quaternion rot = seguirRotacion
                ? transform.rotation * prefabElegido.transform.rotation
                : prefabElegido.transform.rotation;
            Instantiate(prefabElegido, transform.position, rot, transform.parent);
        }

        // Restaurar el estado aleatorio global para no interferir con otros sistemas
        Random.state = estadoViejo;

        // 4. Autodestruir este script/GameObject vacío. 
        // Ya hizo su trabajo, así que lo borramos para que no consuma memoria.
        Destroy(gameObject);
    }
}
