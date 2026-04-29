using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BillPaperPuzzle : PuzzleBase, IDragHandler, IEndDragHandler, IBeginDragHandler
{
    [Header("퍼즐 설정")]
    public List<Image> puzzlePiecesImages = new List<Image>();

    [Range(0f, 1f)]
    public float alphaThreshold = 0.1f;
    public float snapRange = 10f;

    // 외부에서 데이터를 넣어주기 추후에 추가
    public Dictionary<Image, Vector2> savePositions = new Dictionary<Image, Vector2>();
    private Image currentTarget;

    public GameObject BillPaperPuzzleUI;

    void Awake()
    {
        foreach (Image img in puzzlePiecesImages)
        {
            // 1. 투명도 히트 테스트 설정
            img.alphaHitTestMinimumThreshold = alphaThreshold;

            // 2. 저장된 위치가 있다면 거기로, 없다면 현재 위치 유지
            if (savePositions.ContainsKey(img))
            {
                img.rectTransform.anchoredPosition = savePositions[img];
            }

            // 3. 만약 이미 정답 위치(0,0)에 있다면 처음부터 클릭 막기
            if (img.rectTransform.anchoredPosition == Vector2.zero)
            {
                img.raycastTarget = false;
            }
        }
    }



    public void OnBeginDrag(PointerEventData eventData)
    {
        GameObject clickedObj = eventData.pointerCurrentRaycast.gameObject;
        if (clickedObj != null)
        {
            Image img = clickedObj.GetComponent<Image>();

            // 리스트에 포함되어 있고, raycastTarget이 켜져 있는(아직 안 맞춘) 경우에만 잡기
            if (img != null && puzzlePiecesImages.Contains(img) && img.raycastTarget)
            {
                currentTarget = img;
                currentTarget.transform.SetAsLastSibling();
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (currentTarget != null)
        {
            currentTarget.rectTransform.anchoredPosition += eventData.delta / GetCanvasScale();

            // 움직일 때마다 위치 정보 업데이트 (Dictionary 저장)
            savePositions[currentTarget] = currentTarget.rectTransform.anchoredPosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentTarget == null) return;

        float distance = Vector2.Distance(currentTarget.rectTransform.anchoredPosition, Vector2.zero);

        if (distance <= snapRange)
        {
            currentTarget.rectTransform.anchoredPosition = Vector2.zero;

            // 4. 정답 시 더 이상 클릭/드래그에 반응하지 않도록 차단
            currentTarget.raycastTarget = false;

            // 정답 위치(0,0)도 저장 데이터에 반영
            savePositions[currentTarget] = Vector2.zero;

            Debug.Log($"{currentTarget.name} 고정 완료!");
        }

        currentTarget = null;
    }

    private float GetCanvasScale()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        return canvas != null ? canvas.scaleFactor : 1f;
    }


    public override void StartPuzzle()
    {
        BillPaperPuzzleUI.SetActive(true);

    }

    public override void StopPuzzle()
    {
        BillPaperPuzzleUI.SetActive(false);
    }
}