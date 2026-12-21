using System.Collections;
using UnityEngine;

/// Spawns ScentWisp prefabs at a steady rhythm, each one drifting toward a target.
/// A task starts it with StartEmitting() and stops it with StopEmitting().
public class ScentEmitter : MonoBehaviour
{
    [SerializeField] private GameObject wispPrefab;
    [SerializeField] private Transform target;           // where the scent leads
    [SerializeField] private Transform source;           // optional: where the scent starts (e.g. the dog); empty = this object
    [SerializeField] private float interval = 0.4f;      // seconds between puffs

    private Coroutine routine;
    private Vector3 startPosition;   // fixed when the trail starts, so the trail doesn't chase the dog

    public void StartEmitting()
    {
        if (routine != null) return;

        startPosition = source != null ? source.position : transform.position;
        routine = StartCoroutine(EmitLoop());
    }

    public void StopEmitting()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }
    }

    private IEnumerator EmitLoop()
    {
        if (wispPrefab == null || target == null) yield break;   // nothing to do

        while (true)
        {
            GameObject wisp = Instantiate(wispPrefab, startPosition, Quaternion.identity);
            wisp.GetComponent<ScentWisp>().Init(target.position);
            yield return new WaitForSeconds(interval);
        }
    }
}
