using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//public enum EGridDirection
//{
//    Vertical,
//    Horizontal
//}

public enum EChildStart
{
    LeftTop,
    LeftBottom,
    RightTop,
    RightBottom
}

public enum EChildPivot
{
    LeftTop,
    CenterTop,
    RightTop,
    LeftMiddle,
    CenterMiddle,
    RightMiddle,
    LeftBottom,
    CenterBottom,
    RightBottom
}

[RequireComponent(typeof(RectTransform))]
public class RecycleGridLayout : MonoBehaviour
{
    // RectTransforms
    protected RectTransform mRectTrs;
    [SerializeField] protected ScrollRect mScrollRect;
    [SerializeField] protected RectTransform mViewportRect;
    [SerializeField] protected RectTransform mChildRectTrs;

    // Prefabs
    [Header("Prefab")]
    [SerializeField] GameObject mCellPrefab;

    // Set Info
    [Header("Data Info")]
    [SerializeField] protected int mTotalDataCount;
    public int TotalDataCount { set => mTotalDataCount = value; }

    [Header("Dir")]
    [SerializeField] protected EChildStart mEChildStart;
    [SerializeField] protected EChildPivot mEChildPivot;

    [Header("Count")]
    [SerializeField] protected int mLineCellCount; // 1라인에 들어갈 Cell 갯수
    [SerializeField] protected int mExtraLineCount; // 여유분 Line
    protected int mLineCount;

    [Header("Setting")]
    [SerializeField] protected Vector2 CellSize;
    [SerializeField] protected Vector2 Spacing;
    [SerializeField] protected Vector2 ViewOffset;
    [SerializeField] protected float Offset;

    [Header("Etc")]
    [SerializeField] protected bool mbSticky;
    [SerializeField] protected bool mbHalfMove;

    // CellUI
    protected int mViewLineCount;
    protected int mViewCellCount;
    protected LinkedList<RecycleCellUI> mCellList = new LinkedList<RecycleCellUI>();

    // 계산되어야 하는 값
    protected Vector2 mCellSize;
    protected float mCellPosValue;
    protected float mLinePosValue;

    // 드래그 이동시 사용되는 값
    protected int mCurrentIdx;
    [SerializeField] private int mCurrentLineIdx;

    // 인덱스 기반 이동
    protected System.Action mMoveFunc_Auto;
    protected float mTime;
    protected Vector2[] MoveVec = new Vector2[2];


#if UNITY_EDITOR
    [Header("Only Editor")]
    [SerializeField] protected int mMoveIndex;
    public void MoveIndexInEditor()
    {
        ForceRefreshByDataIndex(mMoveIndex);
        //MoveToPositionByDataIndex(mMoveIndex);
    }
#endif

    // 모노
    private void Update()
    {
        // 자동으로 움직이는 함수 끝나면 Null된다.
        mMoveFunc_Auto?.Invoke();

        // 유저가 직접 움직이는 부분
        MoveContentByInput();
    }

    // 초기화
    public virtual void Init()
    {
        mRectTrs = transform as RectTransform;

        Setting_ContentPivot();      // 컨텐츠 오브젝트의 Pivot설정
        Setting_ChildRectPivot();    // CellUI의 Pivot설정
        Setting_PosValue();          // 시작점, 방향에 따른 위치 조절에 필요한 값 설정

        // 공통으로 쓰일 값들 계산        
        mLineCount = mTotalDataCount / mLineCellCount; // 전체 라인수 계산
        if (mTotalDataCount % mLineCellCount != 0)
        {
            mLineCount += 1;
        }
        mCellSize = CellSize + Spacing;

        // Content 사이즈 계산
        Setting_ContentSize();

        // 셀 갯수 관련
        Setting_ViewLineCount();
        int totalViewLineCount = (mViewLineCount + mExtraLineCount);
        mViewCellCount = totalViewLineCount * mLineCellCount; // > 한번에 표시될 Cell의 개수

        mCurrentIdx = 0;

        // 셀 생성
        CreateCellUI_Pool();

        // 시작시 보여지기 원하는 인덱스를 넣으면된다.
        //ForceRefreshByDataIndex(0); // > 얘도 고장났네... 고쳐야한다..
    }

    public void RefreshLayout(int refreshIndex)
    {
        ForceRefreshByDataIndex(refreshIndex);
    }

