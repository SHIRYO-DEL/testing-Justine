using UnityEngine;

public class TestDatabase : MonoBehaviour
{
    private void Start()
    {
        ItemData item = GameDatabase.Instance.GetItemByID(1);

        if (item != null)
        {
            Debug.Log("Item Found: " + item.itemName);
        }
        else
        {
            Debug.Log("Item not found!");
        }
    }
}
