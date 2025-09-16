using UnityEngine;

public class SinRocket : MonoBehaviour
{
    // Player stuff idk
    public Transform CircP;

    // Rocket
    private GameObject Rockit;
    public float rocketSalvo;
    public float degrees = 360;

    float timeNum;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Move
        if (Input.GetKeyDown(KeyCode.W))
        {
            CircP.Translate(0, 0.005f, 0);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            CircP.Translate(0, -0.005f, 0);
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            CircP.Translate(-0.005f, 0, 0);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            CircP.Translate(0.005f, 0, 0);
        }

        // Rocket Spawn

        // Power

        //timeNum += Time.deltaTime * speed;
        //this.transform.position = new Vector3(Mathf.Cos(timeNum) * radius, Mathf.Sin(timeNum) * radius, 0);
    }
