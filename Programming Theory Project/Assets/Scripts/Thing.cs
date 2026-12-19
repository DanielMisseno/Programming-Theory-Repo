using System;
using UnityEngine;

public abstract class Thing : MonoBehaviour
{
    protected virtual int MaxCommonNameLength => 30;

    [SerializeField]
    private string commonName;

    [SerializeField]
    private Sprite sprite;

    public string CommonName
    {
        get => commonName;
        set => commonName = value.Substring(0, Math.Min(value.Length, MaxCommonNameLength));
    }

    public Sprite Sprite => sprite;

#if UNITY_EDITOR
    private void OnValidate()
    {
        CommonName = commonName;
    }
#endif
}
