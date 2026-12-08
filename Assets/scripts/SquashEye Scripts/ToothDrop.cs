using UnityEngine;

public class ZahnDrop : MonoBehaviour
{
    [SerializeField] GameObject ZahnPrefab;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void DropTooth()
    {
        Instantiate(ZahnPrefab, transform.position, Quaternion.identity);
    }
}
