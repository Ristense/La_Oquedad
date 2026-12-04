using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WorldGenerator : MonoBehaviour
{
    public static WorldGenerator Instance { get; private set; }
    public bool MundoListo => mundoListo;

    [Header("Configuración Base")]
    public float cellSize = 20f; 
    
    [Header("Prefabs de Construcción")]
    public GameObject[] prefabsPared;

    public GameObject[] prefabsPiso; 
    public GameObject prefabPisoSeguro;

    [Header("Carteles de Coordenadas")]
    [Tooltip("Prefab del cartel de coordenadas que se instanciará en las paredes.")]
    public GameObject prefabCartelCoordenadas;
    [Range(0f, 1f)]
    [Tooltip("Probabilidad de que aparezca un cartel de coordenadas en una pared.")]
    public float probabilidadCartelCoordenadas = 0.25f;
    [Tooltip("Distancia desde la pared hacia el interior del pasillo/sala para evitar que el cartel quede dentro del modelo de pared.")]
    public float cartelCoordenadasOffset = 1.0f;
    [Tooltip("Separación mínima (en CELDAS) entre carteles de coordenadas.\n\nLa probabilidad sola no garantiza nada: dos celdas vecinas pueden sacar cara las dos y quedan dos carteles pared con pared. Esto los fuerza a una retícula, así que en un pasillo recto sale uno cada N celdas exacto.\n\n1 = sin separación (comportamiento viejo).\n\nOJO: la probabilidad se sigue aplicando ENCIMA de la retícula. Con separación 5 y probabilidad 0.25 solo 1 de cada 4 puntos permitidos recibe cartel, o sea uno cada ~20 celdas. Si ponés separación, probablemente quieras SUBIR la probabilidad (0.7-1.0) y dejar que la separación haga el trabajo de espaciar.")]
    [Min(1)]
    public int separacionCartelesCeldas = 5;
    [Tooltip("ON = el cartel con el NOMBRE DE LA SALA (el de la celda central) se pone SOLO en la cara NORTE, no en las 4. Así deja de ser decoración repetida y pasa a ser una brújula: si lo estás viendo, estás mirando al norte.\n\nNorte = +Z, la misma convención que usa DireccionCardinal para las pistas de los NPC ('hacia el NORESTE'), así que las dos cosas concuerdan.\n\nOFF = las 4 caras, como antes.")]
    public bool cartelSalaSoloAlNorte = true;
    [Header("Pilares Estructurales")]
    public GameObject[] prefabsPilaresGigantes;
    [Header("Paredes Exteriores")]
    [Tooltip("Prefabs de pared para la carcasa exterior del mapa.")]
    public GameObject[] prefabsParedExterior;
    [Tooltip("Prefabs de pared exterior final de grupo (más cortos, opcionales) para esquinas cerradas/cóncavas.")]
    public GameObject[] prefabsParedExteriorEnd;
    [Tooltip("Prefabs de pilares chicos que sostienen las paredes exteriores.")]
    public GameObject[] prefabsPilaresParedExterior;
    [Tooltip("Generar también estos pilares entre el pasillo y las placas de techo/piso exterior (mismo prefab, girado hacia la normal vertical).")]
    public bool pilaresEnTechoPisoExterior = true;
    [Tooltip("Prefabs de arista que conectan la pared exterior con el techo del pasillo (se elige uno al azar).")]
    public GameObject[] prefabsAristaExteriorTecho;
    [Tooltip("Prefabs de aristas de techo final de grupo (más cortos, opcionales) para esquinas cerradas/cóncavas.")]
    public GameObject[] prefabsAristaExteriorTechoEnd;
    [Tooltip("Prefabs de arista que conectan la pared exterior con el piso del pasillo (se elige uno al azar).")]
    public GameObject[] prefabsAristaExteriorPiso;
    [Tooltip("Prefabs de aristas de piso final de grupo (más cortos, opcionales) para esquinas cerradas/cóncavas.")]
    public GameObject[] prefabsAristaExteriorPisoEnd;
    [Tooltip("Prefabs de arista VERTICAL para las 4 esquinas exteriores de las salas. Modelar mirando hacia +Z con pivote en la base inferior centrado.")]
    public GameObject[] prefabsAristaExteriorVertical;
    [Tooltip("Activa la generación de aristas horizontales en las paredes exteriores de los pasillos.")]
    public bool generarAristasExteriores = true;
    [Tooltip("Probabilidad de generar aristas horizontales en los pasillos (0 a 1).")]
    [Range(0f, 1f)]
    public float probabilidadAristaExterior = 1f;
    [Tooltip("Activa la generación de aristas verticales en las 4 esquinas de las salas (tipo 1).")]
    public bool generarAristasVerticales = true;
    [Tooltip("Niveles ly dentro del macro chunk de sala en los que se generan las aristas verticales (default: 1 y 3 — los 2 pisos).")]
    public int[] nivelesAristasVerticales = new int[] { 1, 3 };
    [Tooltip("Offset adicional hacia afuera (en la diagonal) desde la esquina interior de la pared exterior.")]
    public float offsetAristaVertical = 0f;
    [Tooltip("Offset en Y para la arista vertical (sube/baja el prefab respecto al piso de la celda). Si el pivote del prefab está en su centro, dejá esto en cellSize/2 (ej. 10).")]
    public float offsetYAristaVertical = 10f;
    [Tooltip("Yaw base (grados). Default 0 asume prefab modelado para esquina NW. Ajustá en pasos de 90 si está modelado para otra.")]
    public float yawBaseAristaVertical = 0f;
    [Tooltip("Prefabs de vértices convexos exteriores de techo para conectar aristas horizontales en las esquinas superiores.")]
    public GameObject[] prefabsVerticeConvexo;
    [Tooltip("Prefabs de vértices convexos exteriores de piso (volteados) para conectar aristas en las esquinas inferiores.")]
    public GameObject[] prefabsVerticeConvexoPiso;
    [Tooltip("Yaw base para los vértices convexos exteriores (grados).")]
    public float yawBaseVerticeConvexo = 0f;



    [Tooltip("Probabilidad de generar una pared exterior en cada muro que lo permita (0 = apagado, 1 = siempre).")]
    [Range(0f, 1f)]
    public float probabilidadParedExterior = 0.18f;
    [Tooltip("Distancia desde la pared interior hacia afuera para colocar la pared exterior.")]
    public float paredExteriorOffset = 4f;

    [Header("Pisos Exteriores")]
    [Tooltip("Prefabs de piso para la cara exterior (debajo del suelo de los pasillos).")]
    public GameObject[] prefabsPisoExterior;
    [Tooltip("Probabilidad de generar un piso exterior (0 = apagado, 1 = siempre).")]
    [Range(0f, 1f)]
    public float probabilidadPisoExterior = 0.5f;

    [Header("Techos Exteriores")]
    [Tooltip("Prefabs de techo para la cara exterior (encima del techo de los pasillos, visible desde afuera/arriba de la mega-estructura).")]
    public GameObject[] prefabsTechoExterior;
    [Tooltip("Probabilidad de generar un techo exterior (0 = apagado, 1 = siempre).")]
    [Range(0f, 1f)]
    public float probabilidadTechoExterior = 0.5f;

    [Header("Navegación Vertical")]
    [Tooltip("LEGACY: solo se usa en Salas Chicas que NO tienen RoomData asignada. No tiene nada que ver con los pozos verticales — eso es prefabsCentroPozo.")]
    public GameObject[] prefabsEscaleras;

    [Tooltip("UN SOLO array para todos los objetos del POZO VERTICAL (tipo 6). Se sortea uno POR CELDA.\n\nCada prefab se comporta según tenga o no marcadores ParedPozo:\n· CON marcadores: declara qué lados necesitan pared. Se usa SOLO en celdas que tengan exactamente esas paredes, girado de a 90° para que calcen. Nunca se pone donde no calza.\n· SIN marcadores: genérico. Va en cualquier pozo con giro al azar (ver Paso Rotacion Pozo Grados). Es el respaldo cuando ningún prefab con marcadores calza.")]
    public GameObject[] prefabsCentroPozo;

    [Tooltip("Probabilidad de que una celda de pozo reciba objeto. Se tira POR CELDA: con 0.7 vas a ver columnas con huecos. 0 = apagado (ningún pozo lleva nada), 1 = todas las celdas llevan. OJO: el pozo central de cada isla es su esqueleto vertical — si acá poné un valor bajo, puede tocarte una isla sin forma de subir a pie y vas a depender del rapel/tirolina.")]
    [Range(0f, 1f)]
    public float probabilidadObjetoPozo = 0.75f;

    [Tooltip("Paso (en grados) del giro aleatorio de los objetos del pozo. SOLO gira en Y: nunca se inclinan.\n\n90 = cae encarado a una de las 4 paredes. Como el pozo es cuadrado, una escalera queda siempre apoyada contra un muro — desordenado pero coherente.\n\n0 = giro libre 360°, más caótico, pero una escalera puede quedar en diagonal sin apoyarse en nada.\n\nTambién sirven 180 (dos orientaciones) o 45 (ocho).")]
    public float pasoRotacionPozoGrados = 90f;

    [Header("Pozo: variantes según paredes alrededor")]
    [Tooltip("ON = los prefabs con marcadores ParedPozo se ubican según las paredes reales de cada celda (ver Prefabs Centro Pozo). OFF = todos se tratan como genéricos, con giro al azar.")]
    public bool pozoSegunParedes = true;
    [Tooltip("Log por cada celda de pozo: qué paredes detectó, qué declara el prefab elegido y con qué giro lo puso. Para comparar con lo que ves en pantalla.")]
    public bool logPozoParedes = false;

    [Header("Datos de Salas (Loot)")]
    [Tooltip("Se cargan automáticamente todos los RoomData en Resources/RoomData/ en Awake. Si dejás algo asignado a mano acá, se respeta y NO se sobreescribe.")]
    public RoomData[] salasGrandesPosibles;

    [Header("Secciones de Vivienda (agua / comida / batería / dormir)")]
    [Tooltip("Las secciones van en las 4 esquinas del 3x3, y cada esquina tiene 2 lados contra la masa sólida y 2 LIBRES (hacia las celdas de paso). Con esto activo cada sección se gira para mirar a uno de sus dos lados libres — cuál de los dos lo decide la semilla — y así queda de espaldas a una pared en vez de con la rotación fija de siempre, que a veces la dejaba mirando al muro.")]
    public bool orientarSeccionesALadoLibre = true;
    [Tooltip("Yaw base (grados) por si tus prefabs de sección están modelados mirando a otro eje que +Z. Ajustar en pasos de 90 (mismo criterio que yawBaseVerticeConvexo).")]
    public float yawBaseSeccion = 0f;

    private Dictionary<Vector3Int, NotaData> misionesPorCelda = new Dictionary<Vector3Int, NotaData>();

    // --- Misiones encadenadas (cadenas de notas) ---
    // celda destino → nota que la originó (al generar esa celda se spawnea la recompensa)
    private Dictionary<Vector3Int, NotaData> misionesEncadenadasPorCelda = new Dictionary<Vector3Int, NotaData>();
    // nota → su celda destino (para que la UI muestre las coordenadas)
    private Dictionary<NotaData, Vector3Int> destinoPorNota = new Dictionary<NotaData, Vector3Int>();

    [Header("Red de Viviendas (conexión narrativa entre viviendas)")]
    [Tooltip("NPC opcional (con componente NPCHabitante) que se instancia en el centro de la vivienda. Tiene prioridad sobre el cartel si están los dos asignados. Dejalo vacío si el NPC ya viene dentro del prefab de la sala.")]
    public GameObject prefabNPCHabitante;
    [Tooltip("Cartel opcional (con un TMP_Text hijo) que se instancia en la celda central de la vivienda mostrando hacia qué dirección 'creen' que está la otra vivienda que buscan. Se usa solo si NO hay NPC asignado.")]
    public GameObject prefabCartelBusquedaVivienda;
    [Tooltip("Radio de búsqueda en macro chunks (horizontal) donde cada vivienda puede 'creer' que está la vecina que le toca buscar.")]
    public int radioBusquedaViviendaMacros = 15;
    [Tooltip("Lo mismo pero en VERTICAL. Va aparte del horizontal porque el volumen crece al cubo: con un radio grande en los tres ejes la búsqueda se vuelve carísima y además te manda a viviendas absurdamente lejos.\n\n⚠️ Si es menor que radioVerticalIslaChunks.y * 2 + 1 se sube solo a ese valor (la altura de la isla más alta). Si es menor que la altura de una isla, las viviendas de tu propia isla quedan fuera de alcance y nadie tiene a quién buscar — separacionMinimaSalasChunks las empuja hacia arriba justamente porque a lo ancho no entran.")]
    public int radioYBusquedaViviendaMacros = 5;
    [Tooltip("Loguea un aviso cuando una vivienda NO encuentra pareja, con cuántas salas tipo 1 vio en el rango y cuántas descartó por ser cuartel. Es lo que distingue 'no hay salas cerca' de 'hay salas pero todas son cuartel'.")]
    public bool logBusquedaVivienda = true;
    [Tooltip("Altura sobre el PISO de la celda central a la que se coloca el NPC/cartel instanciado. 0 = parado en el piso (lo normal para un NPC). Subilo si usás un cartel colgado.")]
    public float alturaPistaVivienda = 0f;
    [Tooltip("Se cargan automáticamente todos los HabitanteData en Resources/NPCData/ en Awake. Cada vivienda recibe uno determinista por semilla, así su NPC tiene nombre y frases propias. Vacío = todos los NPC usan el texto genérico.")]
    public HabitanteData[] habitantesPosibles;

    // --- Red de viviendas (id natural = coordenada de macro chunk) ---
    // macro chunk de la vivienda → sus datos de instancia (petición/conexión).
    private Dictionary<Vector3Int, DatosVivienda> registroViviendas = new Dictionary<Vector3Int, DatosVivienda>();
    // macro chunk BUSCADO → LISTA de macro chunks que lo están buscando. Es lista (no un solo
    // valor) porque dos viviendas distintas pueden apuntar al mismo objetivo por casualidad —
    // con un solo valor, la segunda en registrarse pisaba el rastro de la primera y esa conexión
    // se perdía para siempre al hablarle al NPC del objetivo.
    private Dictionary<Vector3Int, List<Vector3Int>> viviendaBuscadaPor = new Dictionary<Vector3Int, List<Vector3Int>>();

    [Header("Luces de Techo")]
    [Tooltip("Activa la generación de luces en el techo de los pasillos")]
    public bool generarLucesTecho = true;
    [Tooltip("Array de prefabs de luces para el techo. Puedes tener: 1 luz, 2 luces, 3 luces, versiones parpadeantes, apagadas, etc.")]
    public GameObject[] prefabsLucesTecho;
    [Tooltip("Probabilidad de generar luces en el techo de un pasillo (0 a 1)")]
    [Range(0f, 1f)]
    public float probabilidadLuzTecho = 0.5f;
    [Tooltip("Capas con las que choca el raycast que cuelga cada luz del techo real del pasillo (LuzPegadaAlTecho). Everything sirve; si alguna luz se cuelga de algo que no es techo, sacá esa capa.")]
    public LayerMask capasTechoLuces = ~0;
    [Tooltip("Margen mínimo entre cada luz y la pared lateral (unidades). La separación se recorta para respetarlo, evitando que modelos grandes atraviesen la pared.")]
    public float luzTechoMargenPared = 2.0f;

    [Header("Carriles de Techo (reparto tubería / luces)")]
    [Tooltip("El techo del pasillo se divide en 3 CARRILES a lo ancho (izquierda / centro / derecha) y cada sistema reclama uno, para que nunca se superpongan.\n\nEste valor es la distancia del centro del pasillo a los carriles laterales. El carril del medio va en 0. Con 5.64 los carriles quedan donde ya estaban tus luces.\n\n⚠️ Se recorta igual por luzTechoMargenPared para no atravesar las paredes.")]
    public float separacionCarrilesTecho = 5.64f;
    [Tooltip("Si está tildado, cada corrida de tubería elige su carril por semilla (a veces izquierda, a veces centro, a veces derecha). Destildado = SIEMPRE por el carril del medio, que es el comportamiento actual.\n\nEl carril se decide con un hash sobre la coordenada PERPENDICULAR al recorrido, así toda la corrida usa el mismo — si se decidiera por celda, la tubería quedaría en zigzag.")]
    public bool tuberiaUsaCarrilAleatorio = false;


    [Header("Pasarelas Industriales")]
    [Tooltip("Prefabs de pasarela recta CON escalera (vertical/caracol). Van SOLO en los EXTREMOS de una corrida, como terminación alternativa a la tapa de fin — la escalera es el acceso a la pasarela. Nunca caen al medio del tramo (cortaban la línea de baranda y la hilera se veía picada).")]
    public GameObject[] prefabsPasarelaConEscalera;
    [Range(0f, 1f)]
    [Tooltip("Probabilidad de que un EXTREMO de corrida termine en escalera en vez de en tapa de fin. Se evalúa por extremo (una corrida puede tener escalera de un lado y tapa del otro, escalera en ambos, o tapa en ambos).")]
    public float probabilidadEscaleraExtremo = 0.35f;
    [Tooltip("Prefab de UN TRAMO de escalera, para bajar desde la pasarela con escalera hasta el piso del pasillo. Se APILA 1, 2 o 3 veces según a qué altura quedó la corrida.\n\nPor qué un solo prefab alcanza: las alturas posibles de pasarela son cellSize*0.25, *0.50 y *0.75 — o sea 1:2:3. Un tramo de un cuarto de celda las cubre las tres exacto, sin estirar (que separaría los peldaños) y sin modelar tres largos distintos.\n\nMODELADO: pivote en la BASE del tramo y centrado en X/Z (mismo criterio que los objetos de pozo). Se instancia con la misma rotación que la plataforma, así que queda encarado igual que la pasarela. Vacío = no se genera ninguna escalera de bajada (comportamiento viejo).")]
    public GameObject prefabTramoEscalera;
    [Tooltip("Alto real (en unidades) de tu tramo de escalera. Dejalo en 0 y lo calcula solo como cellSize * 0.25 — que es la medida que hace que la relación 1:2:3 calce perfecta. Solo tocalo si modelaste el tramo con otra altura y te quedan huecos o solapes entre tramos.")]
    public float alturaTramoEscalera = 0f;
    [Tooltip("Prefab de pasarela recta")]
    public GameObject prefabPasarelaRecta;

    [Space(4)]
    [Tooltip("El mismo prefab de extremo pero ESPEJADO A LO LARGO (la tapa en la punta contraria).\n\nPOR QUÉ HACE FALTA: hay DOS cosas que invierten la pieza — contra qué pared va (la rotación difiere 180°) y qué punta de la corrida es. Cuando se dan las dos a la vez se cancelan y sirve el prefab normal; cuando se da UNA SOLA, hace falta el espejo. Por eso sin esto acertaba en 2 de las 4 combinaciones.\n\nNo se puede resolver girando 180° en Y: eso también manda las barandas contra el muro.\n\nVacío = se usa siempre el prefab normal, y la tapa queda en la punta equivocada en la mitad de los extremos.")]
    public GameObject prefabPasarelaFinInvertida;

    [Tooltip("Lo mismo que prefabPasarelaFinInvertida pero para las pasarelas CON ESCALERA: el mismo modelo espejado A LO LARGO (escalera en la otra punta, barandas donde están).\n\nSe elige con el MISMO ÍNDICE que el array normal, así que conviene mismo orden y misma cantidad de elementos — así la variante espejada es el espejo de la que hubiera tocado, y no una escalera distinta.\n\nVacío = usa el array normal.")]
    public GameObject[] prefabsPasarelaConEscaleraInvertida;

    [Tooltip("Yaw extra (grados) SOLO para las pasarelas con escalera. Corrige de qué lado quedan las BARANDAS si el prefab está modelado al revés que la recta.\n\nEn 180 en este proyecto: con 0 las barandas salen para el lado equivocado.\n\n⚠️ Girar 180 también cambia qué punta de la pieza mira a la unión — eso NO se arregla acá, se arregla con `invertirEspejoPasarela`. Son dos problemas distintos: este es el lado de las barandas, el otro es la punta.")]
    public float yawExtraPasarelaEscalera = 180f;

    [Tooltip("⇄ Da vuelta la elección entre el prefab NORMAL y el INVERTIDO (tanto para la tapa de fin como para la escalera).\n\nEl código sabe CUÁNDO hace falta el espejo, pero no cuál de los dos prefabs asignados es el espejado — eso depende de cómo los modelaste, y encima el yaw de arriba también invierte la punta. Si las piezas te quedan DESPEGADAS de la corrida, tildá o destildá esto: una de las dos posiciones es la correcta.\n\nSíntoma para distinguir: si fallan TODAS es este toggle; si falla la mitad, el problema es otro.")]
    public bool invertirEspejoPasarela = false;

    [Tooltip("Prefab de extremo / cierre de pasarela (1 conexión)")]
    public GameObject prefabPasarelaFin;
    [Tooltip("Rotación extra en Y (grados) SOLO para las piezas de fin. Existe porque el prefab de fin puede estar modelado con el largo sobre OTRO eje que la recta — misma rotación, pieza atravesada 90° contra la pared. Ajustar en pasos de 90: probá 90, y si la tapa queda del lado equivocado, -90.")]
    public float yawExtraPasarelaFin = 0f;
    [Tooltip("Prefab de pasarela en T. Vacío = las intersecciones en T no llevan pieza de T: las corridas llegan al cruce y terminan con sus tapas de fin, sin basura flotante. (Antes caía en silencio al prefab de recta y CADA cruce plantaba una recta suelta atravesada en el medio.)")]
    public GameObject prefabPasarelaT;
    [Tooltip("Prefab de ESQUINA en L: la celda esquina COMPLETA en una sola pieza — los dos brazos (que llegan hasta los bordes de celda, donde empalman con las rectas vecinas) más el codo con la baranda doblando. NO es solo el cuadrado del codo: con rectas fijas de 20m los brazos no se pueden rellenar por separado (se solapan en el codo). Modelado asumido: paredes al SUR y OESTE, abiertos hacia +Z y +X. Si lo modelaste para otra esquina, corregí con el yaw base.")]
    public GameObject prefabPasarelaL;
    private bool avisoPasarelaLSinConector;
    [Tooltip("Distancia desde la pared hacia el interior del pasillo para colocar pasarelas (unidades)")]
    public float pasarelaOffset = 1.0f;
    [Tooltip("Probabilidad de generar pasarelas en un pasillo (0 a 1)")]
    [Range(0f, 1f)]
    public float probabilidadPasarela = 0.6f;
    [Tooltip("Offset de rotación adicional si necesitas ajustar el modelo globalmente. Normalmente 0.")]
    [Range(-180f, 180f)]
    public float pasarelaRotationOffset = 0f;

    [Header("Cierres de Pasillos (puertas en cambios de sección)")]
    [Tooltip("Array de prefabs que se usarán para cerrar los pasillos. Puedes añadir varios.")]
    public GameObject[] prefabsCierrePasillo;
    [Tooltip("Desplazamiento desde el centro de la celda hacia el borde al colocar el cierre (unidades)")]
    public float cierreOffset = 0f;
    [Tooltip("Probabilidad de que un cierre aparezca en un final de pasillo (0 a 1)")]
    [Range(0f, 1f)]
    public float probabilidadCierre = 0.7f;

    [Header("Balcones (celdas de pasillo sin paredes laterales)")]
    [Tooltip("Probabilidad de que una celda de pasillo se convierta en balcón (0 = apagado, 1 = siempre)")]
    [Range(0f, 1f)]
    public float probabilidadBalcon = 0.05f;
    [Tooltip("Prefab opcional que se instancia en el borde de cada celda de balcón (ej. plataforma/baranda que sobresale hacia la pared exterior).")]
    public GameObject prefabBalcon;
    [Tooltip("Ajuste fino de cuánto sobresale el prefab del balcón desde el borde de la celda hacia la pared exterior (unidades). 0 = justo en el borde.")]
    public float balconOffset = 0f;

    [Header("Tuberías Modulares (rectas, curvas y uniones)")]
    [Tooltip("Probabilidad POR CELDA de pasillo. 1 = tuberías continuas; valores menores producen cortes aleatorios, rematados con tapones.")]
    [Range(0f, 1f)]
    public float probabilidadTuberia = 1f;
    [Tooltip("Piezas rectas de 1m. Se combinan con las de 2m y 5m para cubrir cualquier largo (ej. 7 = 5+2).")]
    public GameObject[] prefabsTuberiaRecta1m;
    [Tooltip("Piezas rectas de 2m.")]
    public GameObject[] prefabsTuberiaRecta2m;
    [Tooltip("Piezas rectas de 5m.")]
    public GameObject[] prefabsTuberiaRecta5m;
    [Tooltip("Pieza de curva 90°, para celdas esquina (2 vecinos abiertos en ángulo).")]
    public GameObject[] prefabsTuberiaCurva90;
    [Tooltip("Pieza T opcional para celdas con 3 salidas. Sin prefab, los brazos rectos llegan hasta el centro y se juntan para no cortar el recorrido. Orientación base esperada: +X, +Z y -X; cerrado hacia -Z.")]
    public GameObject[] prefabsTuberiaT = new GameObject[0];
    [Tooltip("Pieza de cruce opcional para celdas con 4 salidas. Sin prefab, los cuatro brazos rectos llegan al centro y se juntan.")]
    public GameObject[] prefabsTuberiaCruce = new GameObject[0];
    [Tooltip("Tapón / extremo roto. Se instancia SOLO en los bordes donde el vecino no continúa la tubería (empieza o termina el recorrido), nunca en el medio de un tramo.")]
    public GameObject[] prefabsTuberiaTapon;
    [Tooltip("Altura local (Y dentro de la celda) a la que corre la tubería. Por defecto cerca del techo.")]
    public float alturaTuberia = 17f;
    [Tooltip("Cuánto largo 'consume' la pieza de curva en cada uno de sus 2 tramos (unidades). Ajustar según el tamaño real del prefab modelado.")]
    public float longitudCurvaTuberia = 2f;
    [Tooltip("Rotación base de la curva si el prefab está modelado mirando hacia otra esquina que la NE por defecto. Ajustar en pasos de 90 (mismo patrón que yawBaseVerticeConvexo).")]
    public float yawBaseTuberiaCurva = 0f;
    [Tooltip("Largo total del fitting entre conectores opuestos. Ejemplo: 2m coloca cada conector a 1m del centro.")]
    public float longitudUnionTuberia = 2f;
    [Tooltip("Yaw extra para orientar la pieza T si su orientación base difiere de brazos +X, +Z y -X.")]
    public float yawBaseTuberiaT = 0f;

    [Header("Generación de Biomas")]
    public float escalaDensidad = 0.15f;

    [Header("Jugador y Spawn")]
    [Tooltip("ON = el jugador arranca siempre en una vivienda (sala tipo 1, en una celda de paso del 3x3 — nunca esquinas con secciones ni la central con estructura). OFF = spawn aleatorio: cualquier vivienda O pasillo. En AMBOS modos los cuarteles de centinelas quedan excluidos — nunca arrancás en la sala de los vigías.")]
    public bool spawnEnVivienda = true;
    [Tooltip("SOLO DEBUG. ON = arrancás dentro del cuartel de centinelas más cercano al origen, en una celda lateral libre (no encima del prefab central). Ignora spawnEnVivienda y el guardado. La ronda sale del mismo cuartel. Acordate de apagarlo antes de jugar en serio.")]
    public bool spawnEnCuartelDebug = false;
    [Tooltip("SOLO DEBUG. ON = arrancás en la boca de pasillo pegada al POZO VERTICAL (tipo 6) más cercano al origen. Igual que el de cuartel: ignora spawnEnVivienda y el guardado. Si también está prendido el de cuartel, manda el cuartel.")]
    public bool spawnEnPozoVerticalDebug = false;
    [Tooltip("SOLO DEBUG. ON = arrancás en el centro de la SALA GRANDE / atrio (tipo 7) más cercana al origen. Igual que el de cuartel: ignora spawnEnVivienda y el guardado. Prioridad: cuartel > pozo vertical > sala grande.")]
    public bool spawnEnSalaGrandeDebug = false;
    [Tooltip("SOLO DEBUG. ON = arrancás en la punta de una rama de NODO COLGANTE (pasarelas dentro de la isla), en la isla más cercana al origen que tenga uno. Prioridad: cuartel > pozo vertical > sala grande > nodo.")]
    public bool spawnEnNodoDebug = false;
    [Tooltip("Solo con los Spawn ... Debug (cuartel, pozo vertical, sala grande). Techo (en macro chunks) de la búsqueda desde el origen del WorldGenerator. 1 macro chunk = 100m: si no encuentra ninguno, subilo.")]
    public int radioBusquedaCuartelDebugMacros = 15;

    private bool AlgunSpawnDebug => spawnEnCuartelDebug || spawnEnPozoVerticalDebug || spawnEnSalaGrandeDebug || spawnEnNodoDebug;
    [Tooltip("Calculada por DefinirPuntoDeSpawn a partir de lugarDeSpawn. Aleatoria por semilla (respeta usarSemillaAleatoria).")]
    public Vector3 posicionSpawn = new Vector3(-58.6f, 21.4f, 170.3f);
    public Transform jugador;
    [Tooltip("Transform opcional para definir el punto de inicio físico del jugador.")]
    public Transform puntoSpawnJugador;
    private Vector3Int celdaSpawn;

    [Header("Generación Procedural Infinita")]
    public int radioVision = 3;   // Distancia de bloques que se renderizan
    public int macroSize = 5;     // Tamaño del chunk estructural (5x5x5)

    private Dictionary<Vector3Int, List<GameObject>> mundoChunks = new Dictionary<Vector3Int, List<GameObject>>();

    /// <summary>
    /// Objetos generados que quedaron registrados en esa celda (paredes, loot, etc.), o null si
    /// la celda no se generó todavía. Sirve para leer "qué hay ahí ahora" sin mantener una
    /// estructura de datos aparte — ej. pantallas de inventario que listan lo que quede.
    /// </summary>
    public IReadOnlyList<GameObject> ObtenerObjetosDeCelda(Vector3Int celda)
    {
        return mundoChunks.TryGetValue(celda, out List<GameObject> objs) ? objs : null;
    }

    // Un contenedor por celda, en la RAÍZ de la escena (no bajo el WorldGenerator).
    //
    // ⚠️ Antes todas las piezas eran hijas directas del WorldGenerator: tras un rato jugando eran
    // miles de hijos bajo un solo transform (las celdas con estado nunca se descargan). En 6000.6
    // eso crasheaba el editor al seleccionar el WorldGenerator en la Hierarchy y al parar Play
    // (destruir esa jerarquía de golpe). Además, una raíz gigante es lenta: cualquier cambio de
    // transform ensucia toda la jerarquía y Unity no la puede repartir entre hilos.
    private readonly Dictionary<Vector3Int, Transform> contenedoresCelda = new Dictionary<Vector3Int, Transform>();

    /// <summary>
    /// Registra la pieza en la celda y la cuelga del contenedor de esa celda. Solo mueve piezas
    /// cuyo padre es el WorldGenerator; si alguna está colgada de otra cosa, la deja donde está.
    /// </summary>
    private void RegistrarEnCelda(Vector3Int celda, GameObject go)
    {
        mundoChunks[celda].Add(go);
        if (go != null && go.transform.parent == transform)
            go.transform.SetParent(ContenedorDeCelda(celda), false);
    }

    /// <summary>
    /// El contenedor copia posición/rotación/escala del WorldGenerator, así el espacio local es el
    /// mismo: SetParent(..., false) deja la pieza exactamente donde estaba y cualquier cuenta con
    /// localPosition sigue valiendo.
    /// </summary>
    private Transform ContenedorDeCelda(Vector3Int celda)
    {
        if (contenedoresCelda.TryGetValue(celda, out Transform cont) && cont != null) return cont;

        GameObject go = new GameObject($"Celda {celda.x},{celda.y},{celda.z}");
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, gameObject.scene);
        cont = go.transform;
        cont.SetPositionAndRotation(transform.position, transform.rotation);
        cont.localScale = transform.lossyScale;
        contenedoresCelda[celda] = cont;
        return cont;
    }

    private void DestruirContenedorCelda(Vector3Int celda)
    {
        if (contenedoresCelda.TryGetValue(celda, out Transform cont))
        {
            if (cont != null) Destroy(cont.gameObject);
            contenedoresCelda.Remove(celda);
        }
    }

    // Tracker de paredes End instanciadas para poder reaplicar offsets en runtime sin regenerar.
    private List<Vector3Int> celdasActivas = new List<Vector3Int>();
    private Vector3Int celdaActualJugador = new Vector3Int(-9999, -9999, -9999);

    [Header("Semilla")]
    public bool usarSemillaAleatoria = false;
    public int semillaDelMundo = 7777777;

    private float offsetX, offsetY, offsetZ;

    // --- Cachés de generación ---
    // Estas funciones son PURAS una vez fijada la semilla/offsets (en Start): mismo input → mismo
    // output toda la partida. Se llaman cientos de veces por celda (decoradores, predictores por
    // hash, chequeos de vecinos) y las originales pagan Perlin + Random.InitState en cada llamada.
    // Los cachés eliminan ese costo sin cambiar ni un bit del resultado. Se limpian en Start().

    // Celdas que YA se evaluaron y resultaron NO descargables porque contienen objetos con estado
    // propio (cofres, items, notas, NPCs, puertas...). Se recuerda el veredicto para no repetir el
    // escaneo de componentes en cada pasada de descarga.
    private readonly HashSet<Vector3Int> celdasNoDescargables = new HashSet<Vector3Int>();

    private readonly Dictionary<Vector3Int, int> cacheTipoChunk = new Dictionary<Vector3Int, int>();
    private readonly Dictionary<Vector3Int, bool> cacheCeldaVacia = new Dictionary<Vector3Int, bool>();
    private readonly Dictionary<Vector3Int, Vector3Int> cacheDirBalcon = new Dictionary<Vector3Int, Vector3Int>();
    private readonly Dictionary<Vector3Int, bool> cacheCierre = new Dictionary<Vector3Int, bool>();
    // Conectividad por isla (región → set de chunks estructura conectados al esqueleto)
    private readonly Dictionary<Vector3Int, HashSet<Vector3Int>> cacheIslaConectada = new Dictionary<Vector3Int, HashSet<Vector3Int>>();
    // Árbol del BFS de cada isla: chunk → el vecino lateral por el que quedó conectado al esqueleto.
    // Ese enlace se talla SIEMPRE (EnlaceForzado), así la conexión deja de depender de que los
    // tipos de pasillo sorteados justo apunten uno hacia el otro.
    private readonly Dictionary<Vector3Int, Vector3Int> padreEnIsla = new Dictionary<Vector3Int, Vector3Int>();
    private readonly Dictionary<Vector3Int, List<NodoIsla>> cacheNodosIsla = new Dictionary<Vector3Int, List<NodoIsla>>();
    private readonly Dictionary<Vector3Int, string> diagPuentesIsla = new Dictionary<Vector3Int, string>();
    public string DiagnosticoPuentesIsla(Vector3Int region) => diagPuentesIsla.TryGetValue(region, out string s) ? s : "";
    // Región → ¿su isla es una Sala Colosal? Cacheado aparte porque CentroIsla lo consulta, y
    // CentroIsla está en el camino caliente de EnIsla/tipado: sin caché, cada llamada pagaría un
    // Random.InitState extra en TODO el mundo, haya salas colosales o no.
    private readonly Dictionary<Vector3Int, bool> cacheIslaColosal = new Dictionary<Vector3Int, bool>();
    // Región → ¿su isla se generó sin viviendas? (hash puro, mismo motivo de caché que el de arriba)
    private readonly Dictionary<Vector3Int, bool> cacheIslaSinViviendas = new Dictionary<Vector3Int, bool>();
    // Región → chunk elegido como cuartel de esa isla. El valor null significa "ya se buscó y esta
    // isla no tiene ningún chunk de núcleo donde meterlo" (islas colosales, o islas tan porosas que
    // todo su volumen quedó tocando el vacío) — se cachea igual para no repetir el escaneo.
    private readonly Dictionary<Vector3Int, Vector3Int?> cacheCuartelIsla = new Dictionary<Vector3Int, Vector3Int?>();

    // Set de chunks que serán Sala Chica en cada isla (el cuartel incluido). Se decide UNA vez por
    // isla, no chunk por chunk, que es lo que permite ponerle un tope real a la cantidad.
    private readonly Dictionary<Vector3Int, HashSet<Vector3Int>> cacheSalasIsla = new Dictionary<Vector3Int, HashSet<Vector3Int>>();

    [Header("Islas + Puentes (LA generación del mundo)")]
    [Tooltip("Período de la grilla de islas en macro chunks: 10 = una isla cada ~1000m (con jitter, quedan a 800-1200m entre sí).")]
    public int periodoIslas = 10;
    [Tooltip("Radio de cada isla en macro chunks (min/max, aleatorio por isla). Radio 2 = estructura de ~500m de lado.")]
    public Vector2Int radioIslaChunks = new Vector2Int(1, 2);
    [Tooltip("Período VERTICAL de las capas de islas, en macro chunks (va aparte de periodoIslas, que queda solo para X/Z). 8 = una capa cada 800m. Más chico = capas más juntas, menos vacío entre una y otra. La isla más alta posible mide periodoIslasVertical - 1 chunks, así siempre queda al menos 1 chunk (100m) de vacío entre capas.")]
    [Min(3)]
    public int periodoIslasVertical = 8;
    [Tooltip("Radio VERTICAL de cada isla en macro chunks (min/max, aleatorio por isla). Va aparte del horizontal (radioIslaChunks) para poder hacer islas más altas que anchas: radio 3 = 7 chunks = 700m de alto. Se recorta solo para que la isla entre en periodoIslasVertical. Con (3,3) y periodoIslasVertical 8, todas las islas miden 700m y entre capas queda siempre 100m de vacío; bajar el mínimo da alturas variadas pero huecos más grandes (hasta 300m con (2,3)).")]
    public Vector2Int radioVerticalIslaChunks = new Vector2Int(3, 3);
    [Tooltip("ON = las islas de una misma columna (mismo X/Z de región) quedan una ENCIMA de otra, y la columna-pozo central sigue por el vacío de isla a isla: se puede bajar por el pozo entre capas, y si te caés del borde hay una isla abajo. OFF = cada capa sortea su X/Z por separado y el pozo termina en la base de su isla (el mundo viejo).")]
    public bool islasApiladas = true;
    [Range(0f, 1f)]
    [Tooltip("Probabilidad de que exista puente entre islas vecinas (por eje X y Z). Lo que no tiene puente directo obliga a rodear por otra isla... o a rapelear. 'A veces tenés suerte.'")]
    public float probabilidadPuente = 0.75f;
    [Tooltip("Puertas para las bocas de pasillo que dan al VACÍO (tipo 9): salir del casco de la isla pasa a ser deliberado (abrís la compuerta y ves la nada). Vacío = bocas abiertas como antes. Las bocas a Sala Grande (7, atrios interiores) siguen abiertas siempre.")]
    public GameObject[] prefabsPuertaBocaVacio;
    [Range(0f, 0.6f)]
    [Tooltip("POROSIDAD de las islas: chunks con densidad bajo este umbral son VACÍO también dentro de la isla. La isla deja de ser un bloque encapsulado y pasa a ser un enjambre de estructuras (tubos, salas) expuestas al void, cada una con su propia piel — sin paredes contenedoras. 0 = isla maciza clásica.")]
    public float umbralVacioIsla = 0.45f;

    [Header("Sacados tipo Tetris en Pasillos")]
    [Tooltip("ON = los pasillos dejan de ser siempre el mismo tubo: se les tallan piezas enteras al costado (ensanches) y hacia arriba (techo alto), por tramos. Solo se tocan celdas interiores del chunk, así que bocas, puertas y conexiones quedan igual. OFF = pasillos de siempre.")]
    public bool pasillosConSacados = true;
    [Tooltip("Cuántas piezas se le tallan a cada chunk de pasillo (mín, máx).")]
    public Vector2Int sacadosPorPasillo = new Vector2Int(0, 3);
    [Tooltip("Probabilidad de que una pieza ENSANCHE el pasillo hacia un costado.")]
    [Range(0f, 1f)]
    public float probabilidadEnsanchePasillo = 0.6f;
    [Tooltip("Probabilidad de que una pieza SUBA el techo (1 o 2 pisos más).")]
    [Range(0f, 1f)]
    public float probabilidadTechoAltoPasillo = 0.5f;

    [Header("Rincones: puntos de interés en los sacados del pasillo")]
    [Tooltip("Escenas para los NICHOS que dejan los ensanches del pasillo (una celda al costado, abierta al pasillo): un taller, un puesto de guardia, un altar, un depósito... Se elige una al azar por semilla.\n\nARMADO DEL PREFAB: pivote en el PISO, al centro de la celda (20x20 m). Su eje Z azul (forward) apunta al PASILLO (el lado abierto); la espalda va contra la pared del fondo. Puede traer PuntoSpawnItem / ItemSpawner adentro para que cada rincón salga distinto.\n\nVacío = los nichos quedan pelados, como antes.")]
    public GameObject[] prefabsRinconPasillo;
    [Tooltip("Probabilidad de que un nicho tenga escena. Con 1 todos; más bajo deja algunos vacíos para que los que tienen algo se noten.")]
    [Range(0f, 1f)]
    public float probabilidadRinconPasillo = 0.7f;

    [Header("Salas Colosales (una isla entera = UNA sola sala)")]
    [Range(0f, 1f)]
    [Tooltip("Probabilidad de que una isla, en vez de ser un enjambre de pasillos/salas, sea UNA sala colosal: todo el volumen de la isla vaciado en un único espacio. Con radioIslaChunks=2 y cellSize=20 son ~460m de lado y de alto. La isla del spawn NUNCA es colosal.")]
    public float probabilidadIslaColosal = 0.2f;
    [Tooltip("Grosor (en celdas) de la cáscara sólida que envuelve la sala colosal. 1 = muros/piso/techo de un cellSize (20m). Tope 2: el tallado de conectores perfora 2 celdas desde cada cara, así que una cáscara más gruesa dejaría la sala sellada sin entrada.")]
    [Range(1, 2)]
    public int grosorCascaraColosal = 1;
    [Tooltip("Generar los pilares gigantes (los mismos de Sala Grande) dentro de la sala colosal. Forman columnas continuas cada 100m — dan escala, pero son muchos objetos. Apagalo si te come performance.")]
    public bool pilaresEnSalaColosal = true;
    [Tooltip("Relieve tipo tetris en la sala colosal: bloques macizos que salen hacia adentro desde el techo y las paredes, cada uno con su profundidad. El piso y la franja de abajo de las paredes (por donde entran los puentes) no se tocan. Determinista por semilla.")]
    public bool relieveColosal = true;
    [Tooltip("Tamaño (en celdas) de cada bloque del relieve. 3 = bloques de 60 m. Más grande = piezas más gruesas y menos cantidad.")]
    [Min(1)]
    public int bloqueRelieveColosal = 3;
    [Tooltip("Probabilidad de que un bloque tenga relieve. El resto queda liso.")]
    [Range(0f, 1f)]
    public float probabilidadBloqueRelieveColosal = 0.6f;
    [Tooltip("Cuántas celdas baja cada bloque del TECHO (mín, máx).")]
    public Vector2Int profundidadRelieveTecho = new Vector2Int(1, 4);
    [Tooltip("Cuántas celdas sale hacia adentro cada bloque de las PAREDES (mín, máx).")]
    public Vector2Int profundidadRelievePared = new Vector2Int(1, 3);

    [Header("Forma de las Comunidades (donde vive la gente)")]
    [Tooltip("ON = cada comunidad tiene su propia silueta por bloques, tipo tetris: techos a distintas alturas y esquinas mordidas en planta. El 3x3 interior de la planta baja (centro + secciones) y las 4 puertas no se tapan nunca. Todo determinista por semilla.\n\nOFF = el cubo hueco de 5x5 de siempre.")]
    public bool viviendasFormaVariable = true;
    [Tooltip("Altura en pisos (1 a 4) que puede tomar cada bloque de la planta. El bloque del centro siempre llega arriba. Rango bajo = techos más bajos y escalones más marcados.")]
    public Vector2Int pisosPorBloqueComunidad = new Vector2Int(1, 4);
    [Tooltip("Probabilidad (0 a 1) de que cada esquina de la planta se muerda (se tapa entera o queda una L). Es lo que rompe el cuadrado visto desde adentro.")]
    [Range(0f, 1f)]
    public float probabilidadMordiscoComunidad = 0.6f;

    [Header("Pilares de la Comunidad")]
    [Tooltip("Prefab del pilar (1 celda de alto, pivote abajo al centro). Se apila piso por piso hasta el techo más bajo de las 4 celdas que lo rodean. Vacío = sin pilares.")]
    public GameObject prefabPilarComunidad;
    [Tooltip("Cuántos pilares por comunidad (mín/máx). Van en vértices interiores de la planta, nunca en el borde ni dos pegados.")]
    public Vector2Int pilaresPorComunidad = new Vector2Int(1, 2);

    [Header("Andamios y Casas Colgantes de la Comunidad")]
    [Tooltip("Debug: dibuja en el Game los puentes y bajadas entre casas colgantes (dibujarCaminosAndamio), solo en la comunidad donde estás. Apagado = no dibuja nada. Las casas salen igual.")]
    public bool dibujarPuntosAndamio = true;
    [Tooltip("Cuántos puntos por piso de la grilla (mín/máx), desde el segundo piso para arriba.")]
    public Vector2Int puntosAndamioPorPiso = new Vector2Int(1, 3);
    [Tooltip("Probabilidad (0 a 1) de que un piso se salte y no tenga ningún punto.")]
    [Range(0f, 1f)]
    public float probabilidadSaltarPisoAndamio = 0.25f;
    [Tooltip("Dibuja además los CAMINOS que conectan el piso con cada punto de andamio y con el centro del techo: celeste = tramo de pasillo, naranjo = escalera (sube/baja un piso). Solo dibujo, no genera nada.")]
    public bool dibujarCaminosAndamio = true;
    [Tooltip("Cuánto se castiga pasar por una celda que NO toca ninguna pared. Más alto = los caminos se pegan más a las paredes aunque den más vuelta.")]
    [Min(0f)]
    public float costoLejosDePared = 3f;
    [Tooltip("Costo extra de subir o bajar un piso (escalera) frente a avanzar un tramo de pasillo.")]
    [Min(0f)]
    public float costoEscalera = 1f;
    [Tooltip("Agrega una segunda subida separada de la primera, que se une a la red arriba.")]
    public bool segundaSubidaComunidad = false;

    [Header("Nodos Colgantes: pasarelas dentro de la Isla (ETAPA 1: solo dibujo)")]
    [Tooltip("Nodos colgantes: un punto en el AIRE de la isla del que salen pasarelas hacia distintas partes de la misma isla. Son un ATAJO, nunca el único camino. Por ahora solo se dibujan (Dibujar Puentes Isla), no se genera geometría.")]
    public bool puentesDentroDeIsla = true;
    [Tooltip("Dibuja en el Game los nodos de la isla donde estás: cubo amarillo = centro del nodo; verde = rama al mismo nivel; naranjo = tramo a 45°; celeste = bajada vertical del zigzag; rojo = rama rota; cubo blanco = punta de llegada.")]
    public bool dibujarPuentesIsla = true;
    [Tooltip("Cuántos nodos colgantes por isla (mín, máx). Si no hay tantos lugares buenos, salen menos.")]
    public Vector2Int nodosPorIsla = new Vector2Int(1, 3);
    [Tooltip("Mínimo de ramas COMPLETAS (que llegan a un pasillo) para que el nodo exista. Con menos no se podría usar para cruzar.")]
    [Range(1, 4)]
    public int minRamasNodo = 2;
    [Tooltip("Probabilidad de que hacia donde no se llega a nada quede igual el arranque de una pasarela, cortada en el aire (se cayó, quedó a medio hacer).")]
    [Range(0f, 1f)]
    public float probabilidadRamaRota = 0.35f;
    [Tooltip("Largo de cada rama en celdas, en horizontal (mín, máx). Con cellSize 20: 2 = 40 m.")]
    public Vector2Int largoPuenteCeldas = new Vector2Int(2, 12);
    [Tooltip("Solo vale la pena si caminar entre dos puntas del nodo por los pasillos es al menos esto veces más largo que cruzar por el nodo. Más alto = menos nodos, solo los atajos de verdad.")]
    [Min(1f)]
    public float factorAtajoPuente = 2f;
    [Tooltip("Cuántas celdas puede subir o bajar una rama hasta su punta. 0 = solo mismo nivel. Los niveles de pasillo están cada 5 celdas: con 5 ya llega al nivel de arriba o de abajo.")]
    [Range(0, 5)]
    public int desnivelMaxPuenteCeldas = 5;
    [Tooltip("Cuando una rama sube o baja: probabilidad de hacerlo en ZIGZAG (bajada vertical + tramo plano, por escalones). El resto va en rampa a 45° (1 celda de avance por cada celda de altura).")]
    [Range(0f, 1f)]
    public float probabilidadZigzag = 0.5f;
    [Tooltip("Subidas largas: cuántos escalones (rampas de 1 celda) seguidos antes de un DESCANSO donde la pasarela gira al costado y después vuelve a su línea. 2 = sube 2, descansa, dobla. Más alto = subidas más derechas.")]
    [Range(1, 6)]
    public int escalonesSeguidosMax = 2;
    [Header("Pasarelas Exteriores (las piezas de los nodos colgantes)")]
    [Tooltip("ON = los nodos colgantes se CONSTRUYEN con las piezas de abajo (además del dibujo de debug). Cada pieza mide 1 celda (20 m) y va centrada en su celda; no hace falta Conector: el generador mide el modelo y lo gira solo.")]
    public bool generarPasarelasExteriores = true;
    [Tooltip("Tramos planos de 1 celda. Si ponés varias, cada celda elige una por semilla.")]
    public GameObject[] prefabsPasarelaExtRecta;
    [Tooltip("Tramos que suben 1 celda mientras avanzan 1 (45°). El modelo puede subir para cualquier lado: se detecta solo.")]
    public GameObject[] prefabsPasarelaExtRampa;
    [Tooltip("La plataforma del centro del nodo (1x1 celda).")]
    public GameObject[] prefabsPasarelaExtNodo;
    [Tooltip("Metros que se sube cada pieza sobre el piso de su celda (si quedan hundidas o flotando respecto al pasillo).")]
    public float alturaPasarelaExterior = 0f;

    [Tooltip("Cuántas celdas SEGUIDAS de pasillo puede atravesar una rama en su camino. 1 = solo cruzar un pasillo de lado a lado o cortar una esquina (ahí después va la pasarela en vez de esa pared). Más alto = puede correr a lo largo de un pasillo. 0 = nunca atraviesa nada.")]
    [Range(0, 5)]
    public int maxCeldasPasilloAtravesadas = 1;

    [Header("Habitantes con Rutina (gente que vive en la vivienda)")]
    [Tooltip("Prefabs de las personas que viven en cada vivienda y caminan por su planta baja. Cada prefab necesita el componente HabitanteRutina (ahí se ajustan velocidad, paradas y tiempos). Se elige uno por persona, determinista por semilla. Vacío = sistema apagado.")]
    public GameObject[] prefabsHabitantesRutina;
    [Tooltip("Cuántas personas con rutina viven en cada vivienda.")]
    [Range(0, 20)] public int habitantesPorVivienda = 2;

    [Header("Viviendas y Cuarteles por Isla")]
    [Tooltip("Cuántas SALAS CHICAS tiene cada isla, mínimo y máximo — y el cuartel garantizado CUENTA como una. Con (2,4): siempre el cuartel + 1 a 3 viviendas. Antes no había tope: cada chunk del núcleo tiraba los dados por su cuenta, así que una isla grande y maciza podía llenarse de decenas de viviendas (y cada una cuesta prefab + NPC + items en RAM). Los chunks del núcleo que NO salen elegidos pasan a intersecciones/pozos (5,6,8), así que la isla no queda hueca.")]
    public Vector2Int salasPorIsla = new Vector2Int(2, 4);

    [Tooltip("Separación mínima entre salas, medida en MACRO CHUNKS (distancia Chebyshev, así que cuenta también la VERTICAL). Cuenta el cuartel: una vivienda no puede quedar pegada a él.\n\nOJO CON LA UNIDAD: dos macro chunks vecinos ya están macroSize celdas aparte (con macroSize=5, eso es 5 celdas). Por eso 1 = permite salas en chunks pegados, que es justo lo que se veía mal. 2 = deja al menos un chunk de aire en medio (~10 celdas).\n\nSi la isla es chica y no entran tan separadas, se relaja de a uno hasta llegar al mínimo de salasPorIsla — preferible un poco más juntas que quedarse sin viviendas.")]
    [Min(1)]
    public int separacionMinimaSalasChunks = 2;

    [Range(0f, 1f)]
    [Tooltip("Probabilidad de que una isla NO tenga viviendas: sus chunks de densidad alta que hubieran salido Sala Chica (1) se remapean a intersecciones/pozos (5,6,8). Queda una isla puramente industrial, de tránsito, sin nadie viviendo ahí. El cuartel garantizado NO se ve afectado — esa sala aparece igual.")]
    public float probabilidadIslaSinViviendas = 0.35f;
    [Tooltip("Garantizar UN cuartel de centinelas por isla, cueste lo que cueste: se elige un chunk (núcleo idealmente; si no hay, borde; si no hay, cualquiera que no sea pozo/lane/spawn) y se fuerza a Sala Chica con la RoomData de cuartel, desplazando lo que hubiera tocado ahí — viviendas incluidas. Es el ÚNICO cuartel de la isla: las RoomData de cuartel ya no entran en la ruleta de viviendas, así que ninguna vivienda común puede hacer de cuartel ni spawnear centinelas. Las islas colosales quedan fuera: son una sola sala, no hay dónde meterlo.")]
    public bool cuartelGarantizadoPorIsla = true;

    [Tooltip("Si está tildado, la ronda de centinelas puede elegir destinos DENTRO de las viviendas (entran a las casas). Destildado (por defecto) patrullan solo pasillos/cruces/pozos y su propio cuartel. Ojo: esto solo cubre la RONDA — si un centinela te persigue o va a investigar un ruido, entra igual adonde sea.")]
    public bool centinelasEntranAViviendas = false;

    [Header("Densidad (tipado de chunks)")]
    [Tooltip("Densidad sobre este umbral = complejos industriales densos (tipos 1,5,6,8). Subirlo = menos zonas densas.")]
    public float umbralDensidadAlta = 0.55f;
    [Tooltip("Entre este umbral y el alto = pasillos (2,3,4). SUBIRLO = interiores menos claustrofóbicos: más atrios (7) y huecos dentro de las islas.")]
    public float umbralDensidadMedia = 0.30f;
    [Tooltip("Entre este umbral y el medio = Sala Grande/atrio (7). Debajo = Abismo (9).")]
    public float umbralDensidadBaja = 0.20f;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;

        // Auto-cargar RoomData desde Resources/RoomData/ si el array está vacío en el inspector
        if (salasGrandesPosibles == null || salasGrandesPosibles.Length == 0)
        {
            salasGrandesPosibles = Resources.LoadAll<RoomData>("RoomData");
        }

        // Volcado de lo que quedó cargado. Si TODAS son cuartel, la ruleta de ObtenerRoomDataParaMacro
        // entra en su modo de emergencia ("soloHayCuarteles") y devuelve cuartel para cada sala del
        // mundo — con lo cual ninguna vivienda encuentra pareja y nadie da misiones.
        if (logBusquedaVivienda && salasGrandesPosibles != null)
        {
            var sb = new System.Text.StringBuilder();
            int normales = 0;
            foreach (RoomData s in salasGrandesPosibles)
            {
                if (s == null) { sb.Append("[NULL] "); continue; }
                if (!s.esCuartelCentinelas) normales++;
                sb.Append($"'{s.nombreSala}'{(s.esCuartelCentinelas ? "(CUARTEL)" : $"(peso {s.pesoAparicion})")} ");
            }
            Debug.Log($"[RedViviendas] RoomData cargadas: {salasGrandesPosibles.Length} · no-cuartel: {normales} → {sb}");
        }

        // Ídem con los habitantes de vivienda (Resources/NPCData/).
        // Si preferís control manual, arrastrá los assets al array en el inspector: con el array
        // ya lleno este bloque ni corre. El warning existe porque LoadAll busca por STRING —
        // si alguien renombra/mueve la carpeta no hay error de compilación, solo un array vacío
        // y los NPC quedarían mudos sin explicación.
        // Se chequea que haya al menos uno NO NULO, no solo que el array tenga largo: un array
        // de tamaño 1 con el slot vacío (lo que deja Unity al tocar el "+" del inspector) haría
        // creer que está asignado a mano y saltearía la auto-carga en silencio.
        if (!TieneAlgunoNoNulo(habitantesPosibles))
        {
            habitantesPosibles = Resources.LoadAll<HabitanteData>("NPCData");
            if (!TieneAlgunoNoNulo(habitantesPosibles))
                Debug.LogWarning("[WorldGenerator] No se encontró ningún HabitanteData en Resources/NPCData/ — los NPC de vivienda van a usar el texto genérico. Revisá que la carpeta exista con ese nombre exacto, o asigná los assets a mano en 'Habitantes Posibles'.");
        }
    }

    private static bool TieneAlgunoNoNulo<T>(T[] array) where T : Object
    {
        if (array == null) return false;
        foreach (T item in array)
            if (item != null) return true;
        return false;
    }

    [Header("Sistema de Guardado")]
    [Tooltip("Si hay una partida guardada, la carga al iniciar en vez de generar un spawn aleatorio.")]
    public bool cargarPartidaAlIniciar = true;
    private bool cargadoDesdeGuardado = false;
    private float rotYGuardada = 0f;

    void Start()
    {
        // Dibujante de los puntos de andamio: se agrega solo, se prende/apaga con dibujarPuntosAndamio.
        if (GetComponent<DebugAndamiosComunidad>() == null) gameObject.AddComponent<DebugAndamiosComunidad>();
        if (GetComponent<DebugPuentesIsla>() == null) gameObject.AddComponent<DebugPuentesIsla>();

        // El toggle de debug manda sobre el guardado: si no, cargar la partida te devolvía a donde
        // estabas y el spawn en cuartel nunca llegaba a calcularse.
        if (!AlgunSpawnDebug && cargarPartidaAlIniciar && SistemaGuardado.Cargar(out int seedGuardada, out Vector3 posGuardada, out rotYGuardada))
        {
            semillaDelMundo = seedGuardada;
            usarSemillaAleatoria = false;
            cargadoDesdeGuardado = true;
            posicionSpawn = posGuardada;
            celdaSpawn = MundoACelda(posGuardada);
            Debug.Log($"[WorldGenerator] Partida cargada exitosamente. Semilla: {semillaDelMundo} | Pos: {posicionSpawn}");
        }
        else if (usarSemillaAleatoria)
        {
            semillaDelMundo = Random.Range(0, 99999999);
        }

        Random.InitState(semillaDelMundo);

        offsetX = Random.Range(-10000f, 10000f);
        offsetY = Random.Range(-10000f, 10000f);
        offsetZ = Random.Range(-10000f, 10000f);

        // Los codex son estáticos: en el editor con "Enter Play Mode" sin domain reload sobreviven
        // a salir y volver a entrar. Sin esto arrancabas viendo los descubrimientos de la corrida
        // anterior — justo lo que confunde al testear con semillas distintas.
        ReiniciarCodex();

        // La semilla/offsets quedaron fijos: invalidar los cachés de generación
        celdasNoDescargables.Clear();
        cacheTipoChunk.Clear();
        cacheFormaComunidad.Clear();
        cacheSacadosPasillo.Clear();
        cacheArranquesCaminos.Clear();
        cacheCeldaVacia.Clear();
        cacheDirBalcon.Clear();
        cacheCierre.Clear();
        cacheIslaConectada.Clear();
        padreEnIsla.Clear();
        cacheNodosIsla.Clear();
        cachePiezasExt.Clear();
        diagPuentesIsla.Clear();
        cacheIslaColosal.Clear();
        cacheIslaSinViviendas.Clear();
        cacheCuartelIsla.Clear();
        cacheSalasIsla.Clear();
        misionesEncadenadasPorCelda.Clear();
        destinoPorNota.Clear();
        registroViviendas.Clear();
        RegistroMisiones.LimpiarMisiones();
        viviendaBuscadaPor.Clear();

        // Precalcular misiones de las notas
        NotaData[] todasLasNotas = Resources.LoadAll<NotaData>("");
        misionesPorCelda.Clear();
        foreach (NotaData nota in todasLasNotas)
        {
            if (nota != null && nota.tieneMision && nota.prefabCofre != null)
            {
                int seed = nota.titulo.GetHashCode() + semillaDelMundo;
                if (ObtenerCeldaDestinoMision(seed, out Vector3Int celdaDestino))
                {
                    misionesPorCelda[celdaDestino] = nota;
                }
            }
        }

        if (cargadoDesdeGuardado)
        {
            if (jugador != null)
            {
                PosicionarJugadorEn(posicionSpawn, rotYGuardada);
                CongelarJugador(true);
            }
        }
        else
        {
            DefinirPuntoDeSpawn();

            if (jugador != null)
            {
                PosicionarJugadorEnSpawn();
                CongelarJugador(true); // Congelado hasta que el mundo inicial esté generado
            }
        }

        celdaActualJugador = celdaSpawn;
        StartCoroutine(WorkerBurbuja(celdaSpawn));
        // Worker permanente igual que la burbuja: no se re-lanza en los reinicios de semilla.
        StartCoroutine(WorkerDescarga());
    }

    private bool mundoListo = false;

    void Update()
    {
        if (Input.GetKeyDown(teclaDiagnosticoChunk)) DiagnosticarChunkApuntado();

        if (jugador != null && mundoListo)
        {
            // MundoACelda resta transform.position: la grilla lógica es LOCAL al WorldGenerator,
            // igual que GenerarCelda (que instancia en origin + celda*cellSize). Calcularlo sin
            // restar el origen desalinea la burbuja respecto a la geometría cuando el WG no está
            // en (0,0,0) — el spawn arrancaba bien y saltaba de celda en el primer Update.
            Vector3Int celdaJugador = MundoACelda(jugador.position);

            // Sin gate de "generando": el worker permanente re-apunta solo. Acá únicamente
            // publicamos la celda objetivo — el worker la recoge en su próximo yield.
            if (celdaJugador != celdaActualJugador)
            {
                celdaActualJugador = celdaJugador;
                celdaObjetivo = celdaJugador;

                PlayerData pd = jugador.GetComponent<PlayerData>();
                if (pd != null)
                {
                    pd.ActualizarCoordenadaGrilla(celdaJugador);
                }

                IntentarDescubrirLugarActual(celdaJugador);
            }
        }
    }

    /// <summary>
    /// Descubrimiento de LUGAR (bitácora): pisar el macro chunk alcanza, no hace falta hablarle al
    /// NPC (eso es aparte, para la misión de conexión).
    ///
    /// ⚠️ Se llama desde DOS lados a propósito. Antes vivía solo dentro del "cambié de celda" del
    /// Update, y por eso la vivienda donde SPAWNEÁS no se descubría nunca: al arrancar,
    /// celdaActualJugador ya vale celdaSpawn, así que no hay cambio que disparar. Ahora también se
    /// llama una vez cuando el mundo queda listo.
    /// </summary>
    private void IntentarDescubrirLugarActual(Vector3Int celdaJugador)
    {
        Vector3Int macroJugador = new Vector3Int(
            Mathf.FloorToInt((float)celdaJugador.x / macroSize),
            Mathf.FloorToInt((float)celdaJugador.y / macroSize),
            Mathf.FloorToInt((float)celdaJugador.z / macroSize));

        if (registroViviendas.ContainsKey(macroJugador))
        {
            RegistroViviendasVisitadas.Visitar(macroJugador);
        }
    }

    private void CongelarJugador(bool congelar)
    {
        if (jugador == null) return;

        Rigidbody rb = jugador.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (congelar)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            rb.isKinematic = congelar;
        }
    }

    private enum FiltroSpawn { Viviendas, Pasillos, ViviendasYPasillos, Cualquiera }

    /// <summary>
    /// Busca una celda de spawn entre los macro chunks de la región del origen, filtrando por
    /// tipo. REGLA DURA: nunca devuelve una celda de un cuartel de centinelas, sea cual sea el
    /// filtro. En viviendas se limita a las celdas de PASO del 3x3 (el medio de cada lado): las
    /// 4 esquinas tienen secciones y la central la estructura/escalera.
    /// </summary>
    private bool TryElegirCeldaSpawn(FiltroSpawn filtro, out Vector3Int celda)
    {
        celda = default;

        List<Vector3Int> candidatos = new List<Vector3Int>();
        for (int mx = 0; mx < periodoIslas; mx++)
            for (int my = 0; my < PeriodoVertical; my++)
                for (int mz = 0; mz < periodoIslas; mz++)
                {
                    int tipo = ObtenerTipoMacroChunk(mx, my, mz);
                    if (tipo == 9) continue;  // abismo puro: no hay nada donde pararse
                    if (tipo == 10) continue; // sala colosal: arrancar en medio de la nave, sin
                                              // contexto ni salida a la vista, es desorientador

                    // NUNCA un cuartel de centinelas, en ningún filtro ni fallback. Desde que las
                    // viviendas son comunidades (11), la Sala Chica (1) es solo cuartel.
                    if (tipo == 1) continue;

                    bool esVivienda = EsTipoComunidad(tipo);
                    bool esPasillo = tipo == 2 || tipo == 3 || tipo == 4;

                    bool aceptado = filtro switch
                    {
                        FiltroSpawn.Viviendas => esVivienda,
                        FiltroSpawn.Pasillos => esPasillo,
                        FiltroSpawn.ViviendasYPasillos => esVivienda || esPasillo,
                        _ => true,
                    };
                    if (!aceptado) continue;

                    candidatos.Add(new Vector3Int(mx, my, mz));
                }

        // Sortea macro chunks (sin repetir) hasta encontrar uno con celdas transitables en ly=1
        while (candidatos.Count > 0)
        {
            int idx = Random.Range(0, candidatos.Count);
            Vector3Int macro = candidatos[idx];
            candidatos.RemoveAt(idx);
            bool esVivienda = EsTipoComunidad(ObtenerTipoMacroChunk(macro.x, macro.y, macro.z));

            List<Vector3Int> celdasVacias = new List<Vector3Int>();
            for (int lx = 0; lx < macroSize; lx++)
                for (int lz = 0; lz < macroSize; lz++)
                {
                    if (esVivienda)
                    {
                        // En la comunidad todo el piso es transitable; se evitan solo la celda
                        // central (prefab central / NPC) y la esquina del pilar.
                        if (lx == 2 && lz == 2) continue;
                        if (lx == 0 && lz == 0) continue;
                    }

                    Vector3Int c = new Vector3Int(macro.x * macroSize + lx, macro.y * macroSize + 1, macro.z * macroSize + lz);
                    if (IsCellEmpty(c.x, c.y, c.z)) celdasVacias.Add(c);
                }

            if (celdasVacias.Count > 0)
            {
                celda = celdasVacias[Random.Range(0, celdasVacias.Count)];
                return true;
            }
        }

        return false;
    }

    private bool TryElegirCeldaLibreCuartel(Vector3Int celdaCentral, out Vector3Int celdaLibre)
    {
        celdaLibre = default;
        Vector3Int macro = CeldaAMacroChunk(celdaCentral);
        int pisoY = macro.y * macroSize + 1;
        int centroX = macro.x * macroSize + macroSize / 2;
        int centroZ = macro.z * macroSize + macroSize / 2;
        Vector2Int[] lados =
        {
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, 1)
        };

        var candidatas = new List<Vector3Int>(lados.Length);
        foreach (Vector2Int lado in lados)
        {
            Vector3Int c = new Vector3Int(centroX + lado.x, pisoY, centroZ + lado.y);
            if (!IsCellEmpty(c.x, c.y, c.z) || IsCellEmpty(c.x, c.y - 1, c.z)) continue;
            candidatas.Add(c);
        }

        if (candidatas.Count == 0) return false;
        celdaLibre = candidatas[Random.Range(0, candidatas.Count)];
        return true;
    }

    /// <summary>
    /// Primero busca los cuarteles normales dentro del radio del Inspector. Si no encuentra uno,
    /// calcula los cuarteles garantizados por isla en anillos de regiones y devuelve el más cercano.
    /// Así el spawn debug no termina silenciosamente en el spawn normal por un radio corto.
    /// </summary>
    private bool TryEncontrarCuartelParaSpawn(Vector3 cerca, out Vector3Int celdaCentral)
    {
        if (TryEncontrarSalaCentinela(cerca, radioBusquedaCuartelDebugMacros, out celdaCentral))
            return true;

        celdaCentral = default;
        if (!cuartelGarantizadoPorIsla || ElegirRoomDataCuartel(0, 0, 0) == null)
            return false;

        Vector3Int macroCerca = CeldaAMacroChunk(MundoACelda(cerca));
        Vector3Int regionCerca = RegionDeChunk(macroCerca.x, macroCerca.y, macroCerca.z);

        // El mundo es infinito; buscar regiones completas en anillos deterministas garantiza
        // encontrar una isla normal con cuartel sin depender del radio de búsqueda del Inspector.
        const int radioMaximoRegiones = 32;
        for (int radio = 0; radio <= radioMaximoRegiones; radio++)
        {
            float mejorDistancia = float.MaxValue;
            Vector3Int mejorCelda = default;
            bool encontrada = false;

            for (int rx = regionCerca.x - radio; rx <= regionCerca.x + radio; rx++)
                for (int ry = regionCerca.y - radio; ry <= regionCerca.y + radio; ry++)
                    for (int rz = regionCerca.z - radio; rz <= regionCerca.z + radio; rz++)
                    {
                        if (Mathf.Abs(rx - regionCerca.x) != radio &&
                            Mathf.Abs(ry - regionCerca.y) != radio &&
                            Mathf.Abs(rz - regionCerca.z) != radio)
                            continue;

                        if (IslaEsColosal(rx, ry, rz)) continue;
                        if (!TryCuartelDeIsla(new Vector3Int(rx, ry, rz), out Vector3Int macroCuartel))
                            continue;
                        if (ElegirRoomDataCuartel(macroCuartel.x, macroCuartel.y, macroCuartel.z) == null)
                            continue;

                        Vector3Int candidata = new Vector3Int(
                            macroCuartel.x * macroSize + macroSize / 2,
                            macroCuartel.y * macroSize + 1,
                            macroCuartel.z * macroSize + macroSize / 2);
                        float distancia = (CeldaACentroMundoPiso(candidata) - cerca).sqrMagnitude;
                        if (distancia >= mejorDistancia) continue;

                        mejorDistancia = distancia;
                        mejorCelda = candidata;
                        encontrada = true;
                    }

            if (encontrada)
            {
                celdaCentral = mejorCelda;
                Debug.LogWarning($"[WorldGenerator] Spawn debug: el cuartel no estaba en el radio del Inspector; calculé uno cercano en {celdaCentral}.");
                return true;
            }
        }

        return false;
    }

    private void DefinirPuntoDeSpawn(int semillaExtra = 7777)
    {
        // Aleatorio por semilla (respeta usarSemillaAleatoria: si está activo, la semilla ya fue
        // randomizada en Start). Cascada de fallbacks, todos con la MISMA regla dura de nunca
        // caer en un cuartel de centinelas:
        //   toggle ON  -> vivienda; si no hay ninguna válida -> cualquier pasillo
        //   toggle OFF -> vivienda o pasillo, lo que salga
        //   último recurso (mundo degenerado) -> cualquier celda transitable no-cuartel
        Random.State prev = Random.state;
        Random.InitState(semillaDelMundo + semillaExtra);

        // DEBUG: cortocircuita toda la cascada y te deja DENTRO del cuartel. No usar su celda
        // central: ahí se instancia el prefab central y su collider podía empujarte afuera.
        if (spawnEnCuartelDebug)
        {
            if (TryEncontrarCuartelParaSpawn(transform.position, out Vector3Int celdaCuartelDebug))
            {
                bool encontroCeldaLibre = TryElegirCeldaLibreCuartel(celdaCuartelDebug, out celdaSpawn);
                if (!encontroCeldaLibre)
                {
                    // En un cuartel tipo Sala Chica la planta es 3x3. Si la geometría está
                    // mal configurada y el chequeo de vacío falla, usar de todos modos un lado
                    // del centro evita caer en el prefab central o salirse del edificio.
                    celdaSpawn = celdaCuartelDebug + Vector3Int.forward;
                    Debug.LogWarning($"[WorldGenerator] Cuartel {celdaCuartelDebug} sin celda lateral detectada como libre; uso {celdaSpawn} para mantener el spawn dentro del cuartel.");
                }

                posicionSpawn = CeldaACentroMundoPiso(celdaSpawn) + Vector3.up * 2f;
                Debug.LogWarning($"[WorldGenerator] SPAWN DENTRO DEL CUARTEL (DEBUG) · celda {celdaSpawn} · pos {posicionSpawn}. Acordate de apagar 'Spawn En Cuartel Debug'.");
                Random.state = prev;
                return;
            }

            Debug.LogError("[WorldGenerator] 'Spawn En Cuartel Debug' está activo, pero no hay RoomData de cuartel configurada o no se pudo calcular ningún cuartel. No usaré el spawn normal: revisá cuartelGarantizadoPorIsla y las RoomData.");
            Random.state = prev;
            return;
        }

        if (spawnEnPozoVerticalDebug)
        {
            if (TryEncontrarMacroDeTipo(6, transform.position, radioBusquedaCuartelDebugMacros, out Vector3Int macroPozo))
            {
                celdaSpawn = CeldaSpawnJuntoAPozo(macroPozo);
                FijarSpawnDebug("POZO VERTICAL", "Spawn En Pozo Vertical Debug");
                Random.state = prev;
                return;
            }
            Debug.LogWarning($"[WorldGenerator] 'Spawn En Pozo Vertical Debug' activo pero no hay ningún pozo vertical dentro de {radioBusquedaCuartelDebugMacros} macro chunks del origen — spawn normal. Subí el radio o cambiá de semilla.");
        }

        if (spawnEnSalaGrandeDebug)
        {
            if (TryEncontrarMacroDeTipo(7, transform.position, radioBusquedaCuartelDebugMacros, out Vector3Int macroSala))
            {
                // Piso sólido en ly=0 → se para en ly=1, en el centro (los pilares van en las esquinas).
                int m = macroSize / 2;
                celdaSpawn = new Vector3Int(macroSala.x * macroSize + m, macroSala.y * macroSize + 1, macroSala.z * macroSize + m);
                FijarSpawnDebug("SALA GRANDE", "Spawn En Sala Grande Debug");
                Random.state = prev;
                return;
            }
            Debug.LogWarning($"[WorldGenerator] 'Spawn En Sala Grande Debug' activo pero no hay ninguna sala grande dentro de {radioBusquedaCuartelDebugMacros} macro chunks del origen — spawn normal. Subí el radio o cambiá de semilla.");
        }

        if (spawnEnNodoDebug)
        {
            if (TryEncontrarCeldaJuntoANodo(out celdaSpawn))
            {
                FijarSpawnDebug("PUNTA DE NODO COLGANTE", "Spawn En Nodo Debug");
                Random.state = prev;
                return;
            }
            Debug.LogWarning($"[WorldGenerator] 'Spawn En Nodo Debug' activo pero no encontré ninguna isla con nodo colgante dentro de {radioBusquedaCuartelDebugMacros} macro chunks del origen — spawn normal.");
        }

        bool encontrada;
        if (spawnEnVivienda)
        {
            encontrada = TryElegirCeldaSpawn(FiltroSpawn.Viviendas, out celdaSpawn);
            if (!encontrada)
            {
                Debug.LogWarning("[WorldGenerator] No hay ninguna vivienda no-cuartel en la región del origen — spawneando en un pasillo.");
                encontrada = TryElegirCeldaSpawn(FiltroSpawn.Pasillos, out celdaSpawn);
            }
        }
        else
        {
            // Spawn En Vivienda apagado = posicion totalmente random (cualquier sala/pasillo
            // valido, respetando la unica regla dura: nunca en un cuartel de centinelas).
            encontrada = TryElegirCeldaSpawn(FiltroSpawn.Cualquiera, out celdaSpawn);
        }

        if (!encontrada)
            encontrada = TryElegirCeldaSpawn(FiltroSpawn.Cualquiera, out celdaSpawn);

        if (!encontrada)
        {
            // Solo alcanzable si no hay NI UNA celda transitable no-cuartel en toda la región.
            Debug.LogError("[WorldGenerator] No se encontró ninguna celda de spawn válida. Revisá periodoIslas / los pesos de las RoomData: si TODAS las salas son cuartel, el jugador no tiene dónde arrancar.");
            celdaSpawn = new Vector3Int(2, 1, 2);
        }

        posicionSpawn = transform.position + new Vector3(
            celdaSpawn.x * cellSize + (cellSize / 2f),
            celdaSpawn.y * cellSize + 2f,
            celdaSpawn.z * cellSize + (cellSize / 2f)
        );

        // Log de verificación: si alguna vez volvés a aparecer donde no toca, esto dice exactamente
        // en qué macro chunk caíste y qué RoomData tiene asignada.
        {
            int smx = Mathf.FloorToInt((float)celdaSpawn.x / macroSize);
            int smy = Mathf.FloorToInt((float)celdaSpawn.y / macroSize);
            int smz = Mathf.FloorToInt((float)celdaSpawn.z / macroSize);
            int tipoSpawn = ObtenerTipoMacroChunk(smx, smy, smz);
            RoomData rdSpawn = tipoSpawn == 1 ? ObtenerRoomDataParaMacro(smx, smy, smz) : null;
            string desc = rdSpawn != null ? $"'{rdSpawn.nombreSala}' (cuartel: {rdSpawn.esCuartelCentinelas})" : "—";
            Debug.Log($"[WorldGenerator] Spawn en celda {celdaSpawn} · macro ({smx},{smy},{smz}) tipo {tipoSpawn} · sala {desc}");
        }

        Random.state = prev;
    }

    /// <summary>
    /// Para el spawn de debug en nodo: la isla con nodo colgante más cercana al origen; se arranca
    /// en la punta de una de sus ramas completas (el pasillo desde donde se ve el nodo).
    /// </summary>
    private bool TryEncontrarCeldaJuntoANodo(out Vector3Int celda)
    {
        celda = default;
        int r = Mathf.Max(1, radioBusquedaCuartelDebugMacros);
        var regiones = new HashSet<Vector3Int>();
        for (int mx = -r; mx <= r; mx++)
            for (int my = -2; my <= 2; my++)
                for (int mz = -r; mz <= r; mz++)
                    regiones.Add(RegionDeChunk(mx, my, mz));

        var ordenadas = new List<Vector3Int>(regiones);
        ordenadas.Sort((a, b) => a.sqrMagnitude.CompareTo(b.sqrMagnitude));
        foreach (Vector3Int region in ordenadas)
            foreach (NodoIsla nodo in NodosDeIsla(region))
                foreach (RamaNodo rama in nodo.ramas)
                    if (!rama.rota) { celda = rama.fin; return true; }
        return false;
    }

    /// <summary>posicionSpawn a partir de celdaSpawn (misma cuenta que el spawn normal) + aviso.</summary>

    private void FijarSpawnDebug(string lugar, string nombreToggle)
    {
        posicionSpawn = transform.position + new Vector3(
            celdaSpawn.x * cellSize + (cellSize / 2f),
            celdaSpawn.y * cellSize + 2f,
            celdaSpawn.z * cellSize + (cellSize / 2f)
        );
        Debug.LogWarning($"[WorldGenerator] SPAWN EN {lugar} (DEBUG) · celda {celdaSpawn} · pos {posicionSpawn}. Acordate de apagar '{nombreToggle}'.");
    }

    /// <summary>
    /// Celda pegada a la columna del pozo (tipo 6). La columna (centro del macro) tiene la escalera
    /// adentro, así que no se arranca ahí sino en la boca de pasillo de al lado: CalcularCeldaVacia
    /// talla esas 4 celdas (centro ± 1 en X/Z) cuando el pozo conecta con el vecino. Primero a la
    /// altura de pasillo (ly=1), después cualquier piso; si ninguna está abierta, la columna misma.
    /// </summary>
    private Vector3Int CeldaSpawnJuntoAPozo(Vector3Int macro)
    {
        int m = macroSize / 2;
        Vector3Int[] lados = { Vector3Int.right, Vector3Int.left, Vector3Int.forward, Vector3Int.back };

        int[] niveles = new int[macroSize];
        niveles[0] = 1;
        for (int i = 1, ly = 0; i < macroSize; ly++)
            if (ly != 1) niveles[i++] = ly;

        foreach (int ly in niveles)
        {
            Vector3Int columna = new Vector3Int(macro.x * macroSize + m, macro.y * macroSize + ly, macro.z * macroSize + m);
            foreach (Vector3Int lado in lados)
            {
                Vector3Int c = columna + lado;
                if (IsCellEmpty(c.x, c.y, c.z)) return c;
            }
        }

        Debug.LogWarning($"[WorldGenerator] El pozo del macro {macro} no tiene ninguna boca abierta — spawneando dentro de la columna.");
        return new Vector3Int(macro.x * macroSize + m, macro.y * macroSize + 1, macro.z * macroSize + m);
    }

    /// <summary>
    /// Macro chunk de ese tipo más cercano a `cerca`, abriendo cáscaras de radio creciente (mismo
    /// recorrido que TryEncontrarSalaCentinela). Para los spawns de debug.
    /// </summary>
    private bool TryEncontrarMacroDeTipo(int tipoBuscado, Vector3 cerca, int radioMacros, out Vector3Int macro)
    {
        macro = default;
        Vector3Int c = CeldaAMacroChunk(MundoACelda(cerca));
        int m = macroSize / 2;

        for (int r = 0; r <= Mathf.Max(0, radioMacros); r++)
        {
            float mejorDist = float.MaxValue;
            Vector3Int mejor = default;
            bool encontrada = false;

            void Considerar(int mx, int my, int mz)
            {
                if (ObtenerTipoMacroChunk(mx, my, mz) != tipoBuscado) return;
                // El tramo de pozo que cruza el vacío entre islas apiladas no tiene bocas ni piso:
                // spawnear ahí es caer por la columna hasta la isla de abajo.
                if (EsColumnaPozoEnVacio(mx, my, mz)) return;

                Vector3Int central = new Vector3Int(mx * macroSize + m, my * macroSize + 1, mz * macroSize + m);
                float d = Vector3.Distance(CeldaACentroMundoPiso(central), cerca);
                if (d < mejorDist) { mejorDist = d; mejor = new Vector3Int(mx, my, mz); encontrada = true; }
            }

            for (int mx = c.x - r; mx <= c.x + r; mx++)
                for (int my = c.y - r; my <= c.y + r; my++)
                {
                    if (Mathf.Abs(mx - c.x) == r || Mathf.Abs(my - c.y) == r)
                    {
                        for (int mz = c.z - r; mz <= c.z + r; mz++) Considerar(mx, my, mz);
                    }
                    else
                    {
                        Considerar(mx, my, c.z - r);
                        if (r > 0) Considerar(mx, my, c.z + r);
                    }
                }

            if (encontrada) { macro = mejor; return true; }
        }

        return false;
    }

    private void PosicionarJugadorEnSpawn()
    {
        CharacterController cc = jugador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Rigidbody rb = jugador.GetComponent<Rigidbody>();
        bool wasKinematic = false;
        if (rb != null)
        {
            wasKinematic = rb.isKinematic;
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        jugador.position = posicionSpawn;
        if (rb != null) rb.position = posicionSpawn;

        if (puntoSpawnJugador != null)
        {
            jugador.rotation = puntoSpawnJugador.rotation;
            if (rb != null) rb.rotation = puntoSpawnJugador.rotation;
        }

        PlayerData pd = jugador.GetComponent<PlayerData>();
        if (pd != null) pd.SetearSpawn(posicionSpawn);

        if (rb != null) rb.isKinematic = wasKinematic;
        if (cc != null) cc.enabled = true;

        // Debug.Log("Jugador posicionado en: " + posicionSpawn);
    }

    public void PosicionarJugadorEn(Vector3 destino, float rotY)
    {
        TeletransportarJugador(destino, Quaternion.Euler(0f, rotY, 0f));
    }

    /// <summary>
    /// Elige un punto de spawn (mismo criterio que una partida nueva sin guardado) y
    /// reposiciona al jugador ahi. Pensado para el boton "Jugar" (partida nueva) cuando
    /// ya hay un mundo cargado (por ejemplo si se cargo un guardado al iniciar la escena).
    /// </summary>
    /// <summary>
    /// Vacía los codex (items descubiertos y viviendas visitadas). Son clases ESTÁTICAS, así que
    /// sobreviven a un reinicio de partida — y en el editor con "Enter Play Mode" sin domain reload
    /// sobreviven incluso a salir y volver a entrar a Play.
    ///
    /// ⚠️ En un reinicio con semilla nueva no es cosmético: las viviendas visitadas se guardan por
    /// COORDENADA de macro chunk, y en el mundo nuevo esa misma coordenada es otra cosa. Sin esto,
    /// la pestaña Lugares listaría lugares que nunca existieron.
    /// </summary>
    private void ReiniciarCodex()
    {
        RegistroDescubrimientos.Reset();
        RegistroViviendasVisitadas.Reset();
    }

    public void IniciarNuevaPartidaAleatoria()
    {
        ReiniciarCodex();
        int semillaExtra = Random.Range(0, int.MaxValue);
        DefinirPuntoDeSpawn(semillaExtra);
        if (jugador != null)
        {
            PosicionarJugadorEnSpawn();
        }
    }

    /// <summary>
    /// Partida nueva de verdad: nueva semilla (mundo distinto), destruyendo todo lo ya generado
    /// para que se reconstruya desde cero. El WorkerBurbuja sigue corriendo (es permanente); al
    /// vaciar mundoChunks/celdasActivasSet y reapuntar la celda objetivo, en su proximo ciclo
    /// regenera todo con la semilla nueva sin que haya que tocarlo.
    /// Respeta spawnEnVivienda igual que cualquier spawn nuevo (via DefinirPuntoDeSpawn).
    /// </summary>
    public void ReiniciarMundoConSemillaAleatoria()
    {
        mundoListo = false;
        CongelarJugador(true);
        ReiniciarCodex();

        foreach (List<GameObject> objs in mundoChunks.Values)
            foreach (GameObject obj in objs)
                if (obj != null) Destroy(obj);

        foreach (Transform cont in contenedoresCelda.Values)
            if (cont != null) Destroy(cont.gameObject);
        contenedoresCelda.Clear();

        mundoChunks.Clear();
        celdasActivasSet.Clear();

        semillaDelMundo = Random.Range(0, 99999999);
        cargadoDesdeGuardado = false;

        Random.InitState(semillaDelMundo);
        offsetX = Random.Range(-10000f, 10000f);
        offsetY = Random.Range(-10000f, 10000f);
        offsetZ = Random.Range(-10000f, 10000f);

        celdasNoDescargables.Clear();
        cacheTipoChunk.Clear();
        cacheFormaComunidad.Clear();
        cacheSacadosPasillo.Clear();
        cacheArranquesCaminos.Clear();
        cacheCeldaVacia.Clear();
        cacheDirBalcon.Clear();
        cacheCierre.Clear();
        cacheIslaConectada.Clear();
        padreEnIsla.Clear();
        cacheNodosIsla.Clear();
        cachePiezasExt.Clear();
        diagPuentesIsla.Clear();
        cacheIslaColosal.Clear();
        cacheIslaSinViviendas.Clear();
        cacheCuartelIsla.Clear();
        cacheSalasIsla.Clear();
        misionesEncadenadasPorCelda.Clear();
        destinoPorNota.Clear();
        registroViviendas.Clear();
        RegistroMisiones.LimpiarMisiones();
        viviendaBuscadaPor.Clear();

        NotaData[] todasLasNotas = Resources.LoadAll<NotaData>("");
        misionesPorCelda.Clear();
        foreach (NotaData nota in todasLasNotas)
        {
            if (nota != null && nota.tieneMision && nota.prefabCofre != null)
            {
                int seed = nota.titulo.GetHashCode() + semillaDelMundo;
                if (ObtenerCeldaDestinoMision(seed, out Vector3Int celdaDestino))
                {
                    misionesPorCelda[celdaDestino] = nota;
                }
            }
        }

        DefinirPuntoDeSpawn();
        if (jugador != null)
        {
            PosicionarJugadorEnSpawn();
        }

        celdaActualJugador = celdaSpawn;
        celdaObjetivo = celdaSpawn;

        StartCoroutine(CargarSalaInicialYSoltar(celdaSpawn));
    }

    private IEnumerator CargarSalaInicialYSoltar(Vector3Int centro)
    {
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                {
                    Vector3Int celdaSala = new Vector3Int(centro.x + x, centro.y + y, centro.z + z);
                    GenerarYActivarCelda(celdaSala);
                    celdasActivasSet.Add(celdaSala);
                }
        mundoListo = true;
        // La vivienda del spawn cuenta como descubierta: estás parado adentro.
        if (jugador != null) IntentarDescubrirLugarActual(MundoACelda(jugador.position));
        CongelarJugador(false);
        yield return null;
    }

    public void GuardarPartidaActual()
    {
        if (jugador != null)
        {
            SistemaGuardado.Guardar(semillaDelMundo, jugador.position, jugador.eulerAngles.y);
        }
    }

    /// <summary>
    /// Teletransporta al jugador a una posición arbitraria, con el mismo cuidado que
    /// PosicionarJugadorEnSpawn (desactiva CharacterController y congela el Rigidbody durante
    /// el movimiento para que no lo arrastre la física ni lo frene un collider intermedio).
    /// NO cambia el punto de respawn. La celda destino debe estar ya generada.
    /// </summary>
    public void TeletransportarJugador(Vector3 destino, Quaternion? rotacion = null)
    {
        if (jugador == null) return;

        CharacterController cc = jugador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Rigidbody rb = jugador.GetComponent<Rigidbody>();
        bool wasKinematic = false;
        if (rb != null)
        {
            wasKinematic = rb.isKinematic;
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        jugador.position = destino;
        if (rb != null) rb.position = destino;

        if (rotacion.HasValue)
        {
            jugador.rotation = rotacion.Value;
            if (rb != null) rb.rotation = rotacion.Value;
        }

        if (rb != null) rb.isKinematic = wasKinematic;
        if (cc != null) cc.enabled = true;

        // No se toca celdaObjetivo acá: el Update detecta el cambio de celda el próximo frame
        // y re-apunta la burbuja solo (el worker de streaming es re-apuntable en cada yield).
    }

    [Header("Generación Async")]
    [Tooltip("Presupuesto de TIEMPO (ms) por frame para el streaming de la burbuja (generar/encender/apagar celdas). Subilo para que el mundo cargue más rápido a costa de FPS durante ráfagas de carga; 4-6 es un buen rango a 60fps.")]
    public float msPresupuestoBurbuja = 5f;

    [Header("Burbuja por alcance")]
    [Tooltip("ON = en vez del cubo entero alrededor del jugador, se generan solo las celdas a las que se puede LLEGAR caminando por celdas vacías desde donde está (más un anillo de 1 celda para las paredes, que las genera la celda sólida de al lado). En un pasillo se ve el pasillo y lo que conecta; lo que está detrás de la roca no se genera. Nunca sale del cubo de Radio Vision (máx. 8). OFF = el cubo de siempre.\n\nEn el vacío (abismo) cae al cubo: ahí no hay por dónde caminar.")]
    public bool burbujaPorAlcance = false;
    [Tooltip("Cuántos pasos (celdas de 20 m) se recorren desde el jugador por celdas vacías. 12 = ~240 m de pasillo. Las salas grandes y comunidades entran enteras apenas llegás a su puerta.")]
    [Min(1)]
    public int pasosAlcance = 12;
    [Tooltip("Cubo chico que se genera siempre alrededor del jugador, pase lo que pase (por si queda dentro de una pared o en pleno salto). 1 = 3x3x3 celdas.")]
    [Min(0)]
    public int radioCuboMinimo = 1;

    [Header("Descarga de memoria (streaming de SALIDA)")]
    [Tooltip("Radio en celdas más allá del cual una celda ya generada se DESTRUYE de verdad (Destroy + sale de mundoChunks) para devolverle la RAM al sistema. Sin esto la burbuja solo apaga (SetActive(false)) y todo lo que pisaste queda vivo en memoria para siempre. DEBE ser bastante mayor que el radio de burbuja (8) para no destruir/regenerar en bucle al caminar de ida y vuelta. 0 = nunca descargar (comportamiento viejo).")]
    public int radioDescarga = 16;

    [Tooltip("Cada cuántos segundos se barre buscando celdas lejanas para descargar. No hace falta que sea seguido: 2-5s está bien.")]
    public float intervaloDescarga = 3f;

    [Tooltip("Presupuesto de TIEMPO (ms) por frame para la descarga. Destruir también cuesta, así que se trocea igual que la generación.")]
    public float msPresupuestoDescarga = 2f;

    [Tooltip("Descartar también las entradas de caché (cacheCeldaVacia, por CELDA — el diccionario más grande de lejos) de las celdas descargadas. Son deterministas por semilla: se recalculan solas si volvés. Dejalo en true salvo que estés depurando determinismo.")]
    public bool descartarCacheAlDescargar = true;

    [Tooltip("Tope de entradas de cacheCeldaVacia. Al pasarse, se barren y descartan las de celdas lejanas. Hace falta aparte de la descarga porque los BFS (rutas de centinelas, cámara del menú) consultan IsCellEmpty en MILES de celdas que nunca llegan a generarse ni a entrar en mundoChunks — sin este tope, esas entradas no las limpiaría nadie. 0 = sin tope.")]
    public int maxEntradasCacheCelda = 200000;

    private HashSet<Vector3Int> celdasActivasSet = new HashSet<Vector3Int>();
    private Vector3Int celdaObjetivo;

    /// <summary>
    /// Worker PERMANENTE de streaming: reconcilia continuamente la burbuja hacia la celda actual
    /// del jugador (`celdaObjetivo`). A diferencia del sistema anterior (una coroutine por cruce de
    /// celda, gateada por `!generando`, que debía TERMINAR su pasada completa apuntando al centro
    /// viejo), este worker re-apunta en cada yield: si el jugador se movió a mitad de pasada,
    /// descarta lo pendiente y re-prioriza alrededor de la posición nueva. Presupuesto por TIEMPO
    /// (msPresupuestoBurbuja) en vez de por cantidad de celdas: celdas caras no clavan el frame y
    /// celdas baratas no desperdician presupuesto.
    /// </summary>
    private IEnumerator WorkerBurbuja(Vector3Int celdaInicial)
    {
        // --- Carga inicial priorizada: sala de spawn (3x3x3) y recién ahí soltar al jugador ---
        celdaObjetivo = celdaInicial;
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                {
                    Vector3Int celdaSala = new Vector3Int(celdaInicial.x + x, celdaInicial.y + y, celdaInicial.z + z);
                    GenerarYActivarCelda(celdaSala);
                    celdasActivasSet.Add(celdaSala);
                }
        mundoListo = true;
        // La vivienda del spawn cuenta como descubierta: estás parado adentro.
        if (jugador != null) IntentarDescubrirLugarActual(MundoACelda(jugador.position));
        CongelarJugador(false);
        yield return null;

        var sw = new System.Diagnostics.Stopwatch();

        while (true)
        {
            Vector3Int centro = celdaObjetivo;

            // Clamp de seguridad: el costo de la burbuja crece al CUBO del radio (radio 20 =
            // 68.921 celdas y el worker se pasa el presupuesto reconstruyendo sets en cada
            // cruce en vez de generar). Para "ver más lejos" la solución son impostores, no radio.
            int radio = Mathf.Min(radioVision, 8);

            // 1. Burbuja deseada alrededor del centro ACTUAL
            HashSet<Vector3Int> nuevaBurbuja = new HashSet<Vector3Int>();
            if (burbujaPorAlcance && !CentroEnAbismo(centro))
            {
                CalcularBurbujaPorAlcance(centro, radio, nuevaBurbuja);
            }
            else
            {
                for (int x = -radio; x <= radio; x++)
                    for (int y = -radio; y <= radio; y++)
                        for (int z = -radio; z <= radio; z++)
                        {
                            nuevaBurbuja.Add(new Vector3Int(centro.x + x, centro.y + y, centro.z + z));
                        }
            }

            // 2. Diff contra lo que está activo
            List<Vector3Int> salidas = new List<Vector3Int>();
            foreach (Vector3Int c in celdasActivasSet)
                if (!nuevaBurbuja.Contains(c)) salidas.Add(c);

            List<Vector3Int> pendientes = new List<Vector3Int>();
            foreach (Vector3Int c in nuevaBurbuja)
                if (!celdasActivasSet.Contains(c)) pendientes.Add(c);

            // De adentro hacia afuera: lo más cercano al jugador primero
            pendientes.Sort((a, b) => (a - centro).sqrMagnitude.CompareTo((b - centro).sqrMagnitude));

            bool retarget = false;
            sw.Restart();

            // 3. Apagar las celdas que salieron (el set se actualiza incremental → abortable sin inconsistencias)
            foreach (Vector3Int c in salidas)
            {
                if (mundoChunks.TryGetValue(c, out List<GameObject> objsViejos))
                    foreach (GameObject obj in objsViejos)
                        if (obj != null) obj.SetActive(false);
                celdasActivasSet.Remove(c);

                if (sw.ElapsedMilliseconds >= msPresupuestoBurbuja)
                {
                    yield return null;
                    sw.Restart();
                    if (celdaObjetivo != centro) { retarget = true; break; }
                }
            }

            // 4. Generar/encender las que faltan (presupuestado y re-apuntable)
            if (!retarget)
            {
                foreach (Vector3Int c in pendientes)
                {
                    GenerarYActivarCelda(c);
                    celdasActivasSet.Add(c);

                    if (sw.ElapsedMilliseconds >= msPresupuestoBurbuja)
                    {
                        yield return null;
                        sw.Restart();
                        if (celdaObjetivo != centro) { retarget = true; break; }
                    }
                }
            }

            // 5. Sincronizar la lista pública (gizmos/depuración)
            celdasActivas.Clear();
            celdasActivas.AddRange(celdasActivasSet);

            // Burbuja completa y jugador quieto: dormir hasta que cambie de celda
            if (!retarget)
                while (celdaObjetivo == centro) yield return null;
        }
    }

    private static readonly Vector3Int[] DireccionesAlcance =
    {
        Vector3Int.right, Vector3Int.left, Vector3Int.up, Vector3Int.down,
        new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1),
    };

    /// <summary>¿El jugador está en un macro de abismo (9)? Ahí no hay por dónde caminar: va el cubo.</summary>
    private bool CentroEnAbismo(Vector3Int centro)
    {
        Vector3Int m = CeldaAMacroChunk(centro);
        return ObtenerTipoMacroChunk(m.x, m.y, m.z) == 9;
    }

    /// <summary>
    /// Burbuja por ALCANCE: BFS por celdas vacías desde el jugador (hasta pasosAlcance pasos y sin
    /// salir del cubo de `radio`), más un anillo de 1 celda alrededor de cada celda alcanzada.
    ///
    /// El anillo hace falta porque cada celda genera solo las caras de SU lado -X/-Y/-Z (y las
    /// aristas/vértices miran a sus vecinas): la pared que ves en el lado +X del pasillo la
    /// instancia la celda sólida de al lado. Sin el anillo el pasillo quedaría con huecos.
    ///
    /// No se expande hacia el abismo (9): son celdas vacías sin fin y la burbuja volvería a ser
    /// el cubo entero. Las salas abiertas (7/10/11) sí se recorren: son todo vacío pero acotado.
    /// </summary>
    private void CalcularBurbujaPorAlcance(Vector3Int centro, int radio, HashSet<Vector3Int> salida)
    {
        salida.Clear();

        int rMin = Mathf.Clamp(radioCuboMinimo, 0, radio);
        for (int x = -rMin; x <= rMin; x++)
            for (int y = -rMin; y <= rMin; y++)
                for (int z = -rMin; z <= rMin; z++)
                    salida.Add(new Vector3Int(centro.x + x, centro.y + y, centro.z + z));

        var visitadas = new HashSet<Vector3Int>();
        var frontera = new Queue<(Vector3Int celda, int pasos)>();

        // Semillas: las celdas vacías del cubo mínimo (si el jugador quedó dentro de una pared o
        // en pleno salto, igual arranca desde lo que tiene al lado).
        foreach (Vector3Int c in salida)
        {
            if (!IsCellEmpty(c.x, c.y, c.z)) continue;
            if (visitadas.Add(c)) frontera.Enqueue((c, 0));
        }

        while (frontera.Count > 0)
        {
            var (celda, pasos) = frontera.Dequeue();

            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    for (int dz = -1; dz <= 1; dz++)
                        salida.Add(new Vector3Int(celda.x + dx, celda.y + dy, celda.z + dz));

            if (pasos >= pasosAlcance) continue;

            foreach (Vector3Int dir in DireccionesAlcance)
            {
                Vector3Int vecina = celda + dir;
                if (visitadas.Contains(vecina)) continue;

                Vector3Int d = vecina - centro;
                if (Mathf.Max(Mathf.Abs(d.x), Mathf.Max(Mathf.Abs(d.y), Mathf.Abs(d.z))) > radio) continue;
                if (!IsCellEmpty(vecina.x, vecina.y, vecina.z)) continue;

                Vector3Int m = CeldaAMacroChunk(vecina);
                if (ObtenerTipoMacroChunk(m.x, m.y, m.z) == 9) continue;

                visitadas.Add(vecina);
                frontera.Enqueue((vecina, pasos + 1));
            }
        }
    }

    /// <summary>
    /// Streaming de SALIDA: destruye de verdad las celdas que quedaron lejos y las saca de
    /// `mundoChunks`, devolviéndole la RAM al sistema. La burbuja sola nunca libera nada — solo
    /// hace SetActive(false), así que sin esto la memoria crece de forma monótona con todo lo que
    /// hayas pisado alguna vez.
    ///
    /// Es seguro porque la geometría es PURA POR SEMILLA: si volvés, `GenerarCelda` la reconstruye
    /// idéntica. Lo que NO es reproducible (un cofre saqueado, un item que agarraste, una puerta
    /// que abriste) vive en celdas marcadas como no descargables — esas se dejan en memoria,
    /// apagadas, exactamente como antes. Son pocas: la mayoría del mundo es pared y pasillo.
    ///
    /// Worker permanente, igual que WorkerBurbuja: sobrevive a los reinicios de semilla porque
    /// lee `celdaObjetivo` en cada pasada y `mundoChunks` se vacía solo.
    /// </summary>
    private IEnumerator WorkerDescarga()
    {
        var sw = new System.Diagnostics.Stopwatch();
        var candidatas = new List<Vector3Int>();

        while (true)
        {
            yield return new WaitForSeconds(Mathf.Max(0.5f, intervaloDescarga));

            if (radioDescarga <= 0 || !mundoListo) continue;

            Vector3Int centro = celdaObjetivo;

            // Histéresis dura: nunca descargar dentro de (burbuja + 4). Si el radio de descarga
            // quedara pegado al de la burbuja, caminar de ida y vuelta destruiría y regeneraría
            // las mismas celdas en bucle — el peor de los mundos (tirones Y sin ahorro real).
            int radioBurbuja = Mathf.Min(radioVision, 8);
            int r = Mathf.Max(radioDescarga, radioBurbuja + 4);

            // Se juntan primero y se destruye después: no se puede mutar mundoChunks mientras se
            // lo recorre.
            candidatas.Clear();
            foreach (KeyValuePair<Vector3Int, List<GameObject>> kv in mundoChunks)
            {
                Vector3Int c = kv.Key;
                if (celdasNoDescargables.Contains(c)) continue;

                int d = Mathf.Max(Mathf.Abs(c.x - centro.x),
                        Mathf.Max(Mathf.Abs(c.y - centro.y), Mathf.Abs(c.z - centro.z)));
                if (d > r) candidatas.Add(c);
            }

            sw.Restart();
            foreach (Vector3Int c in candidatas)
            {
                if (!mundoChunks.TryGetValue(c, out List<GameObject> objs)) continue;

                if (TieneObjetosConEstado(objs))
                {
                    // Veredicto permanente: esta celda no se toca más en ninguna pasada futura.
                    celdasNoDescargables.Add(c);
                    continue;
                }

                foreach (GameObject go in objs)
                    if (go != null) Destroy(go);

                DestruirContenedorCelda(c);
                mundoChunks.Remove(c);
                celdasActivasSet.Remove(c);
                if (descartarCacheAlDescargar) cacheCeldaVacia.Remove(c);

                if (sw.ElapsedMilliseconds >= msPresupuestoDescarga)
                {
                    yield return null;
                    sw.Restart();
                    // El jugador pudo haberse movido: si el centro cambió, esta lista ya no vale.
                    if (celdaObjetivo != centro) break;
                }
            }

            PodarCacheCeldaVacia(centro, r);
        }
    }

    /// <summary>
    /// Mantiene acotado `cacheCeldaVacia`, que es el diccionario más grande del generador (una
    /// entrada por CELDA, no por chunk). Descargar celdas no alcanza para acotarlo: los BFS de
    /// pathfinding (rutas de centinelas, búsqueda de celda de la cámara del menú) llaman a
    /// IsCellEmpty sobre miles de celdas que nunca se generan ni entran en `mundoChunks`, así que
    /// esas entradas quedarían huérfanas para siempre.
    ///
    /// Solo barre cuando se pasó del tope, para no pagar el escaneo en cada pasada. Descartar es
    /// gratis en corrección: el valor es puro por semilla y se recalcula solo si vuelve a hacer
    /// falta.
    /// </summary>
    private void PodarCacheCeldaVacia(Vector3Int centro, int radio)
    {
        if (maxEntradasCacheCelda <= 0) return;
        if (cacheCeldaVacia.Count <= maxEntradasCacheCelda) return;

        var lejanas = new List<Vector3Int>();
        foreach (KeyValuePair<Vector3Int, bool> kv in cacheCeldaVacia)
        {
            Vector3Int c = kv.Key;
            int d = Mathf.Max(Mathf.Abs(c.x - centro.x),
                    Mathf.Max(Mathf.Abs(c.y - centro.y), Mathf.Abs(c.z - centro.z)));
            if (d > radio) lejanas.Add(c);
        }

        foreach (Vector3Int c in lejanas) cacheCeldaVacia.Remove(c);
    }

    /// <summary>
    /// ¿Esta celda contiene algo cuyo estado NO se puede reconstruir desde la semilla? Si sí, no
    /// se descarga nunca (un cofre ya saqueado volvería lleno, un item que agarraste reaparecería).
    /// La lista es deliberadamente generosa: equivocarse de más solo cuesta un poco de RAM,
    /// equivocarse de menos duplica objetos de gameplay.
    /// </summary>
    private static bool TieneObjetosConEstado(List<GameObject> objs)
    {
        foreach (GameObject go in objs)
        {
            if (go == null) continue;

            if (go.GetComponentInChildren<NPCHabitante>(true) != null) return true;
            if (go.GetComponentInChildren<NotaMundo>(true) != null) return true;
            if (go.GetComponentInChildren<ItemSpawner>(true) != null) return true;
            if (go.GetComponentInChildren<PuntoSpawnItem>(true) != null) return true;
            if (go.GetComponentInChildren<InventoryItem>(true) != null) return true;
            if (go.GetComponentInChildren<PuertaInteractiva>(true) != null) return true;
            if (go.GetComponentInChildren<Centinela>(true) != null) return true;
            if (go.GetComponentInChildren<BotonMundoInteractivo>(true) != null) return true;
            if (go.GetComponentInChildren<MarcaObjetoEspecial>(true) != null) return true;
            // Viviendas: guardan inventario/reservas propias (StatsVivienda no se chequea directo
            // porque es una clase de datos plana, no un Component — se chequean sus portadores).
            if (go.GetComponentInChildren<PantallaInventarioVivienda>(true) != null) return true;
            if (go.GetComponentInChildren<SeccionSala>(true) != null) return true;
        }
        return false;
    }

    private void GenerarYActivarCelda(Vector3Int celda)
    {
        if (!mundoChunks.ContainsKey(celda))
        {
            try
            {
                GenerarCelda(celda);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error generando celda {celda}: {e.Message}");
            }
        }

        if (mundoChunks.ContainsKey(celda))
        {
            foreach (GameObject obj in mundoChunks[celda])
            {
                if (obj != null) obj.SetActive(true);
            }
        }
    }

    private float ObtenerDensidad(int mx, int my, int mz)
    {
        // Usamos los offsets inicializados en Start para que cambie según la semilla
        float nx = (mx + offsetX) * escalaDensidad;
        float ny = (my + offsetY) * escalaDensidad;
        float nz = (mz + offsetZ) * escalaDensidad;

        // Simulamos ruido 3D promediando 3 muestras 2D en distintos planos
        float xy = Mathf.PerlinNoise(nx, ny);
        float yz = Mathf.PerlinNoise(ny, nz);
        float zx = Mathf.PerlinNoise(nz, nx);

        return (xy + yz + zx) / 3f;
    }

    /// <summary>
    /// Toma una pieza exterior aleatoria activa cerca de la posición dada, la desregistra del
    /// chunk al que pertenecía y la devuelve. Quien la reciba puede agregarle Rigidbody, aplicar
    /// fuerzas, programar su destrucción, etc. — esta función NO añade físicas.
    /// </summary>
    public GameObject TomarPiezaExteriorAleatoria(Vector3 centro, float radio, string[] palabrasClave)
    {
        if (palabrasClave == null || palabrasClave.Length == 0) return null;
        if (mundoChunks == null || mundoChunks.Count == 0) return null;

        int cellsR = Mathf.CeilToInt(radio / cellSize);
        Vector3 origin = transform.position;
        Vector3 local = centro - origin;
        Vector3Int centroCelda = new Vector3Int(
            Mathf.FloorToInt(local.x / cellSize),
            Mathf.FloorToInt(local.y / cellSize),
            Mathf.FloorToInt(local.z / cellSize)
        );

        // Recolectar candidatos: piezas activas, dentro del radio y que matcheen las palabras clave
        List<(Vector3Int celda, int idx, GameObject obj)> candidatos = new List<(Vector3Int, int, GameObject)>();
        for (int x = -cellsR; x <= cellsR; x++)
            for (int y = -cellsR; y <= cellsR; y++)
                for (int z = -cellsR; z <= cellsR; z++)
                {
                    Vector3Int c = centroCelda + new Vector3Int(x, y, z);
                    if (!mundoChunks.TryGetValue(c, out List<GameObject> lista)) continue;
                    for (int i = 0; i < lista.Count; i++)
                    {
                        GameObject obj = lista[i];
                        if (obj == null || !obj.activeInHierarchy) continue;
                        if (!CoincideAlgunaPalabra(obj.name, palabrasClave)) continue;
                        if (Vector3.Distance(obj.transform.position, centro) > radio) continue;
                        candidatos.Add((c, i, obj));
                    }
                }

        if (candidatos.Count == 0) return null;
        var sel = candidatos[Random.Range(0, candidatos.Count)];

        // Desregistrar: el chunk ya no es responsable de ella (la burbuja no la apagará)
        mundoChunks[sel.celda].RemoveAt(sel.idx);
        // Despegarla del transform del WorldGenerator para que vuele libre
        sel.obj.transform.SetParent(null);
        return sel.obj;
    }

    private bool CoincideAlgunaPalabra(string nombre, string[] palabras)
    {
        for (int i = 0; i < palabras.Length; i++)
            if (!string.IsNullOrEmpty(palabras[i]) && nombre.Contains(palabras[i])) return true;
        return false;
    }

    /// <summary>
    /// Devuelve el tipo de Macro Chunk en la posición mundo dada.
    /// Útil para sistemas externos (sonido ambiente, niebla, etc.) que necesitan saber
    /// si el jugador está dentro de una estructura o en el vacío.
    /// Tipos: 1=Sala Chica (ahora solo el Cuartel de centinelas), 2/3/4=Pasillos,
    ///        5/8=Intersecciones, 6=Pozo, 7=Sala Grande (espacio enorme con pilares),
    ///        9=Abismo (void puro, nada), 10=Sala Colosal (la isla entera vaciada en una sola nave),
    ///        11=Sala Comunidad (vivienda: macro entero hueco como la Sala Grande, con pilares).
    /// </summary>
    public int TipoMacroChunkEnPosicion(Vector3 worldPos)
    {
        Vector3 local = worldPos - transform.position;
        int x = Mathf.FloorToInt(local.x / cellSize);
        int y = Mathf.FloorToInt(local.y / cellSize);
        int z = Mathf.FloorToInt(local.z / cellSize);
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        return ObtenerTipoMacroChunk(mx, my, mz);
    }

    /// <summary>
    /// Tipo de las viviendas/comunidades. Antes eran Sala Chica (1), pero en un 3x3 no entra una
    /// comunidad: ahora ocupan el macro chunk entero, hueco como la Sala Grande (7). La identidad
    /// de una vivienda sigue siendo su macro chunk, así que todo lo que la busca por macro
    /// (DatosVivienda, NPC, HUD, bitácora) no cambia. El cuartel de centinelas se queda en 1.
    /// </summary>
    public const int TipoComunidad = 11;

    /// <summary>¿Este tipo de macro chunk es una vivienda/comunidad?</summary>
    public static bool EsTipoComunidad(int tipo) => tipo == TipoComunidad;

    /// <summary>¿Este tipo tiene RoomData asignada? (Cuartel en Sala Chica o comunidad.)</summary>
    private static bool EsTipoConRoomData(int tipo) => tipo == 1 || tipo == TipoComunidad;

    /// <summary>
    /// Sala Grande (7) y Comunidad (11): macro entero hueco con piso en ly==0. Comparten tallado,
    /// conexiones y pilares; lo que las distingue es el contenido (la comunidad tiene RoomData).
    /// </summary>
    private static bool EsTipoSalaAbierta(int tipo) => tipo == 7 || tipo == TipoComunidad;

    /// <summary>
    /// Celdas actualmente activas (generadas y encendidas) en la burbuja alrededor del jugador.
    /// Lee directo del set en tiempo real (`celdasActivasSet`), NO de `celdasActivas` (esa lista
    /// solo se sincroniza al completar cada pasada entera del streaming — puede quedar vacía o
    /// desactualizada por varios segundos justo después de cargar la escena).
    /// </summary>
    public IEnumerable<Vector3Int> CeldasActivas => celdasActivasSet;

    /// <summary>Convierte una posición de mundo a coordenadas de celda de la grilla.</summary>
    public Vector3Int MundoACelda(Vector3 worldPos)
    {
        Vector3 local = worldPos - transform.position;
        return new Vector3Int(
            Mathf.FloorToInt(local.x / cellSize),
            Mathf.FloorToInt(local.y / cellSize),
            Mathf.FloorToInt(local.z / cellSize));
    }

    /// <summary>Macro chunk (el id natural de una vivienda) que contiene una posición de mundo.</summary>
    public Vector3Int MundoAMacroChunk(Vector3 worldPos)
    {
        return CeldaAMacroChunk(MundoACelda(worldPos));
    }

    /// <summary>Macro chunk que contiene la celda dada.</summary>
    public Vector3Int CeldaAMacroChunk(Vector3Int celda)
    {
        return new Vector3Int(
            Mathf.FloorToInt((float)celda.x / macroSize),
            Mathf.FloorToInt((float)celda.y / macroSize),
            Mathf.FloorToInt((float)celda.z / macroSize));
    }

    /// <summary>Posición de mundo del piso, en el centro horizontal de la celda dada.</summary>
    public Vector3 CeldaACentroMundoPiso(Vector3Int celda)
    {
        return transform.position + new Vector3(
            celda.x * cellSize + cellSize / 2f,
            celda.y * cellSize,
            celda.z * cellSize + cellSize / 2f);
    }

    /// <summary>
    /// Cuartel de centinelas (Sala Chica tipo 1 cuya RoomData tenga `esCuartelCentinelas`) MÁS
    /// CERCANO a una posición. Devuelve la celda central habitable de la sala (lx=2, ly=1, lz=2).
    ///
    /// Se resuelve ENTERAMENTE POR CÁLCULO sobre la semilla: no mira la escena, ni la burbuja, ni
    /// lo que esté generado — solo las mismas funciones de hash/densidad que usa la generación.
    /// Misma semilla + misma posición ⇒ mismo cuartel, esté ese chunk instanciado o no.
    ///
    /// Recorre CÁSCARAS concéntricas de macro chunks hacia afuera y corta en la primera que tenga
    /// uno, así que `radioMacros` pasa a ser un TECHO y no un costo fijo: si hay un cuartel al
    /// lado, sale en la primera cáscara sin importar lo alto que esté el tope. Eso permite subir
    /// el radio para que la ronda nunca falle, sin pagarlo cuando hay uno cerca.
    ///
    /// Dentro de cada chunk el filtro BARATO va primero: ObtenerRoomDataParaMacro es un hash puro,
    /// mientras que ObtenerTipoMacroChunk paga Perlin + lógica de isla + BFS de conectividad. Como
    /// la RoomData se asigna por hash con independencia del tipo, preguntar "¿le tocaría cuartel?"
    /// antes de "¿es vivienda?" descarta la gran mayoría de los chunks sin tocar la parte cara, y
    /// da exactamente el mismo resultado que el orden inverso.
    /// </summary>
    public bool TryEncontrarSalaCentinela(Vector3 cerca, int radioMacros, out Vector3Int celdaCentral)
    {
        celdaCentral = default;
        Vector3Int c = CeldaAMacroChunk(MundoACelda(cerca));

        for (int r = 0; r <= Mathf.Max(0, radioMacros); r++)
        {
            float mejorDist = float.MaxValue;
            Vector3Int mejor = default;
            bool encontrada = false;

            void Considerar(int mx, int my, int mz)
            {
                RoomData sala = ObtenerRoomDataParaMacro(mx, my, mz);
                if (sala == null || !sala.esCuartelCentinelas) return;
                if (ObtenerTipoMacroChunk(mx, my, mz) != 1) return;

                Vector3Int central = new Vector3Int(mx * macroSize + 2, my * macroSize + 1, mz * macroSize + 2);
                float d = Vector3.Distance(CeldaACentroMundoPiso(central), cerca);
                if (d < mejorDist) { mejorDist = d; mejor = central; encontrada = true; }
            }

            // Solo la CÁSCARA de radio r: si (mx,my) ya está en el borde, toda su columna Z
            // pertenece a la cáscara; si no, solo las dos tapas en Z. Lo de adentro ya se miró
            // en las iteraciones anteriores.
            for (int mx = c.x - r; mx <= c.x + r; mx++)
                for (int my = c.y - r; my <= c.y + r; my++)
                {
                    if (Mathf.Abs(mx - c.x) == r || Mathf.Abs(my - c.y) == r)
                    {
                        for (int mz = c.z - r; mz <= c.z + r; mz++) Considerar(mx, my, mz);
                    }
                    else
                    {
                        Considerar(mx, my, c.z - r);
                        if (r > 0) Considerar(mx, my, c.z + r);
                    }
                }

            // Primera cáscara con un cuartel ⇒ es el más cercano, no hace falta seguir abriendo.
            if (encontrada) { celdaCentral = mejor; return true; }
        }

        return false;
    }

    /// <summary>
    /// ¿Estas dos posiciones caen en la MISMA isla? Fuera de toda isla (puentes, vacío) devuelve
    /// false aunque las dos estén afuera: "el mismo vacío" no es una isla compartida.
    /// </summary>
    public bool MismaIsla(Vector3 a, Vector3 b)
    {
        Vector3Int ma = CeldaAMacroChunk(MundoACelda(a));
        Vector3Int mb = CeldaAMacroChunk(MundoACelda(b));
        if (!EnIsla(ma.x, ma.y, ma.z) || !EnIsla(mb.x, mb.y, mb.z)) return false;
        return RegionDeChunk(ma.x, ma.y, ma.z) == RegionDeChunk(mb.x, mb.y, mb.z);
    }

    /// <summary>
    /// Elige AL AZAR una celda pisable de la isla que contiene `desde`, para que una entidad
    /// patrulle toda su isla en vez de dar vueltas siempre por el mismo rincón. Devuelve false si
    /// `desde` no está en ninguna isla (ej. cruzando un puente) — ahí quien llame debería caer a
    /// su comportamiento de vagabundeo local.
    ///
    /// "Pisable" = celda vacía con algo sólido justo debajo. Ese test vale para todos los tipos sin
    /// casos especiales: en pasillos y salas da los ly de piso, y en una Sala Colosal da solo la
    /// planta baja (el resto del volumen es aire y no se puede caminar).
    ///
    /// El muestreo es por macro chunk al azar dentro del volumen de la isla, y dentro de él se
    /// juntan las celdas pisables de las dos alturas que usa el generador (ly 1 y 3). Determinista
    /// solo en la forma del mundo, NO en la elección: usa el Random de Unity a propósito para que
    /// dos centinelas de la misma isla no patrullen exactamente el mismo recorrido.
    /// </summary>
    public bool TryElegirCeldaPatrullaEnIsla(Vector3 desde, out Vector3Int celda, int intentos = 16)
    {
        celda = default;

        Vector3Int macro = CeldaAMacroChunk(MundoACelda(desde));
        if (!EnIsla(macro.x, macro.y, macro.z)) return false;

        Vector3Int region = RegionDeChunk(macro.x, macro.y, macro.z);
        Vector3Int centro = CentroIsla(region.x, region.y, region.z, out int radio, out int radioY, out _);

        List<Vector3Int> pisables = new List<Vector3Int>();

        for (int intento = 0; intento < Mathf.Max(1, intentos); intento++)
        {
            int mx = centro.x + Random.Range(-radio, radio + 1);
            int my = centro.y + Random.Range(-radioY, radioY + 1);
            int mz = centro.z + Random.Range(-radio, radio + 1);
            if (!EnIsla(mx, my, mz)) continue;

            int tipo = ObtenerTipoMacroChunk(mx, my, mz);
            if (tipo == 9) continue; // vacío puro: nada donde pararse

            // Las viviendas son casas de gente: la ronda pasa por fuera (pasillos, cruces, pozos),
            // no se mete adentro. El CUARTEL sí está permitido aunque también sea Sala Chica —
            // es su propia base.
            if (!centinelasEntranAViviendas && EsTipoComunidad(tipo))
                continue;

            pisables.Clear();
            foreach (int ly in new[] { 1, 3 })
                for (int lx = 0; lx < macroSize; lx++)
                    for (int lz = 0; lz < macroSize; lz++)
                    {
                        int x = mx * macroSize + lx;
                        int y = my * macroSize + ly;
                        int z = mz * macroSize + lz;
                        if (IsCellEmpty(x, y, z) && !IsCellEmpty(x, y - 1, z))
                            pisables.Add(new Vector3Int(x, y, z));
                    }

            if (pisables.Count > 0)
            {
                celda = pisables[Random.Range(0, pisables.Count)];
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// ¿Esta celda cae en una vivienda donde los centinelas NO tienen por qué meterse?
    ///
    /// El CUARTEL queda siempre permitido aunque también sea Sala Chica: es su base y tienen que
    /// poder volver. Filtrar solo el destino de la ronda no alcanzaba — por eso este helper se usa
    /// en las TRES vías por las que un centinela elige a dónde ir (punto de interés, ruta de
    /// patrulla y vagabundeo). La ruta es la que más se escapaba: un destino legítimo del otro
    /// lado de una casa hacía que la cruzaran por adentro.
    /// </summary>
    public bool EsCeldaDeViviendaVedada(Vector3Int celda)
    {
        if (centinelasEntranAViviendas) return false;
        Vector3Int m = CeldaAMacroChunk(celda);
        return EsTipoComunidad(ObtenerTipoMacroChunk(m.x, m.y, m.z));
    }

    /// <summary>Igual que EsCeldaDeViviendaVedada pero desde una posición de mundo.</summary>
    public bool EsPosicionDeViviendaVedada(Vector3 mundo) => EsCeldaDeViviendaVedada(MundoACelda(mundo));

    /// <summary>
    /// BFS de celdas vacías (6 vecinos) desde `desde` hasta `hasta`. Si encuentra camino
    /// dentro del presupuesto `maxNodos`, llena `ruta` (incluye ambos extremos) y devuelve
    /// true. Pensado para que entidades (centinelas) caminen por los CENTROS de las celdas
    /// en vez de cortar camino en línea recta a través de paredes.
    ///
    /// `bloqueada` (opcional) marca celdas por las que NO se puede pasar aunque estén vacías.
    /// La celda de ORIGEN nunca se bloquea: si un centinela ya quedó dentro de una vivienda, tiene
    /// que poder salir caminando. El DESTINO tampoco, para no romper llamadas con destino explícito
    /// (volver al cuartel, etc.).
    /// </summary>
    public bool TryCalcularRutaCeldas(Vector3Int desde, Vector3Int hasta, int maxNodos, List<Vector3Int> ruta, System.Func<Vector3Int, bool> bloqueada = null)
    {
        ruta.Clear();
        if (desde == hasta) { ruta.Add(desde); return true; }

        Vector3Int[] vecinos =
        {
            new Vector3Int( 1, 0, 0), new Vector3Int(-1, 0, 0),
            new Vector3Int( 0, 0, 1), new Vector3Int( 0, 0,-1),
            new Vector3Int( 0, 1, 0), new Vector3Int( 0,-1, 0),
        };

        var visitado = new Dictionary<Vector3Int, Vector3Int>(); // celda -> desde dónde se llegó
        var cola = new Queue<Vector3Int>();
        visitado[desde] = desde;
        cola.Enqueue(desde);

        while (cola.Count > 0 && visitado.Count < maxNodos)
        {
            Vector3Int actual = cola.Dequeue();
            foreach (Vector3Int d in vecinos)
            {
                Vector3Int sig = actual + d;
                if (visitado.ContainsKey(sig)) continue;
                if (!IsCellEmpty(sig.x, sig.y, sig.z)) continue;
                if (bloqueada != null && sig != hasta && bloqueada(sig)) continue;
                visitado[sig] = actual;
                if (sig == hasta)
                {
                    // Reconstruir camino de atrás hacia adelante
                    Vector3Int cursor = hasta;
                    while (cursor != desde)
                    {
                        ruta.Add(cursor);
                        cursor = visitado[cursor];
                    }
                    ruta.Add(desde);
                    ruta.Reverse();
                    return true;
                }
                cola.Enqueue(sig);
            }
        }
        return false;
    }

    /// <summary>
    /// Devuelve la RoomData asignada deterministamente a un macro chunk de Sala (tipo 1).
    /// Si el chunk no es una sala o no hay RoomData configuradas, retorna null.
    /// La asignación es estable: mismo macro chunk siempre devuelve la misma RoomData.
    ///
    /// La elección es PONDERADA por `RoomData.pesoAparicion` (ruleta): así una sala especial
    /// (ej. el cuartel de centinelas) puede ser rara sin necesidad de rellenar el array con
    /// copias de las comunes. Con todos los pesos en 1 el reparto es uniforme.
    ///
    /// ÚNICO punto donde se elige la RoomData de un macro chunk: si esto cambia, cambia para
    /// todos los consumidores (celda central, loot, secciones, cuarteles) — no replicar la
    /// lógica en otro lado o se desincronizan.
    /// </summary>
    private RoomData ObtenerRoomDataParaMacro(int mx, int my, int mz)
    {
        if (salasGrandesPosibles == null || salasGrandesPosibles.Length == 0) return null;

        // Cuartel garantizado de la isla: ese chunk devuelve SIEMPRE una RoomData de cuartel, sin
        // pasar por la ruleta ponderada. Es lo que hace que la garantía sea real y no un "quizás".
        if (EsChunkCuartelDeIsla(mx, my, mz))
        {
            RoomData cuartel = ElegirRoomDataCuartel(mx, my, mz);
            if (cuartel != null) return cuartel;
        }

        int hash = semillaDelMundo + mx * 91827 + my * 12453 + mz * 36251;
        Random.State prev = Random.state;
        Random.InitState(hash);

        // Las RoomData de CUARTEL no entran en la ruleta: el ÚNICO cuartel de una isla es el del
        // chunk garantizado (rama de arriba). Antes el roll ponderado podía asignarle la RoomData
        // de cuartel a cualquier vivienda común — se veía como vivienda pero calificaba en
        // TryEncontrarSalaCentinela, y los centinelas aparecían "adentro de una vivienda",
        // incluso pegados al spawn. pesoAparicion de los cuarteles queda sin efecto.
        // (Único caso donde se respetan en la ruleta: si TODAS las RoomData son cuartel, para no
        // devolver null y dejar salas vacías en un proyecto mal configurado.)
        int normalesDisponibles = 0;
        float pesoTotal = 0f;
        foreach (RoomData s in salasGrandesPosibles)
        {
            if (s == null || s.esCuartelCentinelas) continue;
            normalesDisponibles++;
            pesoTotal += Mathf.Max(0f, s.pesoAparicion);
        }
        bool soloHayCuarteles = normalesDisponibles == 0;

        bool Elegible(RoomData s) => s != null && (soloHayCuarteles || !s.esCuartelCentinelas);

        RoomData sala = null;
        if (pesoTotal <= 0f)
        {
            // Todos los pesos en 0 (o solo cuarteles): reparto uniforme entre las elegibles
            int n = 0;
            foreach (RoomData s in salasGrandesPosibles)
                if (Elegible(s)) n++;
            if (n > 0)
            {
                int idx = Random.Range(0, n);
                foreach (RoomData s in salasGrandesPosibles)
                {
                    if (!Elegible(s)) continue;
                    if (idx-- == 0) { sala = s; break; }
                }
            }
        }
        else
        {
            float tirada = Random.value * pesoTotal;
            foreach (RoomData s in salasGrandesPosibles)
            {
                if (s == null || s.esCuartelCentinelas) continue;
                tirada -= Mathf.Max(0f, s.pesoAparicion);
                if (tirada <= 0f) { sala = s; break; }
            }
            // Guard por error de redondeo del float: quedarse con la última válida
            if (sala == null)
                for (int i = salasGrandesPosibles.Length - 1; i >= 0; i--)
                    if (salasGrandesPosibles[i] != null && !salasGrandesPosibles[i].esCuartelCentinelas) { sala = salasGrandesPosibles[i]; break; }
        }

        Random.state = prev;
        return sala;
    }

    private int ObtenerTipoMacroChunk(int mx, int my, int mz)
    {
        Vector3Int k = new Vector3Int(mx, my, mz);
        if (cacheTipoChunk.TryGetValue(k, out int cached)) return cached;
        int tipoCalc = CalcularTipoMacroChunk(mx, my, mz);
        cacheTipoChunk[k] = tipoCalc;
        return tipoCalc;
    }

    private int CalcularTipoMacroChunk(int mx, int my, int mz)
    {
        // Forzar una comunidad en el spawn para evitar quedar atrapado (y que spawnEnVivienda
        // tenga al menos una casa en la isla de origen).
        if (mx == 0 && my == 0 && mz == 0) return TipoComunidad;

        // ISLAS: fuera de las islas todo es vacío, salvo los puentes que las conectan.
        // (Bloque de alcance para las variables locales del branch de isla.)
        {
            bool enIsla = EnIsla(mx, my, mz);
            int tipoPuente = TipoPuente(mx, my, mz);

            if (!enIsla)
            {
                if (tipoPuente != 0) return tipoPuente;
                // Islas apiladas: la columna-pozo sigue por el vacío hasta la isla de arriba.
                if (EsColumnaPozoEnVacio(mx, my, mz)) return 6;
                return 9;
            }

            // 0) SALA COLOSAL: esta isla no se subdivide en nada — su volumen ENTERO es una sola
            //    sala. Se decide antes que la columna-pozo, las lanes y la porosidad: ninguno de
            //    esos sistemas aplica adentro, porque no hay "adentro" que tallar más que el hueco.
            //    El acceso lo abre el puente que llega desde afuera: su lane termina contra la
            //    cáscara y el tallado de conectores (HasConnection del tipo 10) le perfora la boca.
            if (EsIslaColosalDeChunk(mx, my, mz)) return 10;

            // DENTRO de la isla, dos forzados que garantizan que siempre se puede salir:
            // 1) Columna central = POZO vertical (tipo 6): el "shaft" del monolito. Conecta
            //    todos los niveles de la isla entre sí y desemboca en el nivel base, donde
            //    corren los puentes. Desde cualquier piso, encontrás la columna → bajás → salís.
            Vector3Int regionIsla = RegionDeChunk(mx, my, mz);
            Vector3Int centroIsla = CentroIsla(regionIsla.x, regionIsla.y, regionIsla.z, out _, out _);
            if (mx == centroIsla.x && mz == centroIsla.z) return 6;

            // 2) Las lanes de puente ATRAVIESAN la isla a nivel base hasta la columna central:
            //    el puente no muere en el casco — desemboca en el corazón de la isla.
            if (tipoPuente != 0) return tipoPuente;

            // 2.5) CUARTEL GARANTIZADO: el chunk elegido como cuartel de la isla se fuerza a Sala
            //    Chica ANTES de porosidad/coherencia/borde — cueste lo que cueste. Si el único
            //    lugar disponible toca el vacío, el cuartel va igual ahí: preferimos una sala de
            //    borde imperfecta antes que una isla sin cuartel (los centinelas no tendrían de
            //    dónde salir) o que una vivienda común haga de cuartel.
            if (EsChunkCuartelDeIsla(mx, my, mz)) return 1;

            // 2.6) CUPO DE SALAS: las viviendas de la isla son las que eligió SalasDeIsla, y nada
            //    más. Se pueden forzar acá porque se eligen SOLO entre chunks de núcleo (no porosos,
            //    conectados, sin tocar el vacío), así que igual habrían pasado los pasos 3/4/5.
            //    El cuartel ya salió arriba como Sala Chica (1); el resto son comunidades (11).
            if (EsChunkSalaDeIsla(mx, my, mz)) return TipoComunidad;

            // 3) POROSIDAD: chunks de baja densidad son VACÍO también dentro de la isla.
            //    La isla no es un bloque encapsulado sino un ENJAMBRE de estructuras expuestas
            //    al void, cada una con su propia piel (como los tubos de puente) — sin paredes
            //    contenedoras gigantes. La columna-pozo y las lanes (forzadas arriba) garantizan
            //    el esqueleto conectado igual.
            if (ObtenerDensidad(mx, my, mz) < umbralVacioIsla) return 9;

            // 4) COHERENCIA: si la porosidad dejó este chunk AISLADO del esqueleto de la isla
            //    (sin cadena de vecinos hasta la columna-pozo/lanes), se descarta → void.
            //    Nada de pedazos de pasillo flotando sueltos en la nada.
            if (!ChunksConectadosDeIsla(regionIsla).Contains(new Vector3Int(mx, my, mz))) return 9;

            // 5) BORDE DE ISLA → SOLO PASILLOS: los chunks de estructura que tocan el void no
            //    pueden ser salas/cruces (sus interiores tallados grandes quedarían "destapados"
            //    en corte contra el vacío). Las salas viven en el NÚCLEO, siempre cerradas.
            //    (El chequeo del vecino usa la misma cadena candidato+conectividad+lane — NO el
            //    tipo final, que causaría recursión infinita entre vecinos.)
            if (ChunkTocaVoid(mx, my, mz))
            {
                int hashBorde = semillaDelMundo + mx * 60493 + my * 19087 + mz * 43093;
                Random.State prevBorde = Random.state;
                Random.InitState(hashBorde);
                int[] tiposBorde = { 2, 3, 4 }; // pasillos: recto Z, recto X, en L
                int tipoBorde = tiposBorde[Random.Range(0, tiposBorde.Length)];
                Random.state = prevBorde;
                return tipoBorde;
            }

            // 6) El núcleo de la isla: tipado por densidad clásico (cae al código de abajo).
        }

        float densidad = ObtenerDensidad(mx, my, mz);

        // Generador pseudoaleatorio basado en coordenadas del Macro Chunk
        int hash = semillaDelMundo + mx * 73856 + my * 19349 + mz * 83492;
        Random.State estadoViejo = Random.state;
        Random.InitState(hash);

        int tipo;

        if (densidad > umbralDensidadAlta)
        {
            // Densidad Alta: Complejos Industriales habitables
            // Tipos: 5 (Intersección +), 6 (Pozo), 8 (Intersección T).
            //
            // La Sala Chica (1) YA NO sale por acá: las viviendas las reparte SalasDeIsla con un
            // cupo por isla (paso 2.6). Si siguiera en esta ruleta, cada chunk del núcleo tiraría
            // sus propios dados y el tope no serviría de nada. Los chunks densos que no ganaron
            // cupo se vuelven intersecciones/pozos, así que el núcleo no queda hueco.
            // (Por lo mismo, el remap de IslaSinViviendas ya no hace falta acá: esa decisión se
            // toma dentro de SalasDeIsla, que devuelve solo el cuartel.)
            int[] tiposAltos = { 5, 6, 8 };
            tipo = tiposAltos[Random.Range(0, tiposAltos.Length)];
        }
        else if (densidad > umbralDensidadMedia)
        {
            // Densidad Media: Pasillos y Caminos
            // Tipos: 2 (Pasillo Z), 3 (Pasillo X), 4 (Pasillo L)
            int[] tiposMedios = { 2, 3, 4 };
            tipo = tiposMedios[Random.Range(0, tiposMedios.Length)];
        }
        else if (densidad > umbralDensidadBaja)
        {
            // Densidad Baja: Sala Grande — espacio enorme con pilares gigantes en las esquinas.
            // Antes era llamada "Abismo" pero visualmente es más una sala monumental que un vacío.
            tipo = 7;
        }
        else
        {
            // Densidad Muy Baja: Abismo Verdadero — literalmente nada (sin pilares, sin puentes).
            // Solo void puro, perfecto para que los drones vuelen y para sensación de inmensidad.
            tipo = 9;
        }

        Random.state = estadoViejo;
        return tipo;
    }

    private bool HasConnection(int type, Vector3Int dir, int ly)
    {
        // Abismo Verdadero (9): NUNCA conecta — void puro, sin entradas.
        if (type == 9) return false;

        // Sala Grande (7) y Comunidad (11): conectan en TODAS las direcciones a la altura del
        // pasillo (ly==1). El piso sólido en ly==0 garantiza que el jugador pise algo al cruzar.
        if (EsTipoSalaAbierta(type))
        {
            return ly == 1; // toda dirección sirve mientras sea la altura de pasillo
        }

        // Sala Colosal (10): igual que la Sala Grande, acepta boca desde cualquier lado a ly==1.
        // A diferencia del 7, el 10 SÍ pasa por el tallado de conectores: así el puente que llega
        // desde afuera perfora la cáscara. Contra el vacío (9) no se talla nunca, así que la
        // cáscara solo se abre donde de verdad llega un pasillo.
        if (type == 10)
        {
            return ly == 1;
        }

        // Para los demás tipos, las conexiones horizontales ocurren a la altura estándar ly == 1
        if (ly != 1) return false;

        switch (type)
        {
            case 1: // Sala Grande: conecta a todos lados
            case 5: // Intersección +: conecta a todos lados
            case 6: // Pozo Vertical: conecta a todos lados para poder entrar
                return true;

            case 2: // Pasillo Recto Z: conecta en Z (atrás/adelante)
                return dir == Vector3Int.back || dir == Vector3Int.forward;

            case 3: // Pasillo Recto X: conecta en X (izquierda/derecha)
                return dir == Vector3Int.left || dir == Vector3Int.right;

            case 4: // Pasillo en L: conecta a la derecha (X+) y adelante (Z+)
                return dir == Vector3Int.right || dir == Vector3Int.forward;

            case 8: // Intersección T: conecta a la izquierda (X-), derecha (X+) y adelante (Z+)
                return dir == Vector3Int.left || dir == Vector3Int.right || dir == Vector3Int.forward;

            default:
                return false;
        }
    }

    public bool IsCellEmpty(int x, int y, int z)
    {
        Vector3Int k = new Vector3Int(x, y, z);
        if (cacheCeldaVacia.TryGetValue(k, out bool cached)) return cached;
        bool vacia = CalcularCeldaVacia(x, y, z);
        cacheCeldaVacia[k] = vacia;
        return vacia;
    }

    /// <summary>
    /// Instancia a las personas que viven en la vivienda y les arma la rutina. Se registran en la
    /// celda central, así se descargan y regeneran con ella.
    /// </summary>
    private void InstanciarHabitantesRutina(Vector3Int celdaCentral, Vector3Int macro)
    {
        if (prefabsHabitantesRutina == null || prefabsHabitantesRutina.Length == 0) return;
        if (habitantesPorVivienda <= 0) return;

        var rng = new System.Random(semillaDelMundo ^ (macro.x * 40503) ^ (macro.y * 13931) ^ (macro.z * 91711));

        // La misión de BUSCAR OTRA VIVIENDA ya no la da un NPC fijo en el centro: la tiene uno de
        // los que pasean, elegido por semilla (hash aparte, así no cambia quién sale ni su rutina).
        int hashElegido = semillaDelMundo ^ (macro.x * 7919) ^ (macro.y * 104729) ^ (macro.z * 1299709);
        int elegidoMisionVivienda = (int)((uint)hashElegido % (uint)habitantesPorVivienda);

        for (int i = 0; i < habitantesPorVivienda; i++)
        {
            GameObject prefab = prefabsHabitantesRutina[rng.Next(prefabsHabitantesRutina.Length)];
            if (prefab == null) continue;

            GameObject go = Instantiate(prefab, CeldaACentroMundoPiso(celdaCentral), Quaternion.identity, transform);
            HabitanteRutina rutina = go.GetComponent<HabitanteRutina>();
            if (rutina == null)
            {
                Debug.LogWarning($"[Habitantes] El prefab '{prefab.name}' no tiene HabitanteRutina: no sabe adónde caminar. Se descarta.");
                Destroy(go);
                continue;
            }
            rutina.Inicializar(this, macro, i);
            if (i == elegidoMisionVivienda) rutina.AsignarMisionVivienda();
            go.name = $"{prefab.name} · vivienda {macro} · #{i}{(i == elegidoMisionVivienda ? " · misión vivienda" : "")}";
            go.SetActive(false); // lo prende la burbuja junto con el resto de la celda
            RegistrarEnCelda(celdaCentral, go);
        }
    }

    // ---------- Pilares de la comunidad ----------

    /// <summary>
    /// Pone de 1 a N pilares en VÉRTICES interiores de la planta (la esquina compartida por 4
    /// celdas), nunca en el borde de la sala. Un vértice vale si sus 4 celdas están huecas en planta
    /// baja; el pilar se apila piso por piso mientras las 4 sigan huecas, así no atraviesa ningún
    /// techo escalonado. Dos pilares nunca quedan en vértices pegados.
    /// </summary>
    private void InstanciarPilaresComunidad(Vector3Int celdaCentral, Vector3Int macro)
    {
        if (prefabPilarComunidad == null) return;

        int s = macroSize;
        Vector3Int b = macro * s;
        var rng = new System.Random(semillaDelMundo ^ (macro.x * 52361) ^ (macro.y * 33377) ^ (macro.z * 74531) ^ 0x7111);

        bool CuatroHuecas(int vx, int vz, int ly) =>
            IsCellEmpty(b.x + vx - 1, b.y + ly, b.z + vz - 1) && IsCellEmpty(b.x + vx, b.y + ly, b.z + vz - 1) &&
            IsCellEmpty(b.x + vx - 1, b.y + ly, b.z + vz) && IsCellEmpty(b.x + vx, b.y + ly, b.z + vz);

        var candidatos = new List<Vector2Int>();
        for (int vx = 1; vx < s; vx++)
            for (int vz = 1; vz < s; vz++)
                if (CuatroHuecas(vx, vz, 1)) candidatos.Add(new Vector2Int(vx, vz));

        for (int i = candidatos.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (candidatos[i], candidatos[j]) = (candidatos[j], candidatos[i]);
        }

        int minP = Mathf.Max(0, Mathf.Min(pilaresPorComunidad.x, pilaresPorComunidad.y));
        int maxP = Mathf.Max(minP, Mathf.Max(pilaresPorComunidad.x, pilaresPorComunidad.y));
        int objetivo = rng.Next(minP, maxP + 1);

        var puestos = new List<Vector2Int>();
        foreach (Vector2Int v in candidatos)
        {
            if (puestos.Count >= objetivo) break;
            bool pegado = false;
            foreach (Vector2Int p in puestos)
                if (Mathf.Abs(p.x - v.x) <= 1 && Mathf.Abs(p.y - v.y) <= 1) { pegado = true; break; }
            if (pegado) continue;
            puestos.Add(v);

            for (int ly = 1; ly < s && CuatroHuecas(v.x, v.y, ly); ly++)
            {
                // Vértice = punto medio entre los centros de dos celdas en diagonal, a la altura del piso.
                Vector3 pos = (CeldaACentroMundoPiso(new Vector3Int(b.x + v.x - 1, b.y + ly, b.z + v.y - 1)) +
                               CeldaACentroMundoPiso(new Vector3Int(b.x + v.x, b.y + ly, b.z + v.y))) * 0.5f;
                GameObject go = Instantiate(prefabPilarComunidad, pos, Quaternion.identity, transform);
                go.name = $"{prefabPilarComunidad.name} · comunidad {macro} · vértice {v} · piso {ly}";
                go.SetActive(false); // lo prende la burbuja junto con la celda central
                RegistrarEnCelda(celdaCentral, go);
            }
        }
    }

    /// <summary>
    /// Una casa colgante (RoomData.prefabsCasaColgante) en cada punto de andamio de la comunidad,
    /// elegida por hash del punto. Se para en el punto de la pared, a la altura del piso de su celda.
    /// Con marcadores ParedPozo se gira para que un lado marcado quede contra la pared; sin marcadores
    /// su -Z va contra la pared (sale hacia la sala por +Z). Se registra en la celda central, como los
    /// pilares: la prende la burbuja junto con el resto de la comunidad.
    /// </summary>
    private void InstanciarCasasColgantesComunidad(Vector3Int celdaCentral, Vector3Int macro)
    {
        RoomData sala = ObtenerRoomDataParaMacro(macro.x, macro.y, macro.z);
        if (sala == null || sala.prefabsCasaColgante == null || sala.prefabsCasaColgante.Length == 0) return;

        foreach (PuntoAndamio p in PuntosAndamioComunidad(macro))
        {
            uint hash = (uint)(semillaDelMundo + p.celda.x * 91813 + p.celda.y * 43391 + p.celda.z * 27449);
            hash ^= hash >> 13; hash *= 0x5bd1e995; hash ^= hash >> 15;
            GameObject prefab = sala.prefabsCasaColgante[(int)(hash % (uint)sala.prefabsCasaColgante.Length)];
            if (prefab == null) continue;

            // Se instancia derecha en el origen para medir la casa en su propio espacio: el centro y
            // el tamaño de su malla, y de qué lado del CENTRO están sus ParedPozo. Así da igual dónde
            // tenga el pivote.
            GameObject go = Instantiate(prefab, Vector3.zero, Quaternion.identity, transform);
            go.name = $"{prefab.name} · casa colgante · {p.celda}";

            Renderer[] rends = go.GetComponentsInChildren<Renderer>();
            Bounds b = rends.Length > 0 ? rends[0].bounds : new Bounds(Vector3.zero, Vector3.zero);
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);

            // Lado de la pared en espacio de la casa: hacia donde están sus marcadores (promedio)
            // respecto al centro de la malla. Sin marcadores: -Z.
            Vector3 ladoPared = Vector3.back;
            ParedPozo[] marcas = go.GetComponentsInChildren<ParedPozo>(true);
            if (marcas.Length > 0)
            {
                Vector3 prom = Vector3.zero;
                foreach (ParedPozo m in marcas) prom += m.transform.position;
                Vector3 rel = prom / marcas.Length - b.center;
                ladoPared = Mathf.Abs(rel.x) > Mathf.Abs(rel.z)
                    ? new Vector3(Mathf.Sign(rel.x), 0f, 0f)
                    : new Vector3(0f, 0f, Mathf.Sign(rel.z));
            }

            // Ancla = centro de la cara que va contra la pared, a la altura de la base de la malla.
            float ext = Mathf.Abs(ladoPared.x) > 0f ? b.extents.x : b.extents.z;
            Vector3 ancla = b.center + ladoPared * ext;
            ancla.y = b.min.y;

            // Girar para que esa cara mire a la pared, y mover para que el ancla caiga en el punto.
            Vector3 haciaPared = -p.normal;
            Quaternion rot = Quaternion.Euler(0f, Vector3.SignedAngle(ladoPared, haciaPared, Vector3.up), 0f);
            go.transform.SetPositionAndRotation(p.posicion - rot * ancla, rot);

            if (logPozoParedes)
                Debug.Log($"[Casas] '{prefab.name}' en {p.celda}: {marcas.Length} marcador(es), lado pared local {ladoPared}, tamaño {b.size:F1}.");

            go.SetActive(false);
            RegistrarEnCelda(celdaCentral, go);
        }
    }

    // ---------- Cofres de misión ----------

    [Header("Misiones de Cofre")]
    [Tooltip("A cuántas celdas (máximo) del borde de la vivienda puede aparecer el cofre de una misión. Siempre afuera, en una celda con piso.")]
    [Min(1)]
    public int distanciaMaxCofreMision = 2;
    [Tooltip("Solo para cofres SIN malla: cuánto se sube sobre el piso de la celda (m). Los que tienen malla se apoyan solos con la base justo sobre el piso real.")]
    public float alturaCofreMision = 0.5f;

    /// <summary>
    /// Pone el cofre de una misión en un pasillo cerca de la vivienda: una celda vacía con piso,
    /// FUERA de la comunidad y a lo sumo `distanciaMaxCofreMision` celdas de su borde. Le pone el
    /// objeto pedido (garantizado) y resuelve los PuntoSpawnItem del cofre como extras.
    ///
    /// El cofre NO va a los contenedores por celda: la descarga lo destruiría al alejarte y al
    /// volver no se regenera (no es parte de la semilla). Queda suelto en la escena hasta que la
    /// misión se cierre. Devuelve null si no hay ninguna celda que sirva.
    /// </summary>
    public GameObject SpawnCofreMision(Vector3Int macroVivienda, MisionData mision, int semilla, out Vector3Int celdaCofre)
    {
        celdaCofre = default;
        if (mision == null || mision.prefabCofre == null) return null;

        int s = macroSize;
        Vector3Int b = macroVivienda * s;
        int d = Mathf.Max(1, distanciaMaxCofreMision);

        var candidatas = new List<Vector3Int>();
        for (int x = b.x - d; x < b.x + s + d; x++)
            for (int z = b.z - d; z < b.z + s + d; z++)
                for (int y = b.y + 1; y < b.y + s; y++)
                {
                    bool dentro = x >= b.x && x < b.x + s && z >= b.z && z < b.z + s;
                    if (dentro) continue;
                    if (!IsCellEmpty(x, y, z) || IsCellEmpty(x, y - 1, z)) continue; // vacía y con piso

                    Vector3Int c = new Vector3Int(x, y, z);
                    Vector3Int m = CeldaAMacroChunk(c);
                    int t = ObtenerTipoMacroChunk(m.x, m.y, m.z);
                    if (t == 9 || EsTipoComunidad(t)) continue;
                    if (EsPosicionDePozoOSinPiso(CeldaACentroMundoPiso(c) + Vector3.up * 0.5f, out _)) continue;
                    candidatas.Add(c);
                }

        if (candidatas.Count == 0)
        {
            Debug.LogWarning($"[Misiones] No hay ningún pasillo con piso a {d} celdas de la vivienda {macroVivienda}: el cofre de '{mision.titulo}' no aparece.");
            return null;
        }

        var rng = new System.Random(semilla ^ 0x6C0F);
        celdaCofre = candidatas[rng.Next(candidatas.Count)];

        Vector3 pos = CeldaACentroMundoPiso(celdaCofre);
        Quaternion rot = Quaternion.Euler(0f, rng.Next(4) * 90f, 0f);
        GameObject cofre = Instantiate(mision.prefabCofre, pos, rot);
        cofre.name = $"Cofre misión '{mision.titulo}' · {celdaCofre}";
        Congelar(cofre);
        ApoyarEnPiso(cofre, pos);
        pos = cofre.transform.position;

        // Objetos pedidos (todos, uno por unidad): en los hijos "PuntoMision" si los hay; si no, en
        // los PuntoSpawnItem del cofre (elegidos al azar, y esos ya no sacan extras); solo sin
        // ningún punto van encima. Si hay más objetos que puntos, se apilan sobre los mismos.
        var aSpawnear = new List<GameObject>();
        foreach (MisionData.ObjetoPedido pedido in mision.Pedidos())
            for (int k = 0; k < pedido.cantidad; k++) aSpawnear.Add(pedido.prefab);

        var puntos = new List<Transform>();
        foreach (Transform t in cofre.GetComponentsInChildren<Transform>(true))
            if (t.name.StartsWith("PuntoMision")) puntos.Add(t);

        var puntosSpawn = new List<PuntoSpawnItem>(cofre.GetComponentsInChildren<PuntoSpawnItem>(true));
        var usadosPorPedido = new HashSet<PuntoSpawnItem>();
        if (puntos.Count == 0 && puntosSpawn.Count > 0)
        {
            for (int i = puntosSpawn.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (puntosSpawn[i], puntosSpawn[j]) = (puntosSpawn[j], puntosSpawn[i]);
            }
            int n = Mathf.Min(aSpawnear.Count, puntosSpawn.Count);
            for (int i = 0; i < n; i++)
            {
                puntos.Add(puntosSpawn[i].transform);
                usadosPorPedido.Add(puntosSpawn[i]);
            }
        }

        Bounds limites = new Bounds(pos, Vector3.zero);
        foreach (Renderer r in cofre.GetComponentsInChildren<Renderer>()) limites.Encapsulate(r.bounds);

        for (int i = 0; i < aSpawnear.Count; i++)
        {
            Vector3 p = puntos.Count > 0
                ? puntos[i % puntos.Count].position + Vector3.up * 0.3f * (i / puntos.Count)
                : new Vector3(pos.x, limites.max.y + 0.2f + i * 0.3f, pos.z);
            Quaternion r = puntos.Count > 0 ? puntos[i % puntos.Count].rotation : rot;
            GameObject obj = Instantiate(aSpawnear[i], p, r, cofre.transform);
            obj.name = $"{aSpawnear[i].name} (misión)";
            Congelar(obj);
        }

        // Extras: los PuntoSpawnItem que no usó el pedido, con su propio Random (no toca la semilla global).
        foreach (PuntoSpawnItem punto in puntosSpawn)
        {
            if (usadosPorPedido.Contains(punto)) { punto.gameObject.SetActive(false); continue; }

            bool sale = rng.NextDouble() <= punto.probabilidadSpawn;
            GameObject elegido = null;
            if (sale && punto.itemsPosibles != null)
                foreach (PuntoSpawnItem.ItemPosible item in punto.itemsPosibles)
                    if (item.prefab != null && rng.NextDouble() <= item.probabilidad) { elegido = item.prefab; break; }

            if (elegido != null)
                Congelar(Instantiate(elegido, punto.transform.position, punto.transform.rotation, cofre.transform));
            punto.gameObject.SetActive(false);
        }

        return cofre;
    }

    /// <summary>
    /// Apoya un objeto recién instanciado sobre el piso REAL: busca la superficie con un rayo hacia
    /// abajo desde el centro de la celda (si la malla del piso todavía no está prendida, usa el piso
    /// de la grilla) y lo sube o baja hasta que la parte de abajo de sus renderers toque ese punto,
    /// más `alturaCofreMision`. Así da igual dónde tenga el pivote el prefab.
    /// </summary>
    private void ApoyarEnPiso(GameObject go, Vector3 pisoCelda)
    {
        // La superficie más alta que haya bajo el centro de la celda (sin contar al objeto mismo).
        bool hayPiso = false;
        float pisoY = pisoCelda.y;
        Vector3 origenRayo = pisoCelda + Vector3.up * 4f;
        foreach (RaycastHit h in Physics.RaycastAll(origenRayo, Vector3.down, 8f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (h.transform.IsChildOf(go.transform)) continue;
            if (!hayPiso || h.point.y > pisoY) { pisoY = h.point.y; hayPiso = true; }
        }

        Renderer[] rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0)
        {
            // Sin malla no hay de dónde medir la base: se usa el alto fijo de siempre.
            go.transform.position += Vector3.up * (pisoY - pisoCelda.y + alturaCofreMision);
            return;
        }

        Bounds b = rends[0].bounds;
        for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
        go.transform.position += Vector3.up * (pisoY + 0.01f - b.min.y); // base justo sobre el piso
        if (logPozoParedes)
            Debug.Log($"[Misiones] '{go.name}' apoyado en y={pisoY:0.00} ({(hayPiso ? "piso real" : "piso de la grilla, sin collider abajo")}).");
    }

    /// <summary>
    /// Deja quietos todos los Rigidbody de un objeto (kinematic). El cofre y lo que trae aparecen
    /// encimados — los items DENTRO de los colliders del cofre — y con física activa se empujan y
    /// salen disparados. La mano los vuelve dinámicos al soltarlos, como a cualquier item.
    /// </summary>
    private static void Congelar(GameObject go)
    {
        if (go == null) return;
        foreach (Rigidbody rb in go.GetComponentsInChildren<Rigidbody>(true))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    // ---------- Puntos de andamio de la comunidad (por ahora solo para verlos) ----------

    public struct PuntoAndamio
    {
        public Vector3Int celda;     // celda hueca de la comunidad a la que se pega la plataforma
        public Vector3 posicion;     // sobre la pared, a la altura del piso de esa celda
        public Vector3 normal;       // hacia adentro de la sala
    }

    /// <summary>
    /// Dónde irían las plataformas colgadas de andamio de una comunidad: solo en paredes, desde el
    /// segundo piso de la grilla para arriba. Por piso salen de 1 a 3 (o se salta el piso al azar),
    /// prefiriendo paredes distintas. Ningún punto queda pegado a otro: ni al lado, ni encima, ni
    /// en diagonal (siempre al menos una celda de por medio). Determinista por semilla + macro.
    /// </summary>
    public List<PuntoAndamio> PuntosAndamioComunidad(Vector3Int macro)
    {
        var res = new List<PuntoAndamio>();
        if (!EsTipoComunidad(ObtenerTipoMacroChunk(macro.x, macro.y, macro.z))) return res;

        int s = macroSize;
        Vector3Int b = macro * s;
        Vector3Int[] dirs = { Vector3Int.forward, Vector3Int.right, Vector3Int.back, Vector3Int.left };
        var rng = new System.Random(semillaDelMundo ^ (macro.x * 28411) ^ (macro.y * 61463) ^ (macro.z * 10267) ^ 0x2AD0);

        int minP = Mathf.Max(1, Mathf.Min(puntosAndamioPorPiso.x, puntosAndamioPorPiso.y));
        int maxP = Mathf.Max(minP, Mathf.Max(puntosAndamioPorPiso.x, puntosAndamioPorPiso.y));

        var elegidas = new List<Vector3Int>();
        var candidatos = new List<(Vector3Int celda, int dir)>();
        var paredesUsadas = new HashSet<int>();

        for (int ly = 2; ly < s; ly++)
        {
            if (rng.NextDouble() < probabilidadSaltarPisoAndamio) continue;

            candidatos.Clear();
            for (int lx = 0; lx < s; lx++)
                for (int lz = 0; lz < s; lz++)
                {
                    Vector3Int c = b + new Vector3Int(lx, ly, lz);
                    if (!IsCellEmpty(c.x, c.y, c.z)) continue;
                    for (int d = 0; d < 4; d++)
                    {
                        Vector3Int n = c + dirs[d];
                        if (IsCellEmpty(n.x, n.y, n.z)) continue; // del otro lado tiene que haber pared

                        // NUNCA en una esquina: si a un costado (perpendicular a la pared) también
                        // hay pared, la casa colgante se mete adentro de la estructura.
                        Vector3Int ladoA = c + dirs[(d + 1) % 4], ladoB = c + dirs[(d + 3) % 4];
                        if (!IsCellEmpty(ladoA.x, ladoA.y, ladoA.z) || !IsCellEmpty(ladoB.x, ladoB.y, ladoB.z)) continue;

                        candidatos.Add((c, d));
                    }
                }

            for (int i = candidatos.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (candidatos[i], candidatos[j]) = (candidatos[j], candidatos[i]);
            }

            int objetivo = rng.Next(minP, maxP + 1);
            int puestosEnPiso = 0;
            paredesUsadas.Clear();

            // Primera pasada: solo paredes que este piso todavía no usó. Segunda: cualquiera, que
            // igual respeta la celda de separación.
            for (int pasada = 0; pasada < 2 && puestosEnPiso < objetivo; pasada++)
            {
                foreach (var (c, d) in candidatos)
                {
                    if (puestosEnPiso >= objetivo) break;
                    int plano = (d % 2 == 0) ? c.z : c.x;             // forward/back = plano Z, right/left = plano X
                    int pared = d * 100000 + plano;
                    if (pasada == 0 && paredesUsadas.Contains(pared)) continue;

                    bool pegada = false;
                    foreach (Vector3Int e in elegidas)
                        if (Mathf.Abs(e.x - c.x) <= 1 && Mathf.Abs(e.y - c.y) <= 1 && Mathf.Abs(e.z - c.z) <= 1) { pegada = true; break; }
                    if (pegada) continue;

                    elegidas.Add(c);
                    paredesUsadas.Add(pared);
                    puestosEnPiso++;

                    Vector3 dir = new Vector3(dirs[d].x, 0f, dirs[d].z);
                    res.Add(new PuntoAndamio
                    {
                        celda = c,
                        posicion = CeldaACentroMundoPiso(c) + dir * (cellSize * 0.5f),
                        normal = -dir
                    });
                }
            }
        }
        return res;
    }

    /// <summary>
    /// Caminos que conectan TODO lo alto de una comunidad con el piso: cada punto de andamio y el
    /// centro del techo (la columna central llega siempre arriba). Cada camino es una lista de
    /// celdas huecas de la comunidad, de la que ya estaba conectada hasta el objetivo; un paso
    /// horizontal es un tramo de pasillo de 1 celda y uno vertical es una escalera.
    ///
    /// Se conectan de abajo hacia arriba y cada camino se suma a lo conectado, así los de arriba
    /// pueden salir de los de abajo en vez de bajar hasta el piso. Dijkstra por celdas: se paga
    /// extra (costoLejosDePared) por pasar por una celda que no toca ninguna pared, para que los
    /// caminos vayan colgados de los muros, y costoEscalera por cada piso que se sube o baja.
    /// Por ahora solo los dibuja DebugAndamiosComunidad.
    /// </summary>
    public List<List<Vector3Int>> CaminosComunidad(Vector3Int macro)
    {
        var caminos = new List<List<Vector3Int>>();
        if (!EsTipoComunidad(ObtenerTipoMacroChunk(macro.x, macro.y, macro.z))) return caminos;

        int s = macroSize;
        Vector3Int b = macro * s;

        int medio = s / 2;
        bool Transitable(Vector3Int c)
        {
            Vector3Int l = c - b;
            if (l.x < 0 || l.x >= s || l.z < 0 || l.z >= s || l.y < 1 || l.y >= s) return false;
            if (!IsCellEmpty(c.x, c.y, c.z)) return false;

            // Construcciones: en planta baja el 3x3 interior es del prefab central y las secciones.
            // Encima de la estructura central SÍ se puede pasar (un tramo apoyado sobre ella se ve
            // construido); lo que no se puede es subir o bajar por adentro de ella (ver EscaleraOk).
            if (l.y == 1 && l.x >= 1 && l.x <= s - 2 && l.z >= 1 && l.z <= s - 2) return false;
            return true;
        }

        // Las escaleras no van por la columna central: ahí está la estructura.
        bool EscaleraOk(Vector3Int desde, Vector3Int hacia)
        {
            if (desde.y == hacia.y) return true;
            Vector3Int l = desde - b;
            return !(l.x == medio && l.z == medio);
        }

        bool TocaPared(Vector3Int c)
        {
            foreach (Vector3Int d in DireccionesHorizontalesComunidad)
            {
                Vector3Int n = c + d;
                if (!IsCellEmpty(n.x, n.y, n.z)) return true;
            }
            return false;
        }

        // Lo conectado de entrada: todo el piso de la comunidad.
        var conectadas = new HashSet<Vector3Int>();
        for (int lx = 0; lx < s; lx++)
            for (int lz = 0; lz < s; lz++)
            {
                Vector3Int c = b + new Vector3Int(lx, 1, lz);
                if (Transitable(c)) conectadas.Add(c);
            }

        var objetivos = new List<Vector3Int>();
        foreach (PuntoAndamio p in PuntosAndamioComunidad(macro)) objetivos.Add(p.celda);
        Vector3Int techoCentro = b + new Vector3Int(s / 2, s - 1, s / 2);
        if (Transitable(techoCentro)) objetivos.Add(techoCentro);
        objetivos.Sort((a, c) => a.y.CompareTo(c.y));

        foreach (Vector3Int objetivo in objetivos)
        {
            if (conectadas.Contains(objetivo)) continue;
            List<Vector3Int> camino = CaminoMasBaratoComunidad(objetivo, conectadas, Transitable, TocaPared, EscaleraOk);
            if (camino == null) continue;
            caminos.Add(camino);
            foreach (Vector3Int c in camino) conectadas.Add(c);
        }

        // SEGUNDA SUBIDA, independiente de la primera: sale del piso y sube sin acercarse a los
        // caminos anteriores — siempre al menos una celda de aire de por medio (ni al lado, ni
        // encima, ni en diagonal) — y recién al final se UNE a la red, lo más arriba posible. Así hay
        // dos rutas para subir y bajar, y todo queda conectado.
        if (!segundaSubidaComunidad) return caminos;

        var red = new HashSet<Vector3Int>();
        var cercaDeCaminos = new HashSet<Vector3Int>();
        foreach (List<Vector3Int> camino in caminos)
            foreach (Vector3Int c in camino)
            {
                if (c.y - b.y == 1) { cercaDeCaminos.Add(c); continue; } // en el piso basta no repetir la celda
                red.Add(c);
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dz = -1; dz <= 1; dz++)
                            cercaDeCaminos.Add(c + new Vector3Int(dx, dy, dz));
            }

        bool LibreParaSegunda(Vector3Int c) => Transitable(c) && !cercaDeCaminos.Contains(c);

        var pisoLibre = new HashSet<Vector3Int>();
        foreach (Vector3Int c in conectadas)
            if (c.y - b.y == 1 && !cercaDeCaminos.Contains(c)) pisoLibre.Add(c);

        // Puntos de unión: una celda libre pegada (6 direcciones) a una celda de la red. Es la única
        // celda de la segunda subida que puede estar al lado de la red; de ahí para abajo, separada.
        var uniones = new List<(Vector3Int union, Vector3Int enRed)>();
        foreach (Vector3Int r in red)
            foreach (Vector3Int d in DireccionesCaminoComunidad)
            {
                Vector3Int j = r + d;
                if (red.Contains(j) || !Transitable(j) || !EscaleraOk(j, r)) continue;
                uniones.Add((j, r));
            }
        uniones.Sort((a, c) => c.enRed.y.CompareTo(a.enRed.y)); // lo más arriba primero

        List<Vector3Int> segunda = null;
        int alturaUnion = int.MinValue;
        foreach (var (union, enRed) in uniones)
        {
            if (segunda != null && enRed.y < alturaUnion) break; // ya hay una a más altura
            List<Vector3Int> camino = CaminoMasBaratoComunidad(union, pisoLibre,
                c => c == union || LibreParaSegunda(c), TocaPared, EscaleraOk);
            if (camino == null || camino.Count < 3) continue; // que de verdad sea otra subida
            if (segunda != null && camino.Count + 1 >= segunda.Count) continue;
            camino.Add(enRed);
            segunda = camino;
            alturaUnion = enRed.y;
        }

        if (segunda != null) caminos.Add(segunda);
        else Debug.Log($"[Andamios] comunidad {macro}: no hay espacio para una segunda subida separada de la primera.");
        return caminos;
    }

    private static readonly Vector3Int[] DireccionesHorizontalesComunidad =
    {
        Vector3Int.forward, Vector3Int.right, Vector3Int.back, Vector3Int.left,
    };

    private static readonly Vector3Int[] DireccionesCaminoComunidad =
    {
        Vector3Int.forward, Vector3Int.right, Vector3Int.back, Vector3Int.left, Vector3Int.up, Vector3Int.down,
    };

    /// <summary>
    /// Dijkstra desde `desde` hasta la celda conectada más barata. Devuelve el camino ordenado de lo
    /// conectado hacia `desde`, o null si no hay forma de llegar. El grafo es una comunidad (≤125
    /// celdas), así que la cola es una lista con búsqueda lineal: no hace falta un heap.
    /// </summary>
    private List<Vector3Int> CaminoMasBaratoComunidad(Vector3Int desde, HashSet<Vector3Int> conectadas,
        System.Func<Vector3Int, bool> transitable, System.Func<Vector3Int, bool> tocaPared,
        System.Func<Vector3Int, Vector3Int, bool> pasoOk)
    {
        var costo = new Dictionary<Vector3Int, float> { [desde] = 0f };
        var previo = new Dictionary<Vector3Int, Vector3Int>();
        var abiertas = new List<Vector3Int> { desde };
        var cerradas = new HashSet<Vector3Int>();

        while (abiertas.Count > 0)
        {
            int mejor = 0;
            for (int i = 1; i < abiertas.Count; i++)
                if (costo[abiertas[i]] < costo[abiertas[mejor]]) mejor = i;
            Vector3Int actual = abiertas[mejor];
            abiertas.RemoveAt(mejor);
            if (!cerradas.Add(actual)) continue;

            if (conectadas.Contains(actual))
            {
                var camino = new List<Vector3Int> { actual };
                while (previo.TryGetValue(camino[camino.Count - 1], out Vector3Int p)) camino.Add(p);
                return camino;
            }

            foreach (Vector3Int d in DireccionesCaminoComunidad)
            {
                Vector3Int n = actual + d;
                if (cerradas.Contains(n) || !transitable(n) || !pasoOk(actual, n)) continue;

                float paso = 1f + (d.y != 0 ? costoEscalera : 0f) + (tocaPared(n) ? 0f : costoLejosDePared);
                float nuevo = costo[actual] + paso;
                if (costo.TryGetValue(n, out float viejo) && viejo <= nuevo) continue;

                costo[n] = nuevo;
                previo[n] = actual;
                abiertas.Add(n);
            }
        }
        return null;
    }

    // ---------- Forma de las comunidades ----------
    //
    // La comunidad (el lugar donde vive la gente) es un mapa de alturas sobre su planta de 5x5: cada
    // columna (lx, lz) queda hueca desde ly=1 hasta su altura, y sólida de ahí para arriba. Altura 0
    // = la columna entera queda sólida (un mordisco en la planta).
    //
    // Las alturas se reparten por BLOQUES, no celda a celda, para que salgan piezas definidas tipo
    // tetris y no un serrucho. La planta se parte en 3x3 bloques: las bandas son {0,1}, {2}, {3,4}.
    // Así los bloques de esquina son de 2x2, los de lado de 1x2 y el del centro es una sola celda.
    private readonly Dictionary<Vector3Int, int[]> cacheFormaComunidad = new Dictionary<Vector3Int, int[]>();

    private static int BandaComunidad(int l) => l < 2 ? 0 : (l == 2 ? 1 : 2);

    /// <summary>
    /// Altura (en pisos, 0..macroSize-1) de cada columna de la comunidad, índice lx*macroSize+lz.
    /// Determinista por semilla + macro chunk.
    ///
    /// Lo que NUNCA se tapa en planta baja: el 3x3 interior (centro + las 4 zonas de secciones) y
    /// las 4 puertas del centro de cada lado. Todo lo demás de la planta baja son las 12 celdas del
    /// anillo de afuera, y las de cada esquina se pueden morder.
    ///
    /// ⚠️ Usa su propio System.Random: esto se llama desde CalcularCeldaVacia, en medio de cualquier
    /// otro sorteo de la generación, y no puede moverle el UnityEngine.Random global.
    /// </summary>
    private int[] FormaComunidad(int mx, int my, int mz)
    {
        Vector3Int k = new Vector3Int(mx, my, mz);
        if (cacheFormaComunidad.TryGetValue(k, out int[] cacheada)) return cacheada;

        int s = macroSize;
        int techo = s - 1;
        int[] altura = new int[s * s];
        for (int i = 0; i < altura.Length; i++) altura[i] = techo;

        if (viviendasFormaVariable)
        {
            var rng = new System.Random(semillaDelMundo ^ (mx * 73471) ^ (my * 19973) ^ (mz * 51749) ^ 0x5A17);

            int minP = Mathf.Clamp(Mathf.Min(pisosPorBloqueComunidad.x, pisosPorBloqueComunidad.y), 1, techo);
            int maxP = Mathf.Clamp(Mathf.Max(pisosPorBloqueComunidad.x, pisosPorBloqueComunidad.y), minP, techo);

            // 1. Altura de cada bloque. El del centro siempre llega arriba: ahí está la estructura
            //    central y es el eje que se ve desde toda la sala.
            int[] alturaBloque = new int[9];
            for (int b = 0; b < 9; b++) alturaBloque[b] = b == 4 ? techo : rng.Next(minP, maxP + 1);

            for (int lx = 0; lx < s; lx++)
                for (int lz = 0; lz < s; lz++)
                    altura[lx * s + lz] = alturaBloque[BandaComunidad(lx) * 3 + BandaComunidad(lz)];

            // 2. Mordiscos en planta: en cada esquina, las 3 celdas del anillo (la esquina y sus dos
            //    brazos) se pueden tapar enteras, o dejar solo un brazo para que quede una L.
            //    La celda interior del bloque (zona de sección) no se toca nunca.
            int[,] esquinas = { { 0, 0 }, { 0, techo }, { techo, 0 }, { techo, techo } };
            for (int e = 0; e < 4; e++)
            {
                if (rng.NextDouble() >= probabilidadMordiscoComunidad) continue;

                int ex = esquinas[e, 0], ez = esquinas[e, 1];
                int px = ex == 0 ? 1 : techo - 1;   // fila/columna de adentro
                int pz = ez == 0 ? 1 : techo - 1;

                altura[ex * s + ez] = 0;            // la esquina del anillo siempre se va
                int brazo = rng.Next(3);            // 0 = se van los dos brazos, 1/2 = queda uno (L)
                if (brazo != 1) altura[ex * s + pz] = 0;
                if (brazo != 2) altura[px * s + ez] = 0;
            }
        }

        cacheFormaComunidad[k] = altura;
        return altura;
    }

    /// <summary>
    /// ¿El paso entre estos dos chunks vecinos se talla sí o sí? Sí, cuando uno es el "padre" del
    /// otro en el BFS de la isla (ChunksConectadosDeIsla): es justo el vecino por el que ese chunk
    /// quedó dado por conectado. Sin esto la conectividad era solo de vecindad: un pasillo X cuyo
    /// único vecino estaba en Z no tallaba ningún paso y quedaba flotando, a 40 m de la estructura.
    /// Solo a la altura de pasillo (ly == 1). Es simétrico: los dos chunks tallan su mitad.
    /// </summary>
    private bool EnlaceForzado(int ax, int ay, int az, int bx, int by, int bz, int ly)
    {
        if (ly != 1) return false;
        Vector3Int a = new Vector3Int(ax, ay, az), b = new Vector3Int(bx, by, bz);
        // Asegurar que el BFS de la isla de cada uno ya corrió (llena padreEnIsla).
        if (EnIsla(ax, ay, az)) ChunksConectadosDeIsla(RegionDeChunk(ax, ay, az));
        if (EnIsla(bx, by, bz)) ChunksConectadosDeIsla(RegionDeChunk(bx, by, bz));
        return (padreEnIsla.TryGetValue(a, out Vector3Int pa) && pa == b)
            || (padreEnIsla.TryGetValue(b, out Vector3Int pb) && pb == a);
    }

    // ---------- Sacados tipo tetris en los pasillos ----------
    //
    // El pasillo base es un tubo de 1 celda de ancho y 1 de alto. Los sacados le tallan piezas
    // enteras al costado (ensanches) y hacia arriba (techo alto), por tramos de 1 a 3 celdas, para
    // que no sea siempre el mismo tubo. Solo se tallan celdas INTERIORES del chunk (l de 1 a 3): las
    // del borde no se tocan, así que bocas, puertas y conexiones entre chunks quedan como estaban.
    private readonly Dictionary<Vector3Int, bool[]> cacheSacadosPasillo = new Dictionary<Vector3Int, bool[]>();

    private static bool EsTipoPasilloConSacados(int tipo) => tipo == 2 || tipo == 3 || tipo == 4 || tipo == 5 || tipo == 8;

    /// <summary>Forma base del pasillo en planta (ly == 1), igual que los case de CalcularCeldaVacia.</summary>
    private static bool PasilloBaseHueco(int tipo, int lx, int lz)
    {
        switch (tipo)
        {
            case 2: return lx == 2;
            case 3: return lz == 2;
            case 4: return (lx == 2 && lz >= 2) || (lz == 2 && lx >= 2);
            case 5: return lx == 2 || lz == 2;
            case 8: return lx == 2 || (lz == 2 && lx >= 2);
            default: return false;
        }
    }

    private bool EsSacadoPasillo(int tipo, int mx, int my, int mz, int lx, int ly, int lz)
    {
        if (!pasillosConSacados) return false;
        int s = macroSize;
        if (lx < 1 || lx > s - 2 || lz < 1 || lz > s - 2 || ly < 1 || ly > s - 2) return false;
        return SacadosPasillo(tipo, mx, my, mz)[(lx * s + lz) * s + ly];
    }

    private bool[] SacadosPasillo(int tipo, int mx, int my, int mz)
    {
        Vector3Int k = new Vector3Int(mx, my, mz);
        if (cacheSacadosPasillo.TryGetValue(k, out bool[] cacheado)) return cacheado;

        int s = macroSize;
        bool[] hueco = new bool[s * s * s];
        var rng = new System.Random(semillaDelMundo ^ (mx * 48611) ^ (my * 96769) ^ (mz * 28657) ^ 0x7E7B);

        bool Interior(int a, int b) => a >= 1 && a <= s - 2 && b >= 1 && b <= s - 2;
        bool Base(int a, int b) => a >= 0 && a < s && b >= 0 && b < s && PasilloBaseHueco(tipo, a, b);

        var celdas = new List<Vector2Int>();
        for (int a = 1; a <= s - 2; a++)
            for (int b = 1; b <= s - 2; b++)
                if (Base(a, b)) celdas.Add(new Vector2Int(a, b));

        int min = Mathf.Max(0, Mathf.Min(sacadosPorPasillo.x, sacadosPorPasillo.y));
        int max = Mathf.Max(min, Mathf.Max(sacadosPorPasillo.x, sacadosPorPasillo.y));
        int piezas = celdas.Count == 0 ? 0 : rng.Next(min, max + 1);

        for (int p = 0; p < piezas; p++)
        {
            Vector2Int c = celdas[rng.Next(celdas.Count)];
            bool correZ = Base(c.x, c.y + 1) || Base(c.x, c.y - 1);
            bool correX = Base(c.x + 1, c.y) || Base(c.x - 1, c.y);

            bool ensanche = rng.NextDouble() < probabilidadEnsanchePasillo;
            bool alto = rng.NextDouble() < probabilidadTechoAltoPasillo;
            if (!ensanche && !alto) ensanche = true;
            if (correZ == correX) { ensanche = false; alto = true; } // centro de un cruce: solo techo

            Vector2Int eje = correZ ? new Vector2Int(0, 1) : new Vector2Int(1, 0);
            Vector2Int perp = new Vector2Int(eje.y, eje.x);
            int largo = rng.Next(1, 4);                  // 1..3 celdas a lo largo
            int pisosExtra = alto ? rng.Next(1, 3) : 0;  // 1..2 pisos más de alto
            bool dosLados = rng.NextDouble() < 0.25;
            int lado = rng.Next(2) * 2 - 1;

            for (int i = 0; i < largo; i++)
            {
                Vector2Int r = c + eje * i;
                if (!Interior(r.x, r.y) || !Base(r.x, r.y)) break;

                for (int h = 1; h <= pisosExtra; h++) hueco[(r.x * s + r.y) * s + 1 + h] = true;

                if (!ensanche) continue;
                for (int l = -1; l <= 1; l += 2)
                {
                    if (!dosLados && l != lado) continue;
                    Vector2Int q = r + perp * l;
                    if (!Interior(q.x, q.y) || Base(q.x, q.y)) continue;
                    for (int h = 0; h <= pisosExtra; h++) hueco[(q.x * s + q.y) * s + 1 + h] = true;
                }
            }
        }

        cacheSacadosPasillo[k] = hueco;
        return hueco;
    }

    private bool CalcularCeldaVacia(int x, int y, int z)
    {
        // 1. Coordenadas del Macro Chunk
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);

        // 2. Coordenadas locales dentro del Macro Chunk (0 a 4)
        int lx = (x % macroSize + macroSize) % macroSize;
        int ly = (y % macroSize + macroSize) % macroSize;
        int lz = (z % macroSize + macroSize) % macroSize;

        int tipo = ObtenerTipoMacroChunk(mx, my, mz);

        // La fuerza de Sala Grande en el spawn ya se hace dentro de ObtenerTipoMacroChunk

        // --- CONEXIONES DINÁMICAS ENTRE CHUNKS ---
        // Sala Grande (7), Comunidad (11) y Abismo (9) son macro chunks completamente vacíos — no
        // tallan conectores ni interactúan con la lógica de pasillos.
        if (!EsTipoSalaAbierta(tipo) && tipo != 9)
        {
            // CONEXIÓN SIMÉTRICA: el paso se abre si CUALQUIERA de los dos chunks conecta hacia
            // el otro (antes era unilateral: cada chunk tallaba solo si el VECINO conectaba hacia
            // él → un pasillo perpendicular a una vivienda dejaba una rama muerta contra la pared
            // cerrada de la sala, y la vivienda quedaba inaccesible). Como ambos chunks evalúan
            // la MISMA condición (A→B || B→A), o tallan los dos o ninguno: pasos completos,
            // sin ramas muertas, y toda sala/vivienda queda enterable desde cualquier vecino.
            // (El lado propio solo cuenta si el vecino es ESTRUCTURA (1-6,8): hacia Sala Grande (7)
            // decide el vecino como siempre, y hacia el Abismo/vacío (9) NUNCA se talla — si no,
            // toda sala en el borde de una isla se abriría un boquete al vacío.)
            // Conexión con el vecino izquierdo (X-)
            if (lz == 2 && (lx == 0 || lx == 1))
            {
                int tipoVecino = ObtenerTipoMacroChunk(mx - 1, my, mz);
                bool vecinoEstructura = !EsTipoSalaAbierta(tipoVecino) && tipoVecino != 9;
                if (HasConnection(tipoVecino, Vector3Int.right, ly) || (vecinoEstructura && (HasConnection(tipo, Vector3Int.left, ly) || EnlaceForzado(mx, my, mz, mx - 1, my, mz, ly)))) return true;
            }
            // Conexión con el vecino derecho (X+)
            if (lz == 2 && (lx == 3 || lx == 4))
            {
                int tipoVecino = ObtenerTipoMacroChunk(mx + 1, my, mz);
                bool vecinoEstructura = !EsTipoSalaAbierta(tipoVecino) && tipoVecino != 9;
                if (HasConnection(tipoVecino, Vector3Int.left, ly) || (vecinoEstructura && (HasConnection(tipo, Vector3Int.right, ly) || EnlaceForzado(mx, my, mz, mx + 1, my, mz, ly)))) return true;
            }
            // Conexión con el vecino de atrás (Z-)
            if (lx == 2 && (lz == 0 || lz == 1))
            {
                int tipoVecino = ObtenerTipoMacroChunk(mx, my, mz - 1);
                bool vecinoEstructura = !EsTipoSalaAbierta(tipoVecino) && tipoVecino != 9;
                if (HasConnection(tipoVecino, Vector3Int.forward, ly) || (vecinoEstructura && (HasConnection(tipo, Vector3Int.back, ly) || EnlaceForzado(mx, my, mz, mx, my, mz - 1, ly)))) return true;
            }
            // Conexión con el vecino de adelante (Z+)
            if (lx == 2 && (lz == 3 || lz == 4))
            {
                int tipoVecino = ObtenerTipoMacroChunk(mx, my, mz + 1);
                bool vecinoEstructura = !EsTipoSalaAbierta(tipoVecino) && tipoVecino != 9;
                if (HasConnection(tipoVecino, Vector3Int.back, ly) || (vecinoEstructura && (HasConnection(tipo, Vector3Int.forward, ly) || EnlaceForzado(mx, my, mz, mx, my, mz + 1, ly)))) return true;
            }
        }

        switch (tipo)
        {
            case 1: // Sala Chica = cuartel de centinelas (la gente NO vive acá: vive en la comunidad)
                if (ly == 1)
                    return lx > 0 && lx < 4 && lz > 0 && lz < 4; // Piso 1 hueco 3x3
                if (ly == 2)
                    return lx == 2 && lz == 2; // Piso 2 es balcón: solo el centro es hueco
                if (ly == 3)
                    return lx > 0 && lx < 4 && lz > 0 && lz < 4; // Piso 3 hueco 3x3
                return false;

            case 2: // Pasillo Recto Z
                return (lx == 2 && ly == 1) || EsSacadoPasillo(tipo, mx, my, mz, lx, ly, lz);

            case 3: // Pasillo Recto X
                return (lz == 2 && ly == 1) || EsSacadoPasillo(tipo, mx, my, mz, lx, ly, lz);

            case 4: // Pasillo en L
                return (ly == 1 && ((lx == 2 && lz >= 2) || (lz == 2 && lx >= 2))) || EsSacadoPasillo(tipo, mx, my, mz, lx, ly, lz);

            case 5: // Intersección + (Cruce total)
                return (ly == 1 && (lx == 2 || lz == 2)) || EsSacadoPasillo(tipo, mx, my, mz, lx, ly, lz);

            case 6: // Pozo Vertical
                return lx == 2 && lz == 2;

            case 7: // Sala Grande: atrio gigante con PISO SÓLIDO en ly==0 (player puede caminar adentro).
                // Resto del macro vacío (ly 1-4) → 100m de ancho × 80m de altura de espacio abierto.
                // Sin el puente flotante del viejo abismo: el piso es continuo.
                return ly > 0;

            case TipoComunidad: // Comunidad: el mismo hueco que la Sala Grande, pero CERRADO.
                // La Sala Grande depende de sus vecinos para tener paredes: donde toca el vacío
                // queda abierta. Una casa no puede quedar destapada, así que donde el vecino no
                // aporta pared la comunidad pone su propia cáscara.
                // Encima, la silueta: cada columna es hueca solo hasta su altura (FormaComunidad).
                return ly > 0
                    && ly <= FormaComunidad(mx, my, mz)[lx * macroSize + lz]
                    && !EsCascaraComunidad(mx, my, mz, lx, ly, lz);

            case 8: // Intersección T
                return (ly == 1 && (lx == 2 || (lz == 2 && lx >= 2))) || EsSacadoPasillo(tipo, mx, my, mz, lx, ly, lz);

            case 9: // Abismo Verdadero: TODO vacío. Sin piso, sin paredes, sin nada.
                return true;

            case 10: // Sala Colosal: la ISLA ENTERA es una sola sala. La cáscara (las celdas del
                     // borde del volumen de isla) queda sólida y todo lo de adentro hueco — así el
                     // generador de superficies ya existente le pone piso abajo, techo arriba y
                     // muros a los lados, porque ninguna de esas caras da al vacío (tipo 9).
                return !EsCascaraSalaColosal(x, y, z) && !EsRelieveSalaColosal(x, y, z);

            default:
                return false;
        }
    }

    /// <summary>
    /// Busca PuntoSpawnItem dentro de un prefab RECIÉN INSTANCIADO y resuelve cada uno con el
    /// Random.State YA SEMBRADO de la celda (determinismo por semilla — nunca llamar esto sin
    /// que el caller haya hecho Random.InitState(hash) antes). Cada item elegido se instancia
    /// EN la posición/rotación del punto y el punto original se desactiva (o destruye) para no
    /// dejar el marcador visible en juego.
    /// </summary>
    /// <summary>
    /// Resuelve los `PuntoSpawnItem` que traiga adentro un prefab de PARED. Es su propio método
    /// porque necesita SEMBRAR el Random: al llegar a la generación de paredes no hay ningún
    /// `Random.State` sembrado por celda, así que sin esto el resultado dependería del orden en
    /// que la burbuja visitó las celdas (y `WorkerDescarga` las regenera al volver, con lo cual
    /// el mismo pasillo cambiaría de contenido cada vez que te alejás y volvés).
    ///
    /// El hash usa la posición de la pared MÁS su normal interior: las dos paredes que comparten
    /// un plano (una por cada celda vecina) están en la misma posición y sin la normal sortearían
    /// exactamente lo mismo.
    ///
    /// ⚠️ Las paredes son el lugar CORRECTO para los props laterales: su rotación la fija
    /// `RotacionDesdeNormalInterior` (determinista, la cara decorada mira al pasillo). Los prefabs
    /// de PISO reciben un yaw aleatorio de 0/90/180/270 — un punto pegado a un borde ahí termina
    /// contra una pared o en mitad del camino, mitad y mitad.
    /// </summary>
    private void ProcesarPuntosSpawnItemDePared(GameObject instancia, Vector3Int celda, Vector3 pos, Vector3 normalInterior)
    {
        if (instancia == null) return;
        PuntoSpawnItem[] puntosPared = instancia.GetComponentsInChildren<PuntoSpawnItem>(true);
        if (puntosPared.Length == 0) return; // caso normal: pared pelada

        // El filtro de pozos ya no vive acá: lo hace ResolverPuntoSpawnItem mirando la posición REAL
        // de cada punto (EsPosicionDePozoOSinPiso), que cubre también pasarelas y objetos anidados.

        int hash = semillaDelMundo
                 + Mathf.RoundToInt(pos.x) * 73856
                 + Mathf.RoundToInt(pos.y) * 19349
                 + Mathf.RoundToInt(pos.z) * 83492
                 + Mathf.RoundToInt(normalInterior.x) * 3571
                 + Mathf.RoundToInt(normalInterior.z) * 6151;

        Random.State prev = Random.state;
        Random.InitState(hash);
        ProcesarPuntosSpawnItem(instancia, celda);
        Random.state = prev;
    }

    private void ProcesarPuntosSpawnItem(GameObject instancia, Vector3Int celda)
    {
        if (instancia == null) return;
        PuntoSpawnItem[] puntos = instancia.GetComponentsInChildren<PuntoSpawnItem>(true);
        if (puntos.Length == 0) return;

        // Separar en "sin grupo" (comportamiento de siempre: cada uno 100% independiente) y
        // grupos excluyentes (mismo texto en grupoExclusivo). Dentro de un grupo se evalúa por
        // Prioridad — apenas UNO logra spawnear algo, se queda con el grupo entero: los demás se
        // apagan sin tirar sus propios dados (ej. el objeto grande gana y ya no caben los barriles
        // de las esquinas).
        List<PuntoSpawnItem> sinGrupo = new List<PuntoSpawnItem>();
        Dictionary<string, List<PuntoSpawnItem>> grupos = new Dictionary<string, List<PuntoSpawnItem>>();
        foreach (PuntoSpawnItem p in puntos)
        {
            if (string.IsNullOrEmpty(p.grupoExclusivo))
            {
                sinGrupo.Add(p);
                continue;
            }
            string[] nombres = p.grupoExclusivo.Split(',');
            foreach (string nombre in nombres)
            {
                string g = nombre.Trim();
                if (string.IsNullOrEmpty(g)) continue;
                if (!grupos.TryGetValue(g, out List<PuntoSpawnItem> lista))
                {
                    lista = new List<PuntoSpawnItem>();
                    grupos[g] = lista;
                }
                if (!lista.Contains(p)) lista.Add(p);
            }
        }

        foreach (PuntoSpawnItem punto in sinGrupo) ResolverPuntoSpawnItem(punto, celda);

        // Grupos excluyentes = LUGARES que se ocupan. Cada nombre de grupo es un espacio (ej. una
        // esquina del palet) y un punto puede pedir varios separados por coma: la caja grande pide
        // las 4 esquinas, el montón de tubos 2, el barril 1. Se evalúan TODOS los puntos con grupo
        // juntos: primero los de mayor Prioridad (los grandes) y, entre iguales, en orden al azar
        // (sacado del Random ya sembrado, así sigue siendo determinista por semilla). Un punto solo
        // tira sus dados si TODOS sus lugares siguen libres; si spawnea, los ocupa. Si alguno ya está
        // ocupado, se apaga sin tirar dados. Con un único grupo compartido se comporta como antes:
        // el primero que spawnea se queda con el grupo.
        List<PuntoSpawnItem> conGrupo = new List<PuntoSpawnItem>();
        Dictionary<PuntoSpawnItem, List<string>> gruposDe = new Dictionary<PuntoSpawnItem, List<string>>();
        foreach (KeyValuePair<string, List<PuntoSpawnItem>> par in grupos)
        {
            foreach (PuntoSpawnItem p in par.Value)
            {
                if (!gruposDe.TryGetValue(p, out List<string> suyos))
                {
                    suyos = new List<string>();
                    gruposDe[p] = suyos;
                    conGrupo.Add(p);
                }
                suyos.Add(par.Key);
            }
        }

        Dictionary<PuntoSpawnItem, float> desempate = new Dictionary<PuntoSpawnItem, float>();
        foreach (PuntoSpawnItem p in conGrupo) desempate[p] = Random.value;
        conGrupo.Sort((a, b) => a.prioridad != b.prioridad
            ? b.prioridad.CompareTo(a.prioridad)      // mayor prioridad primero
            : desempate[a].CompareTo(desempate[b]));  // empate: al azar

        HashSet<string> ocupados = new HashSet<string>();
        foreach (PuntoSpawnItem punto in conGrupo)
        {
            bool libre = true;
            foreach (string g in gruposDe[punto])
            {
                if (ocupados.Contains(g)) { libre = false; break; }
            }
            if (!libre)
            {
                // Su lugar ya lo tomó otro: se apaga directo, NUNCA tira sus propios dados.
                punto.gameObject.SetActive(false);
                continue;
            }
            if (ResolverPuntoSpawnItem(punto, celda))
            {
                foreach (string g in gruposDe[punto]) ocupados.Add(g);
            }
        }
    }

    /// <summary>
    /// Tira los dados de UN punto (probabilidad de spawn + elección de candidato) y, si gana,
    /// instancia el elegido — recursivo, así que si lo que spawnea tiene sus propios
    /// PuntoSpawnItem adentro, se resuelven en la misma pasada. Devuelve true si spawneó algo,
    /// para que el llamador (el grupo excluyente) sepa que ya no hace falta seguir probando.
    /// </summary>
    /// <summary>
    /// ¿Esta posición cae en la columna de un pozo vertical, o en una celda vacía sin piso abajo?
    /// La columna del pozo es lx==2 && lz==2 de un macro chunk tipo 6 (la única parte hueca del
    /// chunk, a todas las alturas). "Sin piso" = la celda y la de abajo están vacías: lo que se
    /// ponga ahí queda flotando.
    ///
    /// No se bloquea por tener hueco ARRIBA: eso descartaría también salas de doble altura y
    /// balcones, donde los props son legítimos.
    /// </summary>
    private bool EsPosicionDePozoOSinPiso(Vector3 posMundo, out string motivo)
    {
        Vector3Int c = MundoACelda(posMundo);
        Vector3Int mc = CeldaAMacroChunk(c);
        int lx = (c.x % macroSize + macroSize) % macroSize;
        int lz = (c.z % macroSize + macroSize) % macroSize;

        if (lx == 2 && lz == 2 && ObtenerTipoMacroChunk(mc.x, mc.y, mc.z) == 6)
        {
            motivo = "columna de pozo vertical";
            return true;
        }
        if (IsCellEmpty(c.x, c.y, c.z) && IsCellEmpty(c.x, c.y - 1, c.z))
        {
            motivo = "sin piso abajo";
            return true;
        }
        motivo = null;
        return false;
    }

    // Sala de pruebas: mientras no es null, los puntos spawnean como hijos de esto, quedan prendidos
    // y no se registran en ninguna celda (la sala no es parte del mundo generado).
    private Transform padrePrueba;
    private readonly List<GameObject> spawneadosPrueba = new List<GameObject>();

    /// <summary>
    /// Procesa los PuntoSpawnItem de algo armado a mano en la escena (la sala de pruebas) con las
    /// MISMAS reglas que en el mundo: probabilidades, grupos excluyentes, giros, pegar al piso y
    /// puntos anidados. Devuelve lo que spawneó (para poder borrarlo y volver a tirar).
    /// </summary>
    public List<GameObject> SpawnearPuntosDePrueba(GameObject raiz, int semilla)
    {
        spawneadosPrueba.Clear();
        padrePrueba = raiz.transform;
        Random.State prev = Random.state;
        Random.InitState(semilla);
        try { ProcesarPuntosSpawnItem(raiz, Vector3Int.zero); }
        finally { Random.state = prev; padrePrueba = null; }
        return new List<GameObject>(spawneadosPrueba);
    }

    private bool ResolverPuntoSpawnItem(PuntoSpawnItem punto, Vector3Int celda)
    {
        if (punto == null || !punto.gameObject.activeSelf) return false;
        if (punto.itemsPosibles == null || punto.itemsPosibles.Length == 0) return false;

        // Nada de items en un POZO VERTICAL ni donde no hay piso. Se mira la posición REAL del punto
        // (no la celda dueña del prefab), así cubre cualquier fuente: paredes, pasarelas, objetos
        // anidados. Es lo que evita el container flotando en el medio del pozo.
        if (padrePrueba == null && EsPosicionDePozoOSinPiso(punto.transform.position, out string motivo))
        {
            if (logPozoParedes)
                Debug.Log($"[PuntoSpawn] '{punto.name}' en {MundoACelda(punto.transform.position)} BLOQUEADO: {motivo}.");
            punto.gameObject.SetActive(false);
            return false;
        }

        // Roll 1: ¿este punto genera algo?
        if (Random.value > punto.probabilidadSpawn) { punto.gameObject.SetActive(false); return false; }

        // Roll 2: primer candidato que pase su probabilidad (mismo criterio que RoomData.LootEntry)
        GameObject elegido = null;
        foreach (PuntoSpawnItem.ItemPosible item in punto.itemsPosibles)
        {
            if (item.prefab != null && Random.value <= item.probabilidad) { elegido = item.prefab; break; }
        }

        punto.gameObject.SetActive(false); // el marcador nunca se ve en juego
        if (elegido == null) return false;

        Quaternion rotPunto = punto.transform.rotation;
        if (punto.mirarAlCentro && punto.transform.parent != null)
        {
            // Hacia el centro del padre (la mesa), en el plano; después el giro al azar.
            Vector3 alCentro = punto.transform.parent.position - punto.transform.position;
            alCentro.y = 0f;
            float azar = (Random.value * 2f - 1f) * punto.giroAlAzar;
            if (alCentro.sqrMagnitude > 0.0001f)
                rotPunto = Quaternion.LookRotation(-alCentro, Vector3.up) * Quaternion.Euler(0f, punto.yawBase + azar, 0f); // -alCentro: los modelos de silla miran por su -Z
        }
        else if (punto.giroLibreY > 0f)
        {
            float azar = (Random.value * 2f - 1f) * punto.giroLibreY;
            rotPunto = Quaternion.AngleAxis(azar, Vector3.up) * rotPunto;
        }
        GameObject go = Instantiate(elegido, punto.transform.position, rotPunto, padrePrueba != null ? padrePrueba : transform);

        // Pegar al piso: la base de la malla (no el pivote) a la altura del punto. Se mide recién
        // instanciado, que es cuando el objeto todavía está activo y los renderers tienen bounds.
        if (punto.pegarAlPiso)
        {
            Renderer[] rends = go.GetComponentsInChildren<Renderer>();
            if (rends.Length > 0)
            {
                float minY = float.MaxValue;
                foreach (Renderer r in rends)
                    if (!(r is ParticleSystemRenderer) && !(r is TrailRenderer) && !(r is LineRenderer))
                        minY = Mathf.Min(minY, r.bounds.min.y);
                if (minY < float.MaxValue)
                    go.transform.position += Vector3.up * (punto.transform.position.y - minY);
            }
        }

        // Debug: el nombre dice de dónde salió. Si algo aparece donde no debe, lo seleccionás en la
        // Hierarchy y ya sabés qué prefab lo trajo y en qué celda, sin adivinar.
        if (logPozoParedes)
        {
            // El prefab de origen es el ancestro que cuelga directo del WorldGenerator (todo se
            // instancia como hijo suyo); transform.root daría el propio WorldGenerator.
            Transform raizOrigen = punto.transform;
            while (raizOrigen.parent != null && raizOrigen.parent != transform) raizOrigen = raizOrigen.parent;
            go.name = $"{elegido.name} ← {raizOrigen.name} / {punto.name} · celda {MundoACelda(punto.transform.position)}";
        }

        // RECURSIVO: mismo Random.State (ya sembrado por el caller original), así que la cadena
        // entera sigue siendo determinista por semilla sin que cada eslabón siembre el suyo.
        ProcesarPuntosSpawnItem(go, celda);

        if (padrePrueba != null) { spawneadosPrueba.Add(go); return true; } // sala de pruebas: queda prendido, sin celda
        go.SetActive(false);
        RegistrarEnCelda(celda, go);
        return true;
    }

    /// <summary>
    /// Instancia el prefab de sección (SeccionSala) que le toca a esta celda, centrado en la
    /// celda y a la altura del piso. El contenido va armado a mano dentro del prefab, así que
    /// acá no se genera nada más. Sin `rotacion` va sin girar (lo que necesita la sección de
    /// almacenamiento de la celda central, que tiene sus 4 lados libres y no hay a cuál apuntar).
    /// </summary>
    private GameObject InstanciarSeccion(GameObject prefabSeccion, Vector3Int celda, Vector3 origin, int x, int y, int z, Quaternion? rotacion = null)
    {
        if (prefabSeccion == null) return null;

        Vector3 pos = origin + new Vector3(
            x * cellSize + (cellSize / 2f),
            y * cellSize,
            z * cellSize + (cellSize / 2f));

        GameObject go = Instantiate(prefabSeccion, pos, rotacion ?? Quaternion.identity, transform);
        go.SetActive(false);
        RegistrarEnCelda(celda, go);
        return go;
    }

    /// <summary>
    /// Secciones de vivienda en las 4 ESQUINAS del 3x3 (lx/lz ∈ {1,3}) — nunca en las celdas
    /// del medio de cada lado, que son las que dan a las puertas.
    /// El reparto sección↔esquina se baraja con el hash del MACRO CHUNK (no de la celda), así
    /// las 4 celdas esquina replican el MISMO barajado por separado y cada una sabe qué le toca
    /// sin comunicarse entre sí (mismo patrón de "predictores por hash" del resto del generador).
    /// </summary>
    /// <summary>
    /// Qué sección va en cada ZONA de la vivienda: orden[zona] = sección (0=Agua, 1=Comida,
    /// 2=Batería, 3=Dormir). Las zonas son las celdas locales (1,1), (3,1), (1,3) y (3,3), en ese
    /// orden.
    ///
    /// ⚠️ Es la ÚNICA fuente de este reparto. La usan tanto quien coloca las secciones como los
    /// habitantes que van a trabajar a la suya. Antes cada uno tenía su propia copia del barajado, y
    /// si alguien tocaba una sin la otra, la gente se iba a la zona equivocada sin ningún aviso.
    /// </summary>
    private int[] OrdenZonasSecciones(int mx, int my, int mz)
    {
        int hashMacro = semillaDelMundo + mx * 55103 + my * 71317 + mz * 90379;
        Random.State prev = Random.state;
        Random.InitState(hashMacro);

        int[] orden = { 0, 1, 2, 3 };
        for (int i = orden.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (orden[i], orden[j]) = (orden[j], orden[i]);
        }
        Random.state = prev;
        return orden;
    }

    /// <summary>Índice de zona (0..3) de una celda local, en el orden de OrdenZonasSecciones.</summary>
    private static int IndiceZona(int lx, int lz) => (lx == 1 ? 0 : 1) + (lz == 1 ? 0 : 2);

    /// <summary>
    /// En qué zona (celda local lx, lz) quedó una sección (0=Agua, 1=Comida, 2=Batería, 3=Dormir)
    /// de la vivienda de ese macro chunk.
    /// </summary>
    public Vector2Int ObtenerZonaDeSeccion(Vector3Int macro, int indiceSeccion)
    {
        int[] orden = OrdenZonasSecciones(macro.x, macro.y, macro.z);
        for (int zona = 0; zona < 4; zona++)
        {
            if (orden[zona] != indiceSeccion) continue;
            return new Vector2Int((zona & 1) == 0 ? 1 : 3, (zona & 2) == 0 ? 1 : 3);
        }
        return new Vector2Int(1, 1);
    }

    private void IntentarGenerarSeccionVivienda(int mx, int my, int mz, Vector3Int celda, Vector3 origin, int x, int y, int z, int lx, int lz)
    {
        RoomData sala = ObtenerRoomDataParaMacro(mx, my, mz);
        if (sala == null) return;

        GameObject[] secciones = { sala.seccionAgua, sala.seccionComida, sala.seccionBateria, sala.seccionDormir };

        // Qué sección le toca a esta zona: la misma función que usan los habitantes para ir a la suya.
        int[] orden = OrdenZonasSecciones(mx, my, mz);
        GameObject prefabSeccion = secciones[orden[IndiceZona(lx, lz)]];

        Quaternion rot = prefabSeccion != null && MascaraParedesDePrefab(prefabSeccion) != 0
            ? RotacionSeccionSegunParedes(prefabSeccion, x, y, z, lx, lz)
            : RotacionSeccionEsquina(x, y, z, lx, lz);
        InstanciarSeccion(prefabSeccion, celda, origin, x, y, z, rot);
    }

    // Celdas de planta baja donde arranca un camino de andamio (ahí va la escalera): no se rellenan.
    private readonly Dictionary<Vector3Int, HashSet<Vector3Int>> cacheArranquesCaminos = new Dictionary<Vector3Int, HashSet<Vector3Int>>();

    private HashSet<Vector3Int> ArranquesCaminosComunidad(Vector3Int macro)
    {
        if (cacheArranquesCaminos.TryGetValue(macro, out HashSet<Vector3Int> set)) return set;
        set = new HashSet<Vector3Int>();
        int pisoY = macro.y * macroSize + 1;
        foreach (List<Vector3Int> camino in CaminosComunidad(macro))
            foreach (Vector3Int c in camino)
                if (c.y == pisoY) set.Add(c);
        cacheArranquesCaminos[macro] = set;
        return set;
    }

    /// <summary>
    /// Zona de relleno: una celda hueca del anillo de afuera en planta baja que no es puerta ni
    /// arranque de escalera recibe un prefab de RoomData.seccionesRelleno, elegido por hash de la
    /// celda. Con marcadores ParedPozo se gira igual que las secciones; sin ellos mira al centro.
    /// </summary>
    private void IntentarGenerarRellenoComunidad(int mx, int my, int mz, Vector3Int celda, Vector3 origin, int x, int y, int z, int lx, int lz)
    {
        if (!IsCellEmpty(x, y, z)) return;

        int medio = macroSize / 2;
        bool esPuerta = (lx == medio && (lz == 0 || lz == macroSize - 1)) || (lz == medio && (lx == 0 || lx == macroSize - 1));
        if (esPuerta) return;

        RoomData sala = ObtenerRoomDataParaMacro(mx, my, mz);
        if (sala == null || sala.seccionesRelleno == null || sala.seccionesRelleno.Length == 0) return;

        if (ArranquesCaminosComunidad(new Vector3Int(mx, my, mz)).Contains(celda)) return;

        uint hash = (uint)(semillaDelMundo + x * 73471 + y * 19447 + z * 52391);
        hash ^= hash >> 13; hash *= 0x5bd1e995; hash ^= hash >> 15;
        GameObject prefab = sala.seccionesRelleno[(int)(hash % (uint)sala.seccionesRelleno.Length)];
        if (prefab == null) return;

        Quaternion rot;
        if (MascaraParedesDePrefab(prefab) != 0)
            rot = RotacionSeccionSegunParedes(prefab, x, y, z, lx, lz);
        else
        {
            Vector3 alCentro = new Vector3(medio - lx, 0f, medio - lz);
            bool ejeX = Mathf.Abs(alCentro.x) > Mathf.Abs(alCentro.z)
                || (Mathf.Abs(alCentro.x) == Mathf.Abs(alCentro.z) && (hash & 0x10000) != 0);
            Vector3 mirar = ejeX ? new Vector3(Mathf.Sign(alCentro.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(alCentro.z));
            rot = Quaternion.LookRotation(mirar, Vector3.up) * Quaternion.Euler(0f, yawBaseSeccion, 0f);
        }
        GameObject go = InstanciarSeccion(prefab, celda, origin, x, y, z, rot);
        if (go == null) return;

        // Zona general: faroles y mesas ordenados por semilla; después, las sillas (PuntoSpawnItem) de las mesas.
        ZonaGeneral zona = go.GetComponent<ZonaGeneral>();
        if (zona != null) zona.Poblar(cellSize, (int)(hash ^ 0x3C6EF372u));

        Random.State prev = Random.state;
        Random.InitState((int)(hash * 2654435761u));
        int antes = mundoChunks[celda].Count;
        ProcesarPuntosSpawnItem(go, celda);
        Random.state = prev;

        // Altura extra de la zona: a la sección entera y a lo que salió de sus PuntoSpawnItem (sillas,
        // etc.), que el generador cuelga aparte y no se mueve junto con ella.
        if (zona != null && zona.alturaExtra != 0f)
        {
            Vector3 subir = Vector3.up * zona.alturaExtra;
            go.transform.position += subir;
            for (int i = antes; i < mundoChunks[celda].Count; i++)
                if (mundoChunks[celda][i] != null) mundoChunks[celda][i].transform.position += subir;
        }
    }

    /// <summary>
    /// Giro de una sección que declara sus lados CERRADOS con marcadores ParedPozo (los mismos del
    /// pozo). Los lados sin marcador son por donde se entra: se prueba de a 90° y gana el giro en el
    /// que ninguna entrada queda contra algo sólido. Desempates, en orden: más espalda contra pared
    /// real, una entrada mirando hacia el centro de la sala, y el hash de la celda (variedad estable).
    /// Si ningún giro deja todas las entradas libres, se queda con el que bloquea menos.
    /// </summary>
    private Quaternion RotacionSeccionSegunParedes(GameObject prefab, int x, int y, int z, int lx, int lz)
    {
        int cerrados = MascaraParedesDePrefab(prefab);

        int libres = 0; // bits (orden DireccionesPozo) donde el vecino está hueco
        for (int d = 0; d < 4; d++)
        {
            Vector3Int v = DireccionesPozo[d];
            if (IsCellEmpty(x + v.x, y, z + v.z)) libres |= 1 << d;
        }

        int haciaCentro = 0;
        int c = macroSize / 2;
        if (lz < c) haciaCentro |= 1 << 0; else if (lz > c) haciaCentro |= 1 << 2; // +Z / -Z
        if (lx < c) haciaCentro |= 1 << 1; else if (lx > c) haciaCentro |= 1 << 3; // +X / -X

        int hash = semillaDelMundo + x * 39119 + y * 51749 + z * 64007;
        int mejorK = 0, mejorPuntaje = int.MinValue;
        for (int k = 0; k < 4; k++)
        {
            int girado = ((cerrados << k) | (cerrados >> (4 - k))) & 0b1111;
            int entradas = ~girado & 0b1111;

            int bloqueadas = ContarParedes(entradas & ~libres);
            int espalda = ContarParedes(girado & ~libres);
            int alCentro = (entradas & haciaCentro) != 0 ? 1 : 0;
            int azar = ((hash >> (k * 3)) & 0b111);

            int puntaje = -1000 * bloqueadas + 100 * espalda + 10 * alCentro + azar;
            if (puntaje > mejorPuntaje) { mejorPuntaje = puntaje; mejorK = k; }
        }

        if (logPozoParedes)
            Debug.Log($"[Sección] '{prefab.name}' en ({x},{y},{z}) · cerrados {NombresLados(cerrados)} · vecinos libres {NombresLados(libres)} · giro {mejorK * 90}°");

        return Quaternion.Euler(0f, mejorK * 90f, 0f);
    }

    /// <summary>
    /// Rotación de una sección de esquina para que MIRE a uno de sus dos lados libres.
    ///
    /// En el 3x3 de la vivienda las esquinas son lx/lz ∈ {1,3}: de sus 4 caras, las dos que
    /// apuntan hacia AFUERA del 3x3 (a lx/lz 0 ó 4) dan contra la masa sólida que rodea la sala,
    /// y las dos que apuntan hacia ADENTRO dan a las celdas de paso — esas son las libres. O sea
    /// que la dirección libre en cada eje sale sola de en qué extremo está la esquina: si lx==1
    /// lo libre es +X, si lx==3 es -X, e igual en Z.
    ///
    /// Entre esas dos elige por hash de la CELDA, así no todas las viviendas quedan calcadas pero
    /// cada una es estable con la semilla. Como la elegida siempre es libre, la espalda de la
    /// sección queda contra una de las dos paredes, nunca al aire.
    /// </summary>
    private Quaternion RotacionSeccionEsquina(int x, int y, int z, int lx, int lz)
    {
        if (!orientarSeccionesALadoLibre) return Quaternion.identity;

        Vector3 libreX = lx == 1 ? Vector3.right : Vector3.left;
        Vector3 libreZ = lz == 1 ? Vector3.forward : Vector3.back;

        int hash = semillaDelMundo + x * 39119 + y * 51749 + z * 64007;
        Random.State prev = Random.state;
        Random.InitState(hash);
        Vector3 mirarHacia = Random.value < 0.5f ? libreX : libreZ;
        Random.state = prev;

        return Quaternion.LookRotation(mirarHacia, Vector3.up) * Quaternion.Euler(0f, yawBaseSeccion, 0f);
    }

    // ============================================================
    //  RED DE VIVIENDAS (conexión narrativa entre viviendas)
    // ============================================================

    /// <summary>
    /// Registra esta vivienda en la red (idempotente por macro chunk — el id natural) y elige
    /// de forma determinista hacia dónde "cree" que está la vecina que le toca buscar, entre
    /// viviendas REALES (puede no estar generada todavía).
    ///
    /// ⚠️ NO conecta ni acepta nada acá: esto corre cuando la celda se GENERA (streaming), y la
    /// burbuja genera hasta 8 celdas alrededor del jugador — el centro de un macro chunk vecino
    /// existe mucho antes de que el jugador lo pise, y ni hablar de que le hable al NPC. La
    /// conexión la dispara hablarle al NPC de cada vivienda (ver OnHablarConVivienda).
    /// </summary>
    private void RegistrarVivienda(int mx, int my, int mz, Vector3Int celda, Vector3 origin)
    {
        Vector3Int macroChunk = new Vector3Int(mx, my, mz);
        if (registroViviendas.ContainsKey(macroChunk)) return; // ya registrada

        var datos = new DatosVivienda { macroChunk = macroChunk };
        datos.habitante = ElegirHabitanteParaVivienda(macroChunk);
        registroViviendas[macroChunk] = datos;

        int hash = semillaDelMundo + mx * 50261 + my * 88439 + mz * 27061;
        if (BuscarViviendaCercana(macroChunk, hash, out Vector3Int objetivo))
        {
            datos.macroChunkBuscado = objetivo;
            datos.tieneObjetivo = true;

            if (!viviendaBuscadaPor.TryGetValue(objetivo, out List<Vector3Int> buscadores))
            {
                buscadores = new List<Vector3Int>();
                viviendaBuscadaPor[objetivo] = buscadores;
            }
            buscadores.Add(macroChunk);

            InstanciarCartelBusquedaVivienda(celda, origin, macroChunk, objetivo);
        }
    }

    /// <summary>
    /// Elige el habitante de una vivienda: determinista por semilla + macro chunk, ponderado por
    /// pesoAparicion (mismo criterio que ObtenerRoomDataParaMacro para las salas).
    /// </summary>
    private HabitanteData ElegirHabitanteParaVivienda(Vector3Int macroChunk)
    {
        if (habitantesPosibles == null || habitantesPosibles.Length == 0) return null;

        float pesoTotal = 0f;
        foreach (HabitanteData h in habitantesPosibles)
            if (h != null) pesoTotal += Mathf.Max(0f, h.pesoAparicion);

        if (pesoTotal <= 0f) return null;

        int hash = semillaDelMundo + macroChunk.x * 46021 + macroChunk.y * 12983 + macroChunk.z * 71993;
        Random.State prev = Random.state;
        Random.InitState(hash);
        float tirada = Random.value * pesoTotal;
        Random.state = prev;

        foreach (HabitanteData h in habitantesPosibles)
        {
            if (h == null) continue;
            tirada -= Mathf.Max(0f, h.pesoAparicion);
            if (tirada <= 0f) return h;
        }
        return null;
    }

    /// <summary>
    /// Diálogo completo que da el NPC de esta vivienda (saludo propio del habitante + la pista
    /// hacia la vecina que buscan, o el agradecimiento si ya están conectadas).
    /// El NPC lo PIDE (en vez de que se lo inyecten al instanciar), así funciona igual si el NPC
    /// viene embebido en el prefab de la sala en vez de spawnearlo el generador.
    /// </summary>
    public bool TryObtenerPistaVivienda(Vector3Int macroChunk, out string pista)
    {
        pista = null;
        if (!registroViviendas.TryGetValue(macroChunk, out DatosVivienda datos)) return false;

        // Hash propio para las frases: distinto al de la elección de habitante, así dos
        // viviendas con el MISMO habitante igual pueden usar frases distintas de su repertorio.
        int hashFrase = semillaDelMundo + macroChunk.x * 15413 + macroChunk.y * 33961 + macroChunk.z * 58171;
        HabitanteData hab = datos.habitante;
        string nombre = (hab != null && !string.IsNullOrWhiteSpace(hab.nombre)) ? hab.nombre : null;

        if (datos.conectada)
        {
            // Primera vez que le hablás después de conectar: el agradecimiento de verdad.
            // De ahí en más, si vuelve a hablarle, charla de relleno (o repite el agradecimiento
            // si no se cargó una frase específica para eso).
            string[] repertorio = datos.yaAgradecio ? hab?.charlaPosMision : hab?.agradecimientos;
            string frase = hab != null ? HabitanteData.ElegirFrase(repertorio, hashFrase) : null;
            if (string.IsNullOrWhiteSpace(frase))
            {
                // Antes acá había un "..." literal y se leía como un bug en pantalla, igual que el
                // de NPCHabitante. Si querés que un habitante se quede callado de verdad, cargale
                // los puntos a mano en su charlaPosMision — pero que sea una decisión, no un hueco.
                frase = datos.yaAgradecio
                    ? "Seguimos acá. Gracias de nuevo."
                    : "Gracias por conectarnos. Ahora sabemos que no estamos solos.";
            }
            datos.yaAgradecio = true;

            pista = nombre != null ? $"{nombre}: {frase}" : frase;
            return true;
        }

        // ⚠️ Sin objetivo NO es un error, y no puede devolver false: NPCHabitante interpreta el
        // false como "no hay nada que decir" y muestra "...", que en pantalla se lee como un bug.
        //
        // Pasa cuando BuscarViviendaCercana no encontró ninguna otra vivienda válida en el radio
        // (ej. una isla que salió con el cuartel y una sola casa — el cuartel ocupa un cupo de
        // salasPorIsla y los cuarteles están excluidos como objetivo). Una vivienda realmente
        // aislada es parte de la ficción, así que se responde con una frase de verdad.
        if (!datos.tieneObjetivo)
        {
            string fraseSola = hab != null ? HabitanteData.ElegirFrase(hab.frasesSinObjetivo, hashFrase) : null;
            if (string.IsNullOrWhiteSpace(fraseSola))
                fraseSola = "No sé de nadie más por acá. Hace mucho que no pasa nadie.";

            string saludoSolo = hab != null ? HabitanteData.ElegirFrase(hab.saludos, hashFrase) : null;
            string cuerpoSolo = string.IsNullOrWhiteSpace(saludoSolo) ? fraseSola : $"{saludoSolo}\n{fraseSola}";

            pista = nombre != null ? $"{nombre}: {cuerpoSolo}" : cuerpoSolo;
            return true;
        }

        string dir = DireccionCardinal(macroChunk, datos.macroChunkBuscado);

        string peticion = hab != null ? HabitanteData.ElegirFrase(hab.peticiones, hashFrase) : null;
        if (string.IsNullOrWhiteSpace(peticion))
            peticion = "Creemos que hay otra vivienda hacia el {DIR}...";
        peticion = peticion.Replace("{DIR}", dir);

        string saludo = hab != null ? HabitanteData.ElegirFrase(hab.saludos, hashFrase) : null;

        string cuerpo = string.IsNullOrWhiteSpace(saludo) ? peticion : $"{saludo}\n{peticion}";
        pista = nombre != null ? $"{nombre}: {cuerpo}" : cuerpo;
        return true;
    }

    /// <summary>
    /// Se llama cuando el jugador le habla a un NPC de vivienda (NPCHabitante.Hablar).
    /// Leer/escuchar al NPC = aceptar su pedido en el momento, sin popup de confirmación.
    ///
    /// Cada NPC cumple doble rol:
    ///   1. Acepta la propia misión de ESTA vivienda (que busca a otra).
    ///   2. Si UNA O MÁS viviendas ya te habían registrado a VOS como su objetivo (puede pasar
    ///      más de una por casualidad) Y ya aceptaron la suya, hablarle a este NPC entrega
    ///      TODAS esas misiones pendientes de una — no solo la primera que matchee.
    /// </summary>
    public void OnHablarConVivienda(Vector3Int macroChunk)
    {
        AceptarMisionVivienda(macroChunk);
        EntregarConexionesHacia(macroChunk);
    }

    /// <summary>Aceptar la misión de ESTA vivienda (la de buscar a otra): leerla = aceptarla.</summary>
    public void AceptarMisionVivienda(Vector3Int macroChunk)
    {
        if (registroViviendas.TryGetValue(macroChunk, out DatosVivienda miVivienda))
            miVivienda.misionAceptada = true;
    }

    /// <summary>
    /// Llegaste a esta vivienda: completa TODAS las misiones aceptadas que la estaban buscando.
    /// Lo puede disparar cualquier habitante de la vivienda (no hace falta el que da la misión).
    /// Devuelve true si conectó alguna.
    /// </summary>
    public bool EntregarConexionesHacia(Vector3Int macroChunk)
    {
        bool alguna = false;
        if (viviendaBuscadaPor.TryGetValue(macroChunk, out List<Vector3Int> buscadores))
        {
            foreach (Vector3Int origen in buscadores)
            {
                if (registroViviendas.TryGetValue(origen, out DatosVivienda datosOrigen)
                    && datosOrigen.misionAceptada
                    && !datosOrigen.conectada)
                {
                    ConectarViviendas(origen, macroChunk);
                    alguna = true;
                }
            }
        }
        return alguna;
    }

    /// <summary>
    /// Busca, sin generar nada, una vivienda REAL (macro chunk tipo 1, no cuartel) dentro de
    /// radioBusquedaViviendaMacros alrededor del origen. ObtenerTipoMacroChunk es una función
    /// pura — funciona aunque esa región del mundo nunca se haya generado todavía.
    /// </summary>
    private bool BuscarViviendaCercana(Vector3Int origenMacro, int hash, out Vector3Int viviendaEncontrada)
    {
        viviendaEncontrada = Vector3Int.zero;
        int radioMax = Mathf.Max(3, radioBusquedaViviendaMacros);

        // ⚠️ El alcance VERTICAL estaba hardcodeado en ±2 y eso rompía el emparejamiento entero
        // dentro de la isla del spawn:
        //
        //   · La isla mide radioIslaChunks.y*2+1 macro chunks de lado (5 con radio 2), así que
        //     desde el chunk de spawn (0,0,0) la distancia Chebyshev MÁXIMA en XZ es 2.
        //   · separacionMinimaSalasChunks (3) se mide en Chebyshev INCLUYENDO Y, así que ninguna
        //     otra sala puede separarse lo suficiente usando solo X/Z — no hay lugar. El generador
        //     está OBLIGADO a empujarlas a my = 3 o 4.
        //   · Y ±2 excluye exactamente ese rango. Resultado: tieneObjetivo = false para siempre,
        //     por más que subieras salasPorIsla.
        //
        // Con el default (5) se cubre la altura completa de una isla desde cualquier punto de ella.
        // Nunca menos que la altura de la isla más alta (radioVerticalIslaChunks): con islas altas el
        // valor del Inspector puede quedar corto y las viviendas de arriba serían inalcanzables.
        int radioY = Mathf.Max(Mathf.Max(2, radioYBusquedaViviendaMacros), 2 * radioVerticalIslaChunks.y + 1);

        // Cáscaras Chebyshev crecientes: nos quedamos con la PRIMERA cáscara que tenga
        // viviendas (las más cercanas). Sortear entre todo el volumen del radio hacía que
        // casi siempre saliera una lejísimos — el volumen crece al cubo, así que la enorme
        // mayoría de candidatas están en el borde exterior.
        // Contadores solo para el diagnóstico de abajo.
        int tipo1Vistos = 0, cuartelesDescartados = 0, porGarantiaDeIsla = 0, muestras = 0;
        var detalle = new System.Text.StringBuilder();

        List<Vector3Int> candidatas = new List<Vector3Int>();
        for (int r = 1; r <= radioMax && candidatas.Count == 0; r++)
        {
            for (int dx = -r; dx <= r; dx++)
                for (int dy = -radioY; dy <= radioY; dy++)
                    for (int dz = -r; dz <= r; dz++)
                    {
                        // Solo el borde de la cáscara actual (el interior ya se revisó).
                        // ⚠️ La cáscara se define SOLO en XZ, así que la columna dx==0 && dz==0
                        // nunca entra (daría Max=0, y r arranca en 1). En la práctica no importa:
                        // SalasDeIsla ya excluye la columna central de la isla, que es justo esa.
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz)) != r) continue;

                        int cmx = origenMacro.x + dx, cmy = origenMacro.y + dy, cmz = origenMacro.z + dz;
                        if (!EsTipoComunidad(ObtenerTipoMacroChunk(cmx, cmy, cmz))) continue;
                        tipo1Vistos++;

                        RoomData rd = ObtenerRoomDataParaMacro(cmx, cmy, cmz);
                        if (rd != null && rd.esCuartelCentinelas)
                        {
                            cuartelesDescartados++;
                            // ¿Vino de la garantía "un cuartel por isla" o de la ruleta ponderada?
                            // Son dos bugs distintos y el número los separa.
                            if (EsChunkCuartelDeIsla(cmx, cmy, cmz))
                            {
                                porGarantiaDeIsla++;
                                // Muestra de los 3 primeros: chunk, su región, y qué chunk dice esa
                                // región que es su cuartel. Si el "cuartel de la región" cambia en
                                // cada muestra, hay más regiones de las que debería (periodo mal), y
                                // si coincide con el chunk siempre, RegionDeChunk está devolviendo
                                // el chunk en vez de la región.
                                if (muestras < 3)
                                {
                                    muestras++;
                                    Vector3Int reg = RegionDeChunk(cmx, cmy, cmz);
                                    TryCuartelDeIsla(reg, out Vector3Int cu);
                                    detalle.Append($"\n   chunk ({cmx},{cmy},{cmz}) → región {reg} → cuartel de esa región {cu}");
                                }
                            }
                            continue;
                        }

                        candidatas.Add(new Vector3Int(cmx, cmy, cmz));
                    }
        }

        if (candidatas.Count == 0)
        {
            // Diagnóstico: separa las tres causas posibles de que una vivienda quede sin objetivo.
            //   tipo1Vistos == 0                      → no hay NINGUNA sala en el rango (¿radio corto?
            //                                            ¿isla sin viviendas? ¿porosidad muy alta?)
            //   tipo1Vistos > 0 y todas cuarteles     → hay salas pero todas son cuartel
            //   (no debería pasar otro caso)
            // Debug.Log y no LogWarning a propósito: el filtro de warnings de la consola puede
            // estar apagado y el diagnóstico se pierde justo cuando lo necesitás.
            if (logBusquedaVivienda)
            {
                Debug.Log($"[RedViviendas] {origenMacro} NO encontró pareja. " +
                    $"Comunidades vistas: {tipo1Vistos} · cuartel: {cuartelesDescartados} (de los cuales {porGarantiaDeIsla} por la garantía de isla, el resto salió de la RULETA). " +
                    $"Radio XZ: {radioMax}, radio Y: {radioY}, periodoIslas: {periodoIslas}, cuartelGarantizadoPorIsla: {cuartelGarantizadoPorIsla}.{detalle}");
            }
            return false;
        }

        if (logBusquedaVivienda)
            Debug.Log($"[RedViviendas] {origenMacro} → pareja en {candidatas[0]} y {candidatas.Count - 1} alternativa(s) más.");

        Random.State prev = Random.state;
        Random.InitState(hash);
        viviendaEncontrada = candidatas[Random.Range(0, candidatas.Count)];
        Random.state = prev;
        return true;
    }

    private void ConectarViviendas(Vector3Int a, Vector3Int b)
    {
        if (registroViviendas.TryGetValue(a, out DatosVivienda da)) { da.conectada = true; da.conectadaCon = b; }
        if (registroViviendas.TryGetValue(b, out DatosVivienda db)) { db.conectada = true; db.conectadaCon = a; }
        Debug.Log($"[WorldGenerator] Viviendas conectadas: {a} <-> {b}");
    }

    /// <summary>
    /// Instancia lo que le da la pista al jugador sobre la vivienda que busca. Es OPCIONAL: si
    /// el NPC ya viene embebido en el prefab de la sala (Centro.Vivienda.prefab), no hace falta
    /// asignar nada acá — ese NPC deduce su vivienda y pide su pista solo.
    /// Sirve para el cartel plano, o para spawnear un NPC en salas cuyo prefab no lo traiga.
    /// </summary>
    private void InstanciarCartelBusquedaVivienda(Vector3Int celda, Vector3 origin, Vector3Int origenMacro, Vector3Int objetivoMacro)
    {
        if (prefabNPCHabitante == null && prefabCartelBusquedaVivienda == null) return;

        Vector3 pos = CeldaACentroMundoPiso(celda) + Vector3.up * alturaPistaVivienda;

        GameObject prefabElegido = prefabNPCHabitante != null ? prefabNPCHabitante : prefabCartelBusquedaVivienda;
        GameObject go = Instantiate(prefabElegido, pos, Quaternion.identity, transform);

        // El NPC resuelve su vivienda y su pista solo (ver NPCHabitante). Al cartel
        // plano, en cambio, hay que escribirle el texto acá porque no tiene lógica propia.
        if (go.GetComponent<NPCHabitante>() == null)
        {
            TMP_Text texto = go.GetComponentInChildren<TMP_Text>();
            if (texto != null)
                texto.text = $"Creemos que hay otra vivienda hacia el {DireccionCardinal(origenMacro, objetivoMacro)}...";
        }

        go.SetActive(false);
        RegistrarEnCelda(celda, go);
    }

    /// <summary>Dirección cardinal aproximada de un macro chunk a otro (NORTE, SURESTE, etc).</summary>
    public string DireccionCardinal(Vector3Int desde, Vector3Int hacia)
    {
        int dx = hacia.x - desde.x;
        int dz = hacia.z - desde.z;
        bool norte = dz > 0, sur = dz < 0, este = dx > 0, oeste = dx < 0;

        if (norte && este) return "NORESTE";
        if (norte && oeste) return "NOROESTE";
        if (sur && este) return "SURESTE";
        if (sur && oeste) return "SUROESTE";
        if (norte) return "NORTE";
        if (sur) return "SUR";
        if (este) return "ESTE";
        if (oeste) return "OESTE";
        return "ALGÚN LUGAR CERCANO";
    }

    /// <summary>Datos de una vivienda ya registrada (petición/conexión), si existe.</summary>
    public bool TryObtenerDatosVivienda(Vector3Int macroChunk, out DatosVivienda datos)
    {
        return registroViviendas.TryGetValue(macroChunk, out datos);
    }

    /// <summary>Todas las viviendas registradas hasta ahora (para HUD/debug).</summary>
    public IEnumerable<DatosVivienda> ViviendasRegistradas => registroViviendas.Values;

    /// <summary>Debug: vuelca el estado completo de la red de viviendas a la consola.</summary>
    public void DebugImprimirRedViviendas()
    {
        Debug.Log($"[RedViviendas] {registroViviendas.Count} vivienda(s) registrada(s):");
        foreach (var kv in registroViviendas)
        {
            DatosVivienda d = kv.Value;
            string estado = d.conectada ? $"CONECTADA con {d.conectadaCon}" : $"buscando en {d.macroChunkBuscado} (no encontrada aún)";
            Debug.Log($"  · {d.macroChunk} → {estado}");
        }
    }

    private void GenerarLootDeSala(int mx, int my, int mz, Vector3Int celda, Vector3 origin, int x, int y, int z, GameObject roomObj)
    {
        if (salasGrandesPosibles == null || salasGrandesPosibles.Length == 0) return;

        // La RoomData se pide al único punto de decisión (ponderado por pesoAparicion), y
        // recién después se siembra el Random para el reparto del loot en sí.
        RoomData sala = ObtenerRoomDataParaMacro(mx, my, mz);

        if (sala == null || !sala.esCuartelCentinelas)
        {
            RegistrarVivienda(mx, my, mz, celda, origin);
        }

        int hash = semillaDelMundo + mx * 91827 + my * 12453 + mz * 36251;
        Random.State estadoViejo = Random.state;
        Random.InitState(hash);

        if (sala != null)
        {
            // Intentar buscar puntos de spawn en el objeto de la sala
            List<Transform> spawnPoints = new List<Transform>();
            if (roomObj != null)
            {
                Transform[] childs = roomObj.GetComponentsInChildren<Transform>(true);
                foreach (Transform child in childs)
                {
                    if (child != null && (child.name.ToLower().Contains("spawnpoint") || child.name.ToLower().Contains("lootspawn")))
                    {
                        spawnPoints.Add(child);
                    }
                }
            }

            // Generar Loot estándar en la sala
            if (sala.lootPosible != null && sala.lootPosible.Length > 0)
            {
                int cantidad = Random.Range(sala.cantidadLoot.x, sala.cantidadLoot.y + 1);

                // Si hay puntos de spawn definidos en el prefab, los usamos prioritariamente
                if (spawnPoints.Count > 0)
                {
                    // Barajar los puntos de spawn usando la semilla aleatoria
                    for (int i = 0; i < spawnPoints.Count; i++)
                    {
                        int tempIdx = Random.Range(i, spawnPoints.Count);
                        Transform temp = spawnPoints[i];
                        spawnPoints[i] = spawnPoints[tempIdx];
                        spawnPoints[tempIdx] = temp;
                    }

                    int spawnCount = Mathf.Min(cantidad, spawnPoints.Count);
                    for (int i = 0; i < spawnCount; i++)
                    {
                        List<GameObject> candidatos = new List<GameObject>();
                        foreach (RoomData.LootEntry entry in sala.lootPosible)
                        {
                            if (entry.prefab != null && Random.value <= entry.probabilidad)
                                candidatos.Add(entry.prefab);
                        }

                        if (candidatos.Count == 0) continue;

                        GameObject prefabElegido = candidatos[Random.Range(0, candidatos.Count)];
                        Transform pt = spawnPoints[i];

                        // Instanciar usando la posición y rotación exacta del punto de spawn
                        GameObject go = Instantiate(prefabElegido, pt.position, pt.rotation, transform);
                        go.SetActive(false);
                        RegistrarEnCelda(celda, go);
                    }
                }
                else
                {
                    // Fallback: spawn aleatorio por coordenadas (con un rango reducido a 0.7f para evitar paredes exteriores)
                    for (int i = 0; i < cantidad; i++)
                    {
                        List<GameObject> candidatos = new List<GameObject>();
                        foreach (RoomData.LootEntry entry in sala.lootPosible)
                        {
                            if (entry.prefab != null && Random.value <= entry.probabilidad)
                                candidatos.Add(entry.prefab);
                        }

                        if (candidatos.Count == 0) continue;

                        GameObject prefabElegido = candidatos[Random.Range(0, candidatos.Count)];

                        // Rango aleatorio reducido para evitar quedar demasiado pegado a las paredes
                        float offsetX = Random.Range(-1f, 1f) * cellSize * 0.7f;
                        float offsetZ = Random.Range(-1f, 1f) * cellSize * 0.7f;
                        Vector3 pos = origin + new Vector3(
                            x * cellSize + (cellSize / 2f) + offsetX,
                            y * cellSize + 0.1f,
                            z * cellSize + (cellSize / 2f) + offsetZ);

                        GameObject go = Instantiate(prefabElegido, pos, Quaternion.Euler(0f, Random.Range(0, 360), 0f), transform);
                        go.SetActive(false);
                        RegistrarEnCelda(celda, go);
                    }
                }
            }
        }

        Random.state = estadoViejo;
    }

    private void GenerarCelda(Vector3Int celda)
    {
        // IMPORTANTE: Siempre crear la entrada en el diccionario para evitar KeyNotFoundException
        mundoChunks[celda] = new List<GameObject>();

        Vector3 origin = transform.position;
        int x = celda.x;
        int y = celda.y;
        int z = celda.z;

        // 0. ESCALERAS (En el centro de la Sala Grande, para subir del piso 1 al balcón en el piso 2)
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);

        int lx = (x % macroSize + macroSize) % macroSize;
        int ly = (y % macroSize + macroSize) % macroSize;
        int lz = (z % macroSize + macroSize) % macroSize;

        int tipo = ObtenerTipoMacroChunk(mx, my, mz);

        // Misión encadenada: si esta celda es un destino registrado, spawnear la recompensa
        // (cofre + materiales + siguiente nota). GenerarYActivarCelda activa todo al final.
        if (misionesEncadenadasPorCelda.TryGetValue(celda, out NotaData notaCadena))
            SpawnRecompensaMision(celda, notaCadena, false);

        // POZO VERTICAL (tipo 6): objeto central por celda. El pozo talla lx==2 && lz==2 a TODAS
        // las alturas, así que esta es la única posición hueca del chunk y el objeto va justo ahí,
        // apoyado en el piso de su propia celda. Al apilarse los pozos, la columna queda continua.
        //
        // Sorteo POR CELDA (no por chunk): tanto si hay objeto como cuál es. Por eso una misma
        // columna puede mezclar prefabs y tener huecos — es a propósito.
        if (tipo == 6 && lx == 2 && lz == 2 && probabilidadObjetoPozo > 0f)
        {
            int hashPozo = semillaDelMundo + x * 42043 + y * 15683 + z * 70237;
            Random.State estadoPozo = Random.state;
            Random.InitState(hashPozo);
            bool hayObjeto = Random.value < probabilidadObjetoPozo;

            // Variante según las paredes que REALMENTE rodean la celda. El prefab genérico está
            // armado para 4 paredes, y donde el pozo se abre a un pasillo las piezas sujetas a la
            // pared faltante quedaban flotando.
            GameObject prefabPozo = null;
            float yawPozo = 0f;
            bool resueltoPorParedes = false;
            if (hayObjeto && pozoSegunParedes)
                resueltoPorParedes = TryElegirPozoSegunParedes(x, y, z, out prefabPozo, out yawPozo);

            // Si no calzó ningún prefab con paredes, se sortea entre los GENÉRICOS (sin marcadores
            // ParedPozo) del mismo array. ⚠️ Nunca entre los marcados: un prefab hecho para dos
            // paredes de esquina puesto con giro al azar es exactamente lo que dejaba piezas
            // colgando hacia el pasillo.
            if (hayObjeto && !resueltoPorParedes && prefabsCentroPozo != null)
            {
                var genericos = new List<GameObject>();
                foreach (GameObject p in prefabsCentroPozo)
                    if (p != null && MascaraParedesDePrefab(p) == 0) genericos.Add(p);
                if (genericos.Count > 0)
                    prefabPozo = genericos[Random.Range(0, genericos.Count)];
            }

            // Giro SOLO en Y (nunca se inclinan). Se tira dentro del mismo bloque sembrado, así
            // que la rotación también es determinista por semilla. Las variantes por paredes ya
            // traen su giro calculado: girarlas al azar las despegaría de los muros.
            if (prefabPozo != null && !resueltoPorParedes)
            {
                if (pasoRotacionPozoGrados > 0f)
                {
                    int pasos = Mathf.Max(1, Mathf.RoundToInt(360f / pasoRotacionPozoGrados));
                    yawPozo = Random.Range(0, pasos) * pasoRotacionPozoGrados;
                }
                else
                {
                    yawPozo = Random.Range(0f, 360f);
                }
            }
            Random.state = estadoPozo;

            if (prefabPozo != null)
            {
                Vector3 posPozo = origin + new Vector3(
                    x * cellSize + (cellSize / 2f),
                    y * cellSize,
                    z * cellSize + (cellSize / 2f));
                GameObject goPozo = Instantiate(prefabPozo, posPozo, Quaternion.Euler(0f, yawPozo, 0f), transform);
                goPozo.SetActive(false);
                RegistrarEnCelda(celda, goPozo);
            }
        }

        // Celda central de una sala con RoomData (cuartel o comunidad): prefab central (trae al
        // NPC), cartel, almacenamiento, loot, registro de la vivienda y cofre de misión.
        // TODO comunidad: esto es del 3x3 viejo; en la comunidad lo reemplaza la planta de 100x100.
        // Habitantes con rutina: se instancian con la celda central de la vivienda y viven en su
        // planta baja. Son sin estado (su posición sale del reloj), así que da igual cuántas veces
        // la burbuja descargue y regenere esta celda.
        // Vale para viviendas y comunidades por igual: es el lugar donde vive la gente, y el
        // recorrido sale de las celdas caminables reales de cada una.
        if (EsTipoComunidad(tipo) && lx == 2 && ly == 1 && lz == 2)
        {
            InstanciarHabitantesRutina(celda, new Vector3Int(mx, my, mz));
            InstanciarPilaresComunidad(celda, new Vector3Int(mx, my, mz));
            InstanciarCasasColgantesComunidad(celda, new Vector3Int(mx, my, mz));
        }

        if (EsTipoConRoomData(tipo) && lx == 2 && ly == 1 && lz == 2)
        {
            RoomData sala = ObtenerRoomDataParaMacro(mx, my, mz);

            // Decidir qué estructura central poner (si la sala tiene prefabs centrales asignados, se usa uno; si no, y no hay sala, cae en las escaleras por defecto)
            GameObject goCentro = null;
            if (sala != null)
            {
                if (sala.prefabsCentrales != null && sala.prefabsCentrales.Length > 0)
                {
                    int hashCentro = semillaDelMundo + mx * 91827 + my * 12453 + mz * 36251;
                    Random.State estadoViejo = Random.state;
                    Random.InitState(hashCentro);
                    GameObject prefabCentro = sala.prefabsCentrales[Random.Range(0, sala.prefabsCentrales.Length)];
                    Random.state = estadoViejo;

                    if (prefabCentro != null)
                    {
                        Vector3 posCentro = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize, z * cellSize + (cellSize / 2f));
                        goCentro = Instantiate(prefabCentro, posCentro, Quaternion.identity, transform);
                        ProcesarPuntosSpawnItem(goCentro, celda); // mismo Random.State ya sembrado arriba (hashCentro)
                        goCentro.SetActive(false);
                        RegistrarEnCelda(celda, goCentro);
                    }
                }
                else
                {
                    Debug.LogWarning($"[WorldGenerator] Sala '{sala.nombreSala}' sin prefabsCentrales. Celda central queda vacía.");
                }
            }
            else if (prefabsEscaleras != null && prefabsEscaleras.Length > 0)
            {
                // Posicionar en el centro de la celda (escalera por defecto) solo si sala == null
                Vector3 posEscalera = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize, z * cellSize + (cellSize / 2f));
                GameObject prefabEscalera = prefabsEscaleras[Random.Range(0, prefabsEscaleras.Length)];
                GameObject go = Instantiate(prefabEscalera, posEscalera, Quaternion.identity, transform);
                go.SetActive(false);
                RegistrarEnCelda(celda, go);
            }

            // Carteles con el nombre de la sala en la celda central. Con cartelSalaSoloAlNorte
            // va UNO solo, en la cara norte: deja de ser decoración repetida y pasa a servir de
            // brújula — si lo ves, estás mirando al norte. Norte = +Z (Vector3.forward), misma
            // convención que DireccionCardinal, así concuerda con las pistas de los NPC.
            if (sala != null && prefabCartelCoordenadas != null && !string.IsNullOrEmpty(sala.nombreSala))
            {
                Vector3 cellCenter = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize + (cellSize / 2f), z * cellSize + (cellSize / 2f));
                Vector3[] direcciones = cartelSalaSoloAlNorte
                    ? new[] { Vector3.forward }
                    : new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
                foreach (Vector3 dir in direcciones)
                {
                    Vector3 posSign = cellCenter + dir * (cellSize * 0.5f - 0.1f);
                    posSign.y = origin.y + y * cellSize + (cellSize * 0.75f);

                    Quaternion rotSign = RotacionDesdeNormalInterior(dir) * Quaternion.Euler(0, 180f, 0);

                    GameObject goSign = Instantiate(prefabCartelCoordenadas, posSign, rotSign, transform);

                    // Destruir el script de coordenadas ANTES de desactivar para que no sobreescriba el texto al activarse luego
                    CartelCoordenadas comp = goSign.GetComponent<CartelCoordenadas>();
                    if (comp != null)
                    {
                        comp.enabled = false;
                        DestroyImmediate(comp);
                    }

                    // Asignar el texto del nombre de la sala (mientras el GO sigue activo, así GetComponentInChildren lo encuentra)
                    TMP_Text textMesh = goSign.GetComponentInChildren<TMP_Text>(true);
                    if (textMesh != null)
                    {
                        textMesh.text = sala.nombreSala.ToUpper();
                        textMesh.ForceMeshUpdate();
                    }
                    else
                    {
                        Debug.LogWarning($"[WorldGenerator] El prefab del cartel '{prefabCartelCoordenadas.name}' no tiene un componente TMP_Text. No se pudo asignar '{sala.nombreSala}'.");
                    }

                    goSign.SetActive(false); // La burbuja lo activará cuando corresponda
                    RegistrarEnCelda(celda, goSign);
                }
            }

            // Sección de ALMACENAMIENTO en la celda central (opcional, convive con el prefab central).
            if (sala != null && sala.seccionAlmacenamiento != null)
                InstanciarSeccion(sala.seccionAlmacenamiento, celda, origin, x, y, z);

            // Loot de la sala: se elige y genera una sola vez por Macro Chunk, aprovechando
            // que este bloque solo se ejecuta en la celda central (lx==2, ly==1, lz==2).
            GenerarLootDeSala(mx, my, mz, celda, origin, x, y, z, goCentro);

            // Comprobar si esta celda tiene una misión/tesoro asociado
            if (misionesPorCelda.TryGetValue(celda, out NotaData notaMision))
            {
                // Instanciar el cofre de la misión en el centro de la sala
                Vector3 posCofre = origin + new Vector3(
                    x * cellSize + (cellSize / 2f),
                    y * cellSize + 0.1f, // Justo sobre el suelo
                    z * cellSize + (cellSize / 2f)
                );
                
                // Si la sala tiene spawn points, podemos poner el cofre en uno de ellos
                if (goCentro != null)
                {
                    Transform[] childs = goCentro.GetComponentsInChildren<Transform>(true);
                    foreach (Transform child in childs)
                    {
                        if (child != null && (child.name.ToLower().Contains("treasure") || child.name.ToLower().Contains("spawnpoint")))
                        {
                            posCofre = child.position;
                            break;
                        }
                    }
                }

                GameObject cofreInstance = Instantiate(notaMision.prefabCofre, posCofre, Quaternion.identity, transform);
                cofreInstance.SetActive(false);
                RegistrarEnCelda(celda, cofreInstance);
            }
        }

        // Secciones de vivienda: SOLO las 4 esquinas del 3x3 (lx/lz ∈ {1,3}). Las celdas del
        // medio de cada lado (2,1)/(1,2)/(3,2)/(2,3) son las que dan a las puertas → se saltean.
        // En la comunidad (11) van en las mismas 4 celdas, alrededor del centro de la sala grande,
        // mientras no exista la planta con marcadores que las ubique.
        if (EsTipoConRoomData(tipo) && ly == 1 && (lx == 1 || lx == 3) && (lz == 1 || lz == 3))
        {
            IntentarGenerarSeccionVivienda(mx, my, mz, celda, origin, x, y, z, lx, lz);
        }

        // Relleno de la comunidad: las celdas huecas del anillo de afuera en planta baja.
        if (EsTipoComunidad(tipo) && ly == 1 && (lx == 0 || lx == macroSize - 1 || lz == 0 || lz == macroSize - 1))
        {
            IntentarGenerarRellenoComunidad(mx, my, mz, celda, origin, x, y, z, lx, lz);
        }

        // Luces de Sala: para cualquier celda del 3x3 del piso de la Sala Grande, EXCEPTO la central.
        // La configuración (prefabs, cantidad, offset) vive en la RoomData asignada a este macro chunk.
        // Solo Sala Chica: en la comunidad no hay techo a la altura de ly==1 (la sala sube hasta
        // ly==4) y las luces quedarían flotando a media altura.
        // Tampoco bajo un hueco de doble altura (forma variable de vivienda): ahí no hay techo en
        // ly==1 y la luz quedaría colgando en el aire.
        if (tipo == 1 && ly == 1
            && lx >= 1 && lx <= 3 && lz >= 1 && lz <= 3
            && !(lx == 2 && lz == 2)
            && !IsCellEmpty(x, y + 1, z))
        {
            RoomData salaLuces = ObtenerRoomDataParaMacro(mx, my, mz);
            if (salaLuces != null && salaLuces.generarLuces
                && salaLuces.prefabsLuces != null && salaLuces.prefabsLuces.Length > 0)
            {
                GenerarLucesTechoSala(celda, x, y, z, origin, salaLuces);
            }
        }

        bool celdaActualVacia = IsCellEmpty(x, y, z);

        // 1. PILAR GIGANTE (esquinas de Sala Grande / tipo 7 — característica visual de ese tipo).
        // En el Abismo verdadero (tipo 9) no se generan: el abismo es void puro.
        // En la Sala Colosal (10) forman columnas continuas cada 100m que le dan escala al espacio,
        // pero son muchos objetos a la vez: se pueden apagar con pilaresEnSalaColosal.
        if (celdaActualVacia && lx == 0 && lz == 0 && tipo != 9 && (tipo != 10 || pilaresEnSalaColosal))
        {
            if (prefabsPilaresGigantes != null && prefabsPilaresGigantes.Length > 0)
            {
                // Instanciar en el centro de la celda
                Vector3 posPilar = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize, z * cellSize + (cellSize / 2f));
                GameObject prefabPilar = prefabsPilaresGigantes[Random.Range(0, prefabsPilaresGigantes.Length)];
                GameObject go = Instantiate(prefabPilar, posPilar, Quaternion.identity, transform);
                go.SetActive(false);
                RegistrarEnCelda(celda, go);
            }
        }

        // REGLA: Cada celda SOLO se encarga de crear su pared Izquierda, su pared Atrás y su Piso.
        // Las paredes Derecha, Adelante y Techo se crearán por las celdas vecinas. Esto evita que se dupliquen paredes.

        // 1. PARED X (Izquierda)
        bool celdaIzquierdaVacia = IsCellEmpty(x - 1, y, z);
        // Modo islas: caras al VOID no generan pared alguna (sin paredes contenedoras)
        if (celdaActualVacia != celdaIzquierdaVacia && !CaraDaAlVacio(celdaActualVacia, x, y, z, x - 1, y, z))
        {
            // Saltear esta pared (cara X-) solo si un balcón abre justo hacia ella:
            //  - esta celda vacía con balcón abriendo hacia X- (izquierda), o
            //  - la celda izquierda vacía con balcón abriendo hacia X+ (hacia esta celda)
            bool paredXSalteadaPorBalcon =
                DireccionBalcon(x, y, z) == new Vector3Int(-1, 0, 0) ||
                DireccionBalcon(x - 1, y, z) == new Vector3Int(1, 0, 0);

            if (prefabsPared.Length > 0 && !paredXSalteadaPorBalcon)
            {
                Vector3 pos = origin + new Vector3(x * cellSize, y * cellSize + (cellSize / 2f), z * cellSize + (cellSize / 2f));

                GameObject prefab = prefabsPared[Random.Range(0, prefabsPared.Length)];
                // La cara decorada mira hacia el interior (lado vacío) usando la normal de la cara.
                Vector3 normalInterior = celdaActualVacia ? Vector3.right : Vector3.left;
                GameObject go = Instantiate(prefab, pos, RotacionDesdeNormalInterior(normalInterior) * Quaternion.Euler(0, 180f, 0), transform);
                ProcesarPuntosSpawnItemDePared(go, celda, pos, normalInterior);
                go.SetActive(false); // Estará apagado hasta que lo active la Burbuja
                RegistrarEnCelda(celda, go);

                // Intentar colocar cartel de coordenadas en esta pared
                IntentarInstanciarCartelCoordenadas(pos, normalInterior, celda);
            }

            if (!paredXSalteadaPorBalcon)
            {
                Vector3 posBase = origin + new Vector3(x * cellSize, y * cellSize + (cellSize / 2f), z * cellSize + (cellSize / 2f));
                Vector3 dirExterior = celdaActualVacia ? Vector3.left : Vector3.right;
                InstanciarParedExterior(celda, posBase, dirExterior, x, y, z, 0, tipo);
            }

            // Aristas continuas en pasillo Z (cara X) — sobre la pared exterior
            // Aristas en la cara X: cualquier pasillo interactuable (2=Z, 3=X, 4=L, 5=+, 8=T) puede tener arista exterior en esta cara
            if (generarAristasExteriores && !paredXSalteadaPorBalcon && celdaActualVacia
                && (tipo == 1 || tipo == 2 || tipo == 3 || tipo == 4 || tipo == 5 || tipo == 8)
                && !(tipo == 1 && ly == 2) // Sala Chica: NO aristas en ly=2 (columna central que une los pisos)
                && Random.value <= probabilidadAristaExterior)
            {
                // Arista izquierda (X-): la masa sólida está en (x-1,y,z). La pared corre derecha
                // solo si esa masa SE EXTIENDE a (x-1,y,z-1) y (x-1,y,z+1). Si alguno está vacío,
                // la pared dobla en ese extremo (esquina cóncava) y se salta la arista.
                if (!IsCellEmpty(x - 1, y, z)
                    && !IsCellEmpty(x - 1, y, z - 1) && !IsCellEmpty(x - 1, y, z + 1))
                {
                    Vector3 posBaseIzq = origin + new Vector3(x * cellSize, y * cellSize + (cellSize / 2f), z * cellSize + (cellSize / 2f));
                    posBaseIzq += Vector3.left * paredExteriorOffset;
                    InstanciarAristasParaParedExterior(celda, posBaseIzq, Vector3.left, x, y, z, forzar: true);
                }

                // Arista derecha (X+): mismo principio en el lado opuesto.
                if (!IsCellEmpty(x + 1, y, z)
                    && !IsCellEmpty(x + 1, y, z - 1) && !IsCellEmpty(x + 1, y, z + 1))
                {
                    Vector3 posBaseDer = origin + new Vector3((x + 1) * cellSize, y * cellSize + (cellSize / 2f), z * cellSize + (cellSize / 2f));
                    posBaseDer += Vector3.right * paredExteriorOffset;
                    InstanciarAristasParaParedExterior(celda, posBaseDer, Vector3.right, x, y, z, forzar: true);
                }
            }
        }

        // 2. PARED Z (Atrás)
        bool celdaAtrasVacia = IsCellEmpty(x, y, z - 1);

        // Caras al VOID no generan pared alguna (sin paredes contenedoras)
        if (celdaActualVacia != celdaAtrasVacia && !CaraDaAlVacio(celdaActualVacia, x, y, z, x, y, z - 1))
        {
            // Saltear esta pared (cara Z-) solo si un balcón abre justo hacia ella
            bool paredZSalteadaPorBalcon =
                DireccionBalcon(x, y, z) == new Vector3Int(0, 0, -1) ||
                DireccionBalcon(x, y, z - 1) == new Vector3Int(0, 0, 1) ||
                (tipo == 5 && (lz == 2 || lz == 3) && (lx == 1 || lx == 3));

            if (prefabsPared.Length > 0 && !paredZSalteadaPorBalcon)
            {
                Vector3 pos = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize + (cellSize / 2f), z * cellSize);

                GameObject prefab = prefabsPared[Random.Range(0, prefabsPared.Length)];
                // La cara decorada mira hacia el lado vacío.
                Vector3 normalInterior = celdaActualVacia ? Vector3.forward : Vector3.back;
                GameObject go = Instantiate(prefab, pos, RotacionDesdeNormalInterior(normalInterior) * Quaternion.Euler(0, 180f, 0), transform);
                ProcesarPuntosSpawnItemDePared(go, celda, pos, normalInterior);
                go.SetActive(false);
                RegistrarEnCelda(celda, go);

                // Intentar colocar cartel de coordenadas en esta pared
                IntentarInstanciarCartelCoordenadas(pos, normalInterior, celda);
            }

            if (!paredZSalteadaPorBalcon)
            {
                Vector3 posBase = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize + (cellSize / 2f), z * cellSize);
                Vector3 dirExterior = celdaActualVacia ? Vector3.back : Vector3.forward;
                InstanciarParedExterior(celda, posBase, dirExterior, x, y, z, 1, tipo);
            }

            // Aristas continuas en pasillo X (cara Z) — sobre la pared exterior
            // Aristas en la cara Z: cualquier pasillo interactuable puede tener arista exterior
            if (generarAristasExteriores && !paredZSalteadaPorBalcon && celdaActualVacia
                && (tipo == 1 || tipo == 2 || tipo == 3 || tipo == 4 || tipo == 5 || tipo == 8)
                && !(tipo == 1 && ly == 2) // Sala Chica: NO aristas en ly=2 (columna central que une los pisos)
                && Random.value <= probabilidadAristaExterior)
            {
                // Arista atrás (Z-): la pared corre derecha solo si la masa sólida en (x,y,z-1)
                // se extiende a (x-1,y,z-1) y (x+1,y,z-1). Si alguno está vacío, esquina cóncava → skip.
                if (!IsCellEmpty(x, y, z - 1)
                    && !IsCellEmpty(x - 1, y, z - 1) && !IsCellEmpty(x + 1, y, z - 1))
                {
                    Vector3 posBaseAtras = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize + (cellSize / 2f), z * cellSize);
                    posBaseAtras += Vector3.back * paredExteriorOffset;
                    InstanciarAristasParaParedExterior(celda, posBaseAtras, Vector3.back, x, y, z, forzar: true);
                }

                // Arista adelante (Z+): mismo principio.
                if (!IsCellEmpty(x, y, z + 1)
                    && !IsCellEmpty(x - 1, y, z + 1) && !IsCellEmpty(x + 1, y, z + 1))
                {
                    Vector3 posBaseAdelante = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize + (cellSize / 2f), (z + 1) * cellSize);
                    posBaseAdelante += Vector3.forward * paredExteriorOffset;
                    InstanciarAristasParaParedExterior(celda, posBaseAdelante, Vector3.forward, x, y, z, forzar: true);
                }
            }
        }

        // 3. PISO Y (Abajo)
        bool celdaAbajoVacia = IsCellEmpty(x, y - 1, z);

        // Modo islas: caras al VOID tampoco generan piso/techo (ni interior ni exterior) —
        // solo las estructuras llevan sus propias superficies, NADA se genera hacia el vacío.
        if (celdaActualVacia != celdaAbajoVacia && !CaraDaAlVacio(celdaActualVacia, x, y, z, x, y - 1, z))
        {
            if (prefabsPiso.Length > 0)
            {
                Vector3 pos = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize, z * cellSize + (cellSize / 2f));
                GameObject prefab = prefabsPiso[Random.Range(0, prefabsPiso.Length)];
                float rotY = Random.Range(0, 4) * 90f;
                Quaternion rot = Quaternion.Euler(0, rotY, 0);

                // Si la celda actual es sólida y la de abajo es vacía, actúa como techo
                bool caraDecoradaAbajo = !celdaActualVacia && celdaAbajoVacia;
                if (caraDecoradaAbajo)
                {
                    // Rotar 180 grados en el eje X local para que la cara decorada mire hacia abajo (el pasillo)
                    rot = rot * Quaternion.Euler(180f, 0f, 0f);
                }

                GameObject go = Instantiate(prefab, pos, rot, transform);
                go.SetActive(false);
                RegistrarEnCelda(celda, go);
            }

            Vector3 posBasePiel = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize, z * cellSize + (cellSize / 2f));
            if (celdaActualVacia)
            {
                InstanciarPisoExterior(celda, posBasePiel, x, y, z);
            }
        }

        // 3b. TECHO EXTERIOR: cuando esta celda es pasillo (vacía) y la de arriba es sólida (hay techo encima),
        // generar la cara exterior del techo (visible desde el cielo / por encima de la mega-estructura).
        // Modo islas: si esta celda vacía es VOID (tipo 9), nada — el vacío no recibe superficies.
        if (celdaActualVacia && !IsCellEmpty(x, y + 1, z)
            && !CaraDaAlVacio(true, x, y, z, x, y + 1, z))
        {
            Vector3 posBase = origin + new Vector3(x * cellSize + (cellSize / 2f), (y + 1) * cellSize, z * cellSize + (cellSize / 2f));
            InstanciarTechoExterior(celda, posBase, x, y, z);
        }

        // 3.5. BALCÓN: si esta celda es un balcón, spawnear el prefab en el BORDE de la celda
        // hacia la cara abierta (donde se quitó la pared exterior), orientado hacia afuera.
        Vector3Int dirBalcon = DireccionBalcon(x, y, z);
        if (celdaActualVacia && dirBalcon != Vector3Int.zero)
        {
            Vector3 dirF = new Vector3(dirBalcon.x, 0f, dirBalcon.z);
            if (prefabBalcon != null)
            {
                Vector3 posBalcon = origin + new Vector3(
                    x * cellSize + (cellSize / 2f),
                    y * cellSize,
                    z * cellSize + (cellSize / 2f))
                    + dirF * (cellSize * 0.5f + balconOffset); // empujado al borde (+ ajuste fino hacia la pared exterior)
                Quaternion rotBalcon = Quaternion.LookRotation(dirF, Vector3.up);
                GameObject goBalcon = Instantiate(prefabBalcon, posBalcon, rotBalcon, transform);
                goBalcon.SetActive(false);
                RegistrarEnCelda(celda, goBalcon);
            }

        }

        // 4. LUCES DE TECHO EN PASILLOS
        if (generarLucesTecho)
        {
            IntentarGenerarTuberia(celda, x, y, z, tipo, lx, ly, lz, origin);
        }

        // 5. PASARELAS INDUSTRIALES EN PAREDES DE PASILLOS (probabilidadPasarela = 0 las apaga)
        IntentarGenerarPasarela(celda, x, y, z, tipo, lx, ly, lz, origin);

        // 5.6 TUBERÍAS MODULARES (kit por conectores; probabilidadTuberia = 0 las apaga)
        IntentarGenerarTuberiaModular(celda, x, y, z, origin);

        // 5.7 RINCONES: escena en los nichos que dejan los ensanches del pasillo
        IntentarGenerarRinconPasillo(celda, tipo, mx, my, mz, lx, ly, lz);

        // 5.8 PASARELAS EXTERIORES: piezas de los nodos colgantes que caen en esta celda
        IntentarGenerarPasarelasExteriores(celda);

        // 6. CIERRES DE PASILLOS (puertas en cambios de sección; probabilidadCierre = 0 las apaga)
        IntentarGenerarCierrePasillo(celda, x, y, z, tipo, lx, ly, lz, origin);

        // 6.5 MARCOS EN TÉRMINOS DE PASILLO (boca del tubo abierta hacia Sala Grande / Abismo)
        if (generarAristasExteriores)
        {
            IntentarGenerarMarcoTerminoPasillo(celda, x, y, z, origin);
        }

        // 7. ARISTAS VERTICALES EN ESQUINAS DE SALA (arquitectura del mundo, vive en el WorldGenerator)
        if (generarAristasVerticales) IntentarGenerarAristasVerticales(celda, x, y, z, ly, origin);

        // 8. VÉRTICES CONVEXOS EN ESQUINAS EXTERIORES (cierra el espacio con las aristas horizontales)
        IntentarGenerarVerticesConvexos(celda, x, y, z, origin);
    }


    /// <summary>
    /// Genera aristas verticales en las 4 esquinas exteriores de cada Sala (tipo 1).
    /// Es parte de la arquitectura del mundo: la config (prefabs, niveles, offsets, yaw) está
    /// en el WorldGenerator (no en cada RoomData). Las salas no eligen sus aristas.
    /// </summary>
    private void IntentarGenerarAristasVerticales(Vector3Int celda, int x, int y, int z, int ly, Vector3 origin)
    {
        if (prefabsAristaExteriorVertical == null || prefabsAristaExteriorVertical.Length == 0) return;

        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        int tipoChunk = ObtenerTipoMacroChunk(mx, my, mz);

        // Tipo 1 (Sala Chica): aristas solo en niveles configurados (default ly=1,3).
        // Tipo 6 (Pozo Vertical): aristas en TODOS los ly del macro chunk (cubre toda la columna).
        if (tipoChunk == 1)
        {
            bool lyHabilitado = false;
            if (nivelesAristasVerticales != null)
            {
                for (int i = 0; i < nivelesAristasVerticales.Length; i++)
                    if (nivelesAristasVerticales[i] == ly) { lyHabilitado = true; break; }
            }
            if (!lyHabilitado) return;
        }
        else if (tipoChunk == 6)
        {
            // Pozo: todos los ly válidos (la columna se extiende toda la altura del macro chunk).
        }
        else
        {
            return; // otros tipos no generan aristas verticales
        }

        int lx = (x % macroSize + macroSize) % macroSize;
        int lz = (z % macroSize + macroSize) % macroSize;

        bool xExtremo = (lx == 0 || lx == macroSize - 1);
        bool zExtremo = (lz == 0 || lz == macroSize - 1);
        if (!xExtremo || !zExtremo) return;

        int dx = (lx == 0) ? -1 : 1;
        int dz = (lz == 0) ? -1 : 1;

        // Omitir aristas verticales en todo el nivel 'y' del pozo vertical (tipo 6) si hay 
        // una entrada de pasillo transitable (celda vacía) en cualquiera de las 4 direcciones cardinales.
        if (tipoChunk == 6)
        {
            int px = mx * macroSize + 2;
            int pz = mz * macroSize + 2;
            if (IsCellEmpty(px - 1, y, pz) || IsCellEmpty(px + 1, y, pz) ||
                IsCellEmpty(px, y, pz - 1) || IsCellEmpty(px, y, pz + 1))
            {
                return;
            }
        }

        string nombre = (dz > 0 ? "N" : "S") + (dx > 0 ? "E" : "W");

        int hash = semillaDelMundo + mx * 67213 + my * 35817 + mz * 91547 + (dx + 1) * 13 + (dz + 1) * 17;
        Random.State prev = Random.state;
        Random.InitState(hash);
        GameObject prefab = prefabsAristaExteriorVertical[Random.Range(0, prefabsAristaExteriorVertical.Length)];
        Random.state = prev;
        if (prefab == null) return;

        // Distancia (en celdas) desde la esquina del macro hasta donde empieza la zona vacía interior.
        // Sala Chica (tipo 1): empieza a 1 celda (lx=1 es interior). Pozo Vertical (tipo 6): empieza
        // a 2 celdas (solo lx=2 es interior). Esto afecta donde se cruzan las paredes exteriores y
        // por ende donde debe ir la arista vertical.
        int celdasAInterior = (tipoChunk == 6) ? 2 : 1;
        float dxInterior = (dx > 0) ? (x + 1 - celdasAInterior) : (x + celdasAInterior);
        float dzInterior = (dz > 0) ? (z + 1 - celdasAInterior) : (z + celdasAInterior);
        float bordeInteriorX = origin.x + dxInterior * cellSize;
        float bordeInteriorZ = origin.z + dzInterior * cellSize;
        float posX = bordeInteriorX + dx * paredExteriorOffset;
        float posZ = bordeInteriorZ + dz * paredExteriorOffset;
        float posY = origin.y + y * cellSize + offsetYAristaVertical;

        Vector3 outward = new Vector3(dx, 0, dz).normalized;
        Vector3 pos = new Vector3(posX, posY, posZ) + outward * offsetAristaVertical;

        float yawEsquina;
        if      (dx == -1 && dz == -1) yawEsquina = -90f;
        else if (dx == -1 && dz ==  1) yawEsquina =   0f;
        else if (dx ==  1 && dz ==  1) yawEsquina =  90f;
        else                            yawEsquina = 180f;
        Quaternion rot = Quaternion.Euler(0f, yawEsquina + yawBaseAristaVertical, 0f);

        GameObject go = Instantiate(prefab, pos, rot, transform);
        go.name = prefab.name + "_vert_sala_" + nombre;
        go.SetActive(false);
        RegistrarEnCelda(celda, go);
    }

    /// <summary>
    /// Marco para la BOCA de un pasillo que termina abriéndose a una Sala Grande (7) o Abismo (9):
    /// el corte del tubo quedaba sin trim. Coloca arista de techo, de piso y las dos aristas
    /// verticales en los cantos laterales, reusando los mismos prefabs y convenciones (yaw por
    /// esquina, offsets) del resto del sistema de aristas exteriores.
    /// </summary>
    /// <summary>
    /// Nicho = celda de ENSANCHE del pasillo (tallada al costado del tubo, a la altura del piso):
    /// tiene pared al fondo y a los lados, y se abre al pasillo. Ahí va una escena de
    /// prefabsRinconPasillo, mirando al pasillo, para que se note que ese espacio se usaba para algo.
    /// Determinista por semilla + celda.
    /// </summary>
    private void IntentarGenerarRinconPasillo(Vector3Int celda, int tipo, int mx, int my, int mz, int lx, int ly, int lz)
    {
        if (prefabsRinconPasillo == null || prefabsRinconPasillo.Length == 0) return;
        if (ly != 1 || !EsTipoPasilloConSacados(tipo)) return;
        if (PasilloBaseHueco(tipo, lx, lz)) return;                     // es el tubo, no el nicho
        if (!EsSacadoPasillo(tipo, mx, my, mz, lx, ly, lz)) return;

        // Hacia dónde está el pasillo: el vecino lateral que es parte del tubo.
        Vector2Int[] dirs = { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0) };
        Vector2Int haciaPasillo = Vector2Int.zero;
        foreach (Vector2Int d in dirs)
        {
            int nx = lx + d.x, nz = lz + d.y;
            if (nx >= 0 && nx < macroSize && nz >= 0 && nz < macroSize && PasilloBaseHueco(tipo, nx, nz)) { haciaPasillo = d; break; }
        }
        if (haciaPasillo == Vector2Int.zero) return;

        int hash = semillaDelMundo ^ (celda.x * 73856093) ^ (celda.y * 19349663) ^ (celda.z * 83492791) ^ 0x51C0;
        var rng = new System.Random(hash);
        if (rng.NextDouble() >= probabilidadRinconPasillo) return;
        GameObject prefab = prefabsRinconPasillo[rng.Next(prefabsRinconPasillo.Length)];
        if (prefab == null) return;

        Vector3 pos = CeldaACentroMundoPiso(celda);
        Quaternion rot = Quaternion.LookRotation(new Vector3(haciaPasillo.x, 0f, haciaPasillo.y), Vector3.up);
        GameObject go = Instantiate(prefab, pos, rot, transform);
        go.name = $"{prefab.name} · rincón {celda}";

        // Los PuntoSpawnItem de adentro necesitan el Random ya sembrado (mismo patrón que el resto).
        Random.State prev = Random.state;
        Random.InitState(hash);
        ProcesarPuntosSpawnItem(go, celda);
        Random.state = prev;

        go.SetActive(false); // lo prende la burbuja con el resto de la celda
        RegistrarEnCelda(celda, go);
    }

    private void IntentarGenerarMarcoTerminoPasillo(Vector3Int celda, int x, int y, int z, Vector3 origin)
    {
        if (!EsPasilloInteractuable(x, y, z)) return;

        Vector3Int[] dirsLat =
        {
            new Vector3Int( 1, 0,  0), new Vector3Int(-1, 0,  0),
            new Vector3Int( 0, 0,  1), new Vector3Int( 0, 0, -1),
        };
        float hs = cellSize * 0.5f;
        Vector3 cellCenter = origin + new Vector3(x * cellSize + hs, y * cellSize + hs, z * cellSize + hs);

        foreach (var d in dirsLat)
        {
            int nx = x + d.x, nz = z + d.z;
            if (!IsCellEmpty(nx, y, nz)) continue;         // hay pared → no es boca
            if (!EsSalaGrandeOAbismo(nx, y, nz)) continue; // el pasillo continúa → no es término

            // Si en esa cara va una puerta de cambio de sección (_cierre), la boca no queda abierta:
            // el marco quedaría metido adentro de la puerta. La cara X-/Z- es de esta celda; la X+/Z+
            // es la X-/Z- de la vecina (misma regla que usa IntentarGenerarCierrePasillo).
            bool hayPuerta = d.x != 0
                ? TransicionConPuerta(d.x > 0 ? x + 1 : x, y, z, caraX: true)
                : TransicionConPuerta(x, y, d.z > 0 ? z + 1 : z, caraX: false);
            if (hayPuerta) continue;

            Vector3 dirF = new Vector3(d.x, 0f, d.z);
            Quaternion rot = Quaternion.LookRotation(dirF, Vector3.up);
            // La boca se trata como si hubiera una pared exterior en esa cara: mismo offset de piel.
            Vector3 mouthCenter = cellCenter + dirF * (hs + paredExteriorOffset);

            int hash = semillaDelMundo + x * 52361 + y * 24683 + z * 71429 + (d.x * 3 + d.z) * 977;
            Random.State prev = Random.state;
            Random.InitState(hash);

            // PUERTA EN BOCA AL VACÍO: si la boca abre al Abismo (9) y hay prefabs asignados,
            // instalar una compuerta en el plano de la cara — salir del casco es deliberado.
            // (Las bocas a Sala Grande (7) quedan abiertas: son atrios interiores.)
            if (prefabsPuertaBocaVacio != null && prefabsPuertaBocaVacio.Length > 0)
            {
                int tmx = Mathf.FloorToInt((float)nx / macroSize);
                int tmy = Mathf.FloorToInt((float)y / macroSize);
                int tmz = Mathf.FloorToInt((float)nz / macroSize);
                if (ObtenerTipoMacroChunk(tmx, tmy, tmz) == 9)
                {
                    GameObject prefabPuerta = prefabsPuertaBocaVacio[Random.Range(0, prefabsPuertaBocaVacio.Length)];
                    if (prefabPuerta != null)
                    {
                        Vector3 posPuerta = cellCenter + dirF * hs;
                        GameObject puerta = Instantiate(prefabPuerta, posPuerta, rot, transform);
                        puerta.SetActive(false);
                        RegistrarEnCelda(celda, puerta);
                    }
                }
            }

            // Aristas horizontales del marco (mismas piezas que el trim de paredes exteriores)
            InstanciarArista(celda, prefabsAristaExteriorTecho, mouthCenter + Vector3.up * hs, rot, "_termino_techo");
            InstanciarArista(celda, prefabsAristaExteriorPiso,  mouthCenter - Vector3.up * hs, rot, "_termino_piso");

            // Aristas verticales en los dos cantos laterales de la boca. Misma convención de yaw
            // que IntentarGenerarAristasVerticales (prefab modelado para esquina NW a yaw 0).
            if (prefabsAristaExteriorVertical != null && prefabsAristaExteriorVertical.Length > 0)
            {
                Vector3 perpF = Vector3.Cross(Vector3.up, dirF); // eje paralelo a la boca
                for (int s = -1; s <= 1; s += 2)
                {
                    GameObject prefabVert = prefabsAristaExteriorVertical[Random.Range(0, prefabsAristaExteriorVertical.Length)];
                    if (prefabVert == null) continue;

                    Vector3 lateral = perpF * s;
                    // Normales exteriores del canto: dirF (boca) + lateral (piel del costado)
                    int dxC = Mathf.RoundToInt(dirF.x + lateral.x);
                    int dzC = Mathf.RoundToInt(dirF.z + lateral.z);
                    float yawEsquina;
                    if      (dxC == -1 && dzC == -1) yawEsquina = -90f;
                    else if (dxC == -1 && dzC ==  1) yawEsquina =   0f;
                    else if (dxC ==  1 && dzC ==  1) yawEsquina =  90f;
                    else                             yawEsquina = 180f;

                    Vector3 outward = new Vector3(dxC, 0f, dzC).normalized;
                    Vector3 posVert = cellCenter
                        + dirF * (hs + paredExteriorOffset)
                        + lateral * (hs + paredExteriorOffset)
                        + outward * offsetAristaVertical;
                    posVert.y = origin.y + y * cellSize + offsetYAristaVertical;

                    Quaternion rotVert = Quaternion.Euler(0f, yawEsquina + yawBaseAristaVertical, 0f);
                    GameObject goV = Instantiate(prefabVert, posVert, rotVert, transform);
                    goV.name = prefabVert.name + "_termino_vert";
                    goV.SetActive(false);
                    RegistrarEnCelda(celda, goV);
                }
            }

            Random.state = prev;
        }
    }


    private bool EsEsquinaConcava(int cx, int cy, int cz)
    {
        if (IsCellEmpty(cx, cy, cz)) return false;

        bool n = IsCellEmpty(cx, cy, cz + 1);
        bool s = IsCellEmpty(cx, cy, cz - 1);
        bool e = IsCellEmpty(cx + 1, cy, cz);
        bool w = IsCellEmpty(cx - 1, cy, cz);

        bool cornerNE = n && e;
        bool cornerES = e && s;
        bool cornerSW = s && w;
        bool cornerWN = w && n;

        return cornerNE || cornerES || cornerSW || cornerWN;
    }

    /// <summary>
    /// Para una pared End (esquina cóncava): devuelve hacia qué lado del eje paralelo a la cara
    /// continúa el TRAMO LARGO de la pared (+1/-1). 0 si no se puede determinar (masa aislada).
    /// Se usa para espejar la pared End (el hueco apunta a la esquina) y acotar sus pilares.
    /// </summary>
    private int SignoLadoLargoPared(int x, int y, int z, Vector3 dirExterior)
    {
        bool actualVacio = IsCellEmpty(x, y, z);
        int xs = x, zs = z;
        if (dirExterior == Vector3.left) xs = actualVacio ? x - 1 : x;
        else if (dirExterior == Vector3.right) xs = actualVacio ? x + 1 : x;
        else if (dirExterior == Vector3.back) zs = actualVacio ? z - 1 : z;
        else if (dirExterior == Vector3.forward) zs = actualVacio ? z + 1 : z;
        else return 0;

        // Eje paralelo a la cara (mismo que usa el reparto de pilares)
        Vector3 paralelo = Vector3.Cross(Vector3.up, dirExterior.normalized).normalized;
        Vector3Int pd = new Vector3Int(Mathf.RoundToInt(paralelo.x), 0, Mathf.RoundToInt(paralelo.z));
        bool vacioMas   = IsCellEmpty(xs + pd.x, y, zs + pd.z); // ¿la masa termina hacia +paralelo?
        bool vacioMenos = IsCellEmpty(xs - pd.x, y, zs - pd.z); // ¿termina hacia -paralelo?
        if (vacioMas && !vacioMenos) return -1; // esquina en +, tramo largo en -
        if (!vacioMas && vacioMenos) return 1;  // esquina en -, tramo largo en +
        return 0;
    }

    private bool EsParedAdyacenteEsquinaConcava(int x, int y, int z, Vector3 dirExterior)
    {
        // El guard "si es Sala Chica, nunca acortar" fue removido: en las celdas conectoras carved
        // (entradas de pasillo a sala) las paredes laterales SÍ son esquinas cóncavas y deben usar
        // el prefab End. La detección geométrica de EsEsquinaConcava funciona igual en sala que en pasillo.

        int x_solid = x;
        int z_solid = z;

        bool actualVacio = IsCellEmpty(x, y, z);

        if (dirExterior == Vector3.left)
        {
            x_solid = actualVacio ? x - 1 : x;
        }
        else if (dirExterior == Vector3.right)
        {
            x_solid = actualVacio ? x + 1 : x;
        }
        else if (dirExterior == Vector3.back)
        {
            z_solid = actualVacio ? z - 1 : z;
        }
        else if (dirExterior == Vector3.forward)
        {
            z_solid = actualVacio ? z + 1 : z;
        }
        else
        {
            return false;
        }

        return EsEsquinaConcava(x_solid, y, z_solid);
    }

    private bool EsCeldaSolidaParaVertices(int cx, int cy, int cz)
    {
        int mx = Mathf.FloorToInt((float)cx / macroSize);
        int my = Mathf.FloorToInt((float)cy / macroSize);
        int mz = Mathf.FloorToInt((float)cz / macroSize);

        int lcx = (cx % macroSize + macroSize) % macroSize;
        int lcy = (cy % macroSize + macroSize) % macroSize;
        int lcz = (cz % macroSize + macroSize) % macroSize;

        int tipo = ObtenerTipoMacroChunk(mx, my, mz);

        if (tipo == 1) // Sala Grande
        {
            // La sala ocupa lx = 1..3, lz = 1..3 de lcy = 1 y 3 (excluimos lcy = 2 porque no tiene paredes).
            // Consideramos estas celdas como la "estructura sólida" de la sala.
            if (lcy == 1 || lcy == 3)
            {
                return lcx >= 1 && lcx <= 3 && lcz >= 1 && lcz <= 3;
            }
            return false;
        }

        return !IsCellEmpty(cx, cy, cz);
    }


    private void IntentarGenerarVerticesConvexos(Vector3Int celda, int x, int y, int z, Vector3 origin)
    {
        if (!generarAristasExteriores) return;
        if (prefabsVerticeConvexo == null || prefabsVerticeConvexo.Length == 0) return;

        // Verificar las 4 celdas alrededor del vértice S-W de (x, z)
        bool s_SW = EsCeldaSolidaParaVertices(x - 1, y, z - 1);
        bool s_SE = EsCeldaSolidaParaVertices(x,     y, z - 1);
        bool s_NW = EsCeldaSolidaParaVertices(x - 1, y, z);
        bool s_NE = EsCeldaSolidaParaVertices(x,     y, z);

        int solidCount = (s_SW ? 1 : 0) + (s_SE ? 1 : 0) + (s_NW ? 1 : 0) + (s_NE ? 1 : 0);
        if (solidCount != 1) return;

        // Identificar la celda sólida y su dirección hacia afuera
        int sx = x, sz = z;
        int dx = -1, dz = -1;
        float yaw = 0f;

        if (s_NE)
        {
            sx = x; sz = z;
            dx = -1; dz = -1;
            yaw = 180f;

            // Las celdas vacías deben ser exteriores (no jugables)
            if (EsCeldaInteriorJugable(x - 1, y, z - 1) || 
                EsCeldaInteriorJugable(x,     y, z - 1) || 
                EsCeldaInteriorJugable(x - 1, y, z))
                return;
        }
        else if (s_SE)
        {
            sx = x; sz = z - 1;
            dx = -1; dz = 1;
            yaw = -90f;

            if (EsCeldaInteriorJugable(x - 1, y, z - 1) || 
                EsCeldaInteriorJugable(x,     y, z)     || 
                EsCeldaInteriorJugable(x - 1, y, z))
                return;
        }
        else if (s_SW)
        {
            sx = x - 1; sz = z - 1;
            dx = 1; dz = 1;
            yaw = 0f;

            if (EsCeldaInteriorJugable(x,     y, z)     || 
                EsCeldaInteriorJugable(x,     y, z - 1) || 
                EsCeldaInteriorJugable(x - 1, y, z))
                return;
        }
        else if (s_NW)
        {
            sx = x - 1; sz = z;
            dx = 1; dz = -1;
            yaw = 90f;

            if (EsCeldaInteriorJugable(x - 1, y, z - 1) || 
                EsCeldaInteriorJugable(x,     y, z - 1) || 
                EsCeldaInteriorJugable(x,     y, z))
                return;
        }

        // Verificar si la esquina continúa arriba o abajo
        // Una esquina continúa si ambos muros exteriores que se cruzan existen en el nivel vecino
        bool tieneParedXActual = EsCeldaSolidaParaVertices(sx, y, sz) != EsCeldaSolidaParaVertices(sx + dx, y, sz);
        bool tieneParedZActual = EsCeldaSolidaParaVertices(sx, y, sz) != EsCeldaSolidaParaVertices(sx, y, sz + dz);

        // Si por alguna razón no hay muros en este nivel, no tiene sentido poner esquina
        if (!tieneParedXActual || !tieneParedZActual) return;

        bool tieneParedXAbajo = EsCeldaSolidaParaVertices(sx, y - 1, sz) != EsCeldaSolidaParaVertices(sx + dx, y - 1, sz);
        bool tieneParedZAbajo = EsCeldaSolidaParaVertices(sx, y - 1, sz) != EsCeldaSolidaParaVertices(sx, y - 1, sz + dz);
        bool continuaAbajo = tieneParedXAbajo && tieneParedZAbajo;

        bool tieneParedXArriba = EsCeldaSolidaParaVertices(sx, y + 1, sz) != EsCeldaSolidaParaVertices(sx + dx, y + 1, sz);
        bool tieneParedZArriba = EsCeldaSolidaParaVertices(sx, y + 1, sz) != EsCeldaSolidaParaVertices(sx, y + 1, sz + dz);
        bool continuaArriba = tieneParedXArriba && tieneParedZArriba;

        float posX = origin.x + x * cellSize + dx * paredExteriorOffset;
        float posZ = origin.z + z * cellSize + dz * paredExteriorOffset;
        Quaternion rot = Quaternion.Euler(0f, yaw + yawBaseVerticeConvexo, 0f);

        // Generar en el piso (Y = y * cellSize)
        if (!continuaAbajo)
        {
            float posY = origin.y + y * cellSize;
            Vector3 pos = new Vector3(posX, posY, posZ);
            InstanciarVerticeConvexo(celda, pos, rot, x, y, z, dx, dz, true);
        }

        // Generar en el techo (Y = (y + 1) * cellSize)
        if (!continuaArriba)
        {
            float posY = origin.y + (y + 1) * cellSize;
            Vector3 pos = new Vector3(posX, posY, posZ);
            InstanciarVerticeConvexo(celda, pos, rot, x, y, z, dx, dz, false);
        }
    }

    private bool EsCeldaInteriorJugable(int cx, int cy, int cz)
    {
        int cmx = Mathf.FloorToInt((float)cx / macroSize);
        int cmy = Mathf.FloorToInt((float)cy / macroSize);
        int cmz = Mathf.FloorToInt((float)cz / macroSize);
        int ctipo = ObtenerTipoMacroChunk(cmx, cmy, cmz);
        return !EsTipoSalaAbierta(ctipo) && IsCellEmpty(cx, cy, cz);
    }


    private void InstanciarVerticeConvexo(Vector3Int celda, Vector3 pos, Quaternion rot, int x, int y, int z, int dx, int dz, bool esPiso)
    {
        int hash = semillaDelMundo 
                   + x * 73856 
                   + y * 19349 
                   + z * 83492 
                   + (dx + 1) * 31 
                   + (dz + 1) * 37
                   + (esPiso ? 7 : 13);

        GameObject[] arrayPrefabs = (esPiso && prefabsVerticeConvexoPiso != null && prefabsVerticeConvexoPiso.Length > 0)
            ? prefabsVerticeConvexoPiso
            : prefabsVerticeConvexo;

        if (arrayPrefabs == null || arrayPrefabs.Length == 0) return;

        Random.State prev = Random.state;
        Random.InitState(hash);
        GameObject prefab = arrayPrefabs[Random.Range(0, arrayPrefabs.Length)];
        Random.state = prev;

        if (prefab == null) return;

        GameObject go = Instantiate(prefab, pos, rot, transform);
        go.name = prefab.name + (esPiso ? "_piso" : "_techo");
        go.SetActive(false);
        RegistrarEnCelda(celda, go);
    }



    private void IntentarGenerarTuberia(Vector3Int celda, int x, int y, int z, int tipo, int lx, int ly, int lz, Vector3 origin)
    {
        // Solo colocar en el nivel principal de pasillos (ly == 1)
        if (ly != 1) return;
        if (!EsPasilloInteractuable(x, y, z)) return;

        // No generar tuberías en finales de pasillo (0 o 1 conexiones vacías laterales)
        bool nN = IsCellEmpty(x, y, z + 1);
        bool nS = IsCellEmpty(x, y, z - 1);
        bool nE = IsCellEmpty(x + 1, y, z);
        bool nW = IsCellEmpty(x - 1, y, z);
        int totalConexiones = (nN ? 1 : 0) + (nS ? 1 : 0) + (nE ? 1 : 0) + (nW ? 1 : 0);
        if (totalConexiones <= 1) return;

        // Centro de la celda en espacio mundo
        Vector3 cellCenter = origin + new Vector3(
            x * cellSize + cellSize * 0.5f,
            y * cellSize + cellSize * 0.5f,
            z * cellSize + cellSize * 0.5f
        );

        // --- LUCES EN TECHO (en cualquier pasillo horizontal, fuera de salas/viviendas) ---
        bool esPasilloValido = EsPasilloInteractuable(x, y, z) && tipo != 9;
        if (esPasilloValido && generarLucesTecho && prefabsLucesTecho != null && prefabsLucesTecho.Length > 0)
        {
            int hashLuzTecho = semillaDelMundo + x * 37481 + y * 58321 + z * 19283;
            Random.State estadoViejo = Random.state;
            Random.InitState(hashLuzTecho);
            bool debeGenerarLuzTecho = Random.value <= probabilidadLuzTecho;
            Random.state = estadoViejo;

            if (debeGenerarLuzTecho)
            {
                // Seleccionar prefab aleatorio del array
                GameObject prefabLuzTecho = prefabsLucesTecho[Random.Range(0, prefabsLucesTecho.Length)];

                if (prefabLuzTecho != null)
                {
                    // Decidir si el pasillo en esta celda corre en Z o en X
                    bool spawnZ = false;
                    bool spawnX = false;

                    if (lx == 2 && lz != 2)
                    {
                        spawnZ = true;
                    }
                    else if (lz == 2 && lx != 2)
                    {
                        spawnX = true;
                    }
                    else if (lx == 2 && lz == 2)
                    {
                        // Centro de intersección: elegir según el tipo de pasillo
                        if (tipo == 3) // Pasillo X
                            spawnX = true;
                        else // Pasillo Z (tipo 2), L (tipo 4), T (tipo 8), + (tipo 5)
                            spawnZ = true;
                    }

                    if (spawnZ || spawnX)
                    {
                        // CARRILES: se piden los que NO estén reclamados por la tubería. Antes las
                        // dos luces iban fijas a los costados y la tubería por el centro — con
                        // modelos anchos se tocaban, que es el bug que originó todo esto.
                        bool[] ocupados = CarrilesOcupadosTecho(x, y, z);
                        List<int> libres = new List<int>();
                        // Orden de preferencia: laterales primero (0 y 2), centro al final — así,
                        // mientras haya lugar a los costados, el par de luces queda simétrico como
                        // siempre y solo se mete al medio si no le queda otra.
                        foreach (int carril in new[] { 0, 2, 1 })
                            if (!ocupados[carril]) libres.Add(carril);

                        bool sentidoPositivo = Random.value > 0.5f; // 50/50 hacia qué lado mira la luz
                        float yawBase = spawnZ
                            ? (sentidoPositivo ? 0f : 180f)
                            : (sentidoPositivo ? 90f : -90f);
                        string sufijoEje = spawnZ ? "_Z" : "_X";

                        // Hasta 2 luces (el par de siempre), pero solo en carriles libres: si la
                        // tubería ocupó uno, sale una sola en vez de encimarse.
                        int cuantas = Mathf.Min(2, libres.Count);
                        for (int i = 0; i < cuantas; i++)
                        {
                            float offsetLateral = OffsetLateralCarril(libres[i]);

                            Vector3 posLuz = origin + new Vector3(
                                x * cellSize + (cellSize / 2f) + (spawnZ ? offsetLateral : 0f),
                                y * cellSize + cellSize - 0.1f + PisosHuecosEncima(x, y, z) * cellSize, // techo real si hay sacado alto
                                z * cellSize + (cellSize / 2f) + (spawnZ ? 0f : offsetLateral)
                            );

                            GameObject luz = Instantiate(prefabLuzTecho, posLuz, Quaternion.Euler(0, yawBase, 0), transform);
                            luz.name = prefabLuzTecho.name + "_carril" + libres[i] + sufijoEje;

                            // posLuz es solo el punto de partida: al activarse la celda, la luz busca
                            // el techo REAL con un raycast (desde la mitad del pasillo hacia arriba) y
                            // se cuelga de ahí por la punta de arriba de su modelo.
                            LuzPegadaAlTecho pegar = luz.GetComponent<LuzPegadaAlTecho>();
                            if (pegar == null) pegar = luz.AddComponent<LuzPegadaAlTecho>();
                            pegar.alturaDesde = origin.y + y * cellSize + cellSize * 0.5f;
                            pegar.alturaHasta = posLuz.y + 0.6f;
                            pegar.capasTecho = capasTechoLuces;

                            luz.SetActive(false);
                            RegistrarEnCelda(celda, luz);
                        }
                    }
                }
            }
        }
    }

    private Quaternion RotacionDesdeNormalInterior(Vector3 normalInterior)
    {
        return Quaternion.LookRotation(normalInterior.normalized, Vector3.up);
    }

    /// <summary>
    /// Predice si la celda (x,y,z) recibirá una pasarela y a qué altura LOCAL (0..cellSize), sin instanciarla.
    /// Replica la lógica de decisión de <see cref="IntentarGenerarPasarela"/> para que sistemas que corren
    /// antes (como los carteles) puedan evitar superponerse con la pasarela.
    /// </summary>
    private bool HabraPasarelaEn(int x, int y, int z, out float alturaLocal)
    {
        alturaLocal = 0f;
        if (!EsPasilloInteractuable(x, y, z)) return false;

        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        int tipo = ObtenerTipoMacroChunk(mx, my, mz);

        int hashPasarela = semillaDelMundo + x * 19283 + y * 48392 + z * 76234 + tipo * 12345;
        Random.State estadoViejo = Random.state;
        Random.InitState(hashPasarela);
        bool debeGenerar = Random.value <= probabilidadPasarela;
        Random.state = estadoViejo;
        if (!debeGenerar) return false;

        bool nN = IsCellEmpty(x, y, z + 1) && !EsSalaGrandeOAbismo(x, y, z + 1);
        bool nS = IsCellEmpty(x, y, z - 1) && !EsSalaGrandeOAbismo(x, y, z - 1);
        bool nE = IsCellEmpty(x + 1, y, z) && !EsSalaGrandeOAbismo(x + 1, y, z);
        bool nW = IsCellEmpty(x - 1, y, z) && !EsSalaGrandeOAbismo(x - 1, y, z);
        int totalConexiones = (nN ? 1 : 0) + (nS ? 1 : 0) + (nE ? 1 : 0) + (nW ? 1 : 0);
        if (totalConexiones <= 1) return false;

        // Mismo veto por cierres que IntentarGenerarPasarela. Faltaba acá, así que el predictor
        // decía "sí" en celdas donde la pasarela después NO se generaba.
        if (HabraCierreEn(x, y, z)
            // La puerta va en la cara MENOS de su celda (lx==0 / lz==0): solo la tocan esa celda y
            // la de enfrente (x+1 / z+1 la tienen en SU cara menos). Antes se vetaban las 4 vecinas,
            // y con puertas a los dos lados de un chunk no quedaba tramo de 3 para una recta.
            || HabraCierreEn(x + 1, y, z) || HabraCierreEn(x, y, z + 1))
            return false;

        List<float> alturasDisponibles = new List<float> { cellSize * 0.25f, cellSize * 0.75f };
        alturasDisponibles.Add(cellSize * 0.5f); // altura media siempre disponible (sin tuberías/luces de pared que estorben)

        int hashAltura;
        if (tipo == 2)      hashAltura = semillaDelMundo + x * 91733 + y * 26417;
        else if (tipo == 3) hashAltura = semillaDelMundo + z * 91733 + y * 26417;
        else                hashAltura = semillaDelMundo
                                       + Mathf.FloorToInt((float)x / macroSize) * 91733
                                       + Mathf.FloorToInt((float)y / macroSize) * 26417
                                       + Mathf.FloorToInt((float)z / macroSize) * 53729;
        alturaLocal = alturasDisponibles[Mathf.Abs(hashAltura) % alturasDisponibles.Count];
        return true;
    }

    // ---------- Pasarelas por LÍNEA de pasillo y cruce de huecos ----------

    /// <summary>
    /// Altura de la pasarela de una LÍNEA de pasillo: todas las celdas de una misma línea (mismo
    /// eje, misma fila) comparten altura, así la cadena sigue derecho a través de cruces, T y
    /// tipos de chunk distintos. Corre en X → la fila es z; corre en Z → la fila es x.
    /// </summary>
    private float AlturaLineaPasarela(int x, int y, int z, Vector3Int corrAxis)
    {
        int fila = corrAxis.x != 0 ? z : x;
        int hash = semillaDelMundo + fila * 91733 + y * 26417 + (corrAxis.x != 0 ? 7 : 0) * 104729;
        float[] alturas = { cellSize * 0.25f, cellSize * 0.75f, cellSize * 0.5f };
        return alturas[Mathf.Abs(hash) % alturas.Length];
    }

    /// <summary>Las condiciones de siempre para que una celda lleve pasarela (sin la altura).</summary>
    private bool HabraPasarelaBase(int x, int y, int z) => HabraPasarelaEn(x, y, z, out _);

    /// <summary>Eje de la corrida que se apoya en la cara `dir` (la perpendicular a la pared).</summary>
    private static Vector3Int EjeDeCara(Vector3Int dir) => dir.x != 0 ? new Vector3Int(0, 0, 1) : new Vector3Int(1, 0, 0);

    /// <summary>Pasarela normal: celda con pasarela y PARED de ese lado.</summary>
    private bool SlotPasarelaPared(int x, int y, int z, Vector3Int dir)
        => HabraPasarelaBase(x, y, z) && !IsCellEmpty(x + dir.x, y, z + dir.z);

    /// <summary>
    /// Puente sobre un hueco de UNA celda: de ese lado no hay pared (un cruce, la boca de una T,
    /// un ensanche), pero la cadena sigue a los dos lados — se cruza el hueco para no cortarla.
    /// </summary>
    private bool SlotPasarelaPuenteCrudo(int x, int y, int z, Vector3Int dir)
    {
        if (!HabraPasarelaBase(x, y, z) || !IsCellEmpty(x + dir.x, y, z + dir.z)) return false;
        Vector3Int c = EjeDeCara(dir);
        return SlotPasarelaPared(x + c.x, y, z + c.z, dir) && SlotPasarelaPared(x - c.x, y, z - c.z, dir);
    }

    /// <summary>
    /// Puente válido: el crudo, menos el caso en que en ESTA celda también cruza una pasarela del
    /// otro eje a la MISMA altura (se atravesarían). Ahí cruza solo una, elegida por semilla.
    /// </summary>
    private bool SlotPasarelaPuente(int x, int y, int z, Vector3Int dir)
    {
        if (!SlotPasarelaPuenteCrudo(x, y, z, dir)) return false;
        Vector3Int eje = EjeDeCara(dir);
        Vector3Int otroEje = eje.x != 0 ? new Vector3Int(0, 0, 1) : new Vector3Int(1, 0, 0);
        if (!Mathf.Approximately(AlturaLineaPasarela(x, y, z, eje), AlturaLineaPasarela(x, y, z, otroEje))) return true;

        // Caras del otro eje: sus paredes son perpendiculares a `otroEje` (dir del otro = eje).
        bool otroCruza = SlotPasarelaPuenteCrudo(x, y, z, eje) || SlotPasarelaPuenteCrudo(x, y, z, -eje);
        if (!otroCruza) return true;

        int h = semillaDelMundo ^ (x * 73856093) ^ (y * 19349663) ^ (z * 83492791);
        bool ganaX = (h & 1) == 0;
        return (eje.x != 0) == ganaX;
    }

    /// <summary>¿En esa cara de esa celda va pasarela (pared o puente)? Es lo que mira la cadena para seguir.</summary>
    private bool SlotPasarela(int x, int y, int z, Vector3Int dir)
        => SlotPasarelaPared(x, y, z, dir) || SlotPasarelaPuente(x, y, z, dir);

    private void IntentarInstanciarCartelCoordenadas(Vector3 baseWallPos, Vector3 normalInterior, Vector3Int celda, bool forzar = false)
    {
        if (prefabCartelCoordenadas == null) return;

        // Determinar qué celda está en el lado vacío (interior) de la pared
        Vector3 emptyCellPos = baseWallPos + normalInterior * (cellSize * 0.5f);
        Vector3Int emptyCell = MundoACelda(emptyCellPos);

        // SOLO spawnear si la celda vacía/transitable es un pasillo interactuable (excluye salas grandes, pozos, abismos)
        if (!EsPasilloInteractuable(emptyCell.x, emptyCell.y, emptyCell.z)) return;

        // Evitar duplicados: si esta celda ya tiene un cartel de coordenadas, no crear otro
        if (YaTieneCartel(emptyCell)) return;

        // SEPARACIÓN MÍNIMA entre celdas distintas. YaTieneCartel solo cubre la MISMA celda, y la
        // probabilidad no garantiza distancia: dos celdas vecinas pueden sacar cara las dos y
        // quedan dos carteles pared con pared.
        //
        // Regla determinista y sin estado: el cartel solo se permite donde (x + z) cae en la fase
        // de la retícula. En un pasillo recto (X o Z fijos) eso da uno cada `separacion` celdas
        // exacto, y dos celdas vecinas nunca pueden calificar las dos.
        //
        // La fase sale de la semilla y es la MISMA en todo el mundo — a propósito. Si se derivara
        // por macro chunk, en los bordes entre chunks las fases distintas volverían a permitir dos
        // carteles pegados, que es justo lo que estamos arreglando.
        //
        // La Y no entra: dos carteles en la misma columna pero en pisos distintos están a un
        // cellSize de distancia vertical, que ya es separación de sobra.
        if (separacionCartelesCeldas > 1 && !forzar)
        {
            int sep = separacionCartelesCeldas;
            int fase = ((semillaDelMundo % sep) + sep) % sep;
            int resto = ((emptyCell.x + emptyCell.z) % sep + sep) % sep;
            if (resto != fase) return;
        }

        // Semilla determinista basada en la celda y la normal de la cara
        int seed = celda.x * 73856093 ^ celda.y * 19349663 ^ celda.z * 83492791 ^ Mathf.RoundToInt(normalInterior.x + normalInterior.z * 10f);
        Random.State prev = Random.state;
        Random.InitState(seed);

        float randValue = Random.value;
        Random.state = prev; // restaurar estado

        if (forzar || randValue <= probabilidadCartelCoordenadas)
        {
            // No colocar el cartel si esta celda de pasillo va a recibir una pasarela: quedaría
            // atravesado/debajo de ella. Se predice con el mismo hash que IntentarGenerarPasarela.
            // Los carteles forzados (Gran Muralla) se colocan igual porque van en la pared frontera.
            if (!forzar && HabraPasarelaEn(emptyCell.x, emptyCell.y, emptyCell.z, out _))
                return;

            // Altura: 75% de la pared (baseWallPos ya está en 50%, sumamos 25% más).
            Vector3 pos = baseWallPos + normalInterior * cartelCoordenadasOffset + Vector3.up * (cellSize * 0.25f);
            Quaternion rot = RotacionDesdeNormalInterior(normalInterior) * Quaternion.Euler(0, 180f, 0);

            GameObject go = Instantiate(prefabCartelCoordenadas, pos, rot, transform);

            // Inyectar la celda REAL (la transitable hacia la que mira el cartel): el cartel vive
            // en el plano de la cara — el límite exacto entre dos celdas — y si la derivara de su
            // posición, las caras X+/Z+ mostrarían la celda vecina (dos carteles del mismo pasillo
            // con números distintos).
            CartelCoordenadas cartel = go.GetComponentInChildren<CartelCoordenadas>(true);
            if (cartel != null)
            {
                cartel.usarCeldaForzada = true;
                cartel.celdaForzada = emptyCell;
            }

            go.SetActive(false); // La burbuja lo activará cuando corresponda
            RegistrarEnCelda(celda, go);
            
            // LOG DE DIAGNOSTICO DE CARTEL DE COORDENADAS
            int emx = Mathf.FloorToInt((float)emptyCell.x / macroSize);
            int emy = Mathf.FloorToInt((float)emptyCell.y / macroSize);
            int emz = Mathf.FloorToInt((float)emptyCell.z / macroSize);
        }
    }

    private bool YaTieneCartel(Vector3Int emptyCell)
    {
        // 5 celdas posibles que podrían tener el cartel físicamente en emptyCell:
        // emptyCell misma, y sus 4 vecinos laterales.
        Vector3Int[] posiblesDuas = new Vector3Int[]
        {
            emptyCell,
            emptyCell + new Vector3Int(1, 0, 0),
            emptyCell + new Vector3Int(-1, 0, 0),
            emptyCell + new Vector3Int(0, 0, 1),
            emptyCell + new Vector3Int(0, 0, -1)
        };

        foreach (Vector3Int cell in posiblesDuas)
        {
            if (mundoChunks.TryGetValue(cell, out List<GameObject> objs))
            {
                foreach (GameObject obj in objs)
                {
                    if (obj != null && obj.name.StartsWith(prefabCartelCoordenadas.name))
                    {
                        // Verificar si el cartel físicamente pertenece a la misma celda
                        Vector3Int cellOfObj = MundoACelda(obj.transform.position);
                        if (cellOfObj == emptyCell)
                        {
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }

    private float YawDesdeNormalInterior(Vector3 normalInterior)
    {
        normalInterior.Normalize();
        return Mathf.Atan2(normalInterior.x, normalInterior.z) * Mathf.Rad2Deg;
    }

    // Devuelve la dirección hacia la que abre el balcón de una celda (la cara cuya pila de muro se quita),
    // o Vector3Int.zero si la celda no es un balcón. Determinista por celda + semilla del mundo.
    // El balcón abre hacia UNA sola cara lateral que normalmente tendría pared (vecino sólido).
    /// <summary>
    /// ¿Es esta celda un tramo RECTO de pasillo? Exactamente 2 vecinos laterales abiertos
    /// y opuestos entre sí (corredor en X o en Z). Esquinas (vecinos perpendiculares),
    /// intersecciones (3-4 vecinos) y callejones (0-1) devuelven false.
    /// </summary>
    public bool EsTramoRectoDePasillo(int x, int y, int z, out Vector3Int ejeCorredor)
    {
        ejeCorredor = Vector3Int.zero;
        if (!EsPasilloInteractuable(x, y, z)) return false;

        bool nE = IsCellEmpty(x + 1, y, z);
        bool nW = IsCellEmpty(x - 1, y, z);
        bool nN = IsCellEmpty(x, y, z + 1);
        bool nS = IsCellEmpty(x, y, z - 1);
        int total = (nE ? 1 : 0) + (nW ? 1 : 0) + (nN ? 1 : 0) + (nS ? 1 : 0);
        if (total != 2) return false;

        if (nE && nW) { ejeCorredor = new Vector3Int(1, 0, 0); return true; } // corre en X
        if (nN && nS) { ejeCorredor = new Vector3Int(0, 0, 1); return true; } // corre en Z
        return false; // 2 vecinos perpendiculares = esquina
    }

    private Vector3Int DireccionBalcon(int x, int y, int z)
    {
        Vector3Int k = new Vector3Int(x, y, z);
        if (cacheDirBalcon.TryGetValue(k, out Vector3Int cached)) return cached;
        Vector3Int dir = CalcularDireccionBalcon(x, y, z);
        cacheDirBalcon[k] = dir;
        return dir;
    }

    private Vector3Int CalcularDireccionBalcon(int x, int y, int z)
    {
        if (!EsPasilloInteractuable(x, y, z)) return Vector3Int.zero;

        // Solo tramos rectos de pasillo, y NO pegados a una esquina/intersección:
        // la celda debe ser recta Y sus dos vecinas a lo largo del corredor también.
        // En una corrida de 5 celdas entre dos esquinas, solo la 2, 3 y 4 califican.
        if (!EsTramoRectoDePasillo(x, y, z, out Vector3Int eje)) return Vector3Int.zero;
        if (!EsTramoRectoDePasillo(x + eje.x, y, z + eje.z, out _)) return Vector3Int.zero;
        if (!EsTramoRectoDePasillo(x - eje.x, y, z - eje.z, out _)) return Vector3Int.zero;

        int hash = semillaDelMundo + x * 12347 + y * 56419 + z * 39127;
        Random.State estadoViejo = Random.state;
        Random.InitState(hash);

        bool esBalcon = Random.value <= probabilidadBalcon;
        if (!esBalcon)
        {
            Random.state = estadoViejo;
            return Vector3Int.zero;
        }

        // Candidatos: caras laterales que tienen pared (vecino sólido)
        Vector3Int[] dirs =
        {
            new Vector3Int( 1, 0,  0),
            new Vector3Int(-1, 0,  0),
            new Vector3Int( 0, 0,  1),
            new Vector3Int( 0, 0, -1),
        };
        List<Vector3Int> solidos = new List<Vector3Int>();
        foreach (var d in dirs)
        {
            if (!IsCellEmpty(x + d.x, y, z + d.z)) solidos.Add(d);
        }

        Vector3Int elegido = (solidos.Count > 0)
            ? solidos[Random.Range(0, solidos.Count)]
            : Vector3Int.zero;

        Random.state = estadoViejo;
        return elegido;
    }

    /// <summary>
    /// ¿Esta celda de una comunidad es parte de su CÁSCARA (queda sólida)?
    ///
    /// Solo se cierran los bordes donde el vecino no pone pared por su cuenta: el abismo (9),
    /// que es todo vacío, y otra sala abierta (7/11), que también es hueca hasta el borde. Contra
    /// pasillos, pozos, cruces o el cuartel no hace falta: sus celdas del borde ya son sólidas
    /// (salvo la boca del pasillo, que es justo la puerta) y la pared nace de ellas.
    ///
    /// Contra otra sala abierta se deja una PUERTA a la altura del pasillo (ly==1, centro del
    /// lado), igual que la boca que tallan los pasillos. Techo (ly==4) solo contra el abismo: una
    /// sala abierta encima tiene su propio piso sólido en ly==0. El piso (ly==0) ya es sólido.
    /// </summary>
    private bool EsCascaraComunidad(int mx, int my, int mz, int lx, int ly, int lz)
    {
        int ultimo = macroSize - 1;

        if (ly == ultimo && ObtenerTipoMacroChunk(mx, my + 1, mz) == 9) return true;

        bool LadoAbierto(int vx, int vz, bool enCentroDelLado)
        {
            int t = ObtenerTipoMacroChunk(vx, my, vz);
            if (t == 9) return true;
            if (!EsTipoSalaAbierta(t)) return false;
            return !(ly == 1 && enCentroDelLado); // puerta hacia la otra sala
        }

        int centro = macroSize / 2;
        if (lx == 0 && LadoAbierto(mx - 1, mz, lz == centro)) return true;
        if (lx == ultimo && LadoAbierto(mx + 1, mz, lz == centro)) return true;
        if (lz == 0 && LadoAbierto(mx, mz - 1, lx == centro)) return true;
        if (lz == ultimo && LadoAbierto(mx, mz + 1, lx == centro)) return true;
        return false;
    }

    /// <summary>
    /// Devuelve true si la celda está en un macro chunk de Sala Grande (7), Abismo (9) o
    /// Sala Colosal (10). Útil para que decoraciones de pasillo (pasarelas, etc.) no se extiendan
    /// adentro, y para que el pasillo que desemboca ahí se trate como BOCA (recibe su marco).
    /// </summary>
    private bool EsSalaGrandeOAbismo(int x, int y, int z)
    {
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        int t = ObtenerTipoMacroChunk(mx, my, mz);
        return EsTipoSalaAbierta(t) || t == 9 || t == 10;
    }

    private bool EsPasilloInteractuable(int x, int y, int z)
    {
        // 1. Coordenadas del Macro Chunk
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);

        // 2. Coordenadas locales dentro del Macro Chunk
        int ly = (y % macroSize + macroSize) % macroSize;

        // Solo permitir a la altura principal de pasillos (ly == 1)
        if (ly != 1) return false;

        int tipo = ObtenerTipoMacroChunk(mx, my, mz);
        // Excluimos Sala Chica (1), Pozo (6), Sala Grande (7), Abismo (9) y Sala Colosal (10)
        if (tipo == 1 || tipo == 6 || EsTipoSalaAbierta(tipo) || tipo == 9 || tipo == 10) return false;

        // Debe ser una celda transitable (vacía)
        return IsCellEmpty(x, y, z);
    }

    private void IntentarGenerarPasarela(Vector3Int celda, int x, int y, int z, int tipo, int lx, int ly, int lz, Vector3 origin)
    {
        if (!EsPasilloInteractuable(x, y, z)) return;

        // Determinar si este pasillo debe generar pasarelas (probabilidad)
        int hashPasarela = semillaDelMundo + x * 19283 + y * 48392 + z * 76234 + tipo * 12345;
        Random.State estadoViejo = Random.state;
        Random.InitState(hashPasarela);
        bool debeGenerarPasarela = Random.value <= probabilidadPasarela;
        Random.state = estadoViejo;

        if (!debeGenerarPasarela) return;

        // La altura va por LÍNEA de pasillo: ver AlturaLineaPasarela (cada cara usa la de su eje).

        // Detectar vecinos transitables (abiertos): un vecino cuenta como "pasillo continuado"
        // SOLO si es vacío Y está dentro de un macro chunk de pasillo (no Sala Grande ni Abismo).
        // Así las pasarelas no se extienden hacia el interior de salas/abismos quedando flotando.
        bool nN = IsCellEmpty(x, y, z + 1) && !EsSalaGrandeOAbismo(x, y, z + 1);
        bool nS = IsCellEmpty(x, y, z - 1) && !EsSalaGrandeOAbismo(x, y, z - 1);
        bool nE = IsCellEmpty(x + 1, y, z) && !EsSalaGrandeOAbismo(x + 1, y, z);
        bool nW = IsCellEmpty(x - 1, y, z) && !EsSalaGrandeOAbismo(x - 1, y, z);
        int totalConexiones = (nN ? 1 : 0) + (nS ? 1 : 0) + (nE ? 1 : 0) + (nW ? 1 : 0);

        // No generar pasarelas en finales de pasillo (0 o 1 conexiones transitables laterales)
        if (totalConexiones <= 1) return;

        // No generar pasarelas dentro ni pegadas a una puerta interactiva (cierre): la pasarela
        // la atravesaría. Se chequea la celda de la puerta y la de enfrente.
        if (HabraCierreEn(x, y, z)
            // La puerta va en la cara MENOS de su celda (lx==0 / lz==0): solo la tocan esa celda y
            // la de enfrente (x+1 / z+1 la tienen en SU cara menos). Antes se vetaban las 4 vecinas,
            // y con puertas a los dos lados de un chunk no quedaba tramo de 3 para una recta.
            || HabraCierreEn(x + 1, y, z) || HabraCierreEn(x, y, z + 1))
            return;

        // Centro de la celda en espacio mundo
        Vector3 cellCenter = origin + new Vector3(
            x * cellSize + cellSize * 0.5f,
            y * cellSize + cellSize * 0.5f,
            z * cellSize + cellSize * 0.5f
        );

        // ¿El vecino CONTINÚA este tramo de pasarela? Hacen falta las tres cosas:
        //   a) que el vecino también vaya a generar pasarela (probabilidad, tipo, cierres, conexiones),
        //   b) que le toque LA MISMA altura — si no, no se tocan aunque estén pegados, y
        //   c) que la pared que la sostiene siga existiendo de su lado.
        // Antes esto era un IsCellEmpty pelado, que solo responde "¿hay aire al lado?". Por eso el
        // tramo se creía continuo contra celdas que nunca recibían pasarela: quedaba un _mid
        // apuntando al vacío y la pieza de FIN casi no llegaba a colocarse nunca.
        bool ContinuaTramo(int nx, int nz, Vector3Int caraDir)
        {
            // La altura es por LÍNEA (misma fila = misma altura), así que no hace falta compararla:
            // basta con que el vecino tenga pasarela de ese lado, por pared o cruzando un hueco.
            return SlotPasarela(nx, y, nz, caraDir);
        }

        // CORRIDAS DE 2 CELDAS (final+final, sin recta al medio) SE DESCARTAN ENTERAS. Las dos
        // tapas quedan pegadas al mismo punto de unión — se ven como una sola pieza huérfana
        // flotando en la pared, sin pasarela real a la vista. Regla resultante: toda corrida
        // colocada es final-recta(s)-final, así el fin SIEMPRE está unido a una recta. Ambas
        // celdas de la pareja evalúan este mismo filtro por su lado y descartan a la vez.
        (bool, bool) FiltrarCorridaSinRecta(bool cMas, bool cMenos, Vector3Int ejeCorr, Vector3Int caraDir)
        {
            if (cMas == cMenos) return (cMas, cMenos); // tramo medio o aislado: nada que filtrar
            int s = cMas ? 1 : -1;
            bool sigueMasAlla = ContinuaTramo(x + ejeCorr.x * 2 * s, z + ejeCorr.z * 2 * s, caraDir);
            return sigueMasAlla ? (cMas, cMenos) : (false, false);
        }

        // Caras laterales: dir = hacia el vecino, normal = normal interior (hacia pasillo), corrAxis = eje de continuidad, abierto = tiene corredor vecino
        var caras = new (Vector3Int dir, Vector3 normal, Vector3Int corrAxis, bool abierto)[]
        {
            (new Vector3Int(-1, 0,  0), Vector3.right,   new Vector3Int(0, 0, 1), nW), // Pared X- (Oeste)
            (new Vector3Int( 1, 0,  0), Vector3.left,    new Vector3Int(0, 0, 1), nE), // Pared X+ (Este)
            (new Vector3Int( 0, 0, -1), Vector3.forward, new Vector3Int(1, 0, 0), nS), // Pared Z- (Sur)
            (new Vector3Int( 0, 0,  1), Vector3.back,    new Vector3Int(1, 0, 0), nN), // Pared Z+ (Norte)
        };

        // --- CASO 1: INTERSECCIÓN EN T (3 conexiones) ---
        if (totalConexiones == 3)
        {
            foreach (var (dir, normal, corrAxis, abierto) in caras)
            {
                if (abierto) continue; // Buscamos la única cara sólida

                // Cara sólida: colocar segmento recta contra la pared
                Vector3 wallSolida = cellCenter + new Vector3(dir.x, 0, dir.z) * (cellSize * 0.5f);
                Vector3 posSeg = wallSolida + normal * pasarelaOffset;
                posSeg.y = origin.y + y * cellSize + AlturaLineaPasarela(x, y, z, corrAxis);
                bool vm  = ContinuaTramo(x + corrAxis.x, z + corrAxis.z, dir);
                bool vmn = ContinuaTramo(x - corrAxis.x, z - corrAxis.z, dir);
                (vm, vmn) = FiltrarCorridaSinRecta(vm, vmn, corrAxis, dir);
                InstanciarPasarelaSegmento(celda, posSeg, normal, corrAxis, vm, vmn, true);

                // Cara opuesta (abierta hacia el T): la pieza de T va SOLO si (a) hay un prefab de
                // T DE VERDAD — antes esto caía en silencio a la recta, y como además no chequeaba
                // nada, CADA intersección plantaba una recta suelta cruzada en pleno cruce,
                // conectando nada — y (b) el segmento de la cara sólida realmente se colocó:
                // la T acompaña a una corrida existente, no flota sola en el cruce.
                // Cara abierta hacia el brazo de la T: si la línea sigue a los dos lados, la pasarela
                // CRUZA el hueco (recta) en vez de cortarse.
                if (SlotPasarelaPuente(x, y, z, -dir))
                {
                    Vector3 wallHueco = cellCenter + new Vector3(-dir.x, 0, -dir.z) * (cellSize * 0.5f);
                    Vector3 posPuente = wallHueco + (-normal) * pasarelaOffset;
                    posPuente.y = origin.y + y * cellSize + AlturaLineaPasarela(x, y, z, corrAxis);
                    bool izqP = Vector3.Cross(new Vector3(corrAxis.x, 0f, corrAxis.z), new Vector3(-dir.x, 0f, -dir.z)).y > 0f;
                    InstanciarPasarelaSegmento(celda, posPuente, -normal, corrAxis, true, true, izqP);
                }
                else if (prefabPasarelaT != null && (vm || vmn))
                {
                    Vector3 wallOpuesta = cellCenter + new Vector3(-dir.x, 0, -dir.z) * (cellSize * 0.5f);
                    Vector3 posT = wallOpuesta + (-normal) * pasarelaOffset;
                    posT.y = origin.y + y * cellSize + AlturaLineaPasarela(x, y, z, corrAxis);
                    InstanciarTPasarela(celda, posT, -normal);
                }
                break;
            }
            return;
        }

        // --- CASO 1.5: ESQUINA EN L (2 conexiones perpendiculares) ---
        // La celda esquina se cubre con UNA pieza integral (mismo criterio que la T): los dos
        // brazos y el codo vienen juntos en el prefab, así que no hay solapes ni huecos que
        // rellenar con piezas sueltas. Solo va si AMBOS brazos continúan en sus vecinos — si no,
        // la esquina es en realidad un final de corrida y caen los segmentos normales del caso 2.
        // La L une dos líneas: solo si las dos van a la MISMA altura (cada línea tiene la suya).
        if (prefabPasarelaL != null && totalConexiones == 2 && (nN || nS) && (nE || nW)
            && Mathf.Approximately(AlturaLineaPasarela(x, y, z, new Vector3Int(1, 0, 0)), AlturaLineaPasarela(x, y, z, new Vector3Int(0, 0, 1))))
        {
            Vector3Int dirParedZ = nN ? new Vector3Int(0, 0, -1) : new Vector3Int(0, 0, 1); // pared opuesta al abierto en Z
            Vector3Int dirParedX = nE ? new Vector3Int(-1, 0, 0) : new Vector3Int(1, 0, 0); // pared opuesta al abierto en X

            // El brazo que corre pegado a la pared Z-sólida sigue hacia el vecino abierto en X,
            // y el brazo de la pared X-sólida hacia el abierto en Z.
            bool brazoX = ContinuaTramo(x + (nE ? 1 : -1), z, dirParedZ);
            bool brazoZ = ContinuaTramo(x, z + (nN ? 1 : -1), dirParedX);

            // REGLA DURA: sin conectores en el prefab, la L NO se coloca — la esquina cae a las
            // dos tapas de fin del caso 2, que ya calzan bien. Colocarla "por pivote" a ciegas es
            // lo que dejaba cuadrados flotando en el medio de la celda cada vez que el prefab no
            // era la pieza integral esperada. Mejor una esquina sin conectar que basura flotante.
            List<Transform> conectoresPrefabL = new List<Transform>();
            BuscarConectores(prefabPasarelaL.transform, conectoresPrefabL);
            if (conectoresPrefabL.Count == 0)
            {
                if (!avisoPasarelaLSinConector)
                {
                    avisoPasarelaLSinConector = true;
                    Debug.LogWarning("[Pasarelas] 'Prefab Pasarela L' no tiene ningún empty 'Conector' en las puntas de sus brazos — las esquinas usan tapas de fin hasta que se los agregues (o vaciá el slot para sacar este aviso).");
                }
            }
            else if (brazoX && brazoZ)
            {
                // Esquina sólida → yaw, asumiendo prefab modelado para paredes S+O (abiertos N+E).
                float yawEsquina =
                    (!nS && !nW) ? 0f :   // paredes S+O
                    (!nW && !nN) ? 90f :  // paredes O+N
                    (!nN && !nE) ? 180f : // paredes N+E
                    270f;                  // paredes E+S

                Vector3 posL = new Vector3(cellCenter.x, origin.y + y * cellSize + AlturaLineaPasarela(x, y, z, new Vector3Int(1, 0, 0)), cellCenter.z);
                GameObject goL = Instantiate(prefabPasarelaL, posL, Quaternion.Euler(0f, yawEsquina, 0f), transform);
                goL.name = prefabPasarelaL.name + "_L";
                goL.SetActive(false);
                RegistrarEnCelda(celda, goL);

                // Alineación por conector (opcional pero recomendada): si el prefab tiene empties
                // "Conector" en las puntas de sus brazos, se pega el brazo del lado X abierto al
                // punto EXACTO donde arranca la recta vecina — el borde de celda, sobre la línea
                // de pivote de la pared Z-sólida. Con esto el pivote del prefab puede estar en
                // cualquier lado; sin conectores, el prefab debe tener el pivote en el centro de
                // la celda (comportamiento anterior).
                List<Transform> conectoresL = new List<Transform>();
                BuscarConectores(goL.transform, conectoresL);
                if (conectoresL.Count > 0)
                {
                    Vector3 dirAbiertoX = nE ? Vector3.right : Vector3.left;
                    float xUnion = origin.x + (nE ? x + 1 : x) * cellSize;
                    float zLineaPivote = nN
                        ? origin.z + z * cellSize + pasarelaOffset
                        : origin.z + (z + 1) * cellSize - pasarelaOffset;
                    Vector3 puntoUnionL = new Vector3(xUnion, posL.y, zLineaPivote);

                    Transform conectorL = conectoresL[0];
                    float mejorL = Vector3.Dot(conectorL.position - goL.transform.position, dirAbiertoX);
                    for (int i = 1; i < conectoresL.Count; i++)
                    {
                        float dL = Vector3.Dot(conectoresL[i].position - goL.transform.position, dirAbiertoX);
                        if (dL > mejorL) { mejorL = dL; conectorL = conectoresL[i]; }
                    }
                    goL.transform.position += puntoUnionL - conectorL.position;
                }

                return;
            }
        }

        // --- CASO 2: PASILLOS ESTÁNDAR / EXTREMOS — colocar segmento en cada cara sólida ---
        foreach (var (dir, normal, corrAxis, abierto) in caras)
        {
            // Sin pared de este lado (cruce, boca de T, ensanche): solo va si la cadena CRUZA el
            // hueco — o sea, sigue a los dos lados. Entonces es una recta del medio.
            bool puente = abierto && SlotPasarelaPuente(x, y, z, dir);
            if (abierto && !puente) continue;

            // Centro de la cara de la pared
            Vector3 wallFaceCenter = cellCenter + new Vector3(dir.x, 0, dir.z) * (cellSize * 0.5f);

            // Posición: desde la cara de la pared, hacia el interior
            Vector3 pos = wallFaceCenter + normal * pasarelaOffset;
            pos.y = origin.y + y * cellSize + AlturaLineaPasarela(x, y, z, corrAxis);

            bool vecinoMas   = puente || ContinuaTramo(x + corrAxis.x, z + corrAxis.z, dir);
            bool vecinoMenos = puente || ContinuaTramo(x - corrAxis.x, z - corrAxis.z, dir);
            if (!puente) (vecinoMas, vecinoMenos) = FiltrarCorridaSinRecta(vecinoMas, vecinoMenos, corrAxis, dir);
            // ⚠️ De qué LADO de la corrida queda la pared. Antes era `(dir.x < 0 || dir.z < 0)`, y
            // estaba MAL: la izquierda depende de hacia dónde corre el pasillo, no del signo del eje.
            //   · pasillo en Z, pared en X−  → mirando a +Z, la pared está a la IZQUIERDA
            //   · pasillo en X, pared en Z−  → mirando a +X, la pared está a la DERECHA
            // La versión vieja metía las dos en la misma bolsa, así que en los pasillos de un eje
            // la paridad quedaba invertida respecto a los del otro. Síntoma: dentro de un mismo
            // grupo de piezas con nombre `_izq` idéntico, unas encastran y otras quedan despegadas,
            // y ningún valor del toggle global las arregla a todas (arregla un eje y rompe el otro).
            // El producto cruzado da la lateralidad de verdad.
            bool esIzquierda = Vector3.Cross(new Vector3(corrAxis.x, 0f, corrAxis.z),
                                             new Vector3(dir.x, 0f, dir.z)).y > 0f;

            InstanciarPasarelaSegmento(celda, pos, normal, corrAxis, vecinoMas, vecinoMenos, esIzquierda);
        }
    }

    private void InstanciarPasarelaSegmento(Vector3Int celda, Vector3 pos, Vector3 normalInterior, Vector3Int corrAxis, bool conectaMas, bool conectaMenos, bool esIzquierda)
    {
        // Pieza SUELTA (ningún vecino continúa el tramo): no se coloca nada. Una pasarela de una
        // sola celda flotando en la pared no conecta nada con nada — y es lo que hacía que
        // aparecieran finales/rectas huérfanas. Toda pieza colocada pertenece a una corrida de 2+
        // celdas: las puntas llevan el prefab de FIN (el indicativo de que ahí termina) y el medio
        // rectas/escaleras.
        if (!conectaMas && !conectaMenos)
        {
            return;
        }

        GameObject prefabElegido = prefabPasarelaRecta;
        string sufijo = "_isolated";
        Vector3 rotNormal = normalInterior;

        // Detección de tramo continuo: el MEDIO del tramo es SIEMPRE recta pelada. Antes acá había
        // un roll de escalera (20%) y las hileras largas quedaban picadas: una corrida que iba a
        // ser recta 5-6 celdas aparecía cortada en segmentos porque la pieza de escalera rompe la
        // línea de la baranda. La escalera es un ACCESO — vive en los extremos, no en el medio.
        if (conectaMas && conectaMenos)
        {
            sufijo = "_mid";
        }
        // Detección de tramo final (extremo)
        else if (conectaMas || conectaMenos)
        {
            // El extremo elige UNA de dos terminaciones, excluyentes entre sí:
            //   - ESCALERA: pieza de largo completo con escalera vertical/caracol — el punto de
            //     subida/bajada de la pasarela. No lleva tapa de fin (la escalera ES el final).
            //   - TAPA DE FIN: el cierre corto de siempre (con conector y prefab espejado).
            int hashEscalera = semillaDelMundo + Mathf.RoundToInt(pos.x) * 17 + Mathf.RoundToInt(pos.z) * 31;
            bool hayEscaleras = prefabsPasarelaConEscalera != null && prefabsPasarelaConEscalera.Length > 0;
            if (hayEscaleras && (Mathf.Abs(hashEscalera) % 1000) / 1000f < probabilidadEscaleraExtremo)
            {
                sufijo = "_end_escalera"; // distinto de "_end": sin conector, sin yaw extra de fin

                // Mismo índice en las dos listas: así la variante espejada que toca es el espejo de
                // la normal que hubiera tocado, y no una escalera distinta.
                GameObject[] listaEscaleras = (NecesitaEspejo(conectaMenos, esIzquierda)
                        && prefabsPasarelaConEscaleraInvertida != null
                        && prefabsPasarelaConEscaleraInvertida.Length > 0)
                    ? prefabsPasarelaConEscaleraInvertida
                    : prefabsPasarelaConEscalera;

                prefabElegido = listaEscaleras[Mathf.Abs(hashEscalera / 1000) % listaEscaleras.Length];
            }
            else
            {
            sufijo = "_end";
            if (prefabPasarelaFin != null)
            {
                prefabElegido = prefabPasarelaFin;
            }

            // OJO: acá antes se hacía `rotNormal = -normalInterior` para "alinear la conexión".
            // Con el pivote de estos prefabs (centro del largo, sobre el borde OPUESTO a las
            // barandas) eso no giraba la tapa de punta: giraba la pieza entera 180° sobre Y, así
            // que el tablón se metía DENTRO de la pared y las barandas quedaban del lado del muro.
            //
            // La variante espejada (`prefabPasarelaFinInvertida`) resuelve en qué punta queda la
            // tapa. ⚠️ La condición ANTES era solo `conectaMenos` — le faltaba la pared, así que
            // acertaba en 2 de las 4 combinaciones. Ver NecesitaEspejo.
            if (NecesitaEspejo(conectaMenos, esIzquierda) && prefabPasarelaFinInvertida != null)
            {
                prefabElegido = prefabPasarelaFinInvertida;
            }
            }
        }

        if (prefabElegido == null) return;

        string lado = esIzquierda ? "_izq" : "_der";
        string nombre = prefabElegido.name + lado + sufijo;
        Quaternion rotacion = RotacionDesdeNormalInterior(rotNormal);
        // El prefab de fin puede estar modelado con el largo sobre otro eje que la recta: este
        // yaw extra (configurable en el Inspector, pasos de 90) lo endereza sin re-modelar nada.
        if (sufijo == "_end") rotacion *= Quaternion.Euler(0f, yawExtraPasarelaFin, 0f);
        // La escalera tiene su propio yaw: en este proyecto va en 180 porque con 0 las barandas
        // salen para el lado equivocado. ⚠️ Ese giro TAMBIÉN invierte qué punta mira a la unión —
        // de eso se encarga `invertirEspejoPasarela`, no este yaw. Dos problemas, dos perillas.
        else if (sufijo == "_end_escalera") rotacion *= Quaternion.Euler(0f, yawExtraPasarelaEscalera, 0f);
        GameObject go = InstanciarYRegistrarPasarelaRotacion(celda, prefabElegido, pos, rotacion, nombre);

        // Piezas de terminación MÁS CORTAS que la celda (la tapa de fin, y las escaleras que miden
        // ~4-5m menos que la recta): instanciadas "centradas en la pared" quedan flotando con aire
        // a los lados, sin tocar a la recta vecina que termina justo en el borde. Se pegan
        // alineando un empty "Conector" del prefab con el borde de celda del lado conectado.
        //
        // Si el prefab tiene VARIOS conectores (uno por punta — lo recomendado para las
        // escaleras, que tienen sus dos puntas abiertas), se usa el que ya quedó mirando hacia la
        // unión tras la rotación: así la pieza siempre se extiende hacia su PROPIA celda y nunca
        // se solapa con la recta vecina. La tapa de fin debe tener UN solo conector (en su punta
        // abierta): con dos, este picker podría apoyar la tapa contra la recta.
        if (go != null && (sufijo == "_end" || sufijo == "_end_escalera"))
        {
            List<Transform> conectores = new List<Transform>();
            BuscarConectores(go.transform, conectores);
            if (conectores.Count > 0)
            {
                Vector3 dirConexion = new Vector3(corrAxis.x, 0f, corrAxis.z) * (conectaMas ? 1f : -1f);
                Vector3 puntoUnion = pos + dirConexion * (cellSize * 0.5f);

                Transform conector = ConectorHaciaLaUnion(conectores, go.transform.position, dirConexion);
                go.transform.position += puntoUnion - conector.position;
            }
            else
            {
                // Sin conector la pieza queda centrada en la celda en vez de pegada a la recta
                // vecina. Es un error de setup del prefab, no una situación normal — por eso avisa
                // siempre y no detrás de un flag de debug.
                Debug.LogWarning($"[Pasarelas] '{prefabElegido.name}' no tiene ningún hijo 'Conector' — la pieza queda centrada en la celda en vez de pegada a la recta vecina.");
            }
        }

        // ESCALERA DE BAJADA: tramos apilados desde el piso de la celda hasta la plataforma.
        // Va DESPUÉS del ajuste por conector a propósito: la escalera cuelga de la posición FINAL
        // de la plataforma, no de la previa al encastre, o quedaría corrida respecto a ella.
        //
        // Las alturas posibles son cellSize * 0.25/0.50/0.75 (relación 1:2:3), así que un tramo de
        // un cuarto de celda cubre las tres apilándose 1, 2 o 3 veces — sin estirar y sin modelar
        // tres largos.
        if (go != null && sufijo == "_end_escalera" && prefabTramoEscalera != null)
        {
            float alturaTramo = alturaTramoEscalera > 0f ? alturaTramoEscalera : cellSize * 0.25f;
            if (alturaTramo > 0.01f)
            {
                // ANCLAJE: si la plataforma trae un empty hijo llamado "PuntoEscalera", la escalera
                // cuelga EXACTAMENTE de ahí — o sea, del hueco que modelaste. Sin ese marcador cae
                // al pivote de la plataforma, que en estos prefabs está en el CENTRO del largo, y
                // la escalera aparece en la mitad de la pasarela en vez de en la punta.
                Transform anclaEscalera = BuscarHijoPorPrefijo(go.transform, "PuntoEscalera");
                Vector3 ancla = anclaEscalera != null ? anclaEscalera.position : go.transform.position;

                // Igual que el Conector: si falta el marcador es un prefab mal armado, así que
                // conviene que se vea sin tener que prender nada.
                if (anclaEscalera == null)
                    Debug.LogWarning($"[Pasarelas] '{prefabElegido.name}' no tiene un hijo 'PuntoEscalera' — la escalera cuelga del pivote (mitad del largo) en vez de la punta. Hijos que SÍ encontré: {ListarDescendientes(go.transform)}");

                float pisoY = transform.position.y + celda.y * cellSize;
                // Clamp defensivo: si alguien mete un alto de tramo minúsculo en el Inspector, esto
                // podría intentar apilar cientos de piezas en cada extremo de pasarela.
                int tramos = Mathf.Clamp(Mathf.RoundToInt((ancla.y - pisoY) / alturaTramo), 0, 8);

                for (int i = 0; i < tramos; i++)
                {
                    Vector3 posTramo = new Vector3(
                        ancla.x,
                        pisoY + i * alturaTramo,
                        ancla.z);

                    GameObject tramo = Instantiate(prefabTramoEscalera, posTramo, go.transform.rotation, transform);
                    tramo.name = prefabTramoEscalera.name + "_tramo" + i;
                    tramo.SetActive(false);
                    RegistrarEnCelda(celda, tramo);
                }

            }
        }

    }

    private void InstanciarTPasarela(Vector3Int celda, Vector3 pos, Vector3 normalInterior)
    {
        // SIN fallback a la recta: si no hay prefab de T, no se coloca nada. El fallback plantaba
        // una recta suelta atravesada en cada intersección — peor que no poner pieza.
        if (prefabPasarelaT == null) return;

        Quaternion rotacion = RotacionDesdeNormalInterior(normalInterior);
        InstanciarYRegistrarPasarelaRotacion(celda, prefabPasarelaT, pos, rotacion, prefabPasarelaT.name + "_T");
    }

    private void InstanciarYRegistrarPasarela(Vector3Int celda, GameObject prefab, Vector3 pos, float yaw, string nombre)
    {
        if (prefab == null) return;

        Quaternion rot = Quaternion.Euler(0, yaw, 0);
        GameObject go = Instantiate(prefab, pos, rot, transform);
        go.name = nombre;

        go.SetActive(false);
        RegistrarEnCelda(celda, go);
    }

    private GameObject InstanciarYRegistrarPasarelaRotacion(Vector3Int celda, GameObject prefab, Vector3 pos, Quaternion rotacion, string nombre)
    {
        if (prefab == null) return null;

        Quaternion rotacionAjustada = rotacion * Quaternion.Euler(0, 180f, 0);
        GameObject go = Instantiate(prefab, pos, rotacionAjustada, transform);
        go.name = nombre;

        // Único punto de instanciación de TODAS las piezas de pasarela (recta, fin, escalera, L,
        // T) — por eso es acá y no en cada llamador donde se resuelven los `PuntoSpawnItem` que
        // el prefab pueda tener adentro (ej: un palet en el medio de una recta). Antes NADIE
        // llamaba esto para pasarelas — el marcador podía estar perfecto y jamás se leía.
        // Hash propio por posición: ProcesarPuntosSpawnItem exige Random ya sembrado para ser
        // determinista, y acá no llega ninguno sembrado desde el caller (cada roll de la cadena
        // de decisión de la pasarela restaura su propio Random.state apenas termina).
        int hashSpawn = semillaDelMundo
                       + Mathf.RoundToInt(pos.x) * 92821
                       + Mathf.RoundToInt(pos.y) * 68917
                       + Mathf.RoundToInt(pos.z) * 50171;
        Random.State prevSpawn = Random.state;
        Random.InitState(hashSpawn);
        ProcesarPuntosSpawnItem(go, celda);
        Random.state = prevSpawn;

        go.SetActive(false);
        RegistrarEnCelda(celda, go);
        return go;
    }

    /// <summary>
    /// Junta recursivamente TODOS los hijos cuyo nombre empiece con "Conector" (los empties que
    /// marcan las puntas abiertas de una pieza de pasarela). Las piezas con una sola punta
    /// conectable (tapa de fin) llevan uno; las de dos puntas abiertas (escaleras) llevan uno por
    /// punta y el llamador elige cuál alinear.
    /// </summary>
    /// <summary>
    /// Deja solo letras y dígitos en minúscula. Así "Punto_Escalera", "Punto Escalera",
    /// "puntoEscalera.001" y "PUNTO-ESCALERA" son todos el mismo nombre — que es lo que uno espera
    /// al nombrar un empty en Blender/Unity, donde los separadores y los sufijos .001 aparecen solos.
    /// </summary>
    private static string NormalizarNombre(string s)
    {
        var sb = new System.Text.StringBuilder(s.Length);
        foreach (char c in s)
            if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
        return sb.ToString();
    }

    /// <summary>
    /// Primer descendiente cuyo nombre (normalizado) empieza con `prefijo`, o null.
    /// Mismos marcadores-empty-en-el-prefab que BuscarConectores: la posición exacta la decide el
    /// modelo y no un offset a ciegas en código.
    /// </summary>
    private static Transform BuscarHijoPorPrefijo(Transform raiz, string prefijo)
    {
        return BuscarHijoNormalizado(raiz, NormalizarNombre(prefijo));
    }

    private static Transform BuscarHijoNormalizado(Transform raiz, string objetivoNormalizado)
    {
        foreach (Transform hijo in raiz)
        {
            if (NormalizarNombre(hijo.name).StartsWith(objetivoNormalizado, System.StringComparison.Ordinal))
                return hijo;

            Transform enNieto = BuscarHijoNormalizado(hijo, objetivoNormalizado);
            if (enNieto != null) return enNieto;
        }
        return null;
    }

    /// <summary>
    /// ¿Esta pieza de extremo necesita el prefab ESPEJADO A LO LARGO?
    ///
    /// Hay dos cosas que invierten la pieza y son independientes entre sí:
    ///   1. contra qué PARED va → la rotación difiere 180° entre izquierda y derecha
    ///   2. qué PUNTA de la corrida es → la unión cae del otro lado (conectaMas / conectaMenos)
    ///
    /// Si se dan LAS DOS, se cancelan. Si se da UNA SOLA, hace falta el espejo. O sea: XOR.
    ///
    /// `invertirEspejoPasarela` lo da vuelta desde el Inspector. Hace falta porque el código sabe
    /// CUÁNDO espejar pero no cuál de los dos prefabs asignados es el espejado — y encima el
    /// `yawExtraPasarelaEscalera` (180 en este proyecto, para las barandas) también invierte la
    /// punta. Es más rápido que él lo tildee y vea, que deducirlo desde acá: ya se intentó dos
    /// veces adivinando la paridad y las dos veces salió mal.
    ///
    /// ⚠️ Diagnóstico por cantidad de fallos: si fallan TODAS es este toggle; si falla la MITAD,
    /// la condición dejó de mirar una de las dos variables (ver bug histórico en GDD §20.6).
    /// </summary>
    private bool NecesitaEspejo(bool conectaMenos, bool esIzquierda)
        => (conectaMenos != esIzquierda) != invertirEspejoPasarela;

    /// <summary>De los conectores dados, el que quedó MÁS ADELANTADO hacia la unión.</summary>
    private static Transform ConectorHaciaLaUnion(List<Transform> conectores, Vector3 centroPieza, Vector3 dirConexion)
    {
        Transform mejor = conectores[0];
        float mejorProy = Vector3.Dot(mejor.position - centroPieza, dirConexion);
        for (int i = 1; i < conectores.Count; i++)
        {
            float d = Vector3.Dot(conectores[i].position - centroPieza, dirConexion);
            if (d > mejorProy) { mejorProy = d; mejor = conectores[i]; }
        }
        return mejor;
    }

    /// <summary>Nombres de todos los descendientes, para diagnosticar marcadores que no se encuentran.</summary>
    private static string ListarDescendientes(Transform raiz)
    {
        var nombres = new List<string>();
        void Recorrer(Transform t)
        {
            foreach (Transform hijo in t) { nombres.Add(hijo.name); Recorrer(hijo); }
        }
        Recorrer(raiz);
        return nombres.Count == 0 ? "(ningún hijo)" : string.Join(", ", nombres);
    }

    private static void BuscarConectores(Transform raiz, List<Transform> resultado)
    {
        foreach (Transform hijo in raiz)
        {
            if (hijo.name.StartsWith("Conector", System.StringComparison.OrdinalIgnoreCase))
                resultado.Add(hijo);
            BuscarConectores(hijo, resultado);
        }
    }

    // ===================== TUBERÍAS MODULARES (kit por conectores) =====================
    // Cada celda resuelve su geometría según sus salidas: recta, curva, T o cruce. Las uniones
    // T/cruce se activan al asignar sus prefabs; así los tramos vecinos no quedan abiertos.

    /// <summary>
    /// Descompone un largo total en piezas de 5/2/1m (greedy, mismo criterio que el kit del
    /// documento: "7 = 5+2, 8 = 5+2+1"). Minimiza la cantidad de piezas.
    /// </summary>
    private List<float> DescomponerLongitudTuberia(float longitudTotal)
    {
        float[] piezas = { 5f, 2f, 1f };
        List<float> resultado = new List<float>();
        float restante = longitudTotal;
        foreach (float pieza in piezas)
        {
            while (restante >= pieza - 0.01f)
            {
                resultado.Add(pieza);
                restante -= pieza;
            }
        }
        // Los carriles laterales/intersecciones pueden dejar una fracción de metro. En vez de
        // descartarla (y abrir una rendija en la unión), se usa una pieza de 1m acortada al final.
        if (restante > 0.01f) resultado.Add(restante);
        return resultado;
    }

    private GameObject[] ArrayTuberiaParaLongitud(float longitud)
    {
        if (Mathf.Approximately(longitud, 5f)) return prefabsTuberiaRecta5m;
        if (Mathf.Approximately(longitud, 2f)) return prefabsTuberiaRecta2m;
        return prefabsTuberiaRecta1m;
    }

    private static bool HayPrefabTuberia(GameObject[] prefabs)
    {
        if (prefabs == null) return false;
        foreach (GameObject prefab in prefabs)
            if (prefab != null) return true;
        return false;
    }

    private static GameObject ElegirPrefabTuberia(GameObject[] prefabs)
    {
        int cantidad = 0;
        foreach (GameObject prefab in prefabs)
            if (prefab != null) cantidad++;
        if (cantidad == 0) return null;

        int elegido = Random.Range(0, cantidad);
        foreach (GameObject prefab in prefabs)
            if (prefab != null && elegido-- == 0) return prefab;
        return null;
    }

    private void InstanciarYRegistrarTuberia(Vector3Int celda, GameObject prefab, Vector3 pos, Quaternion rotacion, string nombre, float escalaLongitud = 1f)
    {
        if (prefab == null) return;
        GameObject go = Instantiate(prefab, pos, rotacion, transform);
        if (!Mathf.Approximately(escalaLongitud, 1f))
        {
            Vector3 escala = go.transform.localScale;
            go.transform.localScale = new Vector3(escala.x, escala.y, escala.z * escalaLongitud);
        }
        go.name = nombre;
        go.SetActive(false);
        RegistrarEnCelda(celda, go);
    }

    /// <summary>
    /// Instancia una cadena de piezas rectas desde "inicio" avanzando por "ejeDir" (eje X o Z,
    /// con signo), una detrás de otra, según la lista de largos ya decompuesta.
    /// </summary>
    private void InstanciarCadenaTuberiaRecta(Vector3Int celda, Vector3 inicio, Vector3Int ejeDir, List<float> segmentos)
    {
        Vector3 eje = new Vector3(ejeDir.x, 0, ejeDir.z);
        Quaternion rot = Quaternion.LookRotation(eje, Vector3.up);
        Vector3 cursor = inicio;
        foreach (float largo in segmentos)
        {
            GameObject[] candidatos = ArrayTuberiaParaLongitud(largo);
            if (HayPrefabTuberia(candidatos))
            {
                GameObject prefab = ElegirPrefabTuberia(candidatos);
                if (prefab != null)
                {
                    Vector3 pos = cursor + eje * (largo * 0.5f);
                    InstanciarYRegistrarTuberia(celda, prefab, pos, rot, prefab.name,
                        largo < 1f ? largo : 1f);
                }
            }
            cursor += eje * largo;
        }
    }

    /// <summary>¿Esta celda es hueca solo por un SACADO de pasillo (ensanche o techo alto), no por el pasillo base?</summary>
    private bool EsCeldaDeSacado(int x, int y, int z)
    {
        int s = macroSize;
        int mx = Mathf.FloorToInt((float)x / s), my = Mathf.FloorToInt((float)y / s), mz = Mathf.FloorToInt((float)z / s);
        int tipo = ObtenerTipoMacroChunk(mx, my, mz);
        if (!EsTipoPasilloConSacados(tipo)) return false;
        int lx = (x % s + s) % s, ly = (y % s + s) % s, lz = (z % s + s) % s;
        if (ly == 1 && PasilloBaseHueco(tipo, lx, lz)) return false;
        return EsSacadoPasillo(tipo, mx, my, mz, lx, ly, lz);
    }

    /// <summary>
    /// ¿La tubería puede seguir hacia esta celda vecina? Es hueca y es pasillo de verdad: los
    /// ensanches no cuentan. Sin esto, un pasillo con un sacado al costado tenía 3 vecinos abiertos,
    /// dejaba de ser "tramo recto" y la tubería se cortaba justo ahí, con un tapón de cada lado.
    /// </summary>
    private bool EsCeldaBaseDeTuberia(int x, int y, int z)
    {
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        int lx = (x % macroSize + macroSize) % macroSize;
        int ly = (y % macroSize + macroSize) % macroSize;
        int lz = (z % macroSize + macroSize) % macroSize;
        if (ly != 1) return false;

        // Solo el trazado estructural del pasillo cuenta como conexión; huecos laterales o salas
        // abiertas no deben convertir una recta en una T falsa.
        switch (ObtenerTipoMacroChunk(mx, my, mz))
        {
            case 2: return lx == 2;
            case 3: return lz == 2;
            case 4: return (lx == 2 && lz >= 2) || (lz == 2 && lx >= 2);
            case 5: return lx == 2 || lz == 2;
            case 8: return lx == 2 || (lz == 2 && lx >= 2);
            default: return false;
        }
    }

    private bool VecinoDeTuberia(int x, int y, int z) =>
        EsPasilloInteractuable(x, y, z) && EsCeldaBaseDeTuberia(x, y, z);

    /// <summary>
    /// Tubería modular: detecta las salidas del pasillo y permite rectas (2 opuestas), curvas
    /// (2 en ángulo), uniones T (3, cuando hay prefab asignado) y cruces (4, cuando hay prefab).
    /// </summary>
    /// <summary>
    /// Predice si la celda (x,y,z) generaría tubería (sin instanciar nada) — misma elegibilidad
    /// y mismo roll de probabilidad que IntentarGenerarTuberiaModular. La usan: (1) la propia
    /// función para no duplicar el hash, y (2) cada extremo de un recorrido, para saber si el
    /// vecino continúa la tubería o si hay que taponar (ver TaponarSiHaceFalta).
    /// </summary>
    private bool HabraTuberiaEn(int x, int y, int z)
    {
        if (!EsPasilloInteractuable(x, y, z)) return false;
        if (!EsCeldaBaseDeTuberia(x, y, z)) return false;
        if (HabraCierreEn(x, y, z)) return false;

        bool nE = VecinoDeTuberia(x + 1, y, z);
        bool nW = VecinoDeTuberia(x - 1, y, z);
        bool nN = VecinoDeTuberia(x, y, z + 1);
        bool nS = VecinoDeTuberia(x, y, z - 1);
        int total = (nE ? 1 : 0) + (nW ? 1 : 0) + (nN ? 1 : 0) + (nS ? 1 : 0);
        if (total < 2 || total > 4) return false;
        int hash = semillaDelMundo + x * 28657 + y * 46471 + z * 15629;
        Random.State estadoViejo = Random.state;
        Random.InitState(hash);
        bool debeGenerar = Random.value <= probabilidadTuberia;
        Random.state = estadoViejo;
        return debeGenerar;
    }

    public enum EstadoDebugTuberia
    {
        NoEsPasillo,
        Ensanche,
        Cierre,
        PocasSalidas,
        SinFittingT,
        SinFittingCruce,
        Probabilidad,
        Genera
    }

    public struct DiagnosticoTuberia
    {
        public EstadoDebugTuberia estado;
        public bool este, oeste, norte, sur;
        public int salidas;
        public Vector3 centro;
        public Vector3 bordeEste, bordeOeste, bordeNorte, bordeSur;
    }

    /// <summary>
    /// Diagnóstico de la misma regla que usa el generador, para dibujar en Game qué celdas
    /// producirán tubería y dónde se corta la cadena.
    /// </summary>
    public DiagnosticoTuberia DiagnosticarTuberia(Vector3Int celda)
    {
        var d = new DiagnosticoTuberia { estado = EstadoDebugTuberia.NoEsPasillo };
        int x = celda.x, y = celda.y, z = celda.z;
        if (!EsPasilloInteractuable(x, y, z)) return d;
        if (!EsCeldaBaseDeTuberia(x, y, z))
        {
            d.estado = EstadoDebugTuberia.Ensanche;
            return d;
        }

        d.este = VecinoDeTuberia(x + 1, y, z);
        d.oeste = VecinoDeTuberia(x - 1, y, z);
        d.norte = VecinoDeTuberia(x, y, z + 1);
        d.sur = VecinoDeTuberia(x, y, z - 1);
        d.salidas = (d.este ? 1 : 0) + (d.oeste ? 1 : 0) + (d.norte ? 1 : 0) + (d.sur ? 1 : 0);

        int pisosEncima = PisosHuecosEncima(x, y, z);
        Vector3 centroCelda = CeldaACentroMundoPiso(celda) + Vector3.up * (alturaTuberia + pisosEncima * cellSize);
        float offsetX = OffsetTuberiaEnEje(x, y, z, ejeX: true);
        float offsetZ = OffsetTuberiaEnEje(x, y, z, ejeX: false);
        d.centro = CentroUnionTuberia(centroCelda, d.este || d.oeste, d.norte || d.sur, offsetX, offsetZ);
        d.bordeEste = BordeUnionTuberia(centroCelda, Vector3Int.right, offsetX, offsetZ, cellSize * 0.5f);
        d.bordeOeste = BordeUnionTuberia(centroCelda, Vector3Int.left, offsetX, offsetZ, cellSize * 0.5f);
        d.bordeNorte = BordeUnionTuberia(centroCelda, Vector3Int.forward, offsetX, offsetZ, cellSize * 0.5f);
        d.bordeSur = BordeUnionTuberia(centroCelda, Vector3Int.back, offsetX, offsetZ, cellSize * 0.5f);

        if (HabraCierreEn(x, y, z)) d.estado = EstadoDebugTuberia.Cierre;
        else if (d.salidas < 2) d.estado = EstadoDebugTuberia.PocasSalidas;
        else if (d.salidas == 3 && !HayPrefabTuberia(prefabsTuberiaT)) d.estado = EstadoDebugTuberia.SinFittingT;
        else if (d.salidas == 4 && !HayPrefabTuberia(prefabsTuberiaCruce)) d.estado = EstadoDebugTuberia.SinFittingCruce;
        else d.estado = HabraTuberiaEn(x, y, z)
            ? EstadoDebugTuberia.Genera
            : EstadoDebugTuberia.Probabilidad;

        return d;
    }

    // ===================== CARRILES DE TECHO =====================
    // El techo de un pasillo se reparte en 3 carriles a lo ancho: 0=izquierda, 1=centro,
    // 2=derecha. Cada sistema que cuelga algo del techo (tuberías, luces, y lo que venga) reclama
    // carril acá en vez de calcular su offset por su cuenta — así dejan de pisarse.
    //
    // ⚠️ TODO ESTO ES PURO POR SEMILLA, a propósito. La tentación es preguntar "¿qué hay ya
    // instanciado en esta celda?", pero NO SIRVE: las celdas se generan en orden arbitrario según
    // por dónde camina el jugador, y WorkerDescarga además las destruye y regenera. Un chequeo
    // contra objetos vivos daría un resultado distinto según el orden → el mismo seed generaría
    // mundos distintos y las cosas parpadearían entre visitas. Mismo patrón que el resto de
    // predictores del generador (HabraPasarelaEn, HabraCierreEn, HabraTuberiaEn).
    //
    // PRIORIDAD: la tubería reclama primero y la luz cede. No es arbitrario — la tubería es un
    // RECORRIDO CONTINUO entre celdas: si esquivara celda por celda quedaría en zigzag. La luz es
    // un objeto suelto por celda, se puede correr sin que se note.

    private const int CarrilesTecho = 3;

    /// <summary>Desplazamiento lateral (desde el centro del pasillo) del carril dado.</summary>
    private float OffsetLateralCarril(int carril)
    {
        float sep = Mathf.Min(separacionCarrilesTecho, cellSize * 0.5f - luzTechoMargenPared);
        return (carril - 1) * sep; // 0 → -sep, 1 → 0, 2 → +sep
    }

    /// <summary>
    /// Carril que usa la tubería que pasa por esta celda. El hash va sobre la coordenada
    /// PERPENDICULAR al recorrido (mismo truco que la altura de las pasarelas): así todas las
    /// celdas de una misma corrida sacan el mismo carril y la tubería sale derecha, no en zigzag.
    /// </summary>
    private int CarrilTuberiaEn(int x, int y, int z)
    {
        if (!tuberiaUsaCarrilAleatorio) return 1; // centro — comportamiento de siempre

        bool nE = VecinoDeTuberia(x + 1, y, z);
        bool nW = VecinoDeTuberia(x - 1, y, z);
        bool corridaEnX = nE && nW;
        return CarrilTuberiaEnEje(x, y, z, corridaEnX);
    }

    private int CarrilTuberiaEnEje(int x, int y, int z, bool ejeX)
    {
        if (!tuberiaUsaCarrilAleatorio) return 1;
        // Perpendicular: si corre en X, lo constante a lo largo es Z (y viceversa).
        int perpendicular = ejeX ? z : x;
        int hash = semillaDelMundo + perpendicular * 39119 + y * 71413;
        return ((hash % CarrilesTecho) + CarrilesTecho) % CarrilesTecho;
    }

    private float OffsetTuberiaEnEje(int x, int y, int z, bool ejeX)
    {
        return OffsetLateralCarril(CarrilTuberiaEnEje(x, y, z, ejeX));
    }

    /// <summary>
    /// Cruces y codos se sitúan en la intersección geométrica de los carriles X y Z.
    /// Así sus brazos llegan a rectas laterales aunque cada eje haya elegido otro carril.
    /// </summary>
    private Vector3 CentroUnionTuberia(Vector3 centroCelda, bool tieneX, bool tieneZ, float offsetX, float offsetZ)
    {
        if (tieneX && tieneZ) return centroCelda + Vector3.forward * offsetX + Vector3.right * offsetZ;
        if (tieneX) return centroCelda + Vector3.forward * offsetX;
        if (tieneZ) return centroCelda + Vector3.right * offsetZ;
        return centroCelda;
    }

    private static Vector3 BordeUnionTuberia(Vector3 centroCelda, Vector3Int direccion,
        float offsetX, float offsetZ, float medioLadoCelda)
    {
        Vector3 borde = centroCelda + new Vector3(direccion.x, 0f, direccion.z) * medioLadoCelda;
        return direccion.x != 0 ? borde + Vector3.forward * offsetX : borde + Vector3.right * offsetZ;
    }

    /// <summary>
    /// Qué carriles del techo ya están reclamados en esta celda por sistemas de mayor prioridad.
    /// Hoy solo la tubería; si mañana se agrega otra cosa que cuelgue del techo, se suma acá y
    /// todos los sistemas de abajo la respetan automáticamente.
    /// </summary>
    private bool[] CarrilesOcupadosTecho(int x, int y, int z)
    {
        bool[] ocupados = new bool[CarrilesTecho];

        if (HabraTuberiaEn(x, y, z))
            ocupados[CarrilTuberiaEn(x, y, z)] = true;

        return ocupados;
    }

    /// <summary>
    /// Si la celda vecina (nx,ny,nz) NO va a continuar la tubería (HabraTuberiaEn = false),
    /// tapa el extremo en "puntoBorde" con un prefab de Tapón — orientado hacia afuera, hacia
    /// donde el recorrido se corta. Así solo aparece en los extremos reales, nunca en el medio
    /// de un tramo donde sigue conectando con la celda de al lado.
    /// </summary>
    private void TaponarSiHaceFalta(Vector3Int celda, Vector3 puntoBorde, Vector3Int direccionHaciaFuera, int nx, int ny, int nz)
    {
        if (HabraTuberiaEn(nx, ny, nz)) return; // el vecino sigue el recorrido, no es un extremo

        GameObject[] candidatos = prefabsTuberiaTapon;
        if (!HayPrefabTuberia(candidatos)) return;

        GameObject prefab = ElegirPrefabTuberia(candidatos);
        if (prefab == null) return;
        Vector3 dirF = new Vector3(direccionHaciaFuera.x, 0, direccionHaciaFuera.z);
        Quaternion rot = Quaternion.LookRotation(dirF, Vector3.up);
        InstanciarYRegistrarTuberia(celda, prefab, puntoBorde, rot, prefab.name + "_tapon");
    }

    /// <summary>
    /// Cuántos pisos huecos tiene esta celda ENCIMA (0 = techo normal). Es lo que suben la tubería y
    /// las luces de techo en un sacado de techo alto, para colgar del techo real y no del viejo.
    /// </summary>
    private int PisosHuecosEncima(int x, int y, int z)
    {
        int n = 0;
        while (n < macroSize && IsCellEmpty(x, y + n + 1, z)) n++;
        return n;
    }

    /// <summary>
    /// Subida de tubería en el borde de una celda de techo alto: si el vecino también lleva tubería
    /// pero más abajo, las une con un tramo vertical y un codo en cada punta. Lo pone la celda ALTA.
    /// El tramo sube un poco adentro de la celda alta (medio codo), pegado al muro que queda sobre
    /// el vecino. `bordeAlto` es el extremo de la tubería de esta celda, ya a su altura.
    /// </summary>
    private void SubirTuberiaSiHaceFalta(Vector3Int celda, Vector3 bordeAlto, Vector3Int direccionHaciaFuera, int nx, int ny, int nz, int pisosPropios)
    {
        if (pisosPropios <= 0) return;
        if (!HabraTuberiaEn(nx, ny, nz)) return;
        int pisosVecino = PisosHuecosEncima(nx, ny, nz);
        if (pisosVecino >= pisosPropios) return; // misma altura, o la subida le toca al vecino

        Vector3 haciaFuera = new Vector3(direccionHaciaFuera.x, 0f, direccionHaciaFuera.z);
        Vector3 haciaDentro = -haciaFuera;
        GameObject[] curvas = prefabsTuberiaCurva90;
        bool hayCodo = HayPrefabTuberia(curvas);
        float medioCodo = hayCodo ? longitudCurvaTuberia * 0.5f : 0f;

        Vector3 arriba = bordeAlto + haciaDentro * medioCodo;
        Vector3 abajo = arriba - Vector3.up * ((pisosPropios - pisosVecino) * cellSize);

        // Tramo vertical entre los dos codos.
        float largo = Mathf.Max(0f, (arriba.y - abajo.y) - 2f * medioCodo);
        Quaternion rotVertical = Quaternion.LookRotation(Vector3.up, haciaDentro);
        Vector3 cursor = abajo + Vector3.up * medioCodo;
        foreach (float pieza in DescomponerLongitudTuberia(largo))
        {
            GameObject[] candidatos = ArrayTuberiaParaLongitud(pieza);
            if (HayPrefabTuberia(candidatos))
            {
                GameObject prefab = ElegirPrefabTuberia(candidatos);
                if (prefab != null)
                    InstanciarYRegistrarTuberia(celda, prefab, cursor + Vector3.up * (pieza * 0.5f), rotVertical,
                        prefab.name + "_subida", pieza < 1f ? pieza : 1f);
            }
            cursor += Vector3.up * pieza;
        }

        // Codos. El prefab une su +X con su +Z (esquina NE a yaw 0): se gira para que una pata
        // quede vertical y la otra horizontal.
        if (!hayCodo) return; // sin fitting, los tramos rectos ya llegan hasta el mismo punto
        Quaternion ajuste = Quaternion.Euler(0f, yawBaseTuberiaCurva, 0f);

        // Abajo: viene del vecino (horizontal, hacia afuera) y dobla hacia ARRIBA.
        GameObject codoAbajo = ElegirPrefabTuberia(curvas);
        if (codoAbajo == null) return;
        Quaternion rotAbajo = Quaternion.LookRotation(haciaFuera, Vector3.Cross(haciaFuera, Vector3.up)) * ajuste;
        InstanciarYRegistrarTuberia(celda, codoAbajo, abajo, rotAbajo, codoAbajo.name + "_codo_subida");

        // Arriba: llega desde ABAJO y dobla hacia adentro de la celda alta.
        GameObject codoArriba = ElegirPrefabTuberia(curvas);
        if (codoArriba == null) return;
        Quaternion rotArriba = Quaternion.LookRotation(haciaDentro, Vector3.Cross(haciaDentro, Vector3.down)) * ajuste;
        InstanciarYRegistrarTuberia(celda, codoArriba, arriba, rotArriba, codoArriba.name + "_codo_subida");
    }

    /// <summary>Conecta un brazo recto al fitting central y resuelve tapón/subida en el borde de celda.</summary>
    private void InstanciarBrazoUnionTuberia(Vector3Int celda, Vector3 centroCelda, Vector3 centroUnion,
        Vector3Int direccion, int x, int y, int z, int pisosEncima, float offsetX, float offsetZ, float largoFitting)
    {
        Vector3 dir = new Vector3(direccion.x, 0f, direccion.z);
        Vector3 borde = BordeUnionTuberia(centroCelda, direccion, offsetX, offsetZ, cellSize * 0.5f);
        float largoRecto = Mathf.Max(0f, Vector3.Dot(centroUnion - borde, -dir) - largoFitting * 0.5f);
        InstanciarCadenaTuberiaRecta(celda, borde, -direccion, DescomponerLongitudTuberia(largoRecto));

        int nx = x + direccion.x;
        int nz = z + direccion.z;
        TaponarSiHaceFalta(celda, borde, direccion, nx, y, nz);
        SubirTuberiaSiHaceFalta(celda, borde, direccion, nx, y, nz, pisosEncima);
    }

    private void IntentarGenerarTuberiaModular(Vector3Int celda, int x, int y, int z, Vector3 origin)
    {
        if (!HabraTuberiaEn(x, y, z)) return;

        bool nE = VecinoDeTuberia(x + 1, y, z);
        bool nW = VecinoDeTuberia(x - 1, y, z);
        bool nN = VecinoDeTuberia(x, y, z + 1);
        bool nS = VecinoDeTuberia(x, y, z - 1);

        Vector3 cellCenter = origin + new Vector3(
            x * cellSize + cellSize * 0.5f,
            y * cellSize + alturaTuberia,
            z * cellSize + cellSize * 0.5f
        );

        // Techo alto (sacado): la tubería corre colgada del techo REAL, no del viejo.
        int pisosEncima = PisosHuecosEncima(x, y, z);
        cellCenter.y += pisosEncima * cellSize;

        // El desplazamiento lateral sale del CARRIL que le tocó a esta corrida (ver
        // CarrilTuberiaEn) — es lo que después respetan las luces para no encimarse.
        float offsetCarril = OffsetLateralCarril(CarrilTuberiaEn(x, y, z));
        float offsetX = OffsetTuberiaEnEje(x, y, z, ejeX: true);
        float offsetZ = OffsetTuberiaEnEje(x, y, z, ejeX: false);

        int totalSalidas = (nE ? 1 : 0) + (nW ? 1 : 0) + (nN ? 1 : 0) + (nS ? 1 : 0);
        if (totalSalidas >= 3)
        {
            bool esT = totalSalidas == 3;
            GameObject[] prefabsUnion = esT ? prefabsTuberiaT : prefabsTuberiaCruce;
            GameObject prefabUnion = ElegirPrefabTuberia(prefabsUnion);

            Vector3Int[] salidas =
            {
                new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0),
                new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1)
            };
            bool[] abiertas = { nE, nW, nN, nS };
            Vector3 centroUnion = CentroUnionTuberia(cellCenter, nE || nW, nN || nS, offsetX, offsetZ);
            // Sin fitting, alargar brazos hasta el centro para que se toquen.
            // Con fitting, dejar el hueco para encajar sus conectores.
            float largoFitting = prefabUnion != null ? Mathf.Max(0f, longitudUnionTuberia) : 0f;
            for (int i = 0; i < salidas.Length; i++)
                if (abiertas[i])
                    InstanciarBrazoUnionTuberia(celda, cellCenter, centroUnion, salidas[i], x, y, z,
                        pisosEncima, offsetX, offsetZ, largoFitting);

            if (prefabUnion != null && esT)
            {
                // La T se modela con tres brazos abiertos (+X,+Z,-X) y el lado -Z cerrado.
                // Se gira para que el extremo cerrado coincida con la dirección ausente.
                float yaw = !nS ? 0f : (!nW ? 90f : (!nN ? 180f : 270f));
                InstanciarYRegistrarTuberia(celda, prefabUnion, centroUnion,
                    Quaternion.Euler(0f, yaw + yawBaseTuberiaT, 0f), prefabUnion.name + "_union_T");
            }
            else if (prefabUnion != null)
            {
                InstanciarYRegistrarTuberia(celda, prefabUnion, centroUnion, Quaternion.identity,
                    prefabUnion.name + "_union_cruce");
            }
            return;
        }

        if (nE && nW) // tramo recto en X
        {
            Vector3 lateral = new Vector3(0, 0, offsetCarril);
            Vector3 edgeOeste = cellCenter - new Vector3(cellSize * 0.5f, 0, 0) + lateral;
            Vector3 edgeEste = cellCenter + new Vector3(cellSize * 0.5f, 0, 0) + lateral;
            List<float> segmentos = DescomponerLongitudTuberia(cellSize);
            InstanciarCadenaTuberiaRecta(celda, edgeOeste, new Vector3Int(1, 0, 0), segmentos);

            TaponarSiHaceFalta(celda, edgeOeste, new Vector3Int(-1, 0, 0), x - 1, y, z);
            TaponarSiHaceFalta(celda, edgeEste, new Vector3Int(1, 0, 0), x + 1, y, z);
            SubirTuberiaSiHaceFalta(celda, edgeOeste, new Vector3Int(-1, 0, 0), x - 1, y, z, pisosEncima);
            SubirTuberiaSiHaceFalta(celda, edgeEste, new Vector3Int(1, 0, 0), x + 1, y, z, pisosEncima);
        }
        else if (nN && nS) // tramo recto en Z
        {
            Vector3 lateral = new Vector3(offsetCarril, 0, 0);
            Vector3 edgeSur = cellCenter - new Vector3(0, 0, cellSize * 0.5f) + lateral;
            Vector3 edgeNorte = cellCenter + new Vector3(0, 0, cellSize * 0.5f) + lateral;
            List<float> segmentos = DescomponerLongitudTuberia(cellSize);
            InstanciarCadenaTuberiaRecta(celda, edgeSur, new Vector3Int(0, 0, 1), segmentos);

            TaponarSiHaceFalta(celda, edgeSur, new Vector3Int(0, 0, -1), x, y, z - 1);
            TaponarSiHaceFalta(celda, edgeNorte, new Vector3Int(0, 0, 1), x, y, z + 1);
            SubirTuberiaSiHaceFalta(celda, edgeSur, new Vector3Int(0, 0, -1), x, y, z - 1, pisosEncima);
            SubirTuberiaSiHaceFalta(celda, edgeNorte, new Vector3Int(0, 0, 1), x, y, z + 1, pisosEncima);
        }
        else // esquina: 2 vecinos perpendiculares
        {
            GameObject[] curvas = prefabsTuberiaCurva90;
            GameObject prefabCurva = ElegirPrefabTuberia(curvas);
            float largoCodo = prefabCurva != null ? Mathf.Max(0f, longitudCurvaTuberia) : 0f;

            Vector3Int dirA = nE ? new Vector3Int(1, 0, 0) : new Vector3Int(-1, 0, 0);
            Vector3Int dirB = nN ? new Vector3Int(0, 0, 1) : new Vector3Int(0, 0, -1);

            Vector3 centroUnion = CentroUnionTuberia(cellCenter, true, true, offsetX, offsetZ);
            Vector3 edgeA = BordeUnionTuberia(cellCenter, dirA, offsetX, offsetZ, cellSize * 0.5f);
            Vector3 edgeB = BordeUnionTuberia(cellCenter, dirB, offsetX, offsetZ, cellSize * 0.5f);

            float largoA = Mathf.Max(0f, Vector3.Dot(centroUnion - edgeA, -new Vector3(dirA.x, 0f, dirA.z)) - largoCodo * 0.5f);
            float largoB = Mathf.Max(0f, Vector3.Dot(centroUnion - edgeB, -new Vector3(dirB.x, 0f, dirB.z)) - largoCodo * 0.5f);
            InstanciarCadenaTuberiaRecta(celda, edgeA, -dirA, DescomponerLongitudTuberia(largoA));
            InstanciarCadenaTuberiaRecta(celda, edgeB, -dirB, DescomponerLongitudTuberia(largoB));

            TaponarSiHaceFalta(celda, edgeA, dirA, x + dirA.x, y, z + dirA.z);
            TaponarSiHaceFalta(celda, edgeB, dirB, x + dirB.x, y, z + dirB.z);
            SubirTuberiaSiHaceFalta(celda, edgeA, dirA, x + dirA.x, y, z + dirA.z, pisosEncima);
            SubirTuberiaSiHaceFalta(celda, edgeB, dirB, x + dirB.x, y, z + dirB.z, pisosEncima);

            // Tabla de yaw cardinal (mismo criterio que Vértices Convexos, §5.5): prefab
            // modelado por defecto para la esquina NE.
            float yaw;
            if (nE && nN) yaw = 0f;
            else if (nE && nS) yaw = 90f;
            else if (nW && nS) yaw = 180f;
            else yaw = -90f; // nW && nN

            if (prefabCurva != null)
            {
                Quaternion rotCurva = Quaternion.Euler(0, yaw + yawBaseTuberiaCurva, 0);
                InstanciarYRegistrarTuberia(celda, prefabCurva, centroUnion, rotCurva, prefabCurva.name + "_curva");
            }
        }
    }

    /// <summary>
    /// Predice si la celda (x,y,z) generará un cierre/puerta interactiva, sin instanciarlo.
    /// Replica la decisión de <see cref="IntentarGenerarCierrePasillo"/> para que las pasarelas
    /// (que corren antes en el pipeline) puedan evitar cruzarse con las puertas.
    /// </summary>
    private bool HabraCierreEn(int x, int y, int z)
    {
        Vector3Int k = new Vector3Int(x, y, z);
        if (cacheCierre.TryGetValue(k, out bool cached)) return cached;
        bool habra = CalcularHabraCierre(x, y, z);
        cacheCierre[k] = habra;
        return habra;
    }

    private bool CalcularHabraCierre(int x, int y, int z)
    {
        // Delegado a la regla única de transición (misma función que usa la generación →
        // predictor y generador quedan sincronizados por construcción).
        return TransicionConPuerta(x, y, z, caraX: false) || TransicionConPuerta(x, y, z, caraX: true);
    }

    /// <summary>
    /// REGLA ÚNICA de los cierres/puertas: solo en CAMBIOS DE SECCIÓN. La cara Z- (o X-) de
    /// esta celda lleva puerta si: (1) es un límite de macro chunk (lz==0 / lx==0), (2) ambos
    /// lados son caminables (hay conexión real), (3) los dos chunks son de TIPO DISTINTO
    /// (recto→T, pasillo→vivienda, entrada a sala grande, etc. — dentro de la misma sección
    /// nunca hay puerta), y (4) pasa el roll determinista de probabilidadCierre. Las bocas al
    /// void (9) se excluyen: esas las maneja prefabsPuertaBocaVacio.
    /// </summary>
    private bool TransicionConPuerta(int x, int y, int z, bool caraX)
    {
        int ly = (y % macroSize + macroSize) % macroSize;
        if (ly != 1) return false;

        // (1) La cara debe cruzar un límite de macro chunk
        int lFace = caraX ? ((x % macroSize + macroSize) % macroSize)
                          : ((z % macroSize + macroSize) % macroSize);
        if (lFace != 0) return false;

        int nx = caraX ? x - 1 : x;
        int nz = caraX ? z : z - 1;

        // (2) Ambos lados caminables — la puerta va sobre una conexión real
        if (!IsCellEmpty(x, y, z) || !IsCellEmpty(nx, y, nz)) return false;

        // (3) Cambio de tipo entre los dos chunks (y ninguno es void)
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        int nmx = Mathf.FloorToInt((float)nx / macroSize);
        int nmz = Mathf.FloorToInt((float)nz / macroSize);
        int tipoA = ObtenerTipoMacroChunk(mx, my, mz);
        int tipoB = ObtenerTipoMacroChunk(nmx, my, nmz);
        if (tipoA == tipoB) return false;
        if (tipoA == 9 || tipoB == 9) return false;

        // (4) Roll determinista por cara
        int hashCierre = semillaDelMundo + x * 31456 + y * 78923 + z * 12789 + (caraX ? 7 : 913);
        Random.State estadoViejo = Random.state;
        Random.InitState(hashCierre);
        bool debeGenerar = Random.value <= probabilidadCierre;
        Random.state = estadoViejo;
        return debeGenerar;
    }

    private void IntentarGenerarCierrePasillo(Vector3Int celda, int x, int y, int z, int tipo, int lx, int ly, int lz, Vector3 origin)
    {
        // Solo a nivel de pasillos/salas
        if (ly != 1) return;

        // REGLA ÚNICA: puertas solo en CAMBIOS DE SECCIÓN (límite de chunk + tipos distintos
        // + conexión caminable + roll). Ver TransicionConPuerta — misma función que el predictor.
        bool puertaZ = TransicionConPuerta(x, y, z, caraX: false);
        bool puertaX = TransicionConPuerta(x, y, z, caraX: true);
        if (!puertaZ && !puertaX) return;

        Vector3 centerCell = origin + new Vector3(x * cellSize + (cellSize / 2f), y * cellSize + (cellSize / 2f), z * cellSize + (cellSize / 2f));

        // Helper function para instanciar cierres
        System.Action<Vector3, float> InstanciarCierre = (Vector3 pos, float yaw) =>
        {
            Quaternion rot = Quaternion.Euler(0, yaw, 0);
            if (prefabsCierrePasillo != null && prefabsCierrePasillo.Length > 0)
            {
                GameObject prefab = prefabsCierrePasillo[Random.Range(0, prefabsCierrePasillo.Length)];
                GameObject go = Instantiate(prefab, pos, rot, transform);
                go.name = prefab.name + "_cierre";
                go.SetActive(false);
                RegistrarEnCelda(celda, go);
            }
            else
            {
                GameObject placeholder = GameObject.CreatePrimitive(PrimitiveType.Cube);
                placeholder.transform.SetParent(transform);
                placeholder.transform.position = pos;
                placeholder.transform.rotation = rot;
                placeholder.transform.localScale = new Vector3(cellSize * 0.9f, cellSize * 0.9f, 0.2f);
                placeholder.name = "CierrePlaceholder_cierre";
                Renderer r = placeholder.GetComponent<Renderer>();
                if (r != null)
                {
                    Material mat = new Material(Shader.Find("Standard"));
                    mat.color = new Color(0.5f, 0.3f, 0.7f);
                    r.sharedMaterial = mat;
                }
                placeholder.SetActive(false);
                RegistrarEnCelda(celda, placeholder);
            }
        };

        // Puerta en la cara Z- (transición de sección hacia atrás)
        if (puertaZ)
        {
            Vector3 pos = centerCell + Vector3.back * (cellSize / 2f - cierreOffset);
            InstanciarCierre(pos, 180f);
        }
        // Puerta en la cara X- (transición de sección hacia la izquierda)
        if (puertaX)
        {
            Vector3 pos = centerCell + Vector3.left * (cellSize / 2f - cierreOffset);
            InstanciarCierre(pos, 270f);
        }
    }

    /// <param name="forzar">Saltea el roll de probabilidadParedExterior. Lo usa el casco de las
    /// Salas Colosales: una piel con agujeros al 18% no es un casco, se ve como parches.</param>
    private void InstanciarParedExterior(Vector3Int celda, Vector3 posBase, Vector3 dirExterior, int x, int y, int z, int faceSeed, int tipo, bool forzar = false)
    {
        if (prefabsParedExterior == null || prefabsParedExterior.Length == 0) return;

        // Si es adyacente a una esquina cóncava, usar el set "End" (paredes más angostas que no se solapan).
        // Si no hay prefabs End asignados, se salta (compatibilidad con setup anterior).
        bool esConcava = EsParedAdyacenteEsquinaConcava(x, y, z, dirExterior);

        // Esquina cóncava VERTICAL: la masa sólida que respalda la pared termina arriba o abajo
        // (ej. cara alta expuesta a Sala Grande/Abismo, borde superior de la mega-estructura).
        // La pared completa se solaparía con el trim del techo/piso → usar End girada 90°.
        // Prioridad: si ya es End horizontal, se respeta esa (no se combinan).
        bool esConcavaV = false;
        int signoLadoLargoV = 0;
        if (!esConcava)
        {
            bool actualVacioV = IsCellEmpty(x, y, z);
            int xsV = x, zsV = z;
            if (dirExterior == Vector3.left) xsV = actualVacioV ? x - 1 : x;
            else if (dirExterior == Vector3.right) xsV = actualVacioV ? x + 1 : x;
            else if (dirExterior == Vector3.back) zsV = actualVacioV ? z - 1 : z;
            else if (dirExterior == Vector3.forward) zsV = actualVacioV ? z + 1 : z;

            bool vacioArriba = IsCellEmpty(xsV, y + 1, zsV);
            bool vacioAbajo  = IsCellEmpty(xsV, y - 1, zsV);
            if (vacioArriba != vacioAbajo) // XOR: si termina en AMBOS lados es pared aislada de 1 celda → completa
            {
                esConcavaV = true;
                signoLadoLargoV = vacioArriba ? -1 : 1; // masa termina arriba → tramo largo hacia abajo
            }
        }

        bool usaEnd = esConcava || esConcavaV;
        if (usaEnd && (prefabsParedExteriorEnd == null || prefabsParedExteriorEnd.Length == 0))
        {
            return;
        }

        // Si esta cara toca un balcón (en esta celda o en la vecina que comparte la pared), no colocar
        // la pared End: el balcón ya abrió ese lado y la End cliparía con su baranda. Solo aplica a los
        // tramos cóncavos (End); los tramos rectos normales no chocan con balcones.
        if (usaEnd)
        {
            Vector3Int vecino = (faceSeed == 0) ? new Vector3Int(x - 1, y, z) : new Vector3Int(x, y, z - 1);
            if (DireccionBalcon(x, y, z) != Vector3Int.zero
                || DireccionBalcon(vecino.x, vecino.y, vecino.z) != Vector3Int.zero)
                return;
        }

        int hash = semillaDelMundo
                   + x * 91823
                   + y * 13441
                   + z * 44123
                   + faceSeed * 773
                   + Mathf.RoundToInt(paredExteriorOffset * 100f);

        Random.State estadoViejo = Random.state;
        Random.InitState(hash);

        bool debeGenerar = forzar || Random.value <= probabilidadParedExterior;
        if (!debeGenerar)
        {
            Random.state = estadoViejo;
            return;
        }

        // Elegir array según si es esquina cóncava (End, horizontal o vertical) o tramo recto (normal)
        GameObject[] arrayParedExt = usaEnd ? prefabsParedExteriorEnd : prefabsParedExterior;

        if (arrayParedExt == null || arrayParedExt.Length == 0)
        {
            Random.state = estadoViejo;
            return;
        }

        GameObject prefab = arrayParedExt[Random.Range(0, arrayParedExt.Length)];
        if (prefab == null)
        {
            Random.state = estadoViejo;
            return;
        }

        Vector3 pos = posBase + dirExterior.normalized * paredExteriorOffset;
        bool esEjeX = dirExterior == Vector3.left || dirExterior == Vector3.right;
        // La pared exterior mira hacia afuera usando la normal de la cara de la celda.
        Quaternion rot = Quaternion.LookRotation(dirExterior.normalized, Vector3.up);

        // Pared End: el prefab es una pared normal con un tramo removido (mismo pivote), así que va
        // EXACTAMENTE donde la pared completa — sin offsets. Solo se decide el ESPEJO: el hueco debe
        // apuntar hacia la esquina. Como el prefab es simétrico verticalmente, el espejo se logra con
        // un roll local de 180° (voltea izquierda-derecha; el volteo vertical no se nota).
        int signoLadoLargo = esConcava ? SignoLadoLargoPared(x, y, z, dirExterior) : 0;
        if (esConcava && signoLadoLargo != 0)
        {
            // End horizontal: espejo con roll 180° cuando la esquina cae del lado modelado.
            if (signoLadoLargo < 0) rot = rot * Quaternion.Euler(0f, 0f, 180f);
        }
        else if (esConcavaV && signoLadoLargoV != 0)
        {
            // End VERTICAL: mismo prefab girado 90° sobre su normal — el hueco lateral del modelo
            // pasa a apuntar arriba/abajo, hacia donde termina la masa. Como el panel es cuadrado
            // (cellSize×cellSize) el giro no cambia su huella.
            bool huecoArriba = signoLadoLargoV > 0;
            rot = rot * Quaternion.Euler(0f, 0f, huecoArriba ? 90f : -90f);
        }

        GameObject go = Instantiate(prefab, pos, rot, transform);
        go.name = prefab.name + "_externo";
        go.SetActive(false);
        RegistrarEnCelda(celda, go);

        // Pilares: para paredes End se restringen a la mitad del tramo largo (horizontal o vertical).
        InstanciarPilarParaParedExterior(celda, pos, hash, dirExterior, usaEnd, signoLadoLargo, signoLadoLargoV);
        // Aristas exteriores: pasillos rectos según su eje, y también L (4), + (5) y T (8) en
        // cualquier eje — sus tramos mezclan ambas orientaciones. Los checks internos de
        // continuidad de InstanciarAristasParaParedExterior evitan colocar en esquinas/quiebres.
        bool aristaValida = (tipo == 2 && esEjeX) || (tipo == 3 && !esEjeX)
                          || tipo == 4 || tipo == 5 || tipo == 8;
        if (generarAristasExteriores)
        {
            if (aristaValida && IsCellEmpty(x, y, z))
            {
                InstanciarAristasParaParedExterior(celda, pos, dirExterior, x, y, z);
            }
            else
            {
                // Verificar si la celda vacía (interior) pertenece a una sala (tipo 1) en nivel habitable (1 o 3)
                bool actualVacio = IsCellEmpty(x, y, z);
                int x_empty = actualVacio ? x : x - Mathf.RoundToInt(dirExterior.x);
                int y_empty = y;
                int z_empty = actualVacio ? z : z - Mathf.RoundToInt(dirExterior.z);

                int emx = Mathf.FloorToInt((float)x_empty / macroSize);
                int emy = Mathf.FloorToInt((float)y_empty / macroSize);
                int emz = Mathf.FloorToInt((float)z_empty / macroSize);

                int tipoEmpty = ObtenerTipoMacroChunk(emx, emy, emz);
                int ely = (y_empty % macroSize + macroSize) % macroSize;

                // Sala Chica: spawnear aristas en ambos pisos (ly=1 y ly=3) que son los niveles habitables.
                if (tipoEmpty == 1 && (ely == 1 || ely == 3) && !esConcava)
                {
                    float hs = cellSize * 0.5f;
                    Vector3 posTecho = pos + Vector3.up * hs;
                    InstanciarArista(celda, prefabsAristaExteriorTecho, posTecho, rot, "_techo");

                    Vector3 posPiso = pos - Vector3.up * hs;
                    InstanciarArista(celda, prefabsAristaExteriorPiso, posPiso, rot, "_piso");
                }
            }
        }


        Random.state = estadoViejo;
    }

    private void InstanciarPilarParaParedExterior(Vector3Int celda, Vector3 paredPos, int hash, Vector3 normalExterior, bool esEnd = false, int signoLadoLargo = 0, int signoLadoLargoV = 0)
    {
        if (prefabsPilaresParedExterior == null || prefabsPilaresParedExterior.Length == 0) return;

        // Base de ejes robusta para CUALQUIER normal (paredes: horizontal; techo/piso: vertical).
        // Con normal vertical, LookRotation(normal, up) degenera → usar forward como up-hint.
        Vector3 n = normalExterior.normalized;
        Vector3 upHint = Mathf.Abs(n.y) > 0.9f ? Vector3.forward : Vector3.up;
        Quaternion rot = Quaternion.LookRotation(n, upHint);
        // Ejes paralelos a la cara: para paredes, paralelo = horizontal y paraleloB = up (idéntico
        // al comportamiento original); para techo/piso ambos barren el plano XZ.
        Vector3 paralelo = Vector3.Cross(upHint, n).normalized;
        Vector3 paraleloB = Vector3.Cross(n, paralelo).normalized;

        // Entre 3 y 6 pilares repartidos al azar a lo ancho Y alto de la cara.
        // Paredes End (más cortas): solo 3 pilares, y solo en la mitad que apunta al tramo
        // largo del pasillo (lejos de la esquina), para que no queden desfasados de la pared.
        int cantidad = esEnd ? 3 : Random.Range(3, 7);
        float minH = -cellSize * 0.45f, maxH = cellSize * 0.45f;
        if (esEnd && signoLadoLargo != 0)
        {
            if (signoLadoLargo > 0) minH = 0f; // tramo largo hacia +paralelo → solo esa mitad
            else maxH = 0f;                    // tramo largo hacia -paralelo → solo esa mitad
        }
        // End vertical: restringir el reparto en el eje vertical de la cara (paraleloB = up en paredes)
        float minV = -cellSize * 0.45f, maxV = cellSize * 0.45f;
        if (esEnd && signoLadoLargoV != 0)
        {
            if (signoLadoLargoV > 0) minV = 0f; // tramo largo hacia arriba → solo mitad superior
            else maxV = 0f;                     // tramo largo hacia abajo → solo mitad inferior
        }

        for (int i = 0; i < cantidad; i++)
        {
            GameObject prefabPilar = prefabsPilaresParedExterior[Random.Range(0, prefabsPilaresParedExterior.Length)];
            if (prefabPilar == null) continue;

            float offsetH = Random.Range(minH, maxH); // a lo ancho (acotado si es End horizontal)
            float offsetV = Random.Range(minV, maxV); // a lo alto (acotado si es End vertical; 2do eje XZ en techo/piso)
            Vector3 posPilar = paredPos + paralelo * offsetH + paraleloB * offsetV;

            GameObject pilar = Instantiate(prefabPilar, posPilar, rot, transform);
            pilar.name = prefabPilar.name + "_soporte_externo";
            pilar.SetActive(false);
            RegistrarEnCelda(celda, pilar);
        }
    }

    private void InstanciarAristasParaParedExterior(Vector3Int celda, Vector3 paredPos, Vector3 dirExterior, int x, int y, int z, bool forzar = false)
    {
        // Si es esquina cóncava, usar set "End" (aristas más angostas). Si no hay End asignados, skip.
        bool esConcava = EsParedAdyacenteEsquinaConcava(x, y, z, dirExterior);
        if (esConcava)
        {
            bool hayTechoEnd = prefabsAristaExteriorTechoEnd != null && prefabsAristaExteriorTechoEnd.Length > 0;
            bool hayPisoEnd  = prefabsAristaExteriorPisoEnd  != null && prefabsAristaExteriorPisoEnd.Length > 0;
            if (!hayTechoEnd && !hayPisoEnd) return; // ningún End disponible
        }

        bool esEjeX = dirExterior == Vector3.left || dirExterior == Vector3.right;

        Quaternion rotArista = Quaternion.LookRotation(dirExterior.normalized, Vector3.up);

        Vector3Int nd = new Vector3Int(Mathf.RoundToInt(dirExterior.x), 0, Mathf.RoundToInt(dirExterior.z));

        if (!forzar)
        {
            // Detectar vecinos: si tiene cualquier vecino, no generar aristas
            bool paredArriba = IsCellEmpty(x, y + 1, z) != IsCellEmpty(x + nd.x, y + 1, z + nd.z);
            bool paredAbajo  = IsCellEmpty(x, y - 1, z) != IsCellEmpty(x + nd.x, y - 1, z + nd.z);
            Vector3Int perp  = esEjeX ? new Vector3Int(0, 0, 1) : new Vector3Int(1, 0, 0);
            bool paredIzq    = IsCellEmpty(x + perp.x, y, z + perp.z) != IsCellEmpty(x + perp.x + nd.x, y, z + perp.z + nd.z);
            bool paredDer    = IsCellEmpty(x - perp.x, y, z - perp.z) != IsCellEmpty(x - perp.x + nd.x, y, z - perp.z + nd.z);
            if (paredArriba || paredAbajo || paredIzq || paredDer) return;
        }

        // La arista de techo va en la CARA SUPERIOR de la pared exterior (+hs en Y),
        // la de piso en la CARA INFERIOR (-hs). Más el offset fino del inspector (relativo a la cara).
        float hs = cellSize * 0.5f;

        // Elegir array según si es esquina cóncava (End) o tramo recto (normal)
        GameObject[] arrayAristaTecho = esConcava ? prefabsAristaExteriorTechoEnd : prefabsAristaExteriorTecho;
        GameObject[] arrayAristaPiso  = esConcava ? prefabsAristaExteriorPisoEnd  : prefabsAristaExteriorPiso;

        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        int tipo = ObtenerTipoMacroChunk(mx, my, mz);



        // Las aristas rematan el BORDE del tubo: la de techo va solo si encima de la celda hueca hay
        // masa, y la de piso solo si la hay debajo. Si arriba o abajo el hueco sigue (un sacado de
        // techo alto, un apéndice apilado), ahí no hay borde: la pared continúa o se une a otra pieza,
        // y la arista quedaba cruzada en medio del muro o metida en la unión.
        int hx = x, hz = z;
        if (!IsCellEmpty(x, y, z)) { hx = x - nd.x; hz = z - nd.z; }
        bool bordeArriba = !IsCellEmpty(hx, y + 1, hz);
        bool bordeAbajo = !IsCellEmpty(hx, y - 1, hz);

        Vector3 posTecho = paredPos + Vector3.up * hs;
        if (bordeArriba) InstanciarArista(celda, arrayAristaTecho, posTecho, rotArista, "_techo");

        // Si esta cara es la apertura de un balcón, NO colocar la arista inferior:
        // la plataforma/baranda del balcón ocupa ese borde y la arista la atraviesa.
        // (La celda vacía del par puede ser la actual o la vecina, según desde qué lado se llamó.)
        int exB = x, ezB = z;
        if (!IsCellEmpty(x, y, z)) { exB = x - nd.x; ezB = z - nd.z; }
        bool balconEnCara = DireccionBalcon(exB, y, ezB) == nd;

        if (!balconEnCara && bordeAbajo)
        {
            Vector3 posPiso = paredPos - Vector3.up * hs;
            InstanciarArista(celda, arrayAristaPiso, posPiso, rotArista, "_piso");
        }
    }

    private void InstanciarArista(Vector3Int celda, GameObject[] prefabs, Vector3 pos, Quaternion rot, string sufijo)
    {
        if (prefabs == null || prefabs.Length == 0) return;
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        if (prefab == null) return;

        GameObject go = Instantiate(prefab, pos, rot, transform);
        go.name = prefab.name + sufijo;
        go.SetActive(false);
        RegistrarEnCelda(celda, go);
    }


    /// <summary>
    /// Spawnea 1-N luces colgando del techo de una celda del 3x3 de Sala Grande.
    /// La configuración (prefabs, rango de cantidad, offset) viene del RoomData de la sala.
    /// Cantidad y posiciones son deterministas por celda + semilla del mundo.
    /// </summary>
    private void GenerarLucesTechoSala(Vector3Int celda, int x, int y, int z, Vector3 origin, RoomData sala)
    {
        int hash = semillaDelMundo + x * 84621 + y * 49317 + z * 13267;
        Random.State prev = Random.state;
        Random.InitState(hash);

        int minC = Mathf.Max(0, sala.cantidadLuces.x);
        int maxC = Mathf.Max(minC, sala.cantidadLuces.y);
        int cantidad = Random.Range(minC, maxC + 1);

        float techoY = origin.y + (y + 1) * cellSize - sala.luzOffsetTecho;
        float baseX = origin.x + x * cellSize;
        float baseZ = origin.z + z * cellSize;

        for (int i = 0; i < cantidad; i++)
        {
            GameObject prefab = sala.prefabsLuces[Random.Range(0, sala.prefabsLuces.Length)];
            if (prefab == null) continue;

            // Posición dentro de la celda, con un margen para evitar pegarse a las paredes
            float lx = Random.Range(cellSize * 0.25f, cellSize * 0.75f);
            float lz = Random.Range(cellSize * 0.25f, cellSize * 0.75f);
            Vector3 pos = new Vector3(baseX + lx, techoY, baseZ + lz);

            GameObject go = Instantiate(prefab, pos, Quaternion.identity, transform);
            go.name = prefab.name + $"_luz_sala_{i}";
            go.SetActive(false);
            RegistrarEnCelda(celda, go);
        }

        Random.state = prev;
    }

    /// <param name="forzar">Saltea el roll de probabilidadPisoExterior (casco de Sala Colosal).</param>
    private void InstanciarPisoExterior(Vector3Int celda, Vector3 posBase, int x, int y, int z, bool forzar = false)
    {
        if (prefabsPisoExterior == null || prefabsPisoExterior.Length == 0) return;

        int hash = semillaDelMundo + x * 55291 + y * 33847 + z * 71923;
        Random.State estadoViejo = Random.state;
        Random.InitState(hash);

        if (!forzar && Random.value > probabilidadPisoExterior)
        {
            Random.state = estadoViejo;
            return;
        }

        GameObject prefab = prefabsPisoExterior[Random.Range(0, prefabsPisoExterior.Length)];
        if (prefab == null)
        {
            Random.state = estadoViejo;
            return;
        }

        Vector3 pos = posBase + Vector3.down * paredExteriorOffset;
        float rotY = Random.Range(0, 4) * 90f;
        GameObject go = Instantiate(prefab, pos, Quaternion.Euler(0, rotY, 0), transform);
        go.name = prefab.name + "_piso_externo";
        go.SetActive(false);
        RegistrarEnCelda(celda, go);

        // Pilares entre el piso del pasillo y la placa exterior (mismo prefab de pared, girado)
        if (pilaresEnTechoPisoExterior)
            InstanciarPilarParaParedExterior(celda, pos, hash, Vector3.down);

        Random.state = estadoViejo;
    }

    /// <param name="forzar">Saltea el roll de probabilidadTechoExterior (casco de Sala Colosal).</param>
    private void InstanciarTechoExterior(Vector3Int celda, Vector3 posBase, int x, int y, int z, bool forzar = false)
    {
        if (prefabsTechoExterior == null || prefabsTechoExterior.Length == 0) return;

        int hash = semillaDelMundo + x * 41879 + y * 92837 + z * 26431;
        Random.State estadoViejo = Random.state;
        Random.InitState(hash);

        if (!forzar && Random.value > probabilidadTechoExterior)
        {
            Random.state = estadoViejo;
            return;
        }

        GameObject prefab = prefabsTechoExterior[Random.Range(0, prefabsTechoExterior.Length)];
        if (prefab == null)
        {
            Random.state = estadoViejo;
            return;
        }

        Vector3 pos = posBase + Vector3.up * paredExteriorOffset;
        float rotY = 0f;
        GameObject go = Instantiate(prefab, pos, Quaternion.Euler(0, rotY, 0), transform);
        go.name = prefab.name + "_techo_externo";
        go.SetActive(false);
        RegistrarEnCelda(celda, go);

        // Pilares entre el techo del pasillo y la placa exterior (mismo prefab de pared, girado)
        if (pilaresEnTechoPisoExterior)
            InstanciarPilarParaParedExterior(celda, pos, hash, Vector3.up);

        Random.state = estadoViejo;
    }

    // ---------- Diagnóstico de chunks (debug) ----------

    [Header("Diagnóstico de Chunks (debug)")]
    [Tooltip("Apuntá a una pieza (o volá hasta ella) y apretá esta tecla: la consola dice qué macro chunk es, de qué tipo, y POR QUÉ existe (isla, puente, cuartel, conectividad) más el tipo de sus 6 vecinos.")]
    public KeyCode teclaDiagnosticoChunk = KeyCode.F4;

    private void DiagnosticarChunkApuntado()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 10000f, ~0, QueryTriggerInteraction.Ignore))
        {
            // Un pelín adentro de la pieza, para no caer justo en el borde entre dos chunks.
            Vector3 dentro = hit.point + cam.transform.forward * 1f;
            string ruta = hit.collider.name;
            for (Transform t = hit.collider.transform.parent; t != null && t != transform; t = t.parent) ruta = t.name + "/" + ruta;
            Debug.Log($"[Chunk] APUNTADO a {hit.distance:F0} m · objeto '{ruta}' · celda {MundoACelda(dentro)}\n{DescribirChunk(MundoAMacroChunk(dentro))}");
        }
        else
        {
            Debug.Log($"[Chunk] El rayo no pegó en nada. Chunk DONDE ESTÁS:\n{DescribirChunk(MundoAMacroChunk(cam.transform.position))}");
        }
    }

    private static string NombreTipoChunk(int t)
    {
        switch (t)
        {
            case 1: return "1 cuartel";
            case 2: return "2 pasillo Z";
            case 3: return "3 pasillo X";
            case 4: return "4 pasillo L";
            case 5: return "5 cruce +";
            case 6: return "6 pozo";
            case 7: return "7 sala grande";
            case 8: return "8 cruce T";
            case 9: return "9 VACÍO";
            case 10: return "10 sala colosal";
            case 11: return "11 comunidad";
            default: return t.ToString();
        }
    }

    private string DescribirChunk(Vector3Int m)
    {
        var sb = new System.Text.StringBuilder();
        int tipo = ObtenerTipoMacroChunk(m.x, m.y, m.z);
        Vector3Int region = RegionDeChunk(m.x, m.y, m.z);
        Vector3Int centro = CentroIsla(region.x, region.y, region.z, out int radio, out int radioY, out bool esCaja);
        bool enIsla = EnIsla(m.x, m.y, m.z);
        int puente = TipoPuente(m.x, m.y, m.z);
        bool candidato = EsCandidatoEstructura(m);
        bool conectado = enIsla && ChunksConectadosDeIsla(region).Contains(m);

        sb.AppendLine($"  macro {m} · tipo {NombreTipoChunk(tipo)} · semilla {semillaDelMundo}");
        sb.AppendLine($"  región {region} · centro de isla {centro} · radio XZ {radio}, Y {radioY} · {(esCaja ? "caja" : "elipsoide")}{(EsIslaColosalDeChunk(m.x, m.y, m.z) ? " · COLOSAL" : "")}");
        sb.AppendLine($"  en isla: {enIsla} · puente: {puente} · columna-pozo en vacío: {EsColumnaPozoEnVacio(m.x, m.y, m.z)}");
        sb.AppendLine($"  cuartel forzado: {enIsla && EsChunkCuartelDeIsla(m.x, m.y, m.z)} · sala forzada: {enIsla && EsChunkSalaDeIsla(m.x, m.y, m.z)} · spawn forzado: {m == Vector3Int.zero}");
        sb.AppendLine($"  densidad {ObtenerDensidad(m.x, m.y, m.z):F3} (umbral vacío {umbralVacioIsla}) · candidato: {candidato} · conectado al esqueleto: {conectado} · toca vacío: {enIsla && ChunkTocaVoid(m.x, m.y, m.z)}");

        Vector3Int[] dirs = { Vector3Int.right, Vector3Int.left, Vector3Int.forward, Vector3Int.back, Vector3Int.up, Vector3Int.down };
        string[] nombres = { "+X", "-X", "+Z", "-Z", "arriba", "abajo" };
        sb.Append("  vecinos:");
        int lateralesConEstructura = 0;
        for (int i = 0; i < dirs.Length; i++)
        {
            Vector3Int n = m + dirs[i];
            int tn = ObtenerTipoMacroChunk(n.x, n.y, n.z);
            if (i < 4 && tn != 9) lateralesConEstructura++;
            sb.Append($" {nombres[i]}={NombreTipoChunk(tn)};");
        }
        sb.AppendLine();
        if (tipo != 9 && lateralesConEstructura == 0)
            sb.AppendLine("  ⚠️ SUELTO: no tiene ningún vecino lateral con estructura.");
        return sb.ToString();
    }

    [Tooltip("Debug: dibuja en la Scene el borde de cada celda cargada (y la del spawn en verde).")]
    public bool dibujarBordesCeldas = false;

    void OnDrawGizmos()
    {
        if (Application.isPlaying && dibujarBordesCeldas)
        {
            Vector3 origin = transform.position;
            foreach(Vector3Int celda in celdasActivas)
            {
                Vector3 cellCenter = origin + new Vector3(
                    celda.x * cellSize + (cellSize / 2f),
                    celda.y * cellSize + (cellSize / 2f),
                    celda.z * cellSize + (cellSize / 2f)
                );

                Gizmos.color = new Color(0.2f, 0.6f, 1f, 0.15f); 
                Gizmos.DrawWireCube(cellCenter, Vector3.one * cellSize);

                if (celda == celdaSpawn)
                {
                    Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
                    Gizmos.DrawCube(cellCenter, Vector3.one * (cellSize * 0.95f)); 
                }
            }
        }
    }

    /// <summary>
    /// Busca una sala (tipo 1) aleatoria dentro de un rango de macro chunks respecto a una posición del mundo,
    /// de manera determinista usando una semilla provista, y devuelve su nombre de sala y sus coordenadas formateadas.
    /// </summary>
    public bool ObtenerSalaAleatoriaDeterminista(Vector3 posicionCentro, float radioMetros, int semillaNota, out string nombreSala, out string coordsFormateadas)
    {
        nombreSala = "Zona Desconocida";
        coordsFormateadas = "0 / PISO 0 / 00";

        if (salasGrandesPosibles == null || salasGrandesPosibles.Length == 0) return false;

        // Convertir posición centro a coordenadas de macro chunk
        int centroMX = Mathf.FloorToInt(posicionCentro.x / (cellSize * macroSize));
        int centroMY = Mathf.FloorToInt(posicionCentro.y / (cellSize * macroSize));
        int centroMZ = Mathf.FloorToInt(posicionCentro.z / (cellSize * macroSize));

        int rangoMacro = Mathf.CeilToInt(radioMetros / (cellSize * macroSize));
        if (rangoMacro < 1) rangoMacro = 1;

        List<Vector3Int> macrosSala = new List<Vector3Int>();
        for (int mx = centroMX - rangoMacro; mx <= centroMX + rangoMacro; mx++)
        {
            for (int my = centroMY - rangoMacro; my <= centroMY + rangoMacro; my++)
            {
                for (int mz = centroMZ - rangoMacro; mz <= centroMZ + rangoMacro; mz++)
                {
                    // Si el generador considera que este macro chunk es una sala con RoomData
                    // (cuartel en Sala Chica o comunidad)
                    if (EsTipoConRoomData(ObtenerTipoMacroChunk(mx, my, mz)))
                    {
                        macrosSala.Add(new Vector3Int(mx, my, mz));
                    }
                }
            }
        }

        if (macrosSala.Count == 0) return false;

        // Inicializar estado aleatorio determinista
        Random.State prev = Random.state;
        Random.InitState(semillaNota);

        // Elegir una macro chunk de forma determinista
        Vector3Int elegido = macrosSala[Random.Range(0, macrosSala.Count)];

        // Obtener la sala asignada deterministamente
        RoomData dataSala = ObtenerRoomDataParaMacro(elegido.x, elegido.y, elegido.z);
        if (dataSala != null)
        {
            nombreSala = dataSala.nombreSala;
        }

        // Restaurar estado aleatorio anterior
        Random.state = prev;

        // Formatear coordenadas de la celda central de esa sala (lx=2, ly=1, lz=2)
        int cellX = elegido.x * macroSize + 2;
        int cellY = elegido.y * macroSize + 1;
        int cellZ = elegido.z * macroSize + 2;

        string parteX = cellX.ToString();
        // Usar formato de letra para X (copiado de CartelCoordenadas para coherencia)
        char letra = (char)('A' + Mathf.Abs(cellX) % 26);
        parteX = letra.ToString();

        string parteY = $"PISO {cellY}";
        string parteZ = cellZ.ToString("D2");

        coordsFormateadas = $"{parteX} / {parteY} / {parteZ}";
        return true;
    }

    private bool ObtenerCeldaDestinoMision(int semillaNota, out Vector3Int celdaDestino)
    {
        celdaDestino = Vector3Int.zero;
        if (salasGrandesPosibles == null || salasGrandesPosibles.Length == 0) return false;

        // Buscamos en un rango amplio de macro chunks alrededor del spawn (0,0,0)
        int rangoMacro = 15; 
        List<Vector3Int> macrosSala = new List<Vector3Int>();
        for (int mx = -rangoMacro; mx <= rangoMacro; mx++)
        {
            for (int my = -rangoMacro; my <= rangoMacro; my++)
            {
                for (int mz = -rangoMacro; mz <= rangoMacro; mz++)
                {
                    if (EsTipoConRoomData(ObtenerTipoMacroChunk(mx, my, mz)))
                    {
                        macrosSala.Add(new Vector3Int(mx, my, mz));
                    }
                }
            }
        }

        if (macrosSala.Count == 0) return false;

        Random.State prev = Random.state;
        Random.InitState(semillaNota);
        Vector3Int elegido = macrosSala[Random.Range(0, macrosSala.Count)];
        Random.state = prev;

        // Celda central de la sala (lx=2, ly=1, lz=2)
        celdaDestino = new Vector3Int(elegido.x * macroSize + 2, elegido.y * macroSize + 1, elegido.z * macroSize + 2);
        return true;
    }

    // ============================================================
    //  MISIONES ENCADENADAS (cadenas de notas)
    // ============================================================

    /// <summary>
    /// Registra la misión de una nota encadenada. La celda donde spawneó la nota es el punto
    /// inicial; el destino se calcula determinista por semilla a ~distanciaMisionCeldas en
    /// cualquier dirección, ajustado a la celda caminable (vacía con piso) más cercana.
    /// Idempotente por NotaData: si otra copia de la misma nota ya registró, se ignora.
    /// </summary>
    public void RegistrarMisionEncadenada(NotaData nota, Vector3Int celdaInicial)
    {
        if (nota == null || !nota.esMisionEncadenada) return;
        if (destinoPorNota.ContainsKey(nota)) return; // ya registrada por otra copia

        int hash = semillaDelMundo + nota.titulo.GetHashCode() * 31
                 + celdaInicial.x * 73856 + celdaInicial.y * 19349 + celdaInicial.z * 83492;
        Random.State prev = Random.state;
        Random.InitState(hash);
        float ang = Random.Range(0f, Mathf.PI * 2f);
        int dist = Mathf.Max(5, nota.distanciaMisionCeldas);
        int dx = Mathf.RoundToInt(Mathf.Cos(ang) * dist);
        int dz = Mathf.RoundToInt(Mathf.Sin(ang) * dist);
        int dy = Random.Range(-5, 6); // algo de variación vertical
        Random.state = prev;

        Vector3Int objetivo = celdaInicial + new Vector3Int(dx, dy, dz);

        // El objetivo probablemente cae en el vacío → ajustarlo a la isla de la región
        // del objetivo (siempre existe una) antes de buscar piso.
        {
            int cmx = Mathf.FloorToInt((float)objetivo.x / macroSize);
            int cmy = Mathf.FloorToInt((float)objetivo.y / macroSize);
            int cmz = Mathf.FloorToInt((float)objetivo.z / macroSize);
            Vector3Int regionObjetivo = RegionDeChunk(cmx, cmy, cmz);
            Vector3Int centro = CentroIsla(regionObjetivo.x, regionObjetivo.y, regionObjetivo.z, out _, out _);
            objetivo = new Vector3Int(centro.x * macroSize + 2, centro.y * macroSize + 1, centro.z * macroSize + 2);
        }

        Vector3Int destino = BuscarCeldaConPiso(objetivo, 15);
        destinoPorNota[nota] = destino;
        misionesEncadenadasPorCelda[destino] = nota;

        // Caso raro: la celda destino ya estaba generada (jugador ya pasó por ahí) → spawnear ya
        if (mundoChunks.ContainsKey(destino))
            SpawnRecompensaMision(destino, nota, celdasActivasSet.Contains(destino));
    }

    /// <summary>Celda destino de la misión de una nota (para que la UI muestre coordenadas).</summary>
    public bool ObtenerDestinoMision(NotaData nota, out Vector3Int destino)
    {
        if (nota != null && destinoPorNota.TryGetValue(nota, out destino)) return true;
        destino = Vector3Int.zero;
        return false;
    }

    /// <summary>
    /// Busca determinísticamente la celda caminable (vacía y con piso debajo) más cercana al
    /// objetivo, en cáscaras Chebyshev crecientes. Fallback: el objetivo mismo.
    /// </summary>
    private Vector3Int BuscarCeldaConPiso(Vector3Int objetivo, int radioMax)
    {
        for (int r = 0; r <= radioMax; r++)
        {
            for (int ox = -r; ox <= r; ox++)
                for (int oy = -r; oy <= r; oy++)
                    for (int oz = -r; oz <= r; oz++)
                    {
                        // Solo la cáscara del radio actual (el interior ya se revisó)
                        if (Mathf.Max(Mathf.Abs(ox), Mathf.Abs(oy), Mathf.Abs(oz)) != r) continue;

                        int cx = objetivo.x + ox, cy = objetivo.y + oy, cz = objetivo.z + oz;
                        if (IsCellEmpty(cx, cy, cz) && !IsCellEmpty(cx, cy - 1, cz))
                            return new Vector3Int(cx, cy, cz);
                    }
        }
        return objetivo; // sin piso cerca: la nota igual da las coordenadas (rapel mediante)
    }

    /// <summary>
    /// Spawnea la recompensa de una misión encadenada en su celda destino: cofre (si hay),
    /// materiales sueltos y la SIGUIENTE nota de la cadena (que al activarse registra su
    /// propia misión → la cadena continúa sola). Determinista por semilla+celda.
    /// </summary>
    private void SpawnRecompensaMision(Vector3Int celda, NotaData nota, bool activar)
    {
        if (!mundoChunks.ContainsKey(celda)) return;

        Vector3 origin = transform.position;
        Vector3 basePos = origin + new Vector3(
            celda.x * cellSize + cellSize / 2f,
            celda.y * cellSize + 0.15f,
            celda.z * cellSize + cellSize / 2f);

        int hash = semillaDelMundo + celda.x * 52361 + celda.y * 88301 + celda.z * 15683;
        Random.State prev = Random.state;
        Random.InitState(hash);

        // 1. Cofre
        if (nota.prefabCofre != null)
        {
            GameObject cofre = Instantiate(nota.prefabCofre, basePos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            cofre.SetActive(activar);
            RegistrarEnCelda(celda, cofre);
        }

        // 2. Materiales sueltos alrededor
        if (nota.materialesRecompensa != null && nota.materialesRecompensa.Length > 0)
        {
            int cant = Random.Range(nota.cantidadMateriales.x, nota.cantidadMateriales.y + 1);
            for (int i = 0; i < cant; i++)
            {
                GameObject prefabMat = nota.materialesRecompensa[Random.Range(0, nota.materialesRecompensa.Length)];
                if (prefabMat == null) continue;
                float a = Random.Range(0f, Mathf.PI * 2f);
                float radio = Random.Range(0.8f, 2.2f);
                Vector3 pos = basePos + new Vector3(Mathf.Cos(a) * radio, 0.3f, Mathf.Sin(a) * radio);
                GameObject mat = Instantiate(prefabMat, pos, Quaternion.Euler(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f)), transform);
                mat.SetActive(activar);
                RegistrarEnCelda(celda, mat);
            }
        }

        // 3. Siguiente nota de la cadena
        if (nota.notaSiguiente != null && nota.prefabNotaFisica != null)
        {
            Vector3 posNota = basePos + new Vector3(0.6f, 1.0f, 0.6f); // cae con física junto al cofre
            GameObject goNota = Instantiate(nota.prefabNotaFisica, posNota, Quaternion.Euler(0f, Random.Range(0f, 360f), 90f), transform);
            NotaMundo nm = goNota.GetComponent<NotaMundo>();
            if (nm != null) nm.data = nota.notaSiguiente;
            goNota.SetActive(activar);
            RegistrarEnCelda(celda, goNota);
        }

        Random.state = prev;
    }

    // ============================================================
    //  MODO BLAME! — ISLAS + PUENTES
    // ============================================================

    /// <summary>
    /// Centro (en macro chunks) de la isla de una región, con su radio y forma.
    /// Cada región de periodoIslas³ chunks tiene SIEMPRE una isla, jitteada en X/Z con margen
    /// para quedar contenida (así EnIsla solo chequea la región propia). En Y la isla apoya su
    /// base en el nivel inferior de la región (cy = ry*p + radio) → los puentes, que corren en
    /// my = ry*p, siempre tocan la base de cada isla sin importar su radio.
    /// La región (0,0,0) es especial: isla caja de radio máximo centrada sobre el chunk de
    /// spawn (0,0,0 queda en su cara inferior, al nivel de los puentes).
    /// </summary>
    private Vector3Int CentroIsla(int rx, int ry, int rz, out int radio, out bool esCaja)
    {
        return CentroIsla(rx, ry, rz, out radio, out _, out esCaja);
    }

    /// <summary>
    /// Igual, con el radio VERTICAL aparte (radioY): las islas pueden ser más altas que anchas.
    /// La isla ocupa ry*pY .. ry*pY + 2*radioY en Y, así que con radioY ≤ (pY-2)/2 siempre queda
    /// al menos un chunk de vacío hasta la capa de arriba.
    ///
    /// Con islasApiladas, el X/Z del centro sale de un hash SIN ry y con el margen del radio
    /// máximo: todas las islas de una columna de regiones caen exactamente una encima de otra,
    /// sea cual sea el radio que le toque a cada una.
    /// </summary>
    private Vector3Int CentroIsla(int rx, int ry, int rz, out int radio, out int radioY, out bool esCaja)
    {
        int p = Mathf.Max(3, periodoIslas);
        int pY = PeriodoVertical;
        int rMax = Mathf.Min(radioIslaChunks.y, (p - 1) / 2 - 1);
        rMax = Mathf.Max(1, rMax);
        int rYMax = Mathf.Max(1, Mathf.Min(radioVerticalIslaChunks.y, (pY - 2) / 2));
        int rYMin = Mathf.Clamp(radioVerticalIslaChunks.x, 1, rYMax);

        // La columna de la isla del spawn: X/Z fijos en 0 (el chunk de spawn queda en la cara
        // inferior de su isla). Con islasApiladas, toda la columna (0, *, 0) los comparte.
        bool columnaSpawn = rx == 0 && rz == 0 && (ry == 0 || islasApiladas);

        if (rx == 0 && ry == 0 && rz == 0)
        {
            radio = rMax;
            radioY = rYMax;
            esCaja = true;
            return new Vector3Int(0, rYMax, 0); // spawn (0,0,0) en la cara inferior
        }

        int hash = semillaDelMundo + rx * 68111 + ry * 24851 + rz * 47657;
        Random.State prev = Random.state;
        Random.InitState(hash);
        radio = Random.Range(Mathf.Min(radioIslaChunks.x, rMax), rMax + 1);
        radioY = Random.Range(rYMin, rYMax + 1);
        esCaja = Random.value < 0.5f;
        // Las salas colosales van siempre en CAJA y al radio máximo: una nave rectangular limpia
        // y lo más grande que permita el período. En esfera quedaría un hueco abombado con la
        // cáscara escalonada, y con radio chico dejaría de ser "colosal".
        if (IslaEsColosal(rx, ry, rz)) { esCaja = true; radio = rMax; radioY = rYMax; }

        int cx, cz;
        if (columnaSpawn)
        {
            cx = 0;
            cz = 0;
        }
        else if (islasApiladas)
        {
            // Hash por COLUMNA (sin ry) y margen del radio máximo: mismo X/Z en todas las capas.
            Random.InitState(semillaDelMundo + rx * 68111 + rz * 47657 + 911);
            int margen = rMax + 1;
            cx = rx * p + Random.Range(margen, p - margen + 1);
            cz = rz * p + Random.Range(margen, p - margen + 1);
        }
        else
        {
            int margen = radio + 1;
            cx = rx * p + Random.Range(margen, p - margen + 1);
            cz = rz * p + Random.Range(margen, p - margen + 1);
        }
        Random.state = prev;

        return new Vector3Int(cx, ry * pY + radioY, cz);
    }

    /// <summary>
    /// ¿El lado VACÍO de esta cara pertenece al VOID (tipo 9)? En modo islas, esas caras NO
    /// generan pared alguna (ni interior, ni exterior, ni aristas): el vacío queda abierto y
    /// la estructura se muestra tal cual — sin paredes contenedoras que encapsulen nada.
    /// Las estructuras conservan su piel propia (sus caras dan a pasillos/salas, no al void).
    /// </summary>
    // Direcciones horizontales en orden HORARIO visto desde arriba: girar el prefab +90° en Y lleva
    // cada dirección a la siguiente (+Z → +X → -Z → -X). Es lo que permite girar una máscara de
    // paredes con un simple corrimiento de bits.
    private static readonly Vector3Int[] DireccionesPozo =
    {
        new Vector3Int(0, 0, 1),   // bit 0: +Z
        new Vector3Int(1, 0, 0),   // bit 1: +X
        new Vector3Int(0, 0, -1),  // bit 2: -Z
        new Vector3Int(-1, 0, 0),  // bit 3: -X
    };

    /// <summary>
    /// Elige el objeto del pozo según qué lados de la celda tienen pared, y calcula el giro para
    /// que las piezas sujetas del prefab queden contra paredes que existen. Llamar DENTRO del bloque
    /// con el Random ya sembrado por celda: los sorteos son deterministas por semilla.
    ///
    /// Hay pared de un lado cuando la celda vecina es sólida y la cara no da al vacío — el mismo
    /// criterio con el que se instancian las paredes. Devuelve false si no hay variante para este
    /// caso (lista vacía, o la celda no tiene ninguna pared): el que llama cae al genérico.
    /// </summary>
    private bool TryElegirPozoSegunParedes(int x, int y, int z, out GameObject prefab, out float yaw)
    {
        prefab = null;
        yaw = 0f;

        int mascara = 0;
        for (int d = 0; d < 4; d++)
        {
            Vector3Int v = DireccionesPozo[d];
            int nx = x + v.x, nz = z + v.z;
            bool hayPared = !IsCellEmpty(nx, y, nz) && !CaraDaAlVacio(true, x, y, z, nx, y, nz);
            if (hayPared) mascara |= 1 << d;
        }

        if (mascara == 0) return false; // 0 paredes: no hay de dónde sujetar nada

        // Cada prefab declara sus paredes con marcadores ParedPozo (los que no tienen son genéricos y
        // no entran acá). Primero se buscan los que, girados de a 90°, calzan EXACTO con las paredes
        // reales. Si no hay ninguno, RESPALDO: los que necesitan un subconjunto de esas paredes —
        // todas sus paredes existen, así que nada queda flotando; solo sobra muro sin usar. Entre
        // esos se prefieren los que usan MÁS paredes (los que mejor llenan la celda).
        var candidatos = new List<(GameObject prefab, int giro)>();
        AgregarCandidatosPozo(prefabsCentroPozo, mascara, candidatos, exacto: true);
        if (candidatos.Count == 0)
            AgregarCandidatosPozo(prefabsCentroPozo, mascara, candidatos, exacto: false);
        if (candidatos.Count == 0) return false;

        var elegido = candidatos[Random.Range(0, candidatos.Count)];
        prefab = elegido.prefab;
        yaw = elegido.giro * 90f;

        if (logPozoParedes)
        {
            Debug.Log($"[Pozo] celda ({x},{y},{z}) · paredes REALES: {NombresLados(mascara)} " +
                      $"(vecinos: +Z {(IsCellEmpty(x, y, z + 1) ? "hueco" : "sólido")}, +X {(IsCellEmpty(x + 1, y, z) ? "hueco" : "sólido")}, " +
                      $"-Z {(IsCellEmpty(x, y, z - 1) ? "hueco" : "sólido")}, -X {(IsCellEmpty(x - 1, y, z) ? "hueco" : "sólido")}) · " +
                      $"prefab '{prefab.name}' declara {NombresLados(MascaraParedesDePrefab(prefab))} · giro {yaw:0}°");
        }
        return true;
    }

    private static string NombresLados(int mascara)
    {
        string[] n = { "+Z", "+X", "-Z", "-X" };
        var partes = new List<string>();
        for (int d = 0; d < 4; d++) if ((mascara & (1 << d)) != 0) partes.Add(n[d]);
        return partes.Count == 0 ? "ninguna" : string.Join(",", partes);
    }

    // Máscara de paredes de cada prefab de pozo, leída de sus marcadores. Cacheada: los prefabs no
    // cambian en Play, y recorrer sus hijos en cada celda sería trabajo tirado.
    private readonly Dictionary<GameObject, int> cacheMascaraPozo = new Dictionary<GameObject, int>();

    /// <summary>
    /// Qué lados del prefab tienen pared, en espacio LOCAL del prefab (bits como DireccionesPozo).
    /// Sale de los marcadores ParedPozo: cada uno aporta el lado de su eje dominante. Sin
    /// marcadores, devuelve 0: el prefab es GENÉRICO.
    /// </summary>
    private int MascaraParedesDePrefab(GameObject prefab)
    {
        if (cacheMascaraPozo.TryGetValue(prefab, out int cached)) return cached;

        int mascara = 0;
        ParedPozo[] marcadores = prefab.GetComponentsInChildren<ParedPozo>(true);
        Transform raiz = prefab.transform;
        foreach (ParedPozo m in marcadores)
        {
            Vector3 local = raiz.InverseTransformPoint(m.transform.position);
            if (Mathf.Abs(local.x) < 0.01f && Mathf.Abs(local.z) < 0.01f)
            {
                Debug.LogWarning($"[Pozo] El marcador '{m.name}' de '{prefab.name}' está en el centro: no se sabe a qué lado apunta. Corrélo hacia su pared.");
                continue;
            }
            int bit = Mathf.Abs(local.z) >= Mathf.Abs(local.x)
                ? (local.z > 0f ? 0 : 2)   // +Z / -Z
                : (local.x > 0f ? 1 : 3);  // +X / -X
            mascara |= 1 << bit;
        }
        // Sin marcadores → 0 = prefab GENÉRICO: va en cualquier pozo, con giro al azar.

        if (logPozoParedes)
        {
            var sb = new System.Text.StringBuilder();
            foreach (ParedPozo m in marcadores)
                sb.Append($" '{m.name}' local {raiz.InverseTransformPoint(m.transform.position):F1};");
            Debug.Log($"[Pozo] prefab '{prefab.name}': {marcadores.Length} marcador(es) →{sb} " +
                      $"= {NombresLados(mascara)}. Raíz del prefab con rotación {raiz.localEulerAngles:F0}.");
        }

        cacheMascaraPozo[prefab] = mascara;
        return mascara;
    }

    private void AgregarCandidatosPozo(GameObject[] lista, int mascaraReal,
                                       List<(GameObject prefab, int giro)> candidatos, bool exacto)
    {
        if (lista == null) return;
        int mejorCantidad = 0; // solo para el modo subconjunto: cuántas paredes usa el mejor
        foreach (GameObject p in lista)
        {
            if (p == null) continue;
            int patron = MascaraParedesDePrefab(p);
            if (patron == 0) continue; // genérico: no compite acá, se usa solo como respaldo
            int cantidad = ContarParedes(patron);
            // Girar +90° en Y lleva cada lado al siguiente en orden horario (+Z→+X→-Z→-X), que en la
            // máscara es un corrimiento circular de un bit. Con patrones simétricos calza más de un
            // giro: entran todos y se sortea, así hay variedad.
            for (int k = 0; k < 4; k++)
            {
                int girado = ((patron << k) | (patron >> (4 - k))) & 0b1111;
                bool calza = exacto
                    ? girado == mascaraReal
                    : (girado & ~mascaraReal) == 0; // todas sus paredes existen en la celda
                if (!calza) continue;

                if (!exacto)
                {
                    if (cantidad < mejorCantidad) continue;
                    if (cantidad > mejorCantidad) { candidatos.Clear(); mejorCantidad = cantidad; }
                }
                candidatos.Add((p, k));
            }
        }
    }

    private static int ContarParedes(int mascara)
    {
        int n = 0;
        for (int d = 0; d < 4; d++) if ((mascara & (1 << d)) != 0) n++;
        return n;
    }

    private bool CaraDaAlVacio(bool actualVacia, int x, int y, int z, int nx, int ny, int nz)
    {
        // La sala colosal NO tiene casco: hacia el vacío del mundo no se genera nada, igual que
        // cualquier otra estructura (se sacó a pedido; era la "muralla gigante" de afuera).
        int ex = actualVacia ? x : nx;
        int ey = actualVacia ? y : ny;
        int ez = actualVacia ? z : nz;
        return ObtenerTipoMacroChunk(
            Mathf.FloorToInt((float)ex / macroSize),
            Mathf.FloorToInt((float)ey / macroSize),
            Mathf.FloorToInt((float)ez / macroSize)) == 9;
    }

    // ===================== NODOS COLGANTES (PASARELAS DENTRO DE LA ISLA) =====================

    /// <summary>Una rama del nodo: de su centro a una celda pisable de la isla (o cortada a medio camino).</summary>
    public struct RamaNodo
    {
        public Vector3Int fin;      // celda de llegada (pisable) o, si está rota, la última celda de la rama
        public Vector3Int dir;      // dirección lateral desde el nodo
        public int largo;           // celdas en horizontal desde el nodo
        public bool rota;           // true = se corta en el aire (los años, se cayó...)
        public bool zigzag;         // (sin uso por ahora: falta la pieza vertical)
        public List<PasoRama> pasos; // las piezas de la rama, celda por celda (sin la llegada)
    }

    /// <summary>Una pieza de una rama: recta, rampa (sube o baja 1 celda) o descanso (donde gira).</summary>
    public struct PasoRama
    {
        public Vector3Int celda;    // para la rampa, la celda de ABAJO (su base)
        public Vector3Int dir;      // hacia dónde avanza
        public int tipo;            // 0 = recta, 1 = rampa, 2 = descanso
        public bool sube;           // rampa: true = sube al avanzar
        public int alturaLlegada;   // altura (en celdas) del piso al salir de esta pieza
    }

    /// <summary>
    /// Un nodo colgante: un punto en el AIRE de la isla del que salen pasarelas hacia distintas
    /// partes de la misma isla. Es un atajo: siempre tiene al menos `minRamasNodo` ramas completas
    /// que llegan a chunks distintos, así que se puede usar de verdad. Las ramas rotas son extra.
    /// </summary>
    public class NodoIsla
    {
        public Vector3Int centro;
        public List<RamaNodo> ramas = new List<RamaNodo>();
        public int completas;
        public int caminoCeldas;    // lo que costaría unir sus puntas caminando (el mejor par)
    }

    /// <summary>Región (isla) que contiene una posición de mundo.</summary>
    public Vector3Int RegionDeMundo(Vector3 pos)
    {
        Vector3Int m = MundoAMacroChunk(pos);
        return RegionDeChunk(m.x, m.y, m.z);
    }

    private int TipoChunkDeCelda(Vector3Int c)
        => ObtenerTipoMacroChunk(Mathf.FloorToInt((float)c.x / macroSize),
                                 Mathf.FloorToInt((float)c.y / macroSize),
                                 Mathf.FloorToInt((float)c.z / macroSize));

    /// <summary>Celda hueca de una estructura, con piso debajo: un lugar donde se puede pararse.</summary>
    private bool EsCeldaPisable(Vector3Int c)
    {
        int t = TipoChunkDeCelda(c);
        if (t == 9 || t == 10) return false;
        return IsCellEmpty(c.x, c.y, c.z) && !IsCellEmpty(c.x, c.y - 1, c.z);
    }

    /// <summary>
    /// Distancia aproximada (en chunks) entre dos chunks caminando por la isla: sube por el árbol
    /// del BFS (padreEnIsla) hasta la columna-pozo y, si llegan a niveles distintos de la columna,
    /// suma la subida por el pozo. Cota por arriba del camino real: alcanza para decidir si el
    /// nodo es un atajo.
    /// </summary>
    private int DistanciaEnIslaChunks(Vector3Int a, Vector3Int b)
    {
        var distA = new Dictionary<Vector3Int, int>();
        Vector3Int c = a; int d = 0;
        distA[c] = 0;
        while (padreEnIsla.TryGetValue(c, out Vector3Int p) && d < 400) { c = p; d++; distA[c] = d; }
        Vector3Int raizA = c; int dRaizA = d;

        c = b; d = 0;
        while (true)
        {
            if (distA.TryGetValue(c, out int da)) return da + d;
            if (!padreEnIsla.TryGetValue(c, out Vector3Int p) || d >= 400) break;
            c = p; d++;
        }
        return dRaizA + d + Mathf.Abs(raizA.y - c.y);
    }

    private static readonly Vector3Int[] DirsLaterales = { new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0), new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) };

    /// <summary>Por qué la isla tiene los nodos que tiene (contadores del último cálculo).</summary>

    /// <summary>
    /// Nodos colgantes de la isla (determinista por semilla, cacheado). Reglas:
    ///  · El centro es una celda de AIRE de la isla (chunk vacío, tipo 9) a altura de pasillo.
    ///  · De ahí sale una rama recta por cada dirección lateral; llega a la primera celda pisable
    ///    de una estructura de la isla (a la misma altura o hasta desnivelMaxPuenteCeldas
    ///    arriba/abajo: el tramo final puede ir en diagonal o vertical). Si en el camino choca con
    ///    el interior de algo, esa rama no existe.
    ///  · Hacen falta al menos minRamasNodo ramas completas, a chunks distintos, y que sea un
    ///    ATAJO (caminar entre dos de sus puntas cuesta factorAtajoPuente veces más que cruzar).
    ///  · Las direcciones que no llegan a nada pueden quedar como rama ROTA (probabilidadRamaRota).
    ///  · Cupo por isla (nodosPorIsla), separados entre sí, sin compartir puntas.
    /// </summary>
    public List<NodoIsla> NodosDeIsla(Vector3Int region)
    {
        if (cacheNodosIsla.TryGetValue(region, out List<NodoIsla> lista)) return lista;
        lista = new List<NodoIsla>();
        cacheNodosIsla[region] = lista;
        if (!puentesDentroDeIsla) { diagPuentesIsla[region] = "Puentes Dentro De Isla apagado"; return lista; }

        Vector3Int centroIsla = CentroIsla(region.x, region.y, region.z, out int radio, out int radioY, out _);

        HashSet<Vector3Int> set = ChunksConectadosDeIsla(region);
        int s = macroSize;
        int largoMin = Mathf.Max(1, Mathf.Min(largoPuenteCeldas.x, largoPuenteCeldas.y));
        int largoMax = Mathf.Max(largoMin, Mathf.Max(largoPuenteCeldas.x, largoPuenteCeldas.y));
        int semilla = semillaDelMundo ^ (region.x * 92821) ^ (region.y * 68917) ^ (region.z * 34159);

        int nCentros = 0, nPocasRamas = 0, nMismoChunk = 0, nNoAtajo = 0;
        var candidatos = new List<NodoIsla>();

        // TODA la región, no solo la isla: el aire que importa está ENTRE torres (las islas son
        // macizas). Cada chunk de aire pertenece a una sola región, así que dos islas vecinas no
        // calculan el mismo nodo dos veces. Un centro por chunk, al medio y a altura de pasillo:
        // alineado con las líneas centrales de los pasillos vecinos.
        int per = Mathf.Max(3, periodoIslas), pv = PeriodoVertical;
        for (int mx = region.x * per; mx < region.x * per + per; mx++)
            for (int my = region.y * pv; my < region.y * pv + pv; my++)
                for (int mz = region.z * per; mz < region.z * per + per; mz++)
                {
                    if (ObtenerTipoMacroChunk(mx, my, mz) != 9) continue; // solo aire
                    Vector3Int c = new Vector3Int(mx * s + s / 2, my * s + 1, mz * s + s / 2);
                    nCentros++;
                    NodoIsla nodo = ArmarNodo(c, set, largoMin, largoMax, semilla);
                    if (nodo == null) { nPocasRamas++; continue; }
                    if (nodo.caminoCeldas < 0) { nMismoChunk++; continue; }

                    // ¿Es atajo? El mejor par de puntas: lo que cuesta caminar vs. cruzar.
                    if (nodo.caminoCeldas == 0) { nNoAtajo++; continue; }
                    candidatos.Add(nodo);
                }

        // Mejores primero: más ramas completas; a igualdad, orden por hash (determinista).
        candidatos.Sort((p, q) =>
        {
            int cmp = q.completas.CompareTo(p.completas);
            return cmp != 0 ? cmp : HashCelda(p.centro, semilla).CompareTo(HashCelda(q.centro, semilla));
        });

        var rng = new System.Random(semilla);
        int cupoMin = Mathf.Max(0, Mathf.Min(nodosPorIsla.x, nodosPorIsla.y));
        int cupoMax = Mathf.Max(cupoMin, Mathf.Max(nodosPorIsla.x, nodosPorIsla.y));
        int cupo = rng.Next(cupoMin, cupoMax + 1);

        var puntasUsadas = new HashSet<Vector3Int>();
        var columnasUsadas = new HashSet<Vector2Int>(); // ninguna pieza de un nodo encima o debajo de la de otro
        foreach (NodoIsla n in candidatos)
        {
            if (lista.Count >= cupo) break;
            bool cerca = false;
            foreach (NodoIsla ya in lista)
                if (Mathf.Abs(ya.centro.x - n.centro.x) + Mathf.Abs(ya.centro.y - n.centro.y) + Mathf.Abs(ya.centro.z - n.centro.z) < s) { cerca = true; break; }
            if (cerca) continue;

            bool compartida = false;
            foreach (RamaNodo r in n.ramas) if (!r.rota && puntasUsadas.Contains(r.fin)) { compartida = true; break; }
            if (compartida) continue;

            var cols = new List<Vector2Int> { new Vector2Int(n.centro.x, n.centro.z) };
            foreach (RamaNodo r in n.ramas) if (r.pasos != null) foreach (PasoRama pr in r.pasos) cols.Add(new Vector2Int(pr.celda.x, pr.celda.z));
            bool pisa = false;
            foreach (Vector2Int col in cols) if (columnasUsadas.Contains(col)) { pisa = true; break; }
            if (pisa) continue;
            foreach (Vector2Int col in cols) columnasUsadas.Add(col);

            foreach (RamaNodo r in n.ramas) if (!r.rota) puntasUsadas.Add(r.fin);
            lista.Add(n);
        }

        diagPuentesIsla[region] = $"radio XZ {radio}, Y {radioY} · chunks {set.Count} · centros probados {nCentros} · con menos de {minRamasNodo} ramas {nPocasRamas} · todas al mismo chunk {nMismoChunk} · no son atajo {nNoAtajo} · candidatos {candidatos.Count} · cupo {cupo}";
        return lista;
    }

    /// <summary>
    /// Arma el nodo con centro en `c`: una rama por dirección lateral. Devuelve null si no junta
    /// minRamasNodo ramas completas. En `caminoCeldas` deja: -1 si todas las puntas caen en el
    /// mismo chunk, 0 si ningún par es atajo, o el mejor camino a pie (en celdas) si sí lo es.
    /// </summary>
    private NodoIsla ArmarNodo(Vector3Int c, HashSet<Vector3Int> set, int largoMin, int largoMax, int semilla)
    {
        var nodo = new NodoIsla { centro = c };
        var huecas = new List<Vector3Int>(); // direcciones sin llegada, candidatas a rama rota
        var chunksUsados = new HashSet<Vector3Int>();
        var colsNodo = new HashSet<Vector2Int> { new Vector2Int(c.x, c.z) }; // las vueltas de una rama no pueden pisar a otra
        foreach (Vector3Int d in DirsLaterales)
        {
            // La rama puede pasar de largo un pasillo: toma la primera punta que cae en un chunk
            // que ninguna otra rama de este nodo usa todavía.
            List<(Vector3Int fin, int largo)> puntas = PuntasPosiblesRama(c, d, set, largoMax, out int avance);
            bool puesta = false;
            foreach (var (fin, largo) in puntas)
            {
                if (largo < largoMin) continue;
                Vector3Int ch = CeldaAMacroChunk(fin);
                if (chunksUsados.Contains(ch)) continue;
                var rama = new RamaNodo { fin = fin, dir = d, largo = largo, rota = false };
                rama.pasos = PlanRama(c, rama, semilla);
                if (rama.pasos == null) continue;
                bool choca = false;
                foreach (PasoRama pr in rama.pasos) if (colsNodo.Contains(new Vector2Int(pr.celda.x, pr.celda.z))) { choca = true; break; }
                if (choca) continue;
                foreach (PasoRama pr in rama.pasos) colsNodo.Add(new Vector2Int(pr.celda.x, pr.celda.z));
                chunksUsados.Add(ch);
                nodo.ramas.Add(rama);
                puesta = true;
                break;
            }
            if (!puesta && avance > 1) huecas.Add(d);
        }

        nodo.completas = nodo.ramas.Count;
        if (nodo.completas < Mathf.Max(1, minRamasNodo)) return null;

        // Atajo: el mejor par de puntas en chunks distintos.
        int mejor = -1;
        for (int i = 0; i < nodo.ramas.Count; i++)
            for (int j = i + 1; j < nodo.ramas.Count; j++)
            {
                Vector3Int chA = CeldaAMacroChunk(nodo.ramas[i].fin), chB = CeldaAMacroChunk(nodo.ramas[j].fin);
                if (chA == chB) continue;
                // Puntas en islas distintas (o en un puente del vacío): unir islas siempre es atajo.
                bool mismaIsla = EnIsla(chA.x, chA.y, chA.z) && EnIsla(chB.x, chB.y, chB.z)
                    && RegionDeChunk(chA.x, chA.y, chA.z) == RegionDeChunk(chB.x, chB.y, chB.z);
                int camino = mismaIsla ? DistanciaEnIslaChunks(chA, chB) * macroSize : 9999;
                int cruce = nodo.ramas[i].largo + nodo.ramas[j].largo;
                if (camino >= factorAtajoPuente * cruce) mejor = Mathf.Max(mejor, camino);
                else mejor = Mathf.Max(mejor, 0);
            }
        nodo.caminoCeldas = mejor;

        // Ramas rotas: hacia donde no se llega a nada, a veces queda el arranque colgando.
        foreach (Vector3Int d in huecas)
        {
            int h = HashCelda(c + d * 7, semilla);
            if ((h & 0xFFFF) / 65535f >= probabilidadRamaRota) continue;
            int largo = 1 + (int)((uint)(h >> 16) % 3u); // 1 a 3 celdas de arranque
            var rota = new RamaNodo { fin = c + d * largo, dir = d, largo = largo, rota = true };
            rota.pasos = PlanRama(c, rota, semilla);
            if (rota.pasos == null) continue;
            bool chocaRota = false;
            foreach (PasoRama pr in rota.pasos) if (colsNodo.Contains(new Vector2Int(pr.celda.x, pr.celda.z))) { chocaRota = true; break; }
            if (!chocaRota) nodo.ramas.Add(rota);
        }
        return nodo;
    }

    /// <summary>
    /// Avanza en línea recta desde el centro del nodo y junta, en orden, TODAS las celdas
    /// pisables de la isla a las que podría llegar la rama: a la misma altura o hasta
    /// desnivelMaxPuenteCeldas arriba/abajo, siempre que haya espacio para bajar/subir con piezas
    /// de 45° o zigzag (hace falta avanzar al menos tantas celdas como el desnivel). Pasa de largo
    /// por los pasillos (se puede elegir una punta más lejana); se corta si entra al aire de una
    /// sala (hueco sin piso), a una sala colosal, o si se sale de la isla.
    /// En `avance` deja cuántas celdas recorrió (sirve para decidir si queda una rama rota).
    /// </summary>
    /// <summary>
    /// ¿Se puede llegar caminando a este chunk? Dentro de una isla, solo si está conectado a su
    /// esqueleto (los sueltos se descartan al generar). Fuera de las islas, lo que no es vacío es
    /// un puente entre islas o la columna-pozo: transitables.
    /// </summary>
    private bool EsEstructuraTransitable(Vector3Int ch)
    {
        int t = ObtenerTipoMacroChunk(ch.x, ch.y, ch.z);
        if (t == 9 || t == 10 || EsTipoComunidad(t)) return false; // la vivienda es cerrada: no hay por dónde entrar
        if (!EnIsla(ch.x, ch.y, ch.z)) return true;
        return ChunksConectadosDeIsla(RegionDeChunk(ch.x, ch.y, ch.z)).Contains(ch);
    }

    private List<(Vector3Int fin, int largo)> PuntasPosiblesRama(Vector3Int c, Vector3Int d, HashSet<Vector3Int> set, int largoMax, out int avance)
    {
        var res = new List<(Vector3Int, int)>();
        avance = 0;
        for (int k = 1; k <= largoMax; k++)
        {
            Vector3Int n = c + d * k;
            Vector3Int ch = CeldaAMacroChunk(n);
            int t = ObtenerTipoMacroChunk(ch.x, ch.y, ch.z);
            if (t == 10 || EsTipoComunidad(t)) break; // ni la sala colosal ni una vivienda: no se atraviesan
            avance = k;

            if (EsCeldaPisable(n) && EsEstructuraTransitable(ch)) res.Add((n, k));
            for (int dy = 1; dy <= desnivelMaxPuenteCeldas && dy < k; dy++) // dy < k: espacio para la pendiente
            {
                Vector3Int arriba = n + Vector3Int.up * dy, abajo = n + Vector3Int.down * dy;
                if (EsCeldaPisable(arriba) && EsEstructuraTransitable(CeldaAMacroChunk(arriba))) res.Add((arriba, k));
                if (EsCeldaPisable(abajo) && EsEstructuraTransitable(CeldaAMacroChunk(abajo))) res.Add((abajo, k));
            }

            // Hueco SIN piso de una estructura: el aire de adentro de una sala o un pozo. Cruzarlo
            // dejaría la pasarela flotando adentro de un cuarto: ahí se corta.
            if (t != 9 && IsCellEmpty(n.x, n.y, n.z) && IsCellEmpty(n.x, n.y - 1, n.z)) break;
        }
        return res;
    }

    /// <summary>
    /// Piezas de una rama, celda por celda, desde el nodo hasta la celda ANTERIOR a la llegada (la
    /// llegada es el pasillo y no lleva pieza). Devuelve null si no hay forma válida.
    ///
    ///  · Rama rota: rectas hasta su punta.
    ///  · Desnivel corto (hasta escalonesSeguidosMax): tramo plano y al final las rampas.
    ///  · Desnivel largo: SERPENTEA. Sube unos escalones, descanso, gira a un costado y sube por
    ///    ahí, descanso, avanza, descanso, vuelve a la línea... (una S vista desde arriba). Nunca
    ///    pisa dos veces la misma columna, así que no quedan escaleras encima de otras. Si el
    ///    costado está ocupado prueba el otro; si ninguno sirve, sube derecho.
    /// </summary>
    private List<PasoRama> PlanRama(Vector3Int c, RamaNodo r, int semilla)
    {
        if (r.rota)
        {
            var rotas = new List<PasoRama>();
            for (int k = 1; k <= r.largo; k++)
                rotas.Add(new PasoRama { celda = c + r.dir * k, dir = r.dir, tipo = 0, alturaLlegada = c.y });
            return ValidarPlan(c, r, rotas) ? rotas : null;
        }

        int desnivel = r.fin.y - c.y, falta = Mathf.Abs(desnivel), sy = desnivel >= 0 ? 1 : -1;
        int seguidos = Mathf.Max(1, escalonesSeguidosMax);
        int lado0 = (HashCelda(c + r.dir * 31, semilla) & 1) == 0 ? 1 : -1;

        if (falta > seguidos)
        {
            foreach (int lado in new[] { lado0, -lado0 })
            {
                List<PasoRama> s = PlanSerpentea(c, r, sy, falta, seguidos, lado);
                if (s != null && ValidarPlan(c, r, s)) return s;
            }
        }
        List<PasoRama> recto = PlanRecto(c, r, sy, falta);
        return recto != null && ValidarPlan(c, r, recto) ? recto : null;
    }

    /// <summary>Tramo plano y después todas las rampas seguidas, en línea recta hacia la llegada.</summary>
    private List<PasoRama> PlanRecto(Vector3Int c, RamaNodo r, int sy, int falta)
    {
        int columnas = r.largo - 1;
        if (columnas < falta) return null;
        var plan = new List<PasoRama>();
        int y = c.y;
        for (int k = 1; k <= columnas; k++)
        {
            Vector3Int col = c + r.dir * k;
            if (k <= columnas - falta) plan.Add(new PasoRama { celda = new Vector3Int(col.x, y, col.z), dir = r.dir, tipo = 0, alturaLlegada = y });
            else
            {
                int baseY = sy > 0 ? y : y - 1;
                y += sy;
                plan.Add(new PasoRama { celda = new Vector3Int(col.x, baseY, col.z), dir = r.dir, tipo = 1, sube = sy > 0, alturaLlegada = y });
            }
        }
        return plan;
    }

    /// <summary>
    /// La S: [escalones hacia adelante] descanso [escalones al costado] descanso [escalones
    /// adelante] descanso [vuelta a la línea] descanso ... hasta resolver el desnivel; después,
    /// plano hasta la llegada. El tramo plano sobrante va AL PRINCIPIO (cerca del nodo).
    /// </summary>
    private List<PasoRama> PlanSerpentea(Vector3Int c, RamaNodo r, int sy, int falta, int seguidos, int lado)
    {
        Vector3Int perp = new Vector3Int(r.dir.z, 0, r.dir.x) * lado;
        var plan = new List<PasoRama>();
        Vector3Int pos = c; int y = c.y, offset = 0, quedan = falta;

        void Paso(Vector3Int dir, int tipo)
        {
            pos += dir;
            if (tipo == 1)
            {
                int baseY = sy > 0 ? y : y - 1;
                y += sy;
                plan.Add(new PasoRama { celda = new Vector3Int(pos.x, baseY, pos.z), dir = dir, tipo = 1, sube = sy > 0, alturaLlegada = y });
                quedan--;
            }
            else plan.Add(new PasoRama { celda = new Vector3Int(pos.x, y, pos.z), dir = dir, tipo = tipo, alturaLlegada = y });
        }
        void Escalones(Vector3Int dir, int n) { for (int i = 0; i < n; i++) Paso(dir, quedan > 0 ? 1 : 0); }

        int vueltas = 0;
        while (quedan > 0 && vueltas++ < 8)
        {
            Escalones(r.dir, Mathf.Min(seguidos, quedan));              // adelante
            if (quedan == 0) break;
            Paso(r.dir, 2);                                              // descanso (gira)
            int afuera = Mathf.Min(seguidos, quedan);
            Escalones(perp, afuera); offset += afuera;                   // al costado
            Paso(perp, 2); offset++;                                     // descanso (gira)
            Escalones(r.dir, Mathf.Min(seguidos, quedan));               // adelante, corrido
            Paso(r.dir, 2);                                              // descanso (gira de vuelta)
            for (int i = 0; i < offset - 1; i++) Paso(-perp, quedan > 0 ? 1 : 0); // vuelta a la línea
            Paso(-perp, 2); offset = 0;                                  // descanso, otra vez en la línea
        }
        if (quedan > 0) return null;

        // Plano que sobra: al principio, empujando todo hacia adelante.
        int usado = Vector3.Dot(pos - c, (Vector3)r.dir) > 0 ? Mathf.RoundToInt(Vector3.Dot(pos - c, (Vector3)r.dir)) : 0;
        int sobra = (r.largo - 1) - usado;
        if (sobra < 0) return null;
        var final = new List<PasoRama>();
        for (int k = 1; k <= sobra; k++)
            final.Add(new PasoRama { celda = c + r.dir * k, dir = r.dir, tipo = 0, alturaLlegada = c.y });
        foreach (PasoRama p in plan)
        {
            PasoRama q = p; q.celda += r.dir * sobra; final.Add(q);
        }
        // Lo último tiene que quedar justo antes de la llegada, a su altura.
        PasoRama ultimo = final[final.Count - 1];
        Vector3Int antes = r.fin - r.dir;
        if (new Vector3Int(ultimo.celda.x, ultimo.alturaLlegada, ultimo.celda.z) != antes) return null;
        return final;
    }

    /// <summary>
    /// Reglas de un plan: nunca dos piezas en la misma columna (X,Z) — ni encima ni abajo —, las
    /// vueltas al costado solo por aire (chunks vacíos), y al atravesar estructuras solo "a lo
    /// corto" (máximo maxCeldasPasilloAtravesadas de pasillo seguidas, nunca el aire de adentro de
    /// una sala o un pozo, nunca una sala colosal).
    /// </summary>
    private bool ValidarPlan(Vector3Int c, RamaNodo r, List<PasoRama> plan)
    {
        var columnas = new HashSet<Vector2Int> { new Vector2Int(c.x, c.z) };
        int seguidas = 0;
        foreach (PasoRama p in plan)
        {
            if (!columnas.Add(new Vector2Int(p.celda.x, p.celda.z))) return false;
            int t = TipoChunkDeCelda(p.celda);
            if (t == 10 || EsTipoComunidad(t)) return false;
            bool desvio = p.dir != r.dir || p.tipo == 2;
            if (desvio && t != 9) return false;
            bool hueca = t != 9 && IsCellEmpty(p.celda.x, p.celda.y, p.celda.z);
            if (!hueca) { seguidas = 0; continue; }
            if (IsCellEmpty(p.celda.x, p.celda.y - 1, p.celda.z)) return false;
            if (++seguidas > maxCeldasPasilloAtravesadas) return false;
        }
        return true;
    }

    /// <summary>Recorrido para dibujar: centro, la salida de cada pieza y la llegada.</summary>
    public List<Vector3Int> RecorridoRama(Vector3Int centro, RamaNodo r)
    {
        var pts = new List<Vector3Int> { centro };
        if (r.pasos != null)
            foreach (PasoRama p in r.pasos) pts.Add(new Vector3Int(p.celda.x, p.alturaLlegada, p.celda.z));
        if (!r.rota) pts.Add(r.fin);
        return pts;
    }

    // ---------- Piezas de los nodos colgantes ----------

    private struct PiezaExterior { public GameObject prefab; public Vector3 pos; public Quaternion rot; public string nombre; }
    private readonly Dictionary<Vector3Int, Dictionary<Vector3Int, List<PiezaExterior>>> cachePiezasExt = new Dictionary<Vector3Int, Dictionary<Vector3Int, List<PiezaExterior>>>();
    private readonly Dictionary<GameObject, (Vector3 largo, Vector3 subida)> cacheEjesPrefab = new Dictionary<GameObject, (Vector3, Vector3)>();

    /// <summary>
    /// Mide el modelo (en el espacio de la raíz del prefab): hacia dónde corre a lo largo y, si es
    /// una rampa, hacia qué lado SUBE. Así no importa cómo lo exportaste ni dónde quedó el pivote
    /// en planta: se gira solo.
    /// </summary>
    private (Vector3 largo, Vector3 subida) EjesDePrefab(GameObject prefab)
    {
        if (cacheEjesPrefab.TryGetValue(prefab, out var ejes)) return ejes;
        // Ejes en la orientación con que viene el prefab (incluida la rotación de su raíz, típica de
        // los FBX de Blender), relativos a su pivote. Al instanciar se le SUMA el giro en Y.
        Matrix4x4 aRaiz = Matrix4x4.Translate(-prefab.transform.position);
        var pts = new List<Vector3>();
        foreach (MeshFilter mf in prefab.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh == null) continue;
            Matrix4x4 m = aRaiz * mf.transform.localToWorldMatrix;
            // En el editor se puede leer aunque el FBX tenga Read/Write apagado; en un build no:
            // ahí hay que prenderlo en el import (o cae al eje Z por defecto).
            try { foreach (Vector3 v in mf.sharedMesh.vertices) pts.Add(m.MultiplyPoint3x4(v)); }
            catch (System.Exception) { }
        }
        Vector3 largo = Vector3.forward, subida = Vector3.forward;
        if (pts.Count > 0)
        {
            Vector3 mn = pts[0], mx = pts[0];
            foreach (Vector3 p in pts) { mn = Vector3.Min(mn, p); mx = Vector3.Max(mx, p); }
            largo = (mx.x - mn.x) > (mx.z - mn.z) ? Vector3.right : Vector3.forward;
            subida = largo;
            float alto = mx.y - mn.y;
            if (alto > 2f)
            {
                Vector3 bajo = Vector3.zero, arriba = Vector3.zero; int nb = 0, na = 0;
                foreach (Vector3 p in pts)
                {
                    if (p.y < mn.y + alto * 0.25f) { bajo += p; nb++; }
                    else if (p.y > mx.y - alto * 0.25f) { arriba += p; na++; }
                }
                if (nb > 0 && na > 0)
                {
                    Vector3 d = arriba / na - bajo / nb; d.y = 0f;
                    if (d.sqrMagnitude > 0.01f) subida = Vector3.Dot(d, largo) >= 0 ? largo : -largo;
                }
            }
        }
        else Debug.LogWarning($"[PasarelasExt] No pude leer la malla de '{prefab.name}' (¿Read/Write apagado en el import?). Se asume que corre en Z.");
        ejes = (largo, subida);
        cacheEjesPrefab[prefab] = ejes;
        return ejes;
    }

    private static GameObject ElegirPrefab(GameObject[] lista, int hash)
    {
        if (lista == null || lista.Length == 0) return null;
        GameObject p = lista[(int)((uint)hash % (uint)lista.Length)];
        return p;
    }

    /// <summary>
    /// Plan de piezas de una isla, por celda (para que cada pieza se prenda y apague con su celda).
    /// Por cada nodo: plataforma en el centro; por cada rama, columna por columna desde el nodo:
    /// tramos planos, después las rampas que resuelven el desnivel, y la celda de llegada (el
    /// pasillo) no lleva nada. Las ramas rotas son todo recta hasta su punta.
    /// </summary>
    private Dictionary<Vector3Int, List<PiezaExterior>> PiezasExterioresDeRegion(Vector3Int region)
    {
        if (cachePiezasExt.TryGetValue(region, out var plan)) return plan;
        plan = new Dictionary<Vector3Int, List<PiezaExterior>>();
        cachePiezasExt[region] = plan;
        if (!generarPasarelasExteriores) return plan;

        void Agregar(Vector3Int celda, GameObject prefab, Vector3 pos, Vector3 dirDeseada, bool usarSubida, string nombre)
        {
            if (prefab == null) return;
            var (largo, subida) = EjesDePrefab(prefab);
            Vector3 local = usarSubida ? subida : largo;
            float yaw = Vector3.SignedAngle(local, dirDeseada, Vector3.up);
            if (!plan.TryGetValue(celda, out var lista)) plan[celda] = lista = new List<PiezaExterior>();
            lista.Add(new PiezaExterior { prefab = prefab, pos = pos, rot = Quaternion.AngleAxis(yaw, Vector3.up) * prefab.transform.rotation, nombre = nombre });
        }

        int semilla = semillaDelMundo ^ 0x6A11;
        foreach (NodoIsla n in NodosDeIsla(region))
        {
            Vector3 up = Vector3.up * alturaPasarelaExterior;
            Agregar(n.centro, ElegirPrefab(prefabsPasarelaExtNodo, HashCelda(n.centro, semilla)), CeldaACentroMundoPiso(n.centro) + up, Vector3.forward, false, $"PasarelaExt_Nodo {n.centro}");

            foreach (RamaNodo r in n.ramas)
            {
                if (r.pasos == null) continue;
                foreach (PasoRama p in r.pasos)
                {
                    Vector3 d = new Vector3(p.dir.x, 0, p.dir.z);
                    Vector3 pos = CeldaACentroMundoPiso(p.celda) + up;
                    if (p.tipo == 1)
                        // Subiendo, lo alto mira hacia donde avanza; bajando, hacia atrás.
                        Agregar(p.celda, ElegirPrefab(prefabsPasarelaExtRampa, HashCelda(p.celda, semilla)), pos, p.sube ? d : -d, true, $"PasarelaExt_Rampa {p.celda}");
                    else if (p.tipo == 2)
                        Agregar(p.celda, ElegirPrefab(prefabsPasarelaExtNodo, HashCelda(p.celda, semilla)), pos, Vector3.forward, false, $"PasarelaExt_Descanso {p.celda}");
                    else
                        Agregar(p.celda, ElegirPrefab(prefabsPasarelaExtRecta, HashCelda(p.celda, semilla)), pos, d, false, $"PasarelaExt_Recta {p.celda}");
                }
            }
        }
        return plan;
    }

    /// <summary>Instancia las piezas de pasarela exterior que caen en esta celda (si su isla tiene nodos).</summary>
    private void IntentarGenerarPasarelasExteriores(Vector3Int celda)
    {
        if (!generarPasarelasExteriores) return;
        // Un nodo vive en el aire de UNA región, pero sus ramas pueden llegar a la torre vecina:
        // se revisan los planes de las regiones cercanas (cada uno se calcula una sola vez).
        Vector3Int m = CeldaAMacroChunk(celda);
        var regiones = new HashSet<Vector3Int>();
        int alcance = Mathf.CeilToInt((float)Mathf.Max(largoPuenteCeldas.x, largoPuenteCeldas.y) / macroSize) + 1;
        for (int dx = -alcance; dx <= alcance; dx += alcance)
            for (int dz = -alcance; dz <= alcance; dz += alcance)
                for (int dy = -1; dy <= 1; dy++)
                    regiones.Add(RegionDeChunk(m.x + dx, m.y + dy, m.z + dz));
        foreach (Vector3Int region in regiones)
        {
            if (!PiezasExterioresDeRegion(region).TryGetValue(celda, out var piezas)) continue;
            foreach (PiezaExterior p in piezas)
            {
                GameObject go = Instantiate(p.prefab, p.pos, p.rot, transform);
                go.name = p.nombre;
                go.SetActive(false);
                RegistrarEnCelda(celda, go);
            }
        }
    }

    private static int HashCelda(Vector3Int c, int semilla)
    {
        unchecked
        {
            int h = semilla;
            h = h * 31 + c.x; h = h * 31 + c.y; h = h * 31 + c.z;
            h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
            return h;
        }
    }

    /// <summary>
    /// Chunks de estructura de una isla CONECTADOS a su esqueleto (columna-pozo + lanes de
    /// puente), vía BFS LATERAL (ver nota sobre los dirs abajo: lo vertical solo pasa por la
    /// columna). Los candidatos que quedan aislados NO están en el set → se descartan (vuelven
    /// void). Nada de pedazos flotando sueltos en el vacío.
    /// Cacheado por región (el BFS corre una sola vez por isla, ≤343 chunks).
    /// </summary>
    private HashSet<Vector3Int> ChunksConectadosDeIsla(Vector3Int region)
    {
        if (cacheIslaConectada.TryGetValue(region, out HashSet<Vector3Int> set)) return set;

        set = new HashSet<Vector3Int>();
        Vector3Int centro = CentroIsla(region.x, region.y, region.z, out _, out int radioY, out _);

        // Semillas del BFS: la columna central (pozo) de la isla
        Queue<Vector3Int> frontera = new Queue<Vector3Int>();
        for (int dy = -radioY; dy <= radioY; dy++)
        {
            Vector3Int c = new Vector3Int(centro.x, centro.y + dy, centro.z);
            if (EnIsla(c.x, c.y, c.z)) { set.Add(c); frontera.Enqueue(c); }
        }

        // SOLO vecinos LATERALES. La conectividad vertical entre chunks comunes NO existe en el
        // mundo real: los conectores tallados entre chunks vecinos son laterales (los pasos a
        // lz==2 / lx==2), y el único vínculo vertical es la columna-pozo — cuyos niveles ya son
        // todos semillas del BFS. Con arriba/abajo en este BFS, un chunk podía darse por
        // "conectado" a través del chunk de encima: un enlace que no talla ningún paso ni genera
        // geometría — y quedaba un pasillo FLOTANDO solo en el void, imposible de alcanzar.
        // Regla resultante: cada chunk necesita una cadena lateral hasta la columna EN SU NIVEL.
        Vector3Int[] dirs =
        {
            new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1),
        };
        while (frontera.Count > 0)
        {
            Vector3Int c = frontera.Dequeue();
            foreach (Vector3Int d in dirs)
            {
                Vector3Int n = c + d;
                if (set.Contains(n)) continue;
                if (!EnIsla(n.x, n.y, n.z)) continue;
                if (!EsCandidatoEstructura(n)) continue;
                set.Add(n);
                padreEnIsla[n] = c;
                frontera.Enqueue(n);
            }
        }

        cacheIslaConectada[region] = set;
        return set;
    }

    /// <summary>
    /// ¿Este chunk sería estructura según el branch de isla? Réplica LIGERA de esa decisión
    /// (columna/lane/porosidad) sin pasar por ObtenerTipoMacroChunk — evita recursión con el
    /// chequeo de conectividad.
    /// </summary>
    private bool EsCandidatoEstructura(Vector3Int chunk)
    {
        // Sala colosal: la isla entera es estructura maciza (ni porosidad ni columna-pozo aplican).
        if (EsIslaColosalDeChunk(chunk.x, chunk.y, chunk.z)) return true;
        Vector3Int region = RegionDeChunk(chunk.x, chunk.y, chunk.z);
        Vector3Int centro = CentroIsla(region.x, region.y, region.z, out _, out _);
        if (chunk.x == centro.x && chunk.z == centro.z) return true;   // columna-pozo
        if (TipoPuente(chunk.x, chunk.y, chunk.z) != 0) return true;    // lane de puente
        return ObtenerDensidad(chunk.x, chunk.y, chunk.z) >= umbralVacioIsla; // porosidad
    }

    /// <summary>
    /// ¿Este chunk de isla tiene algún vecino (6 direcciones) que terminará siendo VOID?
    /// Replica la decisión del vecino con la cadena candidato+conectividad+lane (funciones
    /// puras, sin consultar su tipo final — eso recursaría entre vecinos). El remapeo de
    /// borde no afecta la void-ness del vecino (solo cambia sala→pasillo), así que es exacto.
    /// </summary>
    private bool ChunkTocaVoid(int mx, int my, int mz)
    {
        Vector3Int[] dirs =
        {
            new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0), new Vector3Int(0, -1, 0),
            new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1),
        };
        foreach (Vector3Int d in dirs)
        {
            int nx = mx + d.x, ny = my + d.y, nz = mz + d.z;
            bool vecinoEstructura;
            if (EnIsla(nx, ny, nz))
            {
                Vector3Int regionVecino = RegionDeChunk(nx, ny, nz);
                vecinoEstructura = EsCandidatoEstructura(new Vector3Int(nx, ny, nz))
                                && ChunksConectadosDeIsla(regionVecino).Contains(new Vector3Int(nx, ny, nz));
            }
            else
            {
                // Fuera de isla solo las lanes de puente y la columna-pozo entre islas apiladas
                // son estructura.
                vecinoEstructura = TipoPuente(nx, ny, nz) != 0 || EsColumnaPozoEnVacio(nx, ny, nz);
            }
            if (!vecinoEstructura) return true;
        }
        return false;
    }

    /// <summary>
    /// ¿La isla de esta REGIÓN es una Sala Colosal (todo su volumen vaciado en un solo espacio)?
    /// Decisión PURA por hash: no consulta CentroIsla ni EnIsla, así CentroIsla puede llamarla
    /// para forzar la forma sin recursión. La región (0,0,0) nunca lo es — la isla del spawn
    /// tiene que ser el mundo normal, con viviendas y pasillos.
    /// </summary>
    private bool IslaEsColosal(int rx, int ry, int rz)
    {
        if (rx == 0 && ry == 0 && rz == 0) return false;
        if (probabilidadIslaColosal <= 0f) return false;

        Vector3Int region = new Vector3Int(rx, ry, rz);
        if (cacheIslaColosal.TryGetValue(region, out bool cached)) return cached;

        int hash = semillaDelMundo + rx * 15487 + ry * 32452 + rz * 49999;
        Random.State prev = Random.state;
        Random.InitState(hash);
        bool colosal = Random.value < probabilidadIslaColosal;
        Random.state = prev;

        cacheIslaColosal[region] = colosal;
        return colosal;
    }

    /// <summary>
    /// ¿La isla de esta región se generó SIN viviendas? Hash puro, mismo patrón que IslaEsColosal.
    /// La región (0,0,0) queda excluida: es donde arranca el jugador y `spawnEnVivienda` necesita
    /// que haya al menos una casa ahí.
    /// </summary>
    private bool IslaSinViviendas(int rx, int ry, int rz)
    {
        if (rx == 0 && ry == 0 && rz == 0) return false;
        if (probabilidadIslaSinViviendas <= 0f) return false;

        Vector3Int region = new Vector3Int(rx, ry, rz);
        if (cacheIslaSinViviendas.TryGetValue(region, out bool cached)) return cached;

        int hash = semillaDelMundo + rx * 26417 + ry * 60013 + rz * 78241;
        Random.State prev = Random.state;
        Random.InitState(hash);
        bool sinViviendas = Random.value < probabilidadIslaSinViviendas;
        Random.state = prev;

        cacheIslaSinViviendas[region] = sinViviendas;
        return sinViviendas;
    }

    /// <summary>
    /// Chunk elegido como CUARTEL de esta isla, o null si la isla no tiene dónde ponerlo.
    ///
    /// Escanea el volumen de la isla y se queda con los chunks de NÚCLEO — los que sobreviven a
    /// todos los forzados previos del tipado: no son la columna-pozo, no son una lane de puente,
    /// pasan el umbral de porosidad, están conectados al esqueleto y NO tocan el vacío (una sala
    /// en el borde quedaría destapada en corte contra el void, que es justo lo que evita el paso
    /// de "borde de isla → solo pasillos"). De esos, elige uno por hash de la región.
    ///
    /// Se apoya solo en las réplicas puras (EsCandidatoEstructura / ChunksConectadosDeIsla /
    /// ChunkTocaVoid), nunca en ObtenerTipoMacroChunk: si preguntara el tipo final entraría en
    /// recursión con el propio tipado que lo consulta. Cacheado por región — el escaneo corre una
    /// sola vez por isla.
    /// </summary>
    private bool TryCuartelDeIsla(Vector3Int region, out Vector3Int chunkCuartel)
    {
        if (cacheCuartelIsla.TryGetValue(region, out Vector3Int? cached))
        {
            chunkCuartel = cached ?? default;
            return cached.HasValue;
        }

        chunkCuartel = default;
        Vector3Int? resultado = null;

        // Una isla colosal es UNA sala: no hay chunks sueltos donde meter un cuartel.
        if (!IslaEsColosal(region.x, region.y, region.z))
        {
            Vector3Int centro = CentroIsla(region.x, region.y, region.z, out int radio, out int radioY, out _);

            // CASCADA de candidatos, del mejor lugar al último recurso. La garantía es DURA: si el
            // nivel ideal no tiene dónde, se relajan las condiciones hasta que quepa — el cuartel
            // desplaza a lo que sea (viviendas incluidas: la ruleta simplemente no corre en ese
            // chunk). Preferimos un cuartel feo a centinelas sin base.
            //   nucleo: conectado al esqueleto y sin tocar el vacío (el cuartel "perfecto").
            //   borde:  conectado pero expuesto al void — la sala queda en el casco, se aguanta.
            //   loQueSea: cualquier chunk de la isla que no sea pozo/lane/spawn, hasta poroso o
            //             desconectado. Solo se llega acá en islas degeneradas (radio 1).
            List<Vector3Int> nucleo = new List<Vector3Int>();
            List<Vector3Int> borde = new List<Vector3Int>();
            List<Vector3Int> loQueSea = new List<Vector3Int>();

            for (int mx = centro.x - radio; mx <= centro.x + radio; mx++)
                for (int my = centro.y - radioY; my <= centro.y + radioY; my++)
                    for (int mz = centro.z - radio; mz <= centro.z + radio; mz++)
                    {
                        // El chunk del spawn está forzado a Sala Chica normal; no puede ser cuartel
                        // o el jugador arrancaría dentro de la sala de los vigías.
                        if (mx == 0 && my == 0 && mz == 0) continue;
                        if (!EnIsla(mx, my, mz)) continue;
                        if (mx == centro.x && mz == centro.z) continue;      // columna-pozo
                        if (TipoPuente(mx, my, mz) != 0) continue;           // lane de puente

                        Vector3Int c = new Vector3Int(mx, my, mz);
                        loQueSea.Add(c);
                        if (!EsCandidatoEstructura(c)) continue;             // porosidad
                        if (!ChunksConectadosDeIsla(region).Contains(c)) continue;
                        if (ChunkTocaVoid(mx, my, mz)) borde.Add(c);
                        else nucleo.Add(c);
                    }

            List<Vector3Int> candidatos = nucleo.Count > 0 ? nucleo
                                        : borde.Count > 0 ? borde
                                        : loQueSea;

            if (candidatos.Count > 0)
            {
                int hash = semillaDelMundo + region.x * 84131 + region.y * 22079 + region.z * 53411;
                Random.State prev = Random.state;
                Random.InitState(hash);
                resultado = candidatos[Random.Range(0, candidatos.Count)];
                Random.state = prev;
            }
            else
            {
                // Solo alcanzable si la isla ENTERA es columna-pozo + lanes (más el chunk de spawn).
                // Con periodoIslas >= 3 y radio >= 1 no debería pasar nunca — si aparece, la
                // configuración de islas está rota de raíz.
                Debug.LogWarning($"[WorldGenerator] La isla de la región {region} quedó SIN cuartel: no tiene NI UN chunk disponible fuera de la columna-pozo y las lanes de puente. Revisá periodoIslas/radioIslaChunks — esto no debería ser posible en una configuración sana.");
            }
        }

        cacheCuartelIsla[region] = resultado;
        chunkCuartel = resultado ?? default;
        return resultado.HasValue;
    }

    /// <summary>¿Este macro chunk es el cuartel garantizado de su isla?</summary>
    private bool EsChunkCuartelDeIsla(int mx, int my, int mz)
    {
        if (!cuartelGarantizadoPorIsla) return false;
        if (!EnIsla(mx, my, mz)) return false;
        Vector3Int region = RegionDeChunk(mx, my, mz);
        return TryCuartelDeIsla(region, out Vector3Int chunk) && chunk == new Vector3Int(mx, my, mz);
    }

    /// <summary>
    /// Los chunks que serán Sala Chica en esta isla — CUARTEL INCLUIDO. Se decide una sola vez por
    /// isla (cacheado) en vez de chunk por chunk, que es lo que permite un tope duro: antes cada
    /// chunk del núcleo tiraba sus propios dados contra `umbralDensidadAlta`, así que la cantidad
    /// de viviendas dependía del tamaño de la isla y podía dispararse a decenas.
    ///
    /// Solo se eligen chunks del NÚCLEO (conectados, no porosos, sin tocar el vacío): una sala en
    /// el borde quedaría destapada contra el void — misma razón que la regla de borde del tipado.
    /// El cuartel es la excepción: puede caer en borde si no hay lugar mejor, pero eso ya lo
    /// resuelve TryCuartelDeIsla con su propia cascada.
    ///
    /// No hay recursión: igual que TryCuartelDeIsla, esto usa la cadena candidato/conectividad/lane
    /// y NUNCA ObtenerTipoMacroChunk.
    /// </summary>
    private HashSet<Vector3Int> SalasDeIsla(Vector3Int region)
    {
        if (cacheSalasIsla.TryGetValue(region, out HashSet<Vector3Int> cached)) return cached;

        HashSet<Vector3Int> set = new HashSet<Vector3Int>();

        // Una isla colosal es UNA sola sala: no hay chunks sueltos donde repartir viviendas.
        if (IslaEsColosal(region.x, region.y, region.z))
        {
            cacheSalasIsla[region] = set;
            return set;
        }

        // El cuartel entra siempre y ocupa uno de los cupos.
        if (TryCuartelDeIsla(region, out Vector3Int cuartel)) set.Add(cuartel);

        int minSalas = Mathf.Max(0, Mathf.Min(salasPorIsla.x, salasPorIsla.y));
        int maxSalas = Mathf.Max(minSalas, Mathf.Max(salasPorIsla.x, salasPorIsla.y));

        // Isla deshabitada: se queda solo con el cuartel, sin viviendas.
        if (IslaSinViviendas(region.x, region.y, region.z))
        {
            cacheSalasIsla[region] = set;
            return set;
        }

        Vector3Int centro = CentroIsla(region.x, region.y, region.z, out int radio, out int radioY, out _);

        List<Vector3Int> candidatos = new List<Vector3Int>();
        List<Vector3Int> borde = new List<Vector3Int>();   // casco de la isla: respaldo, no primera opción
        for (int mx = centro.x - radio; mx <= centro.x + radio; mx++)
            for (int my = centro.y - radioY; my <= centro.y + radioY; my++)
                for (int mz = centro.z - radio; mz <= centro.z + radio; mz++)
                {
                    // El chunk de spawn ya está forzado a Sala Chica desde el tipado.
                    if (mx == 0 && my == 0 && mz == 0) continue;
                    if (!EnIsla(mx, my, mz)) continue;
                    if (mx == centro.x && mz == centro.z) continue;   // columna-pozo
                    if (TipoPuente(mx, my, mz) != 0) continue;        // lane de puente

                    Vector3Int c = new Vector3Int(mx, my, mz);
                    if (set.Contains(c)) continue;                    // ya es el cuartel
                    if (!EsCandidatoEstructura(c)) continue;          // porosidad
                    if (!ChunksConectadosDeIsla(region).Contains(c)) continue;

                    // ⚠️ Antes acá había un `if (ChunkTocaVoid(...)) continue;` que descartaba todo
                    // lo que no fuera núcleo. En islas CHICAS eso vacía la lista entera: una isla de
                    // radio 1 es 3x3x3, o sea que TODOS sus chunks tocan el vacío y el único interior
                    // sería el centro, ya excluido por ser la columna-pozo. Resultado: cero viviendas
                    // en la isla, solo el cuartel (que sí tenía su propia cascada de respaldo) — y
                    // como las viviendas son las únicas que pueden emparejarse, ningún NPC daba
                    // misión en todo el mundo.
                    //
                    // Ahora el borde es respaldo, igual que en TryCuartelDeIsla: se prefiere núcleo,
                    // pero si no alcanza se usa el casco antes que dejar la isla sin gente.
                    if (ChunkTocaVoid(mx, my, mz)) borde.Add(c);
                    else candidatos.Add(c);
                }

        int hash = semillaDelMundo + region.x * 27653 + region.y * 51749 + region.z * 83231;
        Random.State prev = Random.state;
        Random.InitState(hash);

        int objetivo = Random.Range(minSalas, maxSalas + 1);

        // Barajado COMPLETO (Fisher-Yates): ya no alcanza con tomar los primeros N, porque hay que
        // ir descartando los que caen demasiado cerca de los ya elegidos.
        for (int i = candidatos.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (candidatos[i], candidatos[j]) = (candidatos[j], candidatos[i]);
        }
        for (int i = borde.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (borde[i], borde[j]) = (borde[j], borde[i]);
        }

        // El borde va DESPUÉS del núcleo en la misma lista: como la cascada recorre en orden y corta
        // al llegar al objetivo, el núcleo se usa primero por construcción y el casco solo entra
        // cuando falta. No hace falta una segunda pasada.
        candidatos.AddRange(borde);

        // Cascada de separación, mismo espíritu que la del cuartel: se intenta con la separación
        // pedida y se relaja de a uno SOLO si no se llegó al mínimo de salas. Preferimos salas un
        // poco más juntas antes que una isla con menos viviendas de las pedidas.
        //
        // El cuartel ya está en `set` antes de esta vuelta, así que las viviendas se mantienen
        // lejos de él por construcción — que era el caso feo: cuartel y vivienda pared con pared.
        for (int sep = Mathf.Max(1, separacionMinimaSalasChunks); sep >= 1; sep--)
        {
            foreach (Vector3Int c in candidatos)
            {
                if (set.Count >= objetivo) break;
                if (set.Contains(c)) continue;
                if (!RespetaSeparacion(c, set, sep)) continue;
                set.Add(c);
            }
            if (set.Count >= minSalas) break;
        }

        Random.state = prev;

        cacheSalasIsla[region] = set;
        return set;
    }

    /// <summary>
    /// ¿Este chunk está lo bastante lejos de TODAS las salas ya elegidas? Distancia Chebyshev en
    /// macro chunks, así que cuenta la vertical igual que la horizontal: dos salas una encima de
    /// la otra están a distancia 1, exactamente igual que dos pared con pared.
    /// </summary>
    private static bool RespetaSeparacion(Vector3Int candidato, HashSet<Vector3Int> yaElegidas, int separacion)
    {
        foreach (Vector3Int otra in yaElegidas)
        {
            int d = Mathf.Max(Mathf.Abs(candidato.x - otra.x),
                    Mathf.Max(Mathf.Abs(candidato.y - otra.y), Mathf.Abs(candidato.z - otra.z)));
            if (d < separacion) return false;
        }
        return true;
    }

    /// <summary>¿A este macro chunk le toca ser Sala Chica según el cupo de su isla?</summary>
    private bool EsChunkSalaDeIsla(int mx, int my, int mz)
    {
        if (!EnIsla(mx, my, mz)) return false;
        return SalasDeIsla(RegionDeChunk(mx, my, mz)).Contains(new Vector3Int(mx, my, mz));
    }

    /// <summary>
    /// Primera RoomData marcada como cuartel de centinelas (elegida por hash si hay varias), o
    /// null si el proyecto no tiene ninguna configurada.
    /// </summary>
    private RoomData ElegirRoomDataCuartel(int mx, int my, int mz)
    {
        if (salasGrandesPosibles == null) return null;

        List<RoomData> cuarteles = null;
        foreach (RoomData s in salasGrandesPosibles)
        {
            if (s == null || !s.esCuartelCentinelas) continue;
            (cuarteles ??= new List<RoomData>()).Add(s);
        }
        if (cuarteles == null) return null;
        if (cuarteles.Count == 1) return cuarteles[0];

        int hash = semillaDelMundo + mx * 30013 + my * 46589 + mz * 61717;
        Random.State prev = Random.state;
        Random.InitState(hash);
        RoomData elegida = cuarteles[Random.Range(0, cuarteles.Count)];
        Random.state = prev;
        return elegida;
    }

    /// <summary>Región (y por lo tanto isla) a la que pertenece un macro chunk.</summary>
    private Vector3Int RegionDeChunk(int mx, int my, int mz)
    {
        int p = Mathf.Max(3, periodoIslas);
        return new Vector3Int(
            Mathf.FloorToInt((float)mx / p),
            Mathf.FloorToInt((float)my / PeriodoVertical),
            Mathf.FloorToInt((float)mz / p));
    }

    /// <summary>Período de las capas en Y (periodoIslasVertical, mínimo 3).</summary>
    private int PeriodoVertical => Mathf.Max(3, periodoIslasVertical);

    /// <summary>
    /// ¿Este chunk FUERA de isla es parte de la columna-pozo que une dos islas apiladas?
    /// La columna de la región ry sigue por el vacío desde el techo de su isla hasta la base de
    /// la isla de arriba (ry+1), que está en la misma X/Z por estar apiladas. Si cualquiera de
    /// las dos es colosal no se tiende: la colosal no tiene columna adentro y el pozo moriría
    /// contra su cáscara.
    /// </summary>
    private bool EsColumnaPozoEnVacio(int mx, int my, int mz)
    {
        if (!islasApiladas) return false;
        Vector3Int r = RegionDeChunk(mx, my, mz);
        Vector3Int c = CentroIsla(r.x, r.y, r.z, out _, out _);
        if (mx != c.x || mz != c.z) return false;
        if (EnIsla(mx, my, mz)) return false;
        return !IslaEsColosal(r.x, r.y, r.z) && !IslaEsColosal(r.x, r.y + 1, r.z);
    }

    /// <summary>¿Este macro chunk cae en una isla que es Sala Colosal?</summary>
    private bool EsIslaColosalDeChunk(int mx, int my, int mz)
    {
        Vector3Int r = RegionDeChunk(mx, my, mz);
        return IslaEsColosal(r.x, r.y, r.z);
    }

    /// <summary>¿Esta CELDA cae dentro del volumen de una sala colosal?</summary>
    private bool CeldaEnIslaColosal(int x, int y, int z)
    {
        int mx = Mathf.FloorToInt((float)x / macroSize);
        int my = Mathf.FloorToInt((float)y / macroSize);
        int mz = Mathf.FloorToInt((float)z / macroSize);
        return EnIsla(mx, my, mz) && EsIslaColosalDeChunk(mx, my, mz);
    }

    /// <summary>
    /// ¿Esta celda es parte de la CÁSCARA sólida de la sala colosal? Lo es si a grosorCascaraColosal
    /// celdas de distancia, sobre cualquiera de los 6 ejes, ya se sale del volumen de la isla.
    /// Se mide sobre el volumen real y no sobre el macro chunk: así la cáscara sigue la forma de
    /// la isla (caja o esfera) sin casos especiales, y el piso queda abajo de todo — no un piso
    /// flotante por macro chunk como haría el tipo 7 apilado.
    /// </summary>
    private bool EsCascaraSalaColosal(int x, int y, int z)
    {
        int g = Mathf.Max(1, grosorCascaraColosal);
        return !CeldaEnIslaColosal(x + g, y, z) || !CeldaEnIslaColosal(x - g, y, z)
            || !CeldaEnIslaColosal(x, y + g, z) || !CeldaEnIslaColosal(x, y - g, z)
            || !CeldaEnIslaColosal(x, y, z + g) || !CeldaEnIslaColosal(x, y, z - g);
    }

    /// <summary>
    /// Relieve tipo tetris de la sala colosal: bloques sólidos que salen hacia adentro desde el
    /// TECHO y desde las PAREDES, con profundidad por bloque (misma idea que FormaComunidad: por
    /// bloques y no celda a celda, para que salgan piezas definidas y no un serrucho).
    ///
    /// Cada bloque arranca pegado a su techo o a su pared y es macizo hasta su profundidad, así que
    /// nunca queda nada flotando. Lo que NO se toca: el piso, y en las paredes la franja de abajo
    /// (el primer nivel de macro chunk entero), que es donde entran los puentes — las bocas hacia
    /// la sala quedan intactas. Determinista por semilla + región + bloque, sin tocar el Random.
    /// </summary>
    private bool EsRelieveSalaColosal(int x, int y, int z)
    {
        if (!relieveColosal) return false;

        int s = macroSize;
        int mx = Mathf.FloorToInt((float)x / s), my = Mathf.FloorToInt((float)y / s), mz = Mathf.FloorToInt((float)z / s);
        Vector3Int region = RegionDeChunk(mx, my, mz);
        Vector3Int c = CentroIsla(region.x, region.y, region.z, out int radio, out int radioY, out _);

        // Interior de la sala (sin la cáscara), en celdas.
        int g = Mathf.Max(1, grosorCascaraColosal);
        int minX = (c.x - radio) * s + g, maxX = (c.x + radio) * s + s - 1 - g;
        int minZ = (c.z - radio) * s + g, maxZ = (c.z + radio) * s + s - 1 - g;
        int minY = (c.y - radioY) * s + g, maxY = (c.y + radioY) * s + s - 1 - g;
        if (x < minX || x > maxX || y < minY || y > maxY || z < minZ || z > maxZ) return false;

        int b = Mathf.Max(1, bloqueRelieveColosal);
        int semilla = semillaDelMundo ^ (region.x * 73939) ^ (region.y * 19391) ^ (region.z * 51283);

        // Que el relieve nunca cierre la sala: como mucho un cuarto del ancho / del alto.
        int topeTecho = Mathf.Max(0, (maxY - minY + 1) / 4);
        int topePared = Mathf.Max(0, (Mathf.Min(maxX - minX, maxZ - minZ) + 1) / 4);

        // TECHO: bloques sobre el plano X/Z.
        int dTecho = ProfundidadBloqueRelieve(semilla, 0, (x - minX) / b, (z - minZ) / b, profundidadRelieveTecho, topeTecho);
        if (y > maxY - dTecho) return true;

        // PAREDES: bloques sobre (largo de la pared, altura). La franja de abajo queda libre.
        int yLibre = minY + s;
        if (y < yLibre) return false;
        int bv = (y - yLibre) / b;
        if (x - minX < ProfundidadBloqueRelieve(semilla, 1, (z - minZ) / b, bv, profundidadRelievePared, topePared)) return true;
        if (maxX - x < ProfundidadBloqueRelieve(semilla, 2, (z - minZ) / b, bv, profundidadRelievePared, topePared)) return true;
        if (z - minZ < ProfundidadBloqueRelieve(semilla, 3, (x - minX) / b, bv, profundidadRelievePared, topePared)) return true;
        if (maxZ - z < ProfundidadBloqueRelieve(semilla, 4, (x - minX) / b, bv, profundidadRelievePared, topePared)) return true;
        return false;
    }

    /// <summary>Profundidad (en celdas) del bloque (bu, bv) de una cara; 0 = ese bloque queda liso.</summary>
    private int ProfundidadBloqueRelieve(int semilla, int cara, int bu, int bv, Vector2Int rango, int tope)
    {
        uint h = (uint)(semilla + cara * 374761393 + bu * 668265263 + bv * 2147483629);
        h ^= h >> 15; h *= 0x2C1B3C6D; h ^= h >> 12; h *= 0x297A2D39; h ^= h >> 15;

        if ((h & 0xFFFF) / 65535f >= probabilidadBloqueRelieveColosal) return 0;

        int min = Mathf.Max(0, Mathf.Min(rango.x, rango.y));
        int max = Mathf.Max(min, Mathf.Max(rango.x, rango.y));
        int d = min + (int)((h >> 16) % (uint)(max - min + 1));
        return Mathf.Min(d, tope);
    }

    private bool EnIsla(int mx, int my, int mz)
    {
        Vector3Int r = RegionDeChunk(mx, my, mz);
        Vector3Int c = CentroIsla(r.x, r.y, r.z, out int radio, out int radioY, out bool esCaja);
        int dx = mx - c.x, dy = my - c.y, dz = mz - c.z;
        if (esCaja)
            return Mathf.Abs(dx) <= radio && Mathf.Abs(dy) <= radioY && Mathf.Abs(dz) <= radio;
        // Elipsoide: radio en X/Z, radioY en Y. (Entero: multiplicado por radio²·radioY² para no
        // usar floats — con radioY == radio es exactamente la esfera de antes.)
        long r2 = (long)radio * radio, rY2 = (long)radioY * radioY;
        return (dx * dx + dz * dz) * rY2 + (long)dy * dy * r2 <= r2 * rY2;
    }

    /// <summary>
    /// ¿Este chunk (fuera de isla) es parte de un puente entre islas vecinas?
    /// Devuelve el tipo de chunk a forzar: 0 = no hay puente, 2 = pasillo Z, 3 = pasillo X,
    /// 5 = cruce (esquina de camino en L o superposición de puentes).
    /// Cada región decide por hash si tiene puente hacia +X y hacia +Z (probabilidadPuente).
    /// El camino es una L: desde el centro de la isla A a lo largo de X hasta la x del centro
    /// de B, luego a lo largo de Z. Corre en my = ry*p (base de las islas de esa capa).
    /// </summary>
    private int TipoPuente(int mx, int my, int mz)
    {
        int p = Mathf.Max(3, periodoIslas);
        int pY = PeriodoVertical;
        int ry = Mathf.FloorToInt((float)my / pY);
        if (my != ry * pY) return 0; // puentes solo en el nivel base de cada capa

        int rx = Mathf.FloorToInt((float)mx / p);
        int rz = Mathf.FloorToInt((float)mz / p);

        bool enX = false, enZ = false;
        // 4 puentes candidatos pueden pasar por esta región: los 2 propios (hacia +X / +Z)
        // y los entrantes del vecino -X y del vecino -Z.
        ChequearSegmentoPuente(rx, ry, rz, true, mx, mz, ref enX, ref enZ);
        ChequearSegmentoPuente(rx, ry, rz, false, mx, mz, ref enX, ref enZ);
        ChequearSegmentoPuente(rx - 1, ry, rz, true, mx, mz, ref enX, ref enZ);
        ChequearSegmentoPuente(rx, ry, rz - 1, false, mx, mz, ref enX, ref enZ);

        if (enX && enZ) return 5;
        if (enX) return 3;
        if (enZ) return 2;
        return 0;
    }

    /// <summary>
    /// ¿Qué puentes salientes (+X / +Z) tiene la isla de esta región? Se deciden juntos por
    /// hash, y si AMBOS rolls fallan se fuerza el de +X: toda isla tiene SIEMPRE al menos una
    /// conexión saliente (más las entrantes de sus vecinas) — sin islas huérfanas.
    /// </summary>
    private void PuentesDeRegion(int rx, int ry, int rz, out bool hayX, out bool hayZ)
    {
        int hash = semillaDelMundo + rx * 92821 + ry * 31469 + rz * 57943;
        Random.State prev = Random.state;
        Random.InitState(hash);
        hayX = Random.value <= probabilidadPuente;
        hayZ = Random.value <= probabilidadPuente;
        Random.state = prev;
        if (!hayX && !hayZ) hayX = true; // garantía: nunca una isla sin salida
    }

    private void ChequearSegmentoPuente(int rx, int ry, int rz, bool haciaX, int mx, int mz, ref bool enX, ref bool enZ)
    {
        // ¿Existe el puente de esta región hacia +X (o +Z)?
        PuentesDeRegion(rx, ry, rz, out bool hayPuenteX, out bool hayPuenteZ);
        bool hay = haciaX ? hayPuenteX : hayPuenteZ;
        if (!hay) return;

        Vector3Int a = CentroIsla(rx, ry, rz, out _, out _);
        Vector3Int b = haciaX ? CentroIsla(rx + 1, ry, rz, out _, out _)
                              : CentroIsla(rx, ry, rz + 1, out _, out _);

        // Camino en L: X primero (en z = a.z), luego Z (en x = b.x)
        if (mz == a.z && mx >= Mathf.Min(a.x, b.x) && mx <= Mathf.Max(a.x, b.x)) enX = true;
        if (mx == b.x && mz >= Mathf.Min(a.z, b.z) && mz <= Mathf.Max(a.z, b.z)) enZ = true;
    }
}
