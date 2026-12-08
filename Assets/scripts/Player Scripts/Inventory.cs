using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour

{
    [SerializeField] private TMP_Text zahnText;
    public int zaehne = 0;


    void Start()
    {
        UpdateZahnUi();
    }

    void Update()
    {
        
    }

    public void UpdateZahnUi()
    {
        zahnText.text = zaehne.ToString();
        
    }

}
