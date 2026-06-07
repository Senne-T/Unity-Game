using UnityEngine;
using System.Collections.Generic;

public class GameManagerScript : MonoBehaviour
{
    public GameObject platformPrefab;
    public GameObject propellerPrefab;
    public GameObject springPrefab;
    public float minYSpacing = 1.5f;
    public float maxYSpacing = 3f;
    public int initialPlatforms = 10;
    public float horizontalMargin = 1f;

    private Camera mainCamera;
    private float screenWidthWorld;
    private float screenHeightWorld;
    private float lastSpawnY;
    private bool isEasy;

    private List<GameObject> platforms = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string difficulty = PlayerPrefs.GetString("Difficulty", "Easy");
        if (difficulty == "Easy")
        {
            isEasy = true;
        }
        else
        {
            isEasy = false;
        }

        mainCamera = Camera.main;
        screenHeightWorld = mainCamera.orthographicSize * 2f;
        screenWidthWorld = screenHeightWorld * mainCamera.aspect;

        // Spawnen beginplatformen
        lastSpawnY = mainCamera.transform.position.y - screenHeightWorld / 2;
        for (int i = 0; i < 10; i++)
        {
            SpawnPlatform(lastSpawnY);
            lastSpawnY += Random.Range(minYSpacing, maxYSpacing);
        }
    }

    void Update()
    {
        // Spawn nieuwe platforms boven de camera
        while (lastSpawnY < mainCamera.transform.position.y + screenHeightWorld / 2)
        {
            SpawnPlatform(lastSpawnY);
            lastSpawnY += Random.Range(minYSpacing, maxYSpacing);
        }
    }

    void SpawnPlatform(float yPos)
    {
        float minX = -screenWidthWorld / 2f + horizontalMargin;
        float maxX = screenWidthWorld / 2f - horizontalMargin;
        float minHorizontalSpacing = 2f;

        float midX = (minX + maxX) / 2f;

        if (isEasy)
        {
            // Spawn platform in linkerhelft
            float firstX = Random.Range(minX, midX - minHorizontalSpacing / 2f);
            SpawnSinglePlatform(firstX, yPos);

            // Spawn platform in rechterhelft
            float secondX = Random.Range(midX + minHorizontalSpacing / 2f, maxX);
            SpawnSinglePlatform(secondX, yPos);
        }
        else
        {
            float xPos = Random.Range(minX, maxX);
            SpawnSinglePlatform(xPos, yPos);
        }
    }

    void SpawnSinglePlatform(float xPos, float yPos)
    {
        Vector3 spawnPos = new Vector3(xPos, yPos, 0f);
        GameObject newPlatform = Instantiate(platformPrefab, spawnPos, Quaternion.identity);
        newPlatform.tag = "Platform";

        if (newPlatform.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = newPlatform.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        float chance = Random.value;
        if (chance <= 0.05f)
        {
            SpawnPropeller(newPlatform.transform);
        }
        else if (chance >= 0.95)
        {
            SpawnSpring(newPlatform.transform);
        }

            platforms.Add(newPlatform);
    }

    void SpawnPropeller(Transform platform)
    {
        Vector3 spawnPos = platform.position + new Vector3(0f, 0.30f, 0f);
        GameObject propeller = Instantiate(propellerPrefab, spawnPos, Quaternion.identity);
        propeller.tag = "Propeller";

        if (propeller.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = propeller.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    void SpawnSpring(Transform platform)
    {
        Vector3 spawnPos = platform.position + new Vector3(0f, 0.25f, 0f);
        GameObject propeller = Instantiate(springPrefab, spawnPos, Quaternion.identity);
        propeller.tag = "Spring";

        if (propeller.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = propeller.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }
}
