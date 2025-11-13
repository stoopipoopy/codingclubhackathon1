using UnityEngine;
using UnityEngine.EventSystems;

public class build : MonoBehaviour
{
    GameObject highlight;
    public LayerMask hitLayers;
    public GameObject objectsBuilt;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameObject prefab = player.GetComponent<inventory>().GetBuildable();
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, Mathf.Infinity, hitLayers)){
            if(highlight != null){
                Destroy(highlight);
            }
            if(hit.collider.gameObject.tag == "Build-on"){
                 highlight = Instantiate(prefab, hit.point, Quaternion.identity);
                if(Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()){
                    if(player.GetComponent<inventory>().GetBuildableAmount() > 0){
                            
                        Instantiate(prefab, hit.point, Quaternion.identity, objectsBuilt.transform);
                        player.GetComponent<inventory>().Remove();
                    }
                }
            }
           

        }
    }
}
