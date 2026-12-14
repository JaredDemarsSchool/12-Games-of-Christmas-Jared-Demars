using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // void Start()
    // {
    //
    // }

    // Update is called once per frame
    //     void Update()
    //     {
    //
    //     }


    public void OnCollisionEnter2D(Collision2D other)
    {
        // Debug.Log("im in");
        var gameScript = GameObject.Find("GameManager").GetComponent<GameScript>();
        switch (other.gameObject.tag)
        {
            case "Present":
                gameScript.score += 1;
                gameScript.presents.Remove(other.gameObject);
                Destroy(other.gameObject);
                break;
            case "Coal":
                gameScript.timer -= 1;
                gameScript.coalLumps.Remove(other.gameObject);
                Destroy(other.gameObject);
                break;
        }
    }
}