    public void Clear()
    {
        var iter = mCellList.First;
        while (iter != null)
        {
            GameObjectPool.ReturnObject(iter.Value.gameObject);
            iter = iter.Next;
        }
        mCellList.Clear();
    }

    // 값 설정
    private void Setting_ContentPivot()
    {
        switch (mEChildStart)
        {
            case EChildStart.LeftTop:
                mRectTrs.anchorMin = Vector2.up;
                mRectTrs.anchorMax = Vector2.up;
                mRectTrs.pivot = Vector2.up;
                break;
            case EChildStart.LeftBottom:
                mRectTrs.anchorMin = Vector2.zero;
                mRectTrs.anchorMax = Vector2.zero;
                mRectTrs.pivot = Vector2.zero;
                break;
            case EChildStart.RightTop:
                mRectTrs.anchorMin = Vector2.one;
                mRectTrs.anchorMax = Vector2.one;
                mRectTrs.pivot = Vector2.one;
                break;
            case EChildStart.RightBottom:
                mRectTrs.anchorMin = Vector2.right;
                mRectTrs.anchorMax = Vector2.right;
                mRectTrs.pivot = Vector2.right;
                break;
        }
        mRectTrs.anchoredPosition = Vector2.zero;
    }
    private void Setting_ChildRectPivot()
    {
        if (mChildRectTrs == null) { mChildRectTrs = mCellPrefab.transform as RectTransform; }
        switch (mEChildPivot)
        {
            case EChildPivot.LeftTop:
                mChildRectTrs.anchorMin = Vector2.up;
                mChildRectTrs.anchorMax = Vector2.up;
                mChildRectTrs.pivot = Vector2.up;
                break;
            case EChildPivot.CenterTop:
                mChildRectTrs.anchorMin = new Vector2(0.5f, 1f);
                mChildRectTrs.anchorMax = new Vector2(0.5f, 1f);
                mChildRectTrs.pivot = new Vector2(0.5f, 1f);
                break;
            case EChildPivot.RightTop:
                mChildRectTrs.anchorMin = Vector2.one;
                mChildRectTrs.anchorMax = Vector2.one;
                mChildRectTrs.pivot = Vector2.one;
                break;

            case EChildPivot.LeftMiddle:
                mChildRectTrs.anchorMin = new Vector2(0f, 0.5f);
                mChildRectTrs.anchorMax = new Vector2(0f, 0.5f);
                mChildRectTrs.pivot = new Vector2(0f, 0.5f);
                break;
            case EChildPivot.CenterMiddle:
                mChildRectTrs.anchorMin = new Vector2(0.5f, 0.5f);
                mChildRectTrs.anchorMax = new Vector2(0.5f, 0.5f);
                mChildRectTrs.pivot = new Vector2(0.5f, 0.5f);
                break;
            case EChildPivot.RightMiddle:
                mChildRectTrs.anchorMin = new Vector2(1f, 0.5f);
                mChildRectTrs.anchorMax = new Vector2(1f, 0.5f);
                mChildRectTrs.pivot = new Vector2(1f, 0.5f);
                break;

            case EChildPivot.LeftBottom:
                mChildRectTrs.anchorMin = Vector2.zero;
                mChildRectTrs.anchorMax = Vector2.zero;
                mChildRectTrs.pivot = Vector2.zero;
                break;

            case EChildPivot.CenterBottom:
                mChildRectTrs.anchorMin = new Vector2(0.5f, 0f);
                mChildRectTrs.anchorMax = new Vector2(0.5f, 0f);
                mChildRectTrs.pivot = new Vector2(0.5f, 0f);
                break;
            case EChildPivot.RightBottom:
                mChildRectTrs.anchorMin = Vector2.right;
                mChildRectTrs.anchorMax = Vector2.right;
                mChildRectTrs.pivot = Vector2.right;
                break;
        }
    }
    protected virtual void Setting_ViewLineCount()
    {
        //float rectLength;
        //float cellLength;

        //rectLength = mViewportRect.rect.width;
        //cellLength = mCellSize.x;

        //// 양쪽다 고려하는게아니라 움직일 방향에 맞춰서만 계산되면 됨
        //mViewLineCount = (int)(rectLength / cellLength);
    }
    protected virtual void Setting_PosValue()
    {
        //Vector2 pivot = mRectTrs.pivot;
        //pivot *= -2f;
        //pivot += Vector2.one;

        //mCellPosValue = pivot.y;
        //mLinePosValue = pivot.x;
        //mScrollRect.vertical = false;
        //mScrollRect.horizontal = true;
        //mRePositionContentFunc = RePositionContent_Horizontal;
        //mCellUIPos_Func = RePositionCellUI_Horizontal;
        //mMoveFunc_Input = MoveContentByInput_Horizontal;
    }
    protected virtual void Setting_ContentSize()
    {
        //Vector2 contentSize;
        //float width;
        //float height;
        //if (mGridDir == EGridDirection.Vertical)
        //{
        //    width = mCellSize.x * mLineCellCount;
        //    height = mCellSize.y * mLineCount;
        //}
        //else
        //{
        //    width = mCellSize.x * mLineCount;
        //    height = mCellSize.y * mLineCellCount;
        //}

        //contentSize = new Vector2(width, height);

        //// 전체 길이 적용
        //mRectTrs.sizeDelta = contentSize;
    }

