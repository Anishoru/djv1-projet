using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    
    private Vector3 _pos;
    [SerializeField] private GameObject orig;
    IEnumerator Coroutine()
    {
        while (true)
        {
            if (EnemyCharacter.Number < 5)
            {
                _pos.x = Random.Range(-10f, 10f);
                _pos.z = Random.Range(-10f, 10f);
                GameObject obj = Instantiate(orig, _pos, transform.rotation);
                obj.SetActive(true);
                
            }
            yield return new WaitForSeconds(5f);
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        StartCoroutine(Coroutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
