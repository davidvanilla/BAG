using System;
using System.Net;
using UnityEngine;

public static class GameEvents
{
    // Define the event (Action is a delegate with no return type)
    // You can use Action<int> if you want to pass data like item ID or count
    public static event Action OnItemPickedUp;

    public static event Action OnEnteredItem;
    public static event Action OnExitedItem;

    public static event Action OnHealthChanged;

    public static event Action<GameObject> DestroyItem;
    public static event Action OnAmoCountChanged;


    public static event Action OnZombieDied;

    public static event Action<bool> SetSprint;
    public static event Action MobilePickClick;

    public static event Action<bool> MobileAim;

    public static event Action Fire;
    public static event Action CancelFire;

    public static event Action Reload;
    public static event Action Heal;

    public static event Action Jump;

    public static event Action HeadshotSound;
    public static event Action DeathMenu;

    public static event Action UpdateBloodMark;
    public static event Action UpdateBloodImage;


    public static void TriggerUpdateBloodMark()
    {
        UpdateBloodMark?.Invoke();
    }

    public static void TriggerUpdateBloodImage()
    {
        UpdateBloodImage?.Invoke();
    }
    public static void TriggerDeathMenu()
    {
        DeathMenu?.Invoke();
    }

    public static void TriggerSetSprint(bool isSprint)
    {
        SetSprint?.Invoke(isSprint);
    }
   

    public static void TriggerZombieDied()
    {
        OnZombieDied?.Invoke();
    }
    public static void TriggerItemPickedUp()
    {
        OnItemPickedUp?.Invoke();
    }

    public static void TriggerOnEneteredItem()
    {
        OnEnteredItem?.Invoke();
    }
    public static void TriggerOnExitedItem()
    {
        OnExitedItem?.Invoke();
    }

    public static void TriggerHealthChanged()
    {
        OnHealthChanged?.Invoke();
    }

    public static void TriggerDestroyItem(GameObject obj)
    {
        DestroyItem?.Invoke(obj);
    }

    public static void TriggerAmoCountChanged()
    {
        OnAmoCountChanged?.Invoke();
    }

    public static void TriggerMobilePickClick()
    {
        MobilePickClick?.Invoke();
    }

    public static void TriggerMobileAim(bool isAim)
    {
        MobileAim?.Invoke(isAim);
    }

    public static void TriggerFire()
    {
        Fire?.Invoke();
    }

    public static void TriggerCancelFire()
    {
        CancelFire?.Invoke();
    }

    public static void TriggerReload()
    {
        Reload?.Invoke();
    }

    public static void TriggerHeal()
    {
        Heal?.Invoke();
    }

    public static void TriggerJump()
    {
        Jump?.Invoke();
    }

    public static void TriggerHeadshotSound()
    {
        HeadshotSound?.Invoke();
    }
}