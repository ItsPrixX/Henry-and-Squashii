using UnityEditor;
using UnityEngine;

public class SquashEyeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject squashiiPrefab;

    void Start()
    {
        respawn();
    }

    void Update()
    {
        
    }

    public void respawn()
    {
        GameObject newSquashii = Instantiate(
            squashiiPrefab,
            transform.position,
            Quaternion.identity);

        Debug.Log("SQUASHII TOD");

        newSquashii.GetComponent<SquashEyeHealth>().SetSpawner(this);
        
    }

}
