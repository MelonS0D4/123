using System.Collections;
// 코루틴에서 사용하는 IEnumerator 타입을 사용하기 위해 필요합니다.
// ShowBFSPath() 메소드는 IEnumerator를 반환하는 코루틴이므로, 이 using 구문이 필수입니다.
using System.Collections.Generic;
using UnityEngine;
// 이 스크립트에서는 Keyboard.current.bKey.wasPressedThisFrame 과 같이, 키보드 입력을 코드에서 직접 감지하는 기능을 사용합니다.
using UnityEngine.InputSystem;
public class AStarVisualizer : MonoBehaviour
{
    private AStarPathFinder aStarPathFinder = null;

    private GridManager gridManager = null;

    [SerializeField] private float fStepDelaySeconds = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 현재 GameObject(GridRoot)에 붙어 있는 AStarPathFinder 컴포넌트를 찾아서 bfsPathFinder 변수에 저장합니다.
        aStarPathFinder = GetComponent<AStarPathFinder>();

        // 동일하게 GridManager 컴포넌트를 찾아 gridManager 변수에 저장합니다.
        gridManager = GetComponent<GridManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // 새 Input System에서 키보드가 존재하는지 확인
        if (Keyboard.current == null)
        {
            return;
        }

        // A 키가 이번 프레임에 눌렸다면, 경로 표시 코루틴을 실행한다.
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            StartCoroutine(ShowAStarPath());
        }
    }

    private IEnumerator ShowAStarPath()
    {
        // A* 알고리즘을 사용해 계산된 최종 경로를 가져온다.
        List<Vector2Int> path = aStarPathFinder.f_GetAStarPath();

        // 경로가 없으면 아무것도 하지 않고 종료
        if (path == null)
        {
            yield break;
        }

        // 경로에 포함된 각 좌표를 순서대로 처리
        foreach (Vector2Int pos in path)
        {
            // 해당 좌표에 있는 Tile 객체를 GridManager에게서 가져온다.
            Tile tile = gridManager.f_GetTileInBounds(pos);

            // 타일이 존재하면 색을 변경한다. (예: 노란색)
            if (tile != null)
            {
                tile.f_SetColor(Color.lightYellow);
            }

            // fStepDelaySeconds 동안 대기한 뒤, 다음 타일로 넘어간다.
            yield return new WaitForSeconds(fStepDelaySeconds);
        }

    }
}
