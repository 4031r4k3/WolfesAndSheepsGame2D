using JetBrains.Annotations;
using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static float SpawnSpeed;
    [SerializeField] private float StartSpawnSpeed = 3f;
    [SerializeField] private float MinSpawnSpeed = 1f;
    [SerializeField] private float _decreasePerSecond = 0.001f;

    public float CurrentSpawnSpeed { get; private set; }

    [SerializeField] protected GameObject _sheep;
    [SerializeField] protected GameObject _wolf;
    [SerializeField] private GameManager _gameManager;
    private float _elapsedTime;
    private void Start()
    {
        StartCoroutine(Spawn());
    }
    private void Update()
    {
        _elapsedTime += Time.deltaTime;
        SpawnSpeed = StartSpawnSpeed - _decreasePerSecond * _elapsedTime;
        CurrentSpawnSpeed = Mathf.Max(SpawnSpeed, MinSpawnSpeed);
    }
    public IEnumerator Spawn()
    {
        while (_gameManager.gameIsOn)
        {
            if (Random.Range(0, 3) < 2)
            {
                GameObject SpawnedSheep = Instantiate(_sheep, new Vector3(-35, 2, 0), Quaternion.identity);
            }
            else
            {
                GameObject SpawnedWolf = Instantiate(_wolf, new Vector3(-35, 2, 0), Quaternion.identity);
            }

            yield return new WaitForSeconds(CurrentSpawnSpeed);
            Debug.Log(CurrentSpawnSpeed);

        }
    }
}