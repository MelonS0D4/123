// 에이스타 알고리즘이란 무엇일까요
// 에이스타는 g(n) + h(n) 공식을 기반으로 최적 경로를 찾는 탐색 알고리즘이다
// 쥐엔 : 시작점에서 현재 노드까지의 실제 이동 비용
// 에이치엔 : 현재 노드에서 목표까지의 추정 거리 휴리스틱
// 항상 에프엔 값이 가장 작은 노드를 먼저 탐색하여 불필요한 확장을 줄이면서 목표방향으로 빠르게 탐색한다.
// 휴리스틱은 상하좌우 격자에서 맨해튼 거리를 에이치엔으로 사용
// PriorityQueue 내부에서 list를 사용할 것 이기 때문에 반드시 필요하다.
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AStarPathFinder : MonoBehaviour
{
    //GridManager를 통해 그리드 경계/ 통로 여부/ 타일 정보를 조회하기 위함
    GridManager gridManager = null;

    // DFS탐색을 위한 시작/ 도착 지점 설정
    // - Inspector 창에서 직접 수정 가능
    // - (0,0) 좌표가 기본 시작점. (14,14) 좌표가 기본 도착점 (15x15 미로 기준)
    [SerializeField] private Vector2Int vStartLocation = new Vector2Int(0, 0);
    [SerializeField] private Vector2Int vEndLocation = new Vector2Int(14, 14);

    // A* 탐색중 실제로 꺼낸 노드수
    private int nAstarSearchCount = 0;

    // 탐색한 노드 수를 화면에 표시할 텍스트 메쉬 프로 텍스트
    [SerializeField] private TMP_Text AStar_SearchCount_Text = null;
    
    // 탐색 방향: 상, 하, 좌, 우 네 방향으로 이동
    //   - 현재 타일에서 4방향(상/하/좌/우) 을 한 번에 처리하기 위한 배열.
    //   - 이 배열 덕분에 foreach를 사용해서 이웃 칸을 간단하게 탐색할 수 있다.
    Vector2Int[] vDirections = new Vector2Int[]
    {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
    };

    // Awake() 는 유니티 생명주기 함수 중 하나로, “게임이 시작할 때, 이 컴포넌트가 준비되는 순간 한 번만 호출되는 메소드”
    // GetComponent<GridManager>() 는 같은 GameObject에 붙어 있는 GridManager 컴포넌트를 찾아오는 메소드
    // 빈 오브젝트인 GridRoot에 GridManager와 BFSPathFinder를 같이 붙였기 때문에, 이 한 줄의 코드로 오브젝트에 해당 기능을 추가할 수 있다.
    void Awake()
    {
        gridManager = GetComponent<GridManager>(); //GridManager 컴포넌트를 가져옴
    }
    // 에이스타 메인 로직 : 경로 계산
    // 에이스타 알고리즘을 사용하여 시작점부터 끝점까지의 경로를 계산한다
    // 경로가 존재하면 타일 좌표 리스트를 반환하고 없으면 null 을 반환한다.

    public List<Vector2Int> f_GetAStarPath()
    {
        PriorityQueue<Vector2Int> openSet = new PriorityQueue<Vector2Int>();

        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        Dictionary<Vector2Int, int> gScore = new Dictionary<Vector2Int, int>();

        Dictionary<Vector2Int, int> fScore = new Dictionary<Vector2Int, int>();

        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        gScore[vStartLocation] = 0;
        fScore[vStartLocation] = gScore[vStartLocation] + f_Heuristic(vStartLocation, vEndLocation);

        openSet.Enqueue(vStartLocation, fScore[vStartLocation]);

        nAstarSearchCount = 0;

        while (openSet.Count > 0)
        {
            Vector2Int current = openSet.Dequeue();

            nAstarSearchCount++;

            if(current == vEndLocation)
            {
                if(AStar_SearchCount_Text != null)
                {
                    AStar_SearchCount_Text.text = "AStar : " + nAstarSearchCount.ToString();
                }
                
                return f_ReconstructPath(cameFrom, current);
            }
            closedSet.Add(current);

            // 상/하/좌/우 이웃 노드들 검사
            foreach (Vector2Int direction in vDirections)
            {
                Vector2Int neighbor = current + direction;

                // 그리드 밖이거나, 이미 확정된 노드면 건너뛴다.
                if (!f_IsValid(neighbor) || closedSet.Contains(neighbor))
                {
                    continue;
                }

                // current를 거쳐서 neighbor로 이동했을 때의 gScore 후보 값
                int tentative_gScore = gScore[current] + 1;  // 인접 타일까지 비용 1

                // 더 나은 경로인지 검사
                //   - 아직 gScore 정보가 없거나
                //   - 기존 gScore보다 더 작은 값인 경우에만 갱신
                bool isBetterPath =
                    !gScore.ContainsKey(neighbor) ||
                    tentative_gScore < gScore[neighbor];

                if (isBetterPath)
                {
                    // neighbor로 오는 최적의 경로는 current를 통해 왔다고 기록
                    cameFrom[neighbor] = current;

                    // gScore, fScore 갱신
                    gScore[neighbor] = tentative_gScore;
                    fScore[neighbor] = tentative_gScore + f_Heuristic(neighbor, vEndLocation);

                    // 오픈 리스트에 후보로 추가 (우선순위 = fScore)
                    openSet.Enqueue(neighbor, fScore[neighbor]);
                }

            }
        }
        return null;
    }

    // 휴리스틱 계산 : 맨해턴 거리
    private int f_Heuristic(Vector2Int a, Vector2Int b)
    {
       int nDeltaX = Mathf.Abs(a.x - b.x);
       int nDeltaY = Mathf.Abs(a.y - b.y);

        return nDeltaX + nDeltaY;
    }



    // ⑤ 경로 복원 : cameFrom을 이용해 시작→도착 경로 만들기 
    //     - cameFrom 정보를 이용하여 end 지점에서 시작 지점까지 역추적한 뒤,
    //       "시작 → 도착" 순서의 경로 리스트를 만들어 반환한다.
    private List<Vector2Int> f_ReconstructPath(
        Dictionary<Vector2Int, Vector2Int> cameFrom,
        Vector2Int end)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = end;

        // current의 부모가 존재하는 동안 계속 거슬러 올라간다.
        while (cameFrom.ContainsKey(current))
        {
            path.Add(current);
            current = cameFrom[current];
        }

        // 마지막으로 시작 지점(current)을 추가
        path.Add(current);

        // 현재 리스트는 [도착 → ... → 시작] 순서이므로 뒤집어서 반환
        path.Reverse();

        return path;

    }

    // ⑥ 좌표 유효성 검사 : 맵 범위 + 이동 가능 여부 
    //     - 주어진 좌표가 그리드 내부이며, 이동 가능한 타일인지 검사한다.
    private bool f_IsValid(Vector2Int pos)
    {
        // 그리드 범위 안인지 확인
        if (!gridManager.f_IsInside(pos))
        {
            return false;
        }

        // 해당 위치가 이동 가능한 타일인지(벽이 아닌지) 확인
        return gridManager.f_IsWalkable(pos);
    }
}
