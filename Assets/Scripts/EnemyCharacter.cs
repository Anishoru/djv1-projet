using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyCharacter : Character
{
    private int _moveID;
    private int _shootID;
    [SerializeField] private GameObject target;
    private NavMeshAgent _navMeshAgent;
    private static int _number = 0;
    public static int Number { get { return _number; } }
    private static int _killed = 0;
    public static int Killed { get { return _killed; } }
    protected void Start()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<Animator>();
        _moveID = Animator.StringToHash("IsMoving");
        _shootID = Animator.StringToHash("Shoot");
        base.Start();
    }

   

    

    protected void OnDestroy()
    {
        _number--;
        _killed++;
        
    }
    protected void OnEnable()
    {
        _number++;
        StartCoroutine(Coroutine());
        IEnumerator Coroutine()
        {
            yield return null;
            _navMeshAgent.enabled = true;

            while (enabled && Hp > 0f)
            {
                _animator.SetBool(_moveID, true);
                
                _navMeshAgent.SetDestination(new Vector3(
                    Random.Range(-12f, 12f),
                    0f,
                    Random.Range(-12f, 12f)));

                do yield return null;
                while (_navMeshAgent.hasPath);
                

                GameObject obj = Instantiate(bullet, transform.position, transform.rotation);
                obj.transform.Translate(Vector3.forward * 1f);
                obj.SetActive(true);
                _animator.SetBool(_moveID, false);
                _animator.SetTrigger(_shootID);
                // Destination reached, wait before moving again.
                yield return new WaitForSeconds(3f);
            }
        }
    }
}
