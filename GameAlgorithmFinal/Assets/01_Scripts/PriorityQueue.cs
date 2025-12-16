// Priority Queue(우선 순위 큐)란?
// 우선순위 큐는 "먼저 들어온 순서"가 아니라, 우선순위가 더 좋은 요소를 먼ㅁ저 꺼내는 자료구조이다.
// 여기서 숫자가 작을수록 더 높은 우선순위를 가진다고 가정한다
// 예 : A*알고리즘에서 f(n) 값이 더 작은 노드를 먼저 꺼내 탐색할 때 사용한다.
using UnityEngine;
// list와 같은 제네릭 컬렉션을 사용하기 위해 필요한 네임스페이스를 가져온다
// PriorityQueue 내부에서 list를 사용할 것 이기 때문에 반드시 필요하다.
using System.Collections.Generic;
// 우선 순위가 가장낮은 요소를 먼저 꺼내는 프라이어리티 큐 자료구조
// 알고리즘에서 오픈셋 역할을 할 때 사용한다.
// 티아이템은 큐에 저장되는 요소의 타입을 의미한다.
public class PriorityQueue<TItem>
{
    // 1. 멤버변수 정의
    private List<(TItem item, int priority)> listElements = new List<(TItem item, int priority)>();

    // 2. 현재 큐 안에 저장된 요소의 개수를 관리하는 메소드
    // 에이스타 알고리즘에서는 오픈셋이 비어있는지 여부를 확인할 때 사용한다.
    public int Count
    {
        get 
        {
            return listElements.Count; 
        }
    }

    // 3. 새로운 요소를 우선순위와 함께 큐에 추가하는 메소드
    // newItem : 우선 순위를 매기고 싶은 실제 값
    // newPriority : 우선 순위 값이 작을 수록 먼저 처리된다.
    public void Enqueue(TItem newItem, int newPriority)
    {
        // 값, 우선순위 튜플을 리스트 끝에 추가한다
        listElements.Add((newItem, newPriority));
    }
    // 4. 큐 안에서 우선순위가 가장 낮은 요솔르 찾아 꺼낸 뒤,
    // 그 요소를 리스트에서 제거하고 item(TItem 타입)만 반환하는 메소드
    public TItem Dequeue()
    {
        // 우선 순위가 가장 좋은 요소의 인덱스
        // 일단 0번 요소를 기준으로 두고 이후 더 좋은것이 있으면 교체한다.
        int nBestIndex = 0;

        for (int i = 1; i < listElements.Count; i++)
        {
            if (listElements[i].priority < listElements[nBestIndex].priority)
            {
                nBestIndex = i;
            }
        }

        // 가장 우선순위가 높은 요소의 item 값을 따로 저장해 둔다
        TItem bestItem = listElements[nBestIndex].item;

        // 리스트에서 해당 요소를 제거한다.
        listElements.RemoveAt(nBestIndex);

        // 실제 값만 반환한다.
        return bestItem;
    }
}
