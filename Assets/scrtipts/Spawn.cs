using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] protected GameObject _sheep;
    [SerializeField] protected GameObject _wolf;
    [SerializeField] private GameManager _gameManager;
    private void Start()
    {
        StartCoroutine(Spawn());
    }

    public IEnumerator Spawn()
    {
        while (_gameManager.GameIsOn)
            {
            GameObject SpawnedSheep = Instantiate(_sheep, new Vector3(-778, 80, 0), Quaternion.identity);
            yield return new WaitForSeconds(2f);
            SpawnedSheep.SetActive(true);
        }
    }
}