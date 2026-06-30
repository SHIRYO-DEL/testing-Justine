using UnityEngine;

public class GameDatabase : MonoBehaviour
{
    public static GameDatabase Instance;

    public ItemData[] items;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public ItemData GetItemByID(int id)
    {
        foreach (ItemData item in items)
        {
            if (item.itemID == id)
            {
                return item;
            }
        }

        return null;
    }
}