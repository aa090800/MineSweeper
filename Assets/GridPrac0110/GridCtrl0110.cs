using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GridCtrl0110 : MonoBehaviour
{
    public Sprite[] numberSprite=new Sprite[9];
    public Sprite Default,Bomb;
    public TextMeshProUGUI bombtxt;
    int width = 10;
    int height = 10;
    float cellSize = 0.75f;
    Vector2 startPos ;
    Vector2Int[] neighborOffests =
    {
        new Vector2Int(-1,-1),
        new Vector2Int(0,-1),
        new Vector2Int(1,-1),
        new Vector2Int(-1,0),
        new Vector2Int(1,0),
        new Vector2Int(-1,1),
        new Vector2Int(0,1),
        new Vector2Int(1,1),
    };
    public enum CellType
    {
        Empty,Bomb
    }
    CellType[,] gridData;
    public GameObject CellPrefab;
    Dictionary<Vector2Int, GameObject> CheckedCell = new Dictionary<Vector2Int, GameObject>();
    int TotalBombCount = 10;
    SpriteRenderer sr;
    bool[,] isReaveled;
    // Start is called before the first frame update
    void Start()
    {
        startPos = new Vector2(-width * (cellSize + 0.05f) / 2, -height * (cellSize + 0.05f) / 2);
        isReaveled = new bool[ width, height];
        gridData = new CellType[width, height];

        int bombCount=0;
        for(int i = 0; i < width; i++)
        {
            for(int j = 0; j < height; j++)
            {
                Vector3 pos = new Vector3
                (
                    startPos.x + i * cellSize + cellSize * 0.5f,
                    startPos.y + j * cellSize + cellSize * 0.5f,
                    0
                );
                GameObject go = Instantiate(CellPrefab, pos, Quaternion.identity);
                sr = go.GetComponent<SpriteRenderer>();
                sr.sprite = Default;
                CheckedCell.Add(new Vector2Int(i,j), go);


                
            }
        }
        bombtxt.text = "炸彈總數 : " +TotalBombCount.ToString();
        //生成隨機位置炸彈
        while (bombCount < TotalBombCount)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            if (gridData[x, y] == CellType.Bomb) continue;
            gridData[x, y] = CellType.Bomb;
            bombCount++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldMousePos.z = 0;

            Vector2Int gridPos = WorldToGrid(worldMousePos);
            OnClickCell(gridPos);
        }
    }
    Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt((worldPos.x - startPos.x) / cellSize);
        int y = Mathf.FloorToInt((worldPos.y - startPos.y) / cellSize);
        return new Vector2Int(x, y);
    }
    void OnClickCell(Vector2Int gridPos)
    {
        if (!IsInGrid(gridPos)) return;
        if (gridData[gridPos.x, gridPos.y] == CellType.Bomb)
        {
            CheckedCell.TryGetValue(gridPos, out GameObject go);
            sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = Bomb;
            return;
        }
        

        revealArea(gridPos);
    }
    //順序: 按下的格子打開->格子isReaveled=true->如果是數字就停止->如果是0檢查四周8格(用vector2int offset)(超出格子不偵測.打開過的不貞測.是炸彈部偵測)->重複打開格子
    void revealArea(Vector2Int gridPos)
    {
        Queue<Vector2Int> currentRevealing = new Queue<Vector2Int>();
        currentRevealing.Enqueue(gridPos);

        while (currentRevealing.Count > 0)
        {
            Vector2Int current = currentRevealing.Dequeue();

            if (isReaveled[current.x, current.y]) continue;

            isReaveled[current.x, current.y] = true;

            int bombcount = CountNeighBorBombs(current);
            showNumber(bombcount, current);

            if (bombcount != 0) continue;

            foreach(var offset in neighborOffests)
            {
                Vector2Int next = current + offset;

                if (!IsInGrid(next)) continue;
                if (isReaveled[next.x, next.y]) continue;
                if (gridData[next.x, next.y] == CellType.Bomb) continue;

                currentRevealing.Enqueue(next);
                
            }
        }
    }

    int CountNeighBorBombs(Vector2Int center)
    {
        int count = 0;

        foreach(var offset in neighborOffests)
        {
            Vector2Int checkPos = center + offset;
            if (!IsInGrid(checkPos)) continue;

            if (gridData[checkPos.x, checkPos.y] == CellType.Bomb) count++;
        }
        return count;
    }
    bool IsInGrid(Vector2Int gridPos)
    {
        if (gridPos.x >=0 && gridPos.x < width&& gridPos.y >=0 &&gridPos.y < height) return true;
        else return false;
    }

    void showNumber(int num,Vector2Int gridPos)
    {
        if (!CheckedCell.TryGetValue(gridPos, out GameObject cellGo)) return;
        sr = cellGo.GetComponent<SpriteRenderer>();

        if (num >= 0 && num < numberSprite.Length) sr.sprite = numberSprite[num];
    }
}
