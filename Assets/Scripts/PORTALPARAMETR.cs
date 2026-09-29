using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PORTALPARAMETR : MonoBehaviour
{
    public enum PORTAL
    {
        FIRST,
        SECOND,
        THIRD,
    }

    public Dictionary<PORTAL, int> _Pairs = new Dictionary<PORTAL, int>
    {
        {PORTAL.FIRST, 509},
        {PORTAL.SECOND, 1241},
        {PORTAL.THIRD, 123},
    };

    private void Start()
    {
        int increasedValue = GetMoreValue(PORTAL.FIRST);
        int firstValue = GetValueKey(PORTAL.FIRST);
        int finalValue = IncreaseValue(PORTAL.FIRST);

        Debug.Log($"{PORTAL.FIRST} - standart value: {firstValue} increasedValue: {increasedValue}");
        Debug.Log(finalValue);
        Debug.Log(_Pairs[PORTAL.FIRST]);
    }


    private int GetValueKey(PORTAL parameterKey)
    {
        return _Pairs[parameterKey];
    }

    private int GetFIRSTValue()
    {
        return _Pairs[PORTAL.FIRST];    
    }

    private int GetSecondValue()
    {
        return _Pairs[PORTAL.SECOND];
    }

    private int GetThirdValue()
    {
        return _Pairs[PORTAL.THIRD];
    }

    private int GetMoreValue(PORTAL KeyTOvalue)
    {
        int moreValue = 0;

        int valueFromDictionary = _Pairs[KeyTOvalue];

        int modiFier = 10;

        moreValue = valueFromDictionary * modiFier;

        return moreValue;
    }

    private int IncreaseValue(PORTAL keyToIncrease)
    {
        _Pairs[keyToIncrease]*= 100;

        return _Pairs[keyToIncrease];
    }
}