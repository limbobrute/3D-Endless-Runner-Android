using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Tooltip("Save data location. This is a scriptable object in the project")] public DataHolder dataHolder;
    [Tooltip("Player movement script")] public SwipeDetect swipe;
    [Header("GUI")]
    public GameObject Buttons;
    public GameObject CoinButton;
    public TextMeshProUGUI CostShower;
    public TextMeshProUGUI HeldCoinUI;
    public TextMeshProUGUI DistanceUI;
    [Header("Platforms")]
    public GameObject[] Platforms = new GameObject[0];
    [Tooltip("Increase the speed of the platforms by this multiplier. Must be greater than 0.")] public float GlobalSpeedMulti = 1f;
    [System.Obsolete] public float UpRampMod = 0f;
    [System.Obsolete] public float DownRampMod = 0f;
    public int CoinSpawnChance = 15;

    [SerializeField] GameObject JumpingObstcale;
    [SerializeField] GameObject Coin;
    [SerializeField] int CoinsHeld = 0;
    [SerializeField] int Distance = 0;
    [SerializeField] int DistanceThreshold = 50;
    [System.Obsolete] float YSpawn = 0.0f;
    [SerializeField] private bool GameOver = false;
    [SerializeField] private bool CanSpawn = true;
    [System.Obsolete] private bool RampedUp = false;
    [System.Obsolete] private bool RampedDown = false;

    /// <summary>
    /// Makes sure that there is only 1 instance of this script in the current scene upon being loaded
    /// </summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        { Destroy(this); }
        else
        { Instance = this; }
    }

    private void Start()
    {
        CoinsHeld = dataHolder.SavedCoins;
        CoinSpawnChance += dataHolder.CoinSpawnIncrease;
        HeldCoinUI.text = "$ " + CoinsHeld.ToString();
    }

    /// <summary>
    /// Used to track how far the player has 'traveled' in their current attempt
    /// </summary>
   
    public void IncreaseDistance()
    {
        Distance++;
        DistanceUI.text = Distance.ToString();
        if(Distance == DistanceThreshold)
        {
            DistanceThreshold = (int)(DistanceThreshold * 1.5f);
            GlobalSpeedMulti += 0.2f;

        }
    }

    /// <summary>
    /// Used to generate platforms for the player to create the endless runner game loop.
    /// </summary>
    public void Spawn()
    {
        if (CanSpawn)//This is for testing specific platforms or situations
        {
            int rand = Random.Range(0, Platforms.Length);
            GameObject platform = Instantiate(Platforms[rand], new Vector3(0f, 0f, 9f), Quaternion.Euler(0f, 90f, 0f));

            Platforms plat = platform.GetComponent<Platforms>();
            /* This logic won't be used unless ramps are reintroduced
            if (plat.UpRamp || plat.DownRamp)
            {
                if (plat.DownRamp && RampedUp)
                { RampedUp = false; }
                else if (plat.UpRamp && RampedDown)
                { RampedDown = false; }

                if (plat.UpRamp && !RampedUp)
                {
                    SetYSpawn(UpRampMod);
                    platform.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
                    RampedUp = true;
                }
                else if (plat.UpRamp && RampedUp)
                { Destroy(platform); Spawn(); }

                if (plat.DownRamp && !RampedDown)
                {
                    SetYSpawn(DownRampMod);
                    platform.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
                    RampedDown = true;
                }
                else if (plat.DownRamp && RampedDown)
                { Destroy(platform); Spawn(); }
            }*/
        }
    }

    /// <summary>
    /// This is used by ramps to set the Y-level of the player model
    /// </summary>
    /// <param name="ySpawn">Amount to modify the Player's Y-level</param>
    [System.Obsolete]public void SetYSpawn(float ySpawn)
    { YSpawn += ySpawn; }


    /// <summary>
    /// End the current run and move the player to the post-run menu
    /// </summary>
    public void GameEnd()
    {
        GameOver = true;
        swipe.enabled = false;
        Buttons.SetActive(true);
        CheckValidUpgrade();
        GlobalSpeedMulti = 0f;
    }

    /// <summary>
    /// Allow the player to start a new attempt.
    /// </summary>
    public void StartAgain()
    {
        dataHolder.SavedCoins = CoinsHeld;
        GameOver = false;
        swipe.enabled = true;
        Buttons.SetActive(false);
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    /// <summary>
    /// Increase the spawn rate of coins
    /// </summary>
    /// <param name="increase">How much to increase the rate that coins spawn at. Needs to be between 0 and 100, inclusive</param>
    public void IncreaseCoinSpawn(int increase)
    {
        dataHolder.CoinSpawnIncrease += increase;
        dataHolder.CoinSpawnCost += 5;
        CoinsHeld -= dataHolder.CoinSpawnCost;
        HeldCoinUI.text = "$ " + CoinsHeld.ToString();
        CoinSpawnChance += increase;
        Debug.Log("Increased Coin Spawn rate, which is now " + CoinSpawnChance.ToString() + "%");
    }

    /// <summary>
    /// Checks that the player has enough coin to purchase the given upgrade
    /// </summary>
    public void CheckValidUpgrade()
    {
        CostShower.text = "Cost $ " + dataHolder.CoinSpawnCost.ToString();
        Button button = CoinButton.GetComponent<Button>();
        if(CoinsHeld < dataHolder.CoinSpawnCost)
        { button.interactable = false; }
        else 
        { button.interactable = true;}
    }

    /// <summary>
    /// Track the amount of coins the player currently has. Coins unspent carry between runs
    /// </summary>
    public void AddCoin()
    {
        CoinsHeld++;
        HeldCoinUI.text = "$ " + CoinsHeld.ToString();
    }

    /// <summary>
    /// Allows platforms to have a public reference to the coin object
    /// </summary>
    /// <returns>Coin Object</returns>
    public GameObject CoinObj()
    {
        return Coin;
    }

    /// <summary>
    /// Allows platforms to have a public reference to the obscatle that players must jump over
    /// </summary>
    /// <returns>Obscatle for the Player to jump over</returns>
    public GameObject FootObj()
    {
        return JumpingObstcale;
    }
}
