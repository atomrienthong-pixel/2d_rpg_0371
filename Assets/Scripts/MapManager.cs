using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;


public class MapManager : MonoBehaviour
{
    [SerializeField]
    private Player player;
    public Player Player { get { return player; } }

    [SerializeField]
    private Tilemap theMap;
    public Tilemap TheMap { get { return theMap; } }

    [SerializeField]
    private GameObject playerPrefab;

    [SerializeField]
    private AreaExit[] areaExits;
    public AreaExit[] AreaExits { get { return areaExits; } }

    [SerializeField]
    private Hero[] heroes;
    public Hero[] Heroes { get { return heroes; } set { heroes = value; } }

    public static MapManager instance;

    void Awake()
    {
        instance = this;

        if (Settings.isNewGame)
            GeneratePlayer();
        else

            player = FindPlayer();
        if (Settings.isWarping)
            MovePlayerToSpawnPoint();
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public Player FindPlayer()
    {
        return FindAnyObjectByType<Player>();
    }

    private void GeneratePlayer()
    {
        GameObject playerObj = Instantiate(playerPrefab);
        player = playerObj.GetComponent<Player>();

        Settings.isNewGame = false;
    }

    private void MovePlayerToSpawnPoint()
    {
        int id = Settings.enterPointId;
        player.transform.position = areaExits[id].SpawnPoint.transform.position;
        Settings.isWarping = false;
    }

}
