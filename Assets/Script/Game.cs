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

}
