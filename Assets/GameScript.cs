using System.Collections.Generic;
using UnityEngine;

public class GameScript : MonoBehaviour
{
    string scene;
    public GameObject startText;
    public GameObject gameplayText;
    public GameObject playerPrefab;
    GameObject player;
    private const float playerMovementSpeed = 5;

    float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // InitStartScene();
        InitGameplayScene();
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
        if (scene == "gameplay")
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
        timer = 30;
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
