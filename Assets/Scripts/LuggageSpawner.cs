using System.Collections;
using UnityEngine;

public class LuggageSpawner : MonoBehaviour
{
    [Header("References")]
    public Luggage luggagePrefab;
    public ConveyorTile startTile;

    [Header("Spawn Settings")]
    public float spawnInterval = 2f;

    [Header("Luggage Colors")]
    public LuggageColor[] luggageQueue;

    private void Start()
    {
        StartCoroutine(SpawnLuggageRoutine());
    }

    IEnumerator SpawnLuggageRoutine()
    {
        foreach (LuggageColor color in luggageQueue)
        {
            GameManager.Instance.RegisterLuggage();
            Luggage luggage = Instantiate(
                luggagePrefab,
                startTile.transform.position,
                Quaternion.identity);

            luggage.luggageColor = color;

            luggage.StartMoving(startTile);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}