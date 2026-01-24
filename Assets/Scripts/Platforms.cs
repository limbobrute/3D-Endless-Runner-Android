using UnityEngine;

public class Platforms : MonoBehaviour
{
    GameManager gameManager;
    GameObject Coin;
    GameObject FootObs;
    [Tooltip("Is this the starting platform for the run")]public bool isFirst;
    [System.Obsolete] public bool UpRamp;
    [System.Obsolete] public bool DownRamp;
    public GameObject[] SpawnPoints;
    [System.Obsolete] public float RampYSpawn = 0f;
    [Tooltip("Base speed for this platform")]public float speed = 2f;
    private bool hasSpawned = false;
    [SerializeField] int CoinSpawnChance;

    /// <summary>
    /// When a platform is spawned in by the Game Manager, this will establish a reference since there's only 1 in the scene
    /// </summary>
    private void Start()
    {
        gameManager = GameManager.Instance;
        Coin = gameManager.CoinObj();
        FootObs = gameManager.FootObj();
        CoinSpawnChance = gameManager.CoinSpawnChance;

        /*if (UpRamp)
        { gameManager.SetYSpawn(RampYSpawn); }*/

        if (!isFirst)
        { CoinAndFootObs(); }
    }
    private void Update()
    {
        float UpdatedSpeed = speed * gameManager.GlobalSpeedMulti;//Determine how fast based on the distance traveled in this attempt
        float z = transform.position.z;//Because of how objects are facing, the platforms travel along the Z-axis
        z = z - (UpdatedSpeed * Time.deltaTime);//Determine where the platform should be
        transform.position = new Vector3(transform.position.x, transform.position.y, z);//Move the platform
        
        /*Start check to see if a new platform needs to be spawned in*/
        if(transform.position.z >= -0.1f && transform.position.z <= 0.1f && !hasSpawned && gameObject.CompareTag("Ground") && !(UpRamp || DownRamp))
        {
            gameManager.Spawn(); 
            hasSpawned = true;
        }
        else if(transform.position.z >= -4.1f && transform.position.z <= -3.9f && !hasSpawned && gameObject.CompareTag("Ground") && (UpRamp || DownRamp))
        {
            gameManager.Spawn();
            hasSpawned = true;
        }
        /*End check to spawn in a new platform*/

        if(transform.position.z <= -18.8f)
        { Destroy(this.gameObject); }//Fewer objects mean less resources used by the device
    }

    /// <summary>
    /// Randomly determine if and where coins and other objects spawn in on the platform. Spawn rates are obtained from the Game Manager
    /// </summary>
    void CoinAndFootObs()
    {
        foreach(GameObject obj in SpawnPoints) 
        {
            int rand = Random.Range(0, 101);
            if(rand <= CoinSpawnChance)
            {
                Instantiate(Coin, obj.transform.position, Quaternion.Euler(0f, 90f, 0f), this.transform);
            }
            else if(rand <= CoinSpawnChance + 5f)
            {
                GameObject temp = Instantiate(FootObs, obj.transform.position, Quaternion.Euler(0f, 0f, 0f), this.transform);
                Vector3 pos = temp.transform.position;//This is here to adjust the postion of a foot osbcatle based on it's scaling. For now, this is simple due to it being a cube.
                pos.y = pos.y - 0.1f;
                temp.transform.position = pos;
            }
        }
    }
}
