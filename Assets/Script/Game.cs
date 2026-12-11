using UnityEngine;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    // PC adaptation
    [SerializeField] private GameObject carPrefab;
    [SerializeField] private float[] lanes;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float spawnEvery = 1f; // Temps à attendre entre chaque apparition de voiture
    [SerializeField] private float carSpeed = 8f;
    private int lastLaneIndex = -1; // Garde en mémoire l'index en cours du tableau lanes[] (-1 dans Start() -> aucune voie n'est utilisé au lancement)
    private float nextSpawnTime; // Stock le temps à attendre avant la prochaine apparition de voiture
    private List<GameObject> cars = new List<GameObject>();
    private float timer;
    private Vector3 start;

    // Mobile adaptation
    private Vector2 touchStartPos;
    private float minSwipeDistance = 50f; // Distance minimale en pixels pour valider un swipe

    void Start()
    {
        start = transform.position;
        nextSpawnTime = spawnEvery;
    }

    void Update()
    {

        // ===== Déplacement au clavier =====
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Z))
        {
            transform.position += new Vector3(0f, 0f, speed);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            transform.position -= new Vector3(0f, 0f, speed);
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.Q))
        {
            transform.position -= new Vector3(speed, 0f, 0f);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            transform.position += new Vector3(speed, 0f, 0f);
        }

        // ===== Déplacement mobile / smartphone =====
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                touchStartPos = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                Vector2 delta = touch.position - touchStartPos;
                if (delta.magnitude >= minSwipeDistance)
                {
                    if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    {
                        if (delta.x > 0) transform.position += new Vector3(speed, 0f, 0f);
                        else transform.position -= new Vector3(speed, 0f, 0f);
                    }
                    else
                    {
                        if (delta.y > 0) transform.position += new Vector3(0f, 0f, speed);
                        else transform.position -= new Vector3(0f, 0f, speed);
                    }
                }
            }
        }
        // Compatibilité écran mobile étroit et écran d'ordinateur large (responsive)
        Vector3 currentPosition = transform.position;
        float minX = -4f;
        float maxX = 4f;

        Camera cam = Camera.main;
        if (cam != null)
        {
            float dist = Mathf.Abs(currentPosition.z - cam.transform.position.z);
            float leftVisibleX = cam.ViewportToWorldPoint(new Vector3(0.08f, 0.5f, dist)).x;
            float rightVisibleX = cam.ViewportToWorldPoint(new Vector3(0.92f, 0.5f, dist)).x;

            minX = Mathf.Max(minX, leftVisibleX);
            maxX = Mathf.Min(maxX, rightVisibleX);
        }
        currentPosition.x = Mathf.Clamp(currentPosition.x, minX, maxX);
        currentPosition.z = Mathf.Clamp(currentPosition.z, 0f, 8f);
        transform.position = currentPosition;
        // =========

        if (transform.position.z >= 10f) // Si le joueur atteint la voie 10 (la fin)
        {
            transform.position = start; // Réapparition au point de départ
            Debug.Log("You Made It!");
        }

        timer += Time.deltaTime;

        if (timer >= nextSpawnTime) // Si le chronomètre atteint la valeur de nextSpawnTime (1 au départ (voir fonction Start() ))
        {
            timer = 0f; // Le chrono est remis à zéro
            nextSpawnTime = Random.Range(spawnEvery * 0.6f, spawnEvery * 1.5f); // Redéfinition du prochain délais à attendre pour l'apparition d'une voiture
            SpawnCar();
        }
        // ==============
        // Attribution de la direction et de la vitesse + comparaison de la distance entre joueur et voiture pour détecter une collision + destruction du véhicule si il sort du champ (9f)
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
        // ==============
    }

    void SpawnCar()
    {
        if (lanes == null || lanes.Length == 0 || carPrefab == null) return;

        int index = Random.Range(0, lanes.Length);

        if (lanes.Length > 1 && index == lastLaneIndex) // Si il y a au moins 2 voies ET que la voie tirée au sort est la même que la précédente.
        {
            index = (index + 1) % lanes.Length; // Décale index d'une case (+ 1), et l'opérateur modulo % lanes.Length fait revenir à 0 si on dépasse la fin du tableau (par exemple (2 + 1) % 3 = 0)
        }
        lastLaneIndex = index;

        Vector3 spawnPosition = new Vector3(Random.Range(-15f, -20f), 0.5f, lanes[index]);
        GameObject car = Instantiate(carPrefab, spawnPosition, Quaternion.identity);
        cars.Add(car);
    }
}
