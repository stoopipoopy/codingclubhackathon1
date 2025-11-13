using System.Collections.Generic;
using UnityEngine;

public class inventory : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<BuildableItem> buildables = new List<BuildableItem>();
    private int index;
    void Start()
    {
        index = 0;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Inventory Size: " + GetBuildableAmount());
    }

    public GameObject GetBuildable()
    {
        int index = GetComponent<playerManager>().invIndex;
        try
        {
            return buildables[index].GetPrefab();
        }
        catch (System.Exception)
        {
            Debug.Log("Index out of range in inventory.GetBuildable");
        }

        return new GameObject();
    }

    public int GetBuildableAmount()
    {
        int index = GetComponent<playerManager>().invIndex;
        try
        {
            return buildables[index].GetQuantity();
        }
        catch (System.Exception)
        {
            Debug.Log("Index out of range in inventory.GetBuildableAmount");
        }

        return 0;
    }

    public void Remove()
    {
        int index = GetComponent<playerManager>().invIndex;
        buildables[index].build();
    }



    public int getInventorySize()
    {
        return buildables.Count;
    }

    public void addBuildableItem(GameObject prefab, int quantity)
    {
        for(int i = 0; i < buildables.Count; i++)
        {
            if(buildables[i].equals(new BuildableItem(prefab, quantity)))
            {
                for(int j = 0; j < quantity; j++)
                {
                    buildables[i].add();
                }
                return;
            }
        }

        BuildableItem newItem = new BuildableItem(prefab, quantity);
        buildables.Add(newItem);
    }
    private class BuildableItem
    {
        private GameObject prefab;
        private int quantiy;
        public BuildableItem(GameObject prefab, int quantity)
        {
            this.prefab = prefab;
            this.quantiy = quantity;
        }
        public GameObject GetPrefab()
        {
            return prefab;
        }
        public int GetQuantity()
        {
            return quantiy;
        }
        public void build()
        {
            quantiy--;
        }

        public void add()
        {
            quantiy++;
        }

        public bool equals(BuildableItem other)
        {
            if(this.prefab == other.prefab)
            {
                return true;
            }
            return false;
        }

    }

    
}
