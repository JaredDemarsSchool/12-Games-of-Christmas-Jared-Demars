using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameScript : MonoBehaviour
{
    string scene;
    public GameObject startText;
    public GameObject gameplayText;
    public GameObject playerPrefab;
    GameObject player;
    private const float playerMovementSpeed = 5;

    public GameObject endText;

    float timer;
    uint score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitStartScene();
        // InitGameplayScene();
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
        if (scene == "gameplay")
            UpdateGameplayScene();
    }

    private void UpdateGameplayScene()
    {
        if (timer <= 0)
            InitEndScene();
        GameObject.FindWithTag("Text").GetComponent<TextMeshProUGUI>().text = $"Score: {score}\nTime: {timer:F1}";
        timer -= Time.deltaTime;
    }

    private void InitStartScene()
    {
        scene = "start";
        ClearText();
        Instantiate(startText, GameObject.Find("Canvas").transform);
    }

    private void InitGameplayScene()
    {
        scene = "gameplay";
        ClearText();
        Instantiate(gameplayText, GameObject.Find("Canvas").transform);
        player = Instantiate(playerPrefab, new Vector3(0, -4), Quaternion.identity);
        timer = 5;
        score = 0;
    }

    private void InitEndScene()
    {
        scene = "end";
        ClearText();
        Destroy(player);
        var text = Instantiate(endText, GameObject.Find("Canvas").transform);
        var won = score >= 5;
        var wonText = won ? "won" : "lost";
        var howToWin = won ? "" : "Get at least 5 points to win.\n";
        text.GetComponent<TextMeshProUGUI>().text = $"Game over\nScore: {score}\nYou {wonText}!\n{howToWin}Press ENTER to restart.";
    }

    private void HandleInput()
    {
        switch (scene)
        {
            case "start":
                if (Input.GetKeyDown(KeyCode.Return))
                    InitGameplayScene();
                break;
            case "gameplay":
                if (Input.GetKey(KeyCode.LeftArrow))
                    player.GetComponent<Transform>().position += Vector3.left * Time.deltaTime * playerMovementSpeed;
                if (Input.GetKey(KeyCode.RightArrow))
                    player.GetComponent<Transform>().position += Vector3.right * Time.deltaTime * playerMovementSpeed;
                if (Mathf.Abs(player.GetComponent<Transform>().position.x) > 8)
                {
                    var pos = player.GetComponent<Transform>().position;
                    pos.x = Mathf.Clamp(pos.x, -8, 8);
                    player.GetComponent<Transform>().position = pos;
                }
                break;
            case "end":
                if (Input.GetKeyDown(KeyCode.Return))
                    InitGameplayScene();
                break;
        }
    }

    private void ClearText()
    {
        var list = new List<GameObject>();
        GameObject.FindGameObjectsWithTag("Text", list);
        foreach (var textObj in list)
            Destroy(textObj);
    }
}
