using UnityEngine;

public class spawn : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private GameObject _sheep;
    [SerializeField] private GameObject _wolf;
    void Update()
    {
        float randomY = Random.Range(480, -480);
        Vector3 spawnPosition = new Vector3(-12f, randomY, 0f);
        Instantiate(_sheep, spawnPosition, Quaternion.identity);
        _sheep.transform.position = Vector3.forward;

    }
}
