using UnityEngine;
using UnityEngine.Purchasing.MiniJSON;

public class HandleGamePlayButttons : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     
    public void HandlePickup()
    {
        Debug.Log("pickup button clicked");
        GameEvents.TriggerMobilePickClick();
    }

    //public void Fire()
    //{
    //    GameEvents.TriggerFire();
    //}
}