    // 셀 생성
    private void CreateCellUI_Pool()
    {
        Clear();

        RecycleCellUI inst;
        for (int idx = 0; idx < mViewCellCount; ++idx)
        {
            // 생성
            inst = GameObjectPool.Instantiate<RecycleCellUI>(mCellPrefab, transform);

            // 첫 위치 조정
            var rectTrs = inst.transform as RectTransform;
            rectTrs.sizeDelta = CellSize;
            rectTrs.anchorMin = mChildRectTrs.anchorMin;
            rectTrs.anchorMax = mChildRectTrs.anchorMax;
            rectTrs.pivot = mChildRectTrs.pivot;

            // 관리 셀에 추가
            mCellList.AddLast(inst);
            inst.gameObject.SetActive(idx >= 0 && idx < mTotalDataCount);
        }
    }

    // 인덱스 계산
    private void CalLineCellIdxByDataIndex(int dataIdx, out int line, out int cell)
    {
        if (dataIdx < 0)
        {
            int celIdx = dataIdx - mLineCellCount + 1;
            line = celIdx / mLineCellCount;
            cell = celIdx % mLineCellCount + mLineCellCount - 1;
        }
        else
        {
            line = dataIdx / mLineCellCount;
            cell = dataIdx % mLineCellCount;
        }
    }
    // 위치 조절
    protected virtual void RePositionContent()
    {
        int linePosIdx = mCurrentIdx / mLineCellCount;
        Vector2 rectPos;
        rectPos = new Vector2(linePosIdx * mCellSize.x, 0);
        mRectTrs.anchoredPosition = rectPos;
    }
    protected virtual Vector2 RePositionCellUI(float posIdx, float lineIdx)
    {
        Vector2 pos;
        pos.x = lineIdx * mLinePosValue * mCellSize.x;
        pos.y = posIdx * mCellPosValue * mCellSize.y;
        //Debug.Log($"Horizontal : ({posIdx},{lineIdx}){pos}");
        return pos;
    }

