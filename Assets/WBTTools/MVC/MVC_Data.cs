using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MVC_Controller
{
    public static Dictionary<string, object> mDataDict = new Dictionary<string, object>();
    public static object GetTargetData(string key)
    {
        if (!mDataDict.ContainsKey(key)) { return null; }
        return mDataDict[key];
    }
}

public class MVC_Data<T>
{
    public MVC_Data(string key)
    {
        if (MVC_Controller.mDataDict.ContainsKey(key))
        {
            MVC_Controller.mDataDict[key] = this;
            return;
        }
        MVC_Controller.mDataDict.Add(key, this);
    }


    private T value;
    public T Value
    {
        get
        {
            return value;
        }
        set
        {
            this.value = value;
            Refresh();
        }
    }

    private System.Action<T> onChange;

    public void Refresh()
    {
        onChange?.Invoke(value);
    }

    public void Add(System.Action<T> action)
    {
        onChange += action;
        onChange?.Invoke(this.value);
    }
    public void Remove(System.Action<T> action)
    {
        onChange -= action;
    }
}
