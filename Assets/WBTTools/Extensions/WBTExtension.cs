using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WBTExtension
{
    /*
    public static void CommonLog(this WBTTestClass testclass)
    {
        Debug.Log("TestLog");
    }
    public static void GenericTestMethod<T>(this WBTGenericTestClass<T> testGenericClass)
    {
        Debug.Log($"{testGenericClass.Count}");
    }
    public static void GenericTestMethodInt(this WBTGenericTestClass<int> testGenericIntClass)
    {

    }
    public static void IncreaseCount(this IWBTTestInterface testInterface)
    {
        testInterface.Count++;
        Debug.Log($"{testInterface.Count}");
    }
     */
    public static float AngleTo(this Vector2 to, Vector2 from)
    {
        Vector2 dir = from - to;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        angle *= 2f;
        //if (angle < 0f) angle += 360f;
        return angle;
    }
    public static float AngleTo(this Vector2 to)
    {
        float angle = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;
        return angle;
    }
    public static float DotPorduct(this Vector2 to, Vector2 from)
    {
        float dot = (to.x * from.x) + (to.y + from.y);
        return dot;
    }
}
