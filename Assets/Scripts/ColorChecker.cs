using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class ColorChecker : MonoBehaviour
{
    public static readonly Vector2 MapSize = new Vector2(10f, 10f);

    [Header("Map Size")]
    [SerializeField] private Camera mFloorCamera;
    [SerializeField] private Transform mPlaneTrs;
    [SerializeField] private Tilemap mWallTileMap;
    [SerializeField] private Tilemap mFloorTileMap;

    [Header("Color Check")]
    // floor Info
    [SerializeField] private RenderTexture floorTexture;

    private Texture2D flootTexture2d;
    private Rect mReadRect;
    [SerializeField] private Vector2Int mReadSize;
    private Vector2 mReadSizeHalf;

    // for Coordi
    private Vector2 mHalfSize;

    private void Start()
    {
        // for Map Size
        mFloorCamera.orthographicSize = MapSize.x;
        Vector3 sizeVector = new Vector3(MapSize.x * 0.2f, 1f, MapSize.y * 0.2f);
        mPlaneTrs.localScale = sizeVector;

        // for color check
        mHalfSize.x = floorTexture.width / 2;
        mHalfSize.y = floorTexture.height / 2;

        mReadSizeHalf.x = mReadSize.x / 2f;
        mReadSizeHalf.y = mReadSize.y / 2f;

        flootTexture2d = new Texture2D(mReadSize.x, mReadSize.y, TextureFormat.RGBA32, false);
        flootTexture2d.filterMode = FilterMode.Point;
        mReadRect = new Rect(0, 0, mReadSize.x, mReadSize.y);
    }

    private Vector2 GetCurrentPixelCoordi(Vector3 coordi)
    {
        float xf = coordi.x / MapSize.x;
        float yf = coordi.y / MapSize.y;

        xf *= mHalfSize.x;
        yf *= mHalfSize.y;

        xf += mHalfSize.x;
        yf += mHalfSize.y;

        return new Vector2(xf - mReadSizeHalf.x, yf - mReadSizeHalf.y);
    }

    public Color32 GetColorByCoordi(Vector3 coordi)
    {
        var currentRT = RenderTexture.active;

        RenderTexture.active = floorTexture;
        var pos = GetCurrentPixelCoordi(coordi);

        mReadRect.x = pos.x;
        mReadRect.y = pos.y;

        flootTexture2d.ReadPixels(mReadRect, 0, 0, false);
        flootTexture2d.Apply(false);

        var color = flootTexture2d.GetPixelData<Color32>(0);
        for (int index = 0; index < color.Length; ++index)
        {
            if (color[index].a <= 0) { continue; }
            RenderTexture.active = currentRT;
            return color[index];
        }

        return Color.clear;
    }

    public void ClearRenderTexture()
    {
        if (floorTexture == null) { return; }

        // 현재 활성화된 RenderTexture 저장
        RenderTexture currentRT = RenderTexture.active;

        // floorTexture를 활성화
        RenderTexture.active = floorTexture;

        // Clear
        GL.Clear(true, true, Color.clear);

        // 원래 RenderTexture로 복원
        RenderTexture.active = currentRT;
    }
}
