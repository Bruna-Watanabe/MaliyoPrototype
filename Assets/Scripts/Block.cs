using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;

public class Block : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public static event Action<GameObject> OnBlockDrop;
    public static event Action<Sprite> OnBlockBeginDrag;

    private Vector3 offset;
    private Camera cam;
    private int originalLayer;
    private Animator animator; 
    public SpriteRenderer spriteRenderer;

    public List<SmallBlockCollider> blocks = new List<SmallBlockCollider>();
    public bool validDropPosition = false;
    public Vector2Int[] shape;

    private Collider2D[] mainColliders; //the big collider that encompasses the whole block
    public Sprite[] availableColors;

    private float draggingSize = 0.62f;
    private float stockedSize = 0.36f;
    private Vector3 originalPosition;
    public GameObject particles;

    private void Awake() {
        cam = Camera.main;
        originalLayer = gameObject.layer;
        animator = GetComponent<Animator>();
        originalPosition = transform.position;

        mainColliders = GetComponents<Collider2D>();
        PickColor();

        particles.SetActive(false);
    }

    private void PickColor(){
        Sprite color = availableColors[UnityEngine.Random.Range(0,availableColors.Length)];
        for(int i = 0; i < blocks.Count; i++)
            blocks[i].GetComponent<SpriteRenderer>().sprite = color;
    }

    public void OnPointerDown(PointerEventData eventData){
        Vector3 worldPos = cam.ScreenToWorldPoint(eventData.position);
        worldPos.z = transform.position.z;
        offset = transform.position - worldPos;
    }

    public void OnDrag(PointerEventData eventData){
        //drags block
        Vector3 worldPos = cam.ScreenToWorldPoint(eventData.position);
        worldPos.z = transform.position.z;

        transform.position = worldPos + offset;
    }

    public void OnBeginDrag(PointerEventData eventData){
        gameObject.layer = LayerMask.NameToLayer("Dragging");

        GameObject currentDragging = eventData.pointerDrag;
        OnBlockBeginDrag?.Invoke(spriteRenderer.sprite);

        //change size
        transform.localScale = new Vector3(draggingSize,draggingSize,draggingSize);
        animator.SetBool("Drag", true);
    }

    public void OnEndDrag(PointerEventData eventData){
        animator.SetBool("Drag", false);
        gameObject.layer = originalLayer;
        //moves to the tile it is colliding with
        validDropPosition = CheckValidDrop();
        if (validDropPosition){
            DropBlocks();
        }
        else {
            TeleportBackAnim();
        }
        
        //change size
        transform.localScale = new Vector3(stockedSize,stockedSize,stockedSize);
    }

    private bool CheckValidDrop(){
        for(int i = 0; i < blocks.Count; i++){
            //returns false if one or more blocks are not colliding with a tile
            if (blocks[i].isColliding == false){
                return false;
            }
            //returns false if the tile already has a block
            if (blocks[i].CheckTileHasBlock() == true){
                return false;
            }
        }
        return true;
    }

    private void DropBlocks(){
        //saves position to be adjusted after the blocks move to the center of the tile
        Vector3 positionDifference = blocks[0].GetPositionDifference();
        transform.position -= positionDifference;

        //drops the blocks and animates
        for(int i = 0; i < blocks.Count; i++){
            DropAnim();

            //removes the mainCollider component so that it cannot be dragged anymore
            if(validDropPosition)
                for(int c = 0; c < mainColliders.Length; c++){
                    if(mainColliders[c] != null)
                        Destroy(mainColliders[i]);
                        mainColliders[c] = null;
                }
        }

        OnBlockDrop?.Invoke(this.gameObject);
    } 

    public void ActivateParticles(){  
        particles.transform.position = transform.position;
        particles.SetActive(false);
        particles.SetActive(true);
    }
    private void TeleportBack(){
        transform.position = originalPosition;
    }

    public void TeleportBackAnim(){
        animator.SetTrigger("TeleportBack");
    }
    public void DropAnim(){
        animator.SetTrigger("Drop");
    }
}
