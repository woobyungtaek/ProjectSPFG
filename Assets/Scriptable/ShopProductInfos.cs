using System.Collections.Generic;
using UnityEngine;

public enum EShopProductType
{
    HPRecover,
    CardDraw,


    Max
}

[CreateAssetMenu(fileName = "ShopProductInfos", menuName = "Scriptable Objects/ShopProductInfos")]
public class ShopProductInfos : ScriptableObject
{
    public List<ShopProductInfo> ShopProductInfoList = new List<ShopProductInfo>(); 
}

[System.Serializable]
public class ShopProductInfo
{
    public EShopProductType ProductType;

    public string Name;
    public string Desc;
    public Sprite IconSprite;

    public int MinPrice;
    public int MaxPrice;
    public int MaxPriceLevel;
    public AnimationCurve PriceCurve;

    public float Value_0;

    // (max - min) * value + min
    public int CurrentPrice
    {
        get
        {
            int buyCount = PlayRecordManager.Instance.GetCountByShopProductType(ProductType);

            var priceGap = MaxPrice - MinPrice;
            float countValue = (float)buyCount / (float)MaxPriceLevel;
            var buyRate = PriceCurve.Evaluate(countValue);
            return (int)(priceGap * buyRate + MinPrice);
        }
    }
}