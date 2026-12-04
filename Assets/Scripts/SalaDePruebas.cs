using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// SOLO PARA PROBAR. Ponelo en la raíz de una sala armada a mano en la escena: al dar Play hace
/// spawnear todos los PuntoSpawnItem que tenga adentro (también los de los prefabs que pongas ahí),
/// con las mismas reglas que el mundo generado. Así acomodás los puntos y ves qué sale sin salir a
/// buscarlo. Con la tecla se borra lo que salió y se vuelve a tirar.
/// </summary>
public class SalaDePruebas : MonoBehaviour
{
    [Tooltip("ON = cada Play (y cada vez que apretás la tecla) sale distinto. OFF = siempre la Semilla Fija.")]
    public bool semillaAleatoria = true;
    public int semillaFija = 1;
    [Tooltip("Borra lo que salió y vuelve a tirar los dados.")]
    public KeyCode teclaVolverATirar = KeyCode.F7;

    private readonly List<GameObject> spawneados = new List<GameObject>();
    private PuntoSpawnItem[] puntos;

    void Start()
    {
        // Se guardan ANTES de tirar: al resolverse, cada punto se apaga.
        puntos = GetComponentsInChildren<PuntoSpawnItem>(false); // solo los prendidos: los que apagaste a mano quedan apagados
        Tirar();
    }

    void Update()
    {
        if (Input.GetKeyDown(teclaVolverATirar)) Tirar();
    }

    private void Tirar()
    {
        WorldGenerator wg = WorldGenerator.Instance != null ? WorldGenerator.Instance : FindFirstObjectByType<WorldGenerator>();
        if (wg == null) { Debug.LogWarning("[SalaDePruebas] No hay WorldGenerator en la escena: es el que sabe resolver los puntos.", this); return; }

        foreach (GameObject go in spawneados) if (go != null) Destroy(go);
        spawneados.Clear();
        foreach (PuntoSpawnItem p in puntos) if (p != null) p.gameObject.SetActive(true);

        int semilla = semillaAleatoria ? Random.Range(int.MinValue, int.MaxValue) : semillaFija;
        spawneados.AddRange(wg.SpawnearPuntosDePrueba(gameObject, semilla));
        Debug.Log($"[SalaDePruebas] {spawneados.Count} objetos spawneados ({puntos.Length} puntos, semilla {semilla}). [{teclaVolverATirar}] para volver a tirar.", this);
    }
}
