using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecycleVerticalLayout : RecycleGridLayout
{
    protected override void Setting_PosValue()
    {

        Vector2 pivot = mRectTrs.pivot;
        pivot *= -2f;
        pivot += Vector2.one;

        mCellPosValue = pivot.x;
        mLinePosValue = pivot.y;
        mScrollRect.vertical = true;
        mScrollRect.horizontal = false;
    }
    protected override void Setting_ContentSize()
    {
        // ��ü ���� ����
        mRectTrs.sizeDelta = new Vector2(mCellSize.x * mLineCellCount, mCellSize.y * mLineCount - Spacing.y + (Offset * 2f)); ;
    }
    protected override void Setting_ViewLineCount()
    {
        float rectLength;
        float cellLength;

        rectLength = mViewportRect.rect.height;
        cellLength = mCellSize.y;

        mViewLineCount = (int)(rectLength / cellLength);
    }

    // ��ġ ����
    protected override void RePositionContent()
    {
        int linePosIdx = mCurrentIdx / mLineCellCount;
        Vector2 rectPos;
        rectPos = new Vector2(0, linePosIdx * mCellSize.y);
        mRectTrs.anchoredPosition = rectPos;
    }
    protected override Vector2 RePositionCellUI(float posIdx, float lineIdx)
    {
        Vector2 pos;
        pos.x = posIdx * mCellPosValue * mCellSize.x;
        pos.y = lineIdx * mLinePosValue * mCellSize.y - Offset;
        return pos;
    }
    // ���� �̵�
    protected override void MoveContentByInput()
    {
        // 스크롤 위치
        float changePosY = mRectTrs.anchoredPosition.y * -1;
        int changeLineIdx = (int)((changePosY + Offset) / mCellSize.y * mLinePosValue);

        // 부모 클래스의 함수로 처리 위임
        MoveContentByInput_Common(changeLineIdx);
    }
}
