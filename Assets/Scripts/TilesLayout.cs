using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class TilesLayout : MonoBehaviour
{
    public Canvas canvas;
    public Transform TilesLayoutObj;
    public GameObject tileLayoutObjPrefab;
    private List<SmallBlockCollider> blocks = new List<SmallBlockCollider>();

    public List<Vector3> GetPositions(int tileCountSetting){
        // creates ui elements to get the wanted grid. returns the positions of these objects.
        List<GameObject> objects = new List<GameObject>();
        List<Vector3> tilePositionList = new List<Vector3>();
        for(int i = 0; i < tileCountSetting*tileCountSetting; i++){
            GameObject positionObj = Instantiate(tileLayoutObjPrefab, transform.position, Quaternion.identity);
            positionObj.transform.SetParent(TilesLayoutObj);
            objects.Add(positionObj);
        }
        
        //update the canvas to make the objects go to the right positions
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(TilesLayoutObj.GetComponent<RectTransform>());

        //add the positions to the list
        for(int i = 0; i < objects.Count; i++){
            tilePositionList.Add(objects[i].GetComponent<RectTransform>().position);
        }

        return tilePositionList;
    }
}
