
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButtonGenerator : MonoBehaviour
{
    [Header("Button Setup")]
    public GameObject buttonPrefab;
    public Transform buttonContainer;

    [Header("Level Settings")]
    public int totalLevels = 30;
    public int unlockedLevels = 1;

    [Header("Scene Manager")]
    public LevelSelectionManager levelManager;

    private void Start()
    {
        GenerateButtons();
    }

    public void GenerateButtons()
    {
        if (buttonPrefab == null ||
            buttonContainer == null ||
            levelManager == null)
        {
            Debug.LogError(
                "Level Button Generator is missing references."
            );
            return;
        }

        // Remove previously generated buttons.
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        // Generate all level buttons.
        for (int i = 1; i <= totalLevels; i++)
        {
            int levelNumber = i;

            GameObject newButton = Instantiate(
                buttonPrefab,
                buttonContainer
            );

            newButton.name = "LevelButton_" + levelNumber;

            Button button = newButton.GetComponent<Button>();

            TMP_Text buttonText =
                newButton.GetComponentInChildren<TMP_Text>();

            if (button == null || buttonText == null)
            {
                Debug.LogError(
                    "Button prefab needs a Button component and TMP text."
                );

                Destroy(newButton);
                continue;
            }

            buttonText.text = levelNumber.ToString();

            // Only unlocked levels can be selected.
            bool isUnlocked = levelNumber <= unlockedLevels;

            button.interactable = isUnlocked;

            button.onClick.RemoveAllListeners();

            if (isUnlocked)
            {
                button.onClick.AddListener(() =>
                {
                    levelManager.SelectLevel(
                        "Level_" + levelNumber
                    );
                });
            }
        }

        Debug.Log(
            "Generated " + totalLevels + " level buttons."
        );
    }
}
