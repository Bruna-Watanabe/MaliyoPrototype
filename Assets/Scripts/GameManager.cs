using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static event Action<GameManager> GetGameManager;

    public bool gameOver = false;

    public int score;
    public int allTimeScore;
    public int coins;

    public int combo = 0;
    public float comboTimeLimit; //5 seconds to restart the combo
    private float comboEndTime = 0f;

    //number values of the scores on screen
    public TextMeshProUGUI scoreTxt;
    public TextMeshProUGUI allTimeScoreTxt;

    public GameObject gameOverScreen;

    public GameObject tilePrefab;
    public Transform tilesContainer;
    public TilesLayout tilesLayout;
    public int tileCountSetting; //how many tiles for this game. example: 6 for 6x6, 9 for 9x9 
    private List<Vector3> tilePositions;
    private Tile[,] tilesMatrix; //store all the tiles to check if they have blocks on them or not
    public bool isRemovingBlocks = false;
    
    public PlayerHandManager playerHandManager;

    private void PopulateTiles(){
        tilesMatrix = new Tile[tileCountSetting,tileCountSetting];
        int index = 0;

        //instantiates the tiles inside tilesContainer, in the specified positions
        for(int i = 0; i < tileCountSetting; i++){
            for(int j = 0; j < tileCountSetting; j++){
                GameObject newTile = Instantiate(tilePrefab, tilePositions[index], Quaternion.identity);
                newTile.transform.SetParent(tilesContainer, false);
                tilesMatrix[i,j] = newTile.GetComponent<Tile>();
                index++;
            }
        }
        Destroy(tilesLayout.gameObject);
    }

    void Start(){
        tilePositions = tilesLayout.GetPositions(tileCountSetting);
        PopulateTiles();

        Block.OnBlockDrop += UpdateBlocksOnDrop;
        GetGameManager?.Invoke(this.gameObject.GetComponent<GameManager>());
    }

    void AddPoints(int pts){
        score+=pts;
        scoreTxt.text = score.ToString();
        allTimeScoreTxt.text = score.ToString();
    }

    public void UpdateBlocksOnDrop(GameObject obj){
        //get how many small blocks the block had to get points
        int pts = obj.GetComponent<Block>().blocks.Count;
        AddPoints(pts);

        for (int y = 0; y < tileCountSetting; y++)
        {
            string line = "";
            for (int x = 0; x < tileCountSetting; x++)
                line += tilesMatrix[y, x].hasBlock ? "X " : ". ";
        }

        //lines
        //check if full
        List<int> fullRows = new List<int>();
        bool fullLine = true;
        for (int y = 0; y < tileCountSetting; y++){
            fullLine = true;

            for (int x = 0; x < tileCountSetting; x++){
                if (!tilesMatrix[y, x].hasBlock){
                    fullLine = false;
                    break;
                }
            }

            if (fullLine){
                fullRows.Add(y);
            }
        }
        
        //columns
        //check if full
        List<int> fullColumns = new List<int>();
        bool columnFull = true;
        for (int x = 0; x < tileCountSetting; x++){
            columnFull = true;

            for (int y = 0; y < tileCountSetting; y++){
                if (!tilesMatrix[y, x].hasBlock){
                    columnFull = false;
                    break;
                }
            } 

            if (columnFull){
                fullColumns.Add(x);
            }
        }
        
        isRemovingBlocks = true;
        //destroy full line
        for (int i = 0; i < fullRows.Count; i++){
            int row = fullRows[i];

            for (int col = 0; col < tileCountSetting; col++){
                tilesMatrix[row, col].RemoveBlock();
            }
        }

        //destroy full column
        for (int i = 0; i < fullColumns.Count; i++){
            int column = fullColumns[i];

            for (int row = 0; row < tileCountSetting; row++){
                tilesMatrix[row, column].RemoveBlock();
            }
        }

        isRemovingBlocks = false;

        int cleared = (fullRows.Count + fullColumns.Count);
        if(cleared > 0){
            combo = cleared;
            comboEndTime = Time.time + comboTimeLimit;
        }

        //add 10 points per line cleared
        pts = cleared * 10 * (combo+1);
        AddPoints(pts);

        //check if its game over
        gameOver = IsGameOver();
        if(gameOver){
            if(gameOverScreen == null){
                gameOverScreen = GameObject.Find("GameOverScreen");
            }
            gameOverScreen.SetActive(true);
        }
    }

    private bool CanPlaceBlock(Block block, int startX, int startY){
        foreach (Vector2Int offset in block.shape){
            int x = startX + offset.x;
            int y = startY + offset.y;

            // outside board
            if (x < 0 || x >= tileCountSetting || y < 0 || y >= tileCountSetting)
                return false;

            // tile already occupied
            if (tilesMatrix[y, x].hasBlock)
                return false;
        }

        return true;
    }
    
    private bool IsGameOver(){
        GameObject[] currentBlocks = playerHandManager.currentBlocks;
        for(int b = 0; b < currentBlocks.Length; b++){
            for(int ty = 0; ty < tilesMatrix.Length; ty++){
                for(int tx = 0; tx < tilesMatrix.Length; tx++){
                    if(currentBlocks[b] != null)
                        if(CanPlaceBlock(playerHandManager.currentBlocksScripts[b], tx, ty)){
                            return false;
                        } 
                }
            }
        }
        return true;
    }

    void Update(){
        //went too long without a combo
        if(Time.time > comboEndTime){ 
            combo = 0;
        }
    }
}
