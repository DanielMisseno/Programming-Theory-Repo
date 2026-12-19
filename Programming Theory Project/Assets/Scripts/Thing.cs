using System;
using UnityEngine;

public abstract class Thing : MonoBehaviour
{
    // ENCAPSULATION
    protected virtual int MaxCommonNameLength => 30;

    // ENCAPSULATION
    [SerializeField]
    private string commonName;

    // ENCAPSULATION
    [SerializeField]
    private Sprite sprite;

    // ENCAPSULATION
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
