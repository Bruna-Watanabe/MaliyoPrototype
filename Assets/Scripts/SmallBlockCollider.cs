using UnityEngine;

public class SmallBlockCollider : MonoBehaviour
{
    public Collider2D collidingWith;
    public bool isColliding = false;
    public Vector3 positionDifference;

    private void OnTriggerStay2D(Collider2D other) {
        if(other.gameObject.layer == LayerMask.NameToLayer("Tile")){
            collidingWith = other;
            isColliding = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        collidingWith = null;
        isColliding = false;
    }

    public bool CheckTileHasBlock(){
        return collidingWith.GetComponent<Tile>().hasBlock;
    }

    public Vector3 GetPositionDifference(){ //difference between the position on end of drag compared to the center of the tile
        // transform.position = collidingWith.transform.position;
        Vector3 positionDifference = transform.position - collidingWith.transform.position;
        return positionDifference;
    }

}
