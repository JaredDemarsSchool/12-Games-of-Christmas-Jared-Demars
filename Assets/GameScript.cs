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
    private const float presentMovementSpeed = 5;
    private const float coalMovementSpeed = 7;

    public GameObject endText;

    public GameObject presentPrefab;
    public GameObject coalPrefab;

    public readonly List<GameObject> presents = new();
    public readonly List<GameObject> coalLumps = new();

    public float timer;
    public uint score;
    float spawnTimer;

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
            InitEndScene(score >= 10);
        GameObject.FindWithTag("Text").GetComponent<TextMeshProUGUI>().text = $"Score: {score}\nTime: {timer:F1}";
        if (spawnTimer <= 0)
        {
            var isCoal = Random.value < 0.25;
            var pos = new Vector3(Random.Range(-8f, 8f), 4);
            if (isCoal)
            {
                var coalLump = Instantiate(coalPrefab, pos, Quaternion.identity);
                coalLumps.Add(coalLump);
            }
            else
            {
                var present = Instantiate(presentPrefab, pos, Quaternion.identity);
                presents.Add(present);
            }
            spawnTimer = 1;
        }
        foreach (var present in presents)
            present.GetComponent<Transform>().position += Vector3.down * Time.deltaTime * presentMovementSpeed;
        foreach (var coalLump in coalLumps)
            coalLump.GetComponent<Transform>().position += Vector3.down * Time.deltaTime * coalMovementSpeed;

        timer -= Time.deltaTime;
        spawnTimer -= Time.deltaTime;
        // Debug.Log(spawnTimer);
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
        timer = 30;
        spawnTimer = 1;
        score = 0;
    }

    private void InitEndScene(bool won)
    {
        scene = "end";
        ClearText();
        Destroy(player);
        foreach (var present in presents)
            Destroy(present);
        foreach (var coalLump in coalLumps)
            Destroy(coalLump);
        presents.Clear();
        coalLumps.Clear();
        var text = Instantiate(endText, GameObject.Find("Canvas").transform);
        // var won = score >= 10;
        var wonText = won ? "won" : "lost";
        var howToWin = won ? "" : "Get at least 10 points to win.\n";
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
