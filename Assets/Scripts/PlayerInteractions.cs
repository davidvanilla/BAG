using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractions : MonoBehaviour
{
    private InputSystem_Actions _playerControlls;
    private Player player;
    

    public void Awake()
    {
        _playerControlls = new InputSystem_Actions();
        
    }

    public void Start()
    {
        player = GetComponent<Player>();
        _playerControlls.Player.Enable();
    }

    public void OnEnable()
    {
        _playerControlls.Enable();
        _playerControlls.Player.Action.performed += Interact_performed;

        GameEvents.MobilePickClick += InteractAction;
    }

    public void OnDisable()
    {
       
        _playerControlls.Player.Action.performed -= Interact_performed;
        _playerControlls.Disable();
    }


    private void InteractAction()
    {
        Debug.Log($"Interact performed. Near item {player.GetNearItem().ToString()}");
        switch (player.GetNearItem())
        {
            case ItemType.Health:
                player.AddExtraHealth(10);
                GameEvents.TriggerHealthChanged();
                GameEvents.TriggerDestroyItem(player.GetItemPrefab());
                player.PlayPickup();
                break;
            case ItemType.Riffle:
                GameObject rifleToPickup = player.GetItemPrefab();
                RiffleType type = player.GetRiffleType();
                EquipRifle(rifleToPickup, type);
                player.PlayPickup();
                break;

            case ItemType.Ammo:
                if (!player.GetHasRiffle())
                {
                    Debug.Log("No gun equipped, cannot pick up ammo");
                    return;
                }
                if (player.GetCurrentGun().GetCarriedAmo() == player.GetCurrentGun().GetMaxCarriedAmo())
                {
                    Debug.Log("Player has enough amo");
                    return;
                }
                player.AddCarriedAmo(30);
                GameEvents.TriggerAmoCountChanged();
                GameEvents.TriggerDestroyItem(player.GetItemPrefab());
                player.PlayPickup();
                break;
        }
    }

    private void Interact_performed(InputAction.CallbackContext obj)
    {
        InteractAction();
        
    }


    private void EquipRifle(GameObject newRiffle, RiffleType riffleType)
    {
        Debug.Log("Spawning new gun");

        // --- Drop the old gun on the floor ---
        GameObject oldGun = player.GetCurrentGunObject();
        if (oldGun != null)
        {
            // Detach from player's hand
            oldGun.transform.SetParent(null);

            // Add Rigidbody if not present
            Rigidbody rb = oldGun.GetComponent<Rigidbody>();
            if (rb == null)
                rb = oldGun.AddComponent<Rigidbody>();

            // Add Collider if missing (so it doesn't fall through floor)
            Collider col = oldGun.GetComponent<Collider>();
            if (col == null)
                col = oldGun.AddComponent<BoxCollider>();

            // Re-enable ItemScript so it becomes pickable again
            ItemScript oldItemScript = oldGun.GetComponent<ItemScript>();
            if (oldItemScript != null)
                oldItemScript.enabled = true;

            // reenable non trigger collider for gravity
            // remove the non trigger collider for new gun
            Transform oldGunColChild = oldGun.transform.Find("Col");
            if (oldGunColChild != null)
            {
                Collider physicsCollider = oldGunColChild.GetComponent<Collider>();
                if (physicsCollider != null) physicsCollider.enabled = true;
            }

            // Optional: give a small random velocity for a "drop" effect
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;  // helps with fast objects
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        // Spawn the new gun 
        //GameObject newGunObj = Instantiate(player.GetItemPrefab(), player.GetPlayerRightHand().transform);

        newRiffle.transform.SetParent(player.GetPlayerRightHand().transform);
        var newGunObj = newRiffle;
        // Apply position/rotation offsets based on rifle type
        if (riffleType == RiffleType.Ar15)
        {
            //newGunObj.transform.localPosition = new Vector3(-0.1f, 0.214f, 0.054f);
            //newGunObj.transform.localRotation = Quaternion.Euler(177.881f, 22.9259f, 80.247f);

            switch (player.Name)
            {
                case "REMI":
                    newGunObj.transform.localPosition = new Vector3(-0.103f, 0.526f, 0.093f);
                    newGunObj.transform.localRotation = Quaternion.Euler(-199.459f, 8.0995f, 65.539f);
                    Debug.Log("Using REMI gun AR15");
                    //newGunObj.transform.localPosition = new Vector3(-0.163f, 0f, -0.038f);
                    //newGunObj.transform.localRotation = Quaternion.Euler(-81.804f, -323.099f, 336.353f);
                    break;

                case "AMOS":
                    
                    break;

                default:
                    newGunObj.transform.localPosition = new Vector3(-0.074f, 0.219f, 0.05f);
                    newGunObj.transform.localRotation = Quaternion.Euler(-1.652f, -169.048f, -101.102f);
                    break;
            }


        
        }
        else if (riffleType == RiffleType.ARLP)
        {
            //newGunObj.transform.localPosition = new Vector3(-0.09900006f, 0.183f, 0.05399996f);
            //newGunObj.transform.localRotation = Quaternion.Euler(93.496f, -38.13202f, 30.90199f);

            switch (player.Name) { 

                case "REMI":
                    newGunObj.transform.localPosition = new Vector3(-0.149f, 0.362f, 0.107f);
                    newGunObj.transform.localRotation = Quaternion.Euler(113.841f, -130.302f, -64.44598f);
                    Debug.Log("Using REMI gun ARLP");
                    //newGunObj.transform.localPosition = new Vector3(-0.163f, 0f, -0.038f);
                    //newGunObj.transform.localRotation = Quaternion.Euler(-81.804f, -323.099f, 336.353f);
                    break;

                case "AMOS":

                    break;
                case "JAMES":
                    newGunObj.transform.localPosition = new Vector3(-0.08f, 0.143f, 0.061f);
                    newGunObj.transform.localRotation = Quaternion.Euler(73.835f, 83.707f, 144.855f);
                    Debug.Log("Using JAMES gun ARLP");
                    break;

                case "HOPE":
                    newGunObj.transform.localPosition = new Vector3(-0.0879f, 0.1835f, 0.0376f);
                    newGunObj.transform.localRotation = Quaternion.Euler(124.289f, -137.306f, -70.64301f);
                    Debug.Log("Using HOPE gun ARLP");
                    break;

                default:
                    newGunObj.transform.localPosition = new Vector3(-0.08642835f, 0.1261911f, 0.01415792f);
                    newGunObj.transform.localRotation = Quaternion.Euler(101.045f, -54.15698f, 10.56f);
                    break;
             }
       
        }
       


        // remove rigid body for new gun
        Rigidbody newGunRb = newGunObj.GetComponent<Rigidbody>();
        if (newGunRb != null)
        {

            Destroy(newGunRb);
        }
        // remove the non trigger collider for new gun
        Transform colChild = newGunObj.transform.Find("Col");
        if (colChild != null)
        {
            Collider physicsCollider = colChild.GetComponent<Collider>();
            if (physicsCollider != null) physicsCollider.enabled = false;
        }

        // Disable ItemScript on the new gun (so it doesn't detect itself while held)
        ItemScript newItemScript = newGunObj.GetComponent<ItemScript>();
        if (newItemScript != null) newItemScript.enabled = false;

        // Update player reference
        Gun newGunComponent = newGunObj.GetComponent<Gun>();
        player.SetCurrentGun(newGunComponent);

        //set to riffle animation mode
        player.SetRiffleStateAnimation();

        // on exit item event
        GameEvents.TriggerOnExitedItem();
    }

    private void SpawnRiffle(RiffleType riffleType)
    {
        Debug.Log("Spawning new gun");

        // --- Drop the old gun on the floor ---
        GameObject oldGun = player.GetCurrentGunObject();
        if (oldGun != null)
        {
            // Detach from player's hand
            oldGun.transform.SetParent(null);

            // Add Rigidbody if not present
            Rigidbody rb = oldGun.GetComponent<Rigidbody>();
            if (rb == null)
                rb = oldGun.AddComponent<Rigidbody>();

            // Add Collider if missing (so it doesn't fall through floor)
            Collider col = oldGun.GetComponent<Collider>();
            if (col == null)
                col = oldGun.AddComponent<BoxCollider>();
          
            // Re-enable ItemScript so it becomes pickable again
            ItemScript oldItemScript = oldGun.GetComponent<ItemScript>();
            if (oldItemScript != null)
                oldItemScript.enabled = true;

            // reenable non trigger collider for gravity
            // remove the non trigger collider for new gun
            Transform oldGunColChild = oldGun.transform.Find("Col");
            if (oldGunColChild != null)
            {
                Collider physicsCollider = oldGunColChild.GetComponent<Collider>();
                if (physicsCollider != null) physicsCollider.enabled = true;
            }

            // Optional: give a small random velocity for a "drop" effect
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;  // helps with fast objects
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        // Spawn the new gun 
        GameObject newGunObj = Instantiate(player.GetItemPrefab(), player.GetPlayerRightHand().transform);

        // Apply position/rotation offsets based on rifle type
        if (riffleType == RiffleType.Ar15)
        {
            newGunObj.transform.localPosition = new Vector3(-0.1f, 0.214f, 0.054f);
            newGunObj.transform.localRotation = Quaternion.Euler(177.881f, 22.9259f, 80.247f);
        }
        else if (riffleType == RiffleType.ARLP)
        {
            newGunObj.transform.localPosition = new Vector3(-0.09900006f, 0.183f, 0.05399996f);
            newGunObj.transform.localRotation = Quaternion.Euler(93.496f, -38.13202f, 30.90199f);
        }


        // remove rigid body for new gun
        Rigidbody newGunRb = newGunObj.GetComponent<Rigidbody>();
        if (newGunRb != null)
        {
            
            Destroy(newGunRb);
        }
        // remove the non trigger collider for new gun
        Transform colChild = newGunObj.transform.Find("Col");
        if (colChild != null)
        {
            Collider physicsCollider = colChild.GetComponent<Collider>();
            if (physicsCollider != null) physicsCollider.enabled = false;
        }

        // Disable ItemScript on the new gun (so it doesn't detect itself while held)
        ItemScript newItemScript = newGunObj.GetComponent<ItemScript>();
        if (newItemScript != null) newItemScript.enabled = false;

        // Update player reference
        Gun newGunComponent = newGunObj.GetComponent<Gun>();
        player.SetCurrentGun(newGunComponent);

        //set to riffle animation mode
        player.SetRiffleStateAnimation();
    }

    private void SpawnGun(RiffleType riffleType)
    {
        Debug.Log("Spawning new gun");
        var gunTransform = player.GetCurrentGun().transform;
        //Vector3(3.75051975, 192.625763, 258.790619)
        //Vector3(-0.105999999, 0.250999987, 0.0260000005)
         


            //178.24 12.628 78.791
        //GameObject newGunObj =Instantiate(player.GetItemPrefab(), gunTransform.position, gunTransform.rotation,);
        Destroy(player.GetCurrentGunObject());

        GameObject newGunObj = Instantiate(player.GetItemPrefab(), player.GetPlayerRightHand().transform);
        if(riffleType == RiffleType.Ar15)
        {
            newGunObj.transform.localPosition = new Vector3(-0.1f, 0.214f, 0.054f);
            newGunObj.transform.localRotation = Quaternion.Euler(177.881f, 22.9259f, 80.247f);
        }

        if(riffleType == RiffleType.ARLP)
        {
            newGunObj.transform.localPosition = new Vector3(-0.09900006f, 0.183f, 0.05399996f);
            newGunObj.transform.localRotation = Quaternion.Euler(93.496f, -38.13202f, 30.90199f);
        }



        Gun newGunComponent = newGunObj.GetComponent<Gun>();
        ItemScript itemScript = newGunObj.GetComponent<ItemScript>();
        itemScript.enabled = false;
        player.SetCurrentGun(newGunComponent);

    }
}
