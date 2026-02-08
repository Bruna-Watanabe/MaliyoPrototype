using UnityEngine;
using UnityEngine.EventSystems;

public class Tile : MonoBehaviour
{
    public GameManager gameManager;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    public Color hoveringColor;
    private Sprite hoveringBlockSprite;

    public bool hasBlock;
    [SerializeField] private bool isBlockHovering; //if there is a block hovering over this tile
    [SerializeField] private GameObject block;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        Block.OnBlockDrop += DropBlockEvent;
        GameManager.GetGameManager += GetGameManager;
        Block.OnBlockBeginDrag += GetHoveringSprite;
    }

    private void GetGameManager(GameManager gm){
        gameManager = gm;
    }

    private void GetHoveringSprite(Sprite s){
        hoveringBlockSprite = s;
    }

    private void DropBlockEvent(GameObject obj){
        if(!hasBlock && isBlockHovering){
            DropBlock(block);
        }
    }

    public void DropBlock(GameObject b){
        hasBlock = true;
        block = b;
    }

    public void RemoveBlock(){
        if(block){
            hasBlock = false;
            isBlockHovering = false;
            Destroy(block);
            block = null;
        }
    }

    private void OnTriggerStay2D(Collider2D other) {
        //dont run if blocks are being removed
        if(gameManager.isRemovingBlocks){
            return;
        }

        // if the blocks are hovering over this tile
        if (other.gameObject.layer == LayerMask.NameToLayer("Trigger")){
            spriteRenderer.color = hoveringColor;
            isBlockHovering = true;
            //change the sprite to the blocks sprite
            spriteRenderer.sprite = hoveringBlockSprite;

            if(!block){
                block = other.gameObject;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.gameObject.layer == LayerMask.NameToLayer("Trigger")){
            if(!hasBlock){
                spriteRenderer.color = originalColor;
                block = null;
                isBlockHovering = false;
            }
        }
    }
}