    // 데이터 인덱스로 이동
    // 스크롤뷰 갱신 - 즉시 표시
    public void ForceRefreshByDataIndex(int dataIndex)
    {
        mCurrentLineIdx = dataIndex / mLineCellCount;
        mCurrentIdx = dataIndex;

        // Content 위치 설정
        RePositionContent();

        // CellUI들 위치 설정
        int useDataIndex = dataIndex;// - (mLineCellCount * mExtraLineCount);
        foreach (var cell in mCellList)
        {
            CalLineCellIdxByDataIndex(useDataIndex, out int lineIdx, out int cellIdx);

            bool bActive = !(useDataIndex < 0 || useDataIndex >= mTotalDataCount);
            // Cell은 데이터 인덱스로 계산되어야 한다.

            // Cell의 활성화는 Line까지 봐야한다. Line이 보이는 상태인지 확인해야함
            cell.gameObject.SetActive(bActive);
            if (bActive)
            {
                cell.Init(useDataIndex);
            }
            (cell.transform as RectTransform).anchoredPosition = RePositionCellUI(cellIdx, lineIdx);
            useDataIndex++;
        }
    }
    // 스크롤뷰 갱신 - 이동
    public void MoveToPositionByDataIndex(int dataIndex)
    {
        // 인덱스 입력하면 위치 설정해서 지정된 시간동안 이동한다.
        mTime = 0;

        // 현재위치 / 가야할 곳 위치
        MoveVec[0] = mRectTrs.anchoredPosition;
        MoveVec[1] = new Vector2(0, -(dataIndex - 1) * mCellSize.y);

        float dist = Vector2.Distance(MoveVec[0], MoveVec[1]);
        float viewLen = mViewportRect.rect.height - ViewOffset.y;

        if (dist > viewLen)
        {
            // 보여져야하는 만큼 현재 위치에서 이동시켜주기
            MoveVec[1] = MoveVec[0] - new Vector2(0, ViewOffset.y);
        }
        else
        {
            if (dist > CellSize.y / 2) { return; }

            // 거리가 일정 이상이면 안움직여도 됨?
            int maxIndex = mTotalDataCount - mViewLineCount + mExtraLineCount;

            if (dataIndex < 1) { dataIndex = 1; }
            else if (dataIndex > maxIndex) { dataIndex = maxIndex; }

            float max = MoveVec[0].y;
            MoveVec[1] = new Vector2(0, -(dataIndex - 1) * mCellSize.y);
            if (MoveVec[1].y < max) { return; }
        }

        mMoveFunc_Auto = MoveFunc;
    }

    // 유저 입력

    // 가로 이동
    protected virtual void MoveContentByInput()
    {
        //// 방향 별
        //float changePosX = mRectTrs.anchoredPosition.x * -1;
        //int changeLineIdx = (int)(changePosX / mCellSize.x * mLinePosValue);

        //// 나머지는 공통 함수로 처리 가능
        //MoveContentByInput_Common(changeLineIdx);
    }

    protected void MoveContentByInput_Common(int changeLineIdx)
    {
        // 인덱스 변동 체크
        if (mCurrentLineIdx == changeLineIdx) { return; }


        // 이동 방향은 현재 라인 번호에서 바뀐 라인 번호를 빼면 된다.
        int dir = changeLineIdx - mCurrentLineIdx;
        int dataIdx = 0;

        // 바뀐 라인의 끝부분 인덱스부터 갱신이 시작
        if (dir < 0)
        {
            dataIdx = mCurrentLineIdx * mLineCellCount - 1;
        }
        else
        {
            dataIdx = mCurrentLineIdx * mLineCellCount + 1;
        }
        //Debug.Log($"{dataIdx}");

        int loopCount = mViewCellCount;
        // 한번 변경시 라인에 들어가는 수만큼 씩 갱신된다.
        for (int cnt = 0; cnt < loopCount; ++cnt)
        {
            CalLineCellIdxByDataIndex(dataIdx, out int line, out int cell);
            RecycleCellUI cellUI;
            // 인덱스 증가
            if (dir > 0)
            {
                // 재사용 할 Cell UI 선택
                cellUI = mCellList.First.Value;

                // 관리 리스트의 순서 변경
                mCellList.RemoveFirst();
                mCellList.AddLast(cellUI);

                // 위치 변경
                (cellUI.transform as RectTransform).anchoredPosition = RePositionCellUI(cell, line);
            }
            // 인덱스 감소
            else
            {
                // 재사용 할 Cell UI 선택
                cellUI = mCellList.Last.Value;

                // 관리 리스트의 순서 변경
                mCellList.RemoveLast();
                mCellList.AddFirst(cellUI);

                // 위치 변경
                (cellUI.transform as RectTransform).anchoredPosition = RePositionCellUI(cell, line);
            }

            // cell 갱신
            bool isActive = !(dataIdx < 0 || dataIdx >= mTotalDataCount);
            if (isActive)
            {
                cellUI.Init(dataIdx);
            }
            cellUI.gameObject.SetActive(isActive);
            dataIdx += 1;
        }
        mCurrentLineIdx = changeLineIdx;
    }

    private void MoveFunc()
    {
        float value = mTime / 0.5f;
        mRectTrs.anchoredPosition = Vector2.LerpUnclamped(MoveVec[0], MoveVec[1], value);

        if (value >= 1) { mMoveFunc_Auto = null; }

        mTime += Time.unscaledDeltaTime;
    }
}
