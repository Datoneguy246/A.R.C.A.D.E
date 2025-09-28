using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;

public class GameManager : MonoBehaviour
{
    static GameManager singleton;

    // FSM
    public enum GameState
    {
        BUILDING,
        PILOTTING,
        RUN_OVER
    }
    private GameState currentState = GameState.BUILDING;

    private void SetGameState(GameState s)
    {
        currentState = s;

        // Activate certain state behaviour
        switch (currentState)
        {
            case GameState.BUILDING:
                Music.CrossfadeToLose();
                foreach (Rigidbody2D rb in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None))
                {
                    if (!rb.GetComponent<ConnectorSlot>())
                        rb.bodyType = RigidbodyType2D.Static;
                }
                CameraController.SetScreenOffset(Vector2.zero);
                ConnectorSlot.Activate(false);
                SetCreating(true);
                AlterFunds(0);
                runoverUI.SetActive(false);
                pilotUI.SetActive(false);
                buildUI.SetActive(true);
                break;
            case GameState.PILOTTING:
                Music.CrossfadeToMain();
                foreach (Rigidbody2D rb in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None))
                {
                    rb.bodyType = RigidbodyType2D.Dynamic;
                }
                foreach (ConnectorSlot cs in FindObjectsByType<ConnectorSlot>(FindObjectsSortMode.None))
                {
                    Destroy(cs.gameObject);
                }
                foreach (WeatherBalloon balloon in FindObjectsByType<WeatherBalloon>(FindObjectsSortMode.None))
                {
                    balloon.GetComponent<Animator>().SetTrigger("Inflate");
                }
                CameraController.SetScreenOffset(camPilottingScreenOffset);
                runoverUI.SetActive(false);
                pilotUI.SetActive(true);
                buildUI.SetActive(false);
                break;
            case GameState.RUN_OVER:
                Music.CrossfadeToLose();
                runoverUI.SetActive(true);
                pilotUI.SetActive(false);
                buildUI.SetActive(false);
                break;
        }
    }

    public static GameState GetGameState()
    {
        return singleton.currentState;
    }

    public static bool isCreating()
    {
        return singleton.creating;
    }

    // Vars
    private Vector2 camPilottingScreenOffset;
    private int highestPointInRun = 0;

    // Build
    private ComponentData selectedComponent;
    [SerializeField] private float buildBudget = 10;

    [Header("UI")]
    [SerializeField] private Button createButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private TextMeshProUGUI fundsTxt;
    [SerializeField] private TextMeshProUGUI heightTxt;
    [SerializeField] private GameObject buildUI;
    [SerializeField] private GameObject pilotUI;
    [SerializeField] private GameObject runoverUI;
    [SerializeField] private GameObject fadeInScreen;
    [SerializeField] private TextMeshProUGUI runoverSummary;

    void Awake()
    {
        singleton = this;
        buildBudget = PlayerPrefs.HasKey("funds") ? PlayerPrefs.GetFloat("funds") : 15;
        PlayerPrefs.SetFloat("funds", buildBudget);
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.DeleteKey("funds");
    }

    void Start()
    {
        singleton = this;
        camPilottingScreenOffset = CameraController.GetScreenOffset();

        // Start off in BUILDING mode
        SetGameState(GameState.BUILDING);
        StartCoroutine(DeleteFadeIn());
    }

    IEnumerator DeleteFadeIn()
    {
        yield return new WaitForSeconds(1);
        Destroy(fadeInScreen);
    }

    // BUILD MODE FUNCTIONS
    private bool creating = true;
    public void SetCreating(bool v)
    {
        creating = v;
        createButton.image.color = v ? Color.green : Color.gray;
        deleteButton.image.color = !v ? Color.red : Color.gray;
    }

    public void SelectBuildComponent(ComponentData c)
    {
        SetCreating(true);
        singleton.selectedComponent = c;
        ConnectorSlot.Activate(true);
    }

    public static ComponentData GetSelectedComponent()
    {
        return singleton.selectedComponent;
    }

    public static void AlterFunds(float diff)
    {
        singleton.buildBudget += diff;
        singleton.fundsTxt.text = "Remaining Funds: <color=green>$" + singleton.buildBudget + "</color>";
    }

    public static bool HasMoney(float diff)
    {
        return singleton.buildBudget + diff >= 0;
    }

    // PILOT MODE FUNCTIONS
    public void Pilot()
    {
        SetGameState(GameState.PILOTTING);
        EnvPilotTrigger.Instance.BeginPilot();
    }

    void Update()
    {
        if (currentState == GameState.PILOTTING && GameObject.FindWithTag("CommandCrate") != null)
        {
            int height = Mathf.Max((int)Mathf.Floor(GameObject.FindWithTag("CommandCrate").transform.position.y), 0);
            if (height > highestPointInRun)
                highestPointInRun = height;

            heightTxt.text = height + "m\n<size=24>Best: " + highestPointInRun + "m</size>";
        }
    }

    public static void EndRun()
    {
        singleton.StartCoroutine(endRun());
        

    }
    // Turn all coins into the bank and update the UI.
    public void BankCoins()
    {
        float allCoins = coins;
        float newFunds = PlayerPrefs.GetFloat("funds") + allCoins;
        PlayerPrefs.SetFloat("funds", newFunds);
        coins = 0;
        runoverSummary.text = $"Coins Collected: {allCoins}\nNew Balance: {newFunds}";
    }

    static IEnumerator endRun()
    {
        CameraController.Activate(false);
        singleton.BankCoins();
        yield return new WaitForSeconds(1f);
        singleton.SetGameState(GameState.RUN_OVER);
        yield return new WaitForSeconds(3f);
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(2);
    }
    private int coins = 0;
    public static void AddCoin()
    {
        singleton.coins++;
        AudioManager.Play("Collect_Money", 1, 1, false);
    }
}
