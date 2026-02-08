using UnityEngine;
using System.Collections.Generic;
using System;

public class PlayerHandManager : MonoBehaviour
{
    public Transform[] spawnPositions;
    public List<GameObject> blockPrefabs;
    public GameObject[] currentBlocks;
    public Block[] currentBlocksScripts;
    private int maxBlockCount = 3;

    private void Start() {
        Block.OnBlockDrop += RemoveBlockFromHand;
        currentBlocks = new GameObject[maxBlockCount];
        currentBlocksScripts = new Block[maxBlockCount];

        SpawnBlocks();
    }

    private void FixedUpdate() {
        CheckSpawnBlocks();
    }

    public void RemoveBlockFromHand(GameObject block){
        for(int i = 0; i < currentBlocks.Length; i++){
            if(block != null && currentBlocks[i] != null){
                if (block.name == currentBlocks[i].name){
                    currentBlocks[i] = null;
                    break;
                }
            }
        }
        int blockIndex = Array.IndexOf(currentBlocks, block);
    }

    public void RemoveAllBlocksFromHand(){
        for(int i = 0; i < currentBlocks.Length; i++){
            Destroy(currentBlocks[i]);
        }
    }

    public void CheckSpawnBlocks(){
        bool empty = true;
        //checks if the hand is empty. if so, spawn the new blocks
        for(int i = 0; i < currentBlocks.Length; i++){
            if(currentBlocks[i] != null){
                empty = false;
            }
        }

        if(empty){
            SpawnBlocks();
        }
    }

    public void SpawnBlocks(){
        //picks blocks to give the user. All three are going to be different from each other.
        List<int> chosenBlocks = new List<int>();
        int newBlock;
        int prefabsAmount = blockPrefabs.Count;
        bool isNew = false;
        for(int i = 0; i < spawnPositions.Length; i++){
            isNew = false;
            while(chosenBlocks.Count < maxBlockCount && !isNew){
                newBlock = UnityEngine.Random.Range(0, blockPrefabs.Count);
                
                isNew = true;
                for(int chosen = 0; chosen < chosenBlocks.Count; chosen++){
                    if(chosenBlocks.Count > 0){
                        if(newBlock == chosenBlocks[chosen]){
                            isNew = false;
                        }
                    }
                }

                if (isNew == true){
                    chosenBlocks.Add(newBlock);
                    if(spawnPositions[i] == null){
                        spawnPositions[0] = GameObject.Find("pos1").transform;
                        spawnPositions[1] = GameObject.Find("pos2").transform;
                        spawnPositions[2] = GameObject.Find("pos3").transform;
                    }
                    currentBlocks[i] = Instantiate(blockPrefabs[newBlock], spawnPositions[i].position, Quaternion.identity);
                    currentBlocksScripts[i] = currentBlocks[i].GetComponent<Block>();
                }
            }            
        }
    } 
}
