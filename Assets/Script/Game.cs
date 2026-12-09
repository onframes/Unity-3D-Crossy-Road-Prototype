using UnityEngine;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    [SerializeField] private GameObject carPrefab;
    [SerializeField] private float[] lanes;
    [SerializeField] private float spawnEvery = 1f;
    [SerializeField] private float carSpeed = 5f;
    private List<GameObject> cars = new List<GameObject>();
    private float timer;
    private Vector3 start;

    void Start()
    {
        start = transform.position;
    }

    void Update()
    {
        int verticalDirection = 2;
        int horizontalDirection = 2;
        Vector3 currentPosition = transform.position;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            transform.position += new Vector3(0f, 0f, verticalDirection);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            transform.position -= new Vector3(0f, 0f, verticalDirection);
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            transform.position -= new Vector3(horizontalDirection, 0f, 0f);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            transform.position += new Vector3(horizontalDirection, 0f, 0f);
        }
        currentPosition.x = Mathf.Clamp(currentPosition.x, -7f, 7f);
        currentPosition.z = Mathf.Clamp(currentPosition.z, -7f, 7f);
        transform.position = currentPosition;

        if (transform.position.z >= 4f)
        {
            transform.position = start;
            Debug.Log("You Made It!");
        }

        timer += Time.deltaTime;

        if (timer >= spawnEvery)
        {
            timer -= spawnEvery;
            SpawnCar();
        }

        void SpawnCar()
        {
            float lane = lanes[Random.Range(0, lanes.Length)];
            Vector3 spawnPosition = new Vector3(-9, 0.5f, lane);
            GameObject car = Instantiate(carPrefab, spawnPosition, Quaternion.identity);
            cars.Add(car);
        }

        for (int i = cars.Count - 1; i >= 0; i--)
        {
            Transform car = cars[i].transform;
            car.position += Vector3.right * carSpeed * Time.deltaTime;

            if (Mathf.Abs(car.position.x - transform.position.x) < 1.5f && Mathf.Abs(car.position.z - transform.position.z) < 1.5f)
            {
                Debug.Log("Hit!");
                transform.position = start;
            }

            if (car.position.x > 9f)
            {
                Destroy(cars[i]);
                cars.RemoveAt(i);
            }
        }
    }
}
