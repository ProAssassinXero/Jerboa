using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public GameObject mainMenu;
    public bool StartGameBool;
    public bool doneDisable;
    public bool returnToMainMenu;
    public bool resetToNewLocation;
    public bool pressedReset;
    public bool creditsOpen;
    public Animator playerCharAnimator;
    public GameObject playerCharacter;
    public GameObject levelSelection;
    public Vector2 mainMenuStartPos;
    public Vector2 creditsStartPos;
    public float creditsYPos;
    public float playerCharacterStartPosX;

    public GameObject Credits;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //player
        playerCharacter = GameObject.FindGameObjectWithTag("Player");
        playerCharAnimator = GameObject.FindGameObjectWithTag("Player").GetComponent<Animator>();
        playerCharacterStartPosX = playerCharacter.transform.position.x;
        // main menu
        mainMenu = GameObject.FindGameObjectWithTag("MainMenu");
        mainMenuStartPos = mainMenu.transform.position;
        // level selection
        levelSelection = GameObject.FindGameObjectWithTag("LevelSelection");
        // credits
        Credits = GameObject.FindGameObjectWithTag("Credits");
        creditsStartPos = Credits.transform.localPosition;
        Credits.SetActive(false);

    }
    private void FixedUpdate()
    {
        // Main menu start game_____________________________________________________________________________
        if (StartGameBool)
        {
            Vector2 xPos = mainMenu.transform.position;
            xPos.x = Mathf.Lerp(mainMenu.transform.position.x, mainMenu.transform.position.x - 2000, Time.deltaTime * 1f);
            mainMenu.transform.position = xPos;

            Vector3 euler = mainMenu.transform.eulerAngles;
            euler.z = Mathf.Lerp(euler.z, 30, Time.deltaTime * 0.8f);
            mainMenu.transform.eulerAngles = euler;

            playerCharacter.transform.position = Vector2.MoveTowards(playerCharacter.transform.position, new Vector2(playerCharacterStartPosX + 6000, playerCharacter.transform.position.y), Time.deltaTime * 1300f);
            playerCharAnimator.SetBool("StartGame", true);
            doneDisable = true;
            returnToMainMenu = false;
            if (doneDisable)
            {
                StartCoroutine(StartGameCoroutine());
                doneDisable = false;
            }
        }
        // Main menu return to main menu_____________________________________________________________________________
        if (returnToMainMenu && !resetToNewLocation && !StartGameBool)
        {
            playerCharacter.SetActive(true);
            mainMenu.SetActive(true);
            StartGameBool = false;

            Vector3 euler = mainMenu.transform.eulerAngles;
            euler.z = 0;
            mainMenu.transform.eulerAngles = euler;
            mainMenu.transform.position = Vector2.MoveTowards(mainMenu.transform.position, mainMenuStartPos, Time.deltaTime * 1000f);
            playerCharacter.transform.position = Vector2.MoveTowards(playerCharacter.transform.position, new Vector2(playerCharacterStartPosX, playerCharacter.transform.position.y), Time.deltaTime * 600f);
        }

        // Resetting the game state when player character and main menu are back to their starting positions
        if (playerCharacter.transform.position.x >= playerCharacterStartPosX - 1 && playerCharacter.transform.position.x <= playerCharacterStartPosX + 1 && mainMenu.transform.position.x >= mainMenuStartPos.x - 1 && mainMenu.transform.position.x <= mainMenuStartPos.x + 1)
        {
            playerCharAnimator.SetBool("StartGame", false);
            doneDisable = false;
            pressedReset = false;
            returnToMainMenu = false;
        }
        if (playerCharacter.transform.position.x >= playerCharacterStartPosX - 1 && playerCharacter.transform.position.x <= playerCharacterStartPosX + 1)
        {
            playerCharAnimator.SetBool("StartGame", false);
        }

        // Credits & Special Thanks_____________________________________________________________________________
        if (creditsOpen)
        {
            Credits.SetActive(true);
            Credits.transform.localPosition = new Vector2(Credits.transform.localPosition.x, Mathf.MoveTowards(Credits.transform.localPosition.y, creditsStartPos.y, Time.deltaTime * 1000f));
        }
        else if (!creditsOpen)
        {
            Credits.transform.localPosition = new Vector2(Credits.transform.localPosition.x, Mathf.MoveTowards(Credits.transform.localPosition.y, 450f, Time.deltaTime * 1000f));
        }
    }

    // Main menu_____________________________________________________________________________
    public void StartGame()
    {
        StartGameBool = true;
    }

    public IEnumerator StartGameCoroutine()
    {
        pressedReset = false;
        yield return new WaitForSeconds(3f);
        if (StartGameBool)
        {
            playerCharacter.SetActive(false);
            mainMenu.SetActive(false);
            StartGameBool = false;
            doneDisable = true;
        }
    }

    // Main menu return to main menu_____________________________________________________________________________
    public void ReturnToMainMenu()
    {
        if (!pressedReset)
        {
            resetToNewLocation = true;
            StartGameBool = false;
            pressedReset = true;

            if (resetToNewLocation)
            {
                playerCharacter.SetActive(true);
                mainMenu.SetActive(true);
                playerCharAnimator.SetBool("StartGame", true);
                playerCharacter.transform.position = new Vector2(playerCharacterStartPosX - 800, playerCharacter.transform.position.y);
                mainMenu.transform.position = new Vector2(-800, mainMenu.transform.position.y);
                mainMenu.transform.eulerAngles = new Vector2(mainMenu.transform.eulerAngles.x, mainMenu.transform.eulerAngles.y);
                resetToNewLocation = false;
                returnToMainMenu = true;
            }
        }
        StopAllCoroutines();
    }

    // Credits & Special Thanks_____________________________________________________________________________
    public void OpenCredits()
    {
        creditsOpen = true;
    }

    public void CloseCredits()
    {
        creditsOpen = false;
    }




    // Quit game_____________________________________________________________________________
    public void QuitGame()
    {
        Application.Quit();
    }

    // Level Buttons____________________________________________________
    public void Level_1()
    {
        SceneManager.LoadScene(1);
    }
    public void Level_2()
    {
        SceneManager.LoadScene(2);
    }
    public void Level_3()
    {
        SceneManager.LoadScene(3);
    }
    public void Level_4()
    {
        SceneManager.LoadScene(4);
    }
    public void Level_5()
    {
        SceneManager.LoadScene(5);
    }
}
