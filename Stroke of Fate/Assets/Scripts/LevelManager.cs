using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FMODUnity;

public class LevelManager : MonoBehaviour
{
    public GameObject[] levels; // Assign Level_1, Level_2, etc., here in the Inspector
    [SerializeField] private Camera mainCamera; // Assign the main camera in the Inspector
    [SerializeField] private GameObject rightColumn;

    [SerializeField] private Image InventoryBG; // Assign the InventoryBG Image in the Inspector

    private int currentLevelIndex = 0;
    public int par = 5; // Default par value, can be adjusted per level if needed
    [SerializeField] private int[] levelPars;
    private int defaultPar;
    [SerializeField] private TMP_Text parText;
    [SerializeField] private StudioEventEmitter eventEmitter;
    [SerializeField] private string levelsCompleted = "Levels Completed";
    private string grasslandBGColor = "#00FFFF"; // Cyan
    private string volcanoBGColor = "#392021"; // Dark Red
    private string dungeonBGColor = "#181425"; // Navy Blue
    private string cosmicBGColor = "#18205D"; // Blue

    private void Awake()
    {
        defaultPar = par;
        SetParForLevel(currentLevelIndex);
    }

    private void Start()
    {
        SetInventoryBGVisible(false);
        UpdateBackgroundColor();
    }

    public void LoadLevel(int index)
    {
        // Ensure index doesn't exceed total levels
        if (index < 0 || index >= levels.Length) return;

        // Deactivate all levels first
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].SetActive(false);
        }

        currentLevelIndex = index;
        SetParForLevel(index);

        // Activate the target level
        levels[index].SetActive(true);
        SetInventoryBGVisible(currentLevelIndex > 0);
        UpdateBackgroundColor();
    }

    private void SetParForLevel(int index)
    {
        par = levelPars != null && index < levelPars.Length
            ? levelPars[index]
            : defaultPar;
        if (parText != null)
        {
            parText.text = $"Par {par}";
        }
    }

    // Call this method when the current level is finished
    public void CompleteCurrentLevel()
    {
        int nextLevelIndex = currentLevelIndex + 1;
        eventEmitter.SetParameter(levelsCompleted, nextLevelIndex);

        if (currentLevelIndex == 0)
        {
            GameObject column = rightColumn != null ? rightColumn : GameObject.Find("Right Column");
            if (column == null)
            {
                Debug.LogError("Could not find an active GameObject named 'Right Column'.", this);
            }
            else
            {
                column.SetActive(false);
            }
        }

        if (nextLevelIndex < levels.Length)
        {
            // Instantly transition to the next level
            LoadLevel(nextLevelIndex);
        }
        else
        {
            Debug.Log("Game Cleared! No more levels.");
        }
    }

    private void SetInventoryBGVisible(bool visible)
    {
        if (InventoryBG == null)
        {
            GameObject inventoryObject = GameObject.Find("InventoryBG");
            if (inventoryObject != null)
            {
                InventoryBG = inventoryObject.GetComponent<Image>();
            }
        }

        if (InventoryBG == null)
        {
            Debug.LogError("Assign the InventoryBG Image or name its GameObject 'InventoryBG'.", this);
            return;
        }

        InventoryBG.gameObject.SetActive(visible);
    }

    private void UpdateBackgroundColor()
    {
        if (mainCamera == null)
        {
            return;
        }

        string backgroundHexColor;
        if (currentLevelIndex < 5)
        {
            backgroundHexColor = grasslandBGColor;
        }
        else if (currentLevelIndex < 8)
        {
            backgroundHexColor = volcanoBGColor;
        }
        else if (currentLevelIndex < 11)
        {
            backgroundHexColor = dungeonBGColor;
        }
        else
        {
            backgroundHexColor = cosmicBGColor;
        }

        if (ColorUtility.TryParseHtmlString(backgroundHexColor, out Color color))
        {
            mainCamera.backgroundColor = color;
        }
        else
        {
            Debug.LogError($"Invalid camera background hex: {backgroundHexColor}", this);
        }
    }
}