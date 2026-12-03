using System;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

[Serializable]
public class StringSoundElement
{
    public string name;
    public EventReference eventReference;
}

public class DialogueSoundSupplier: MonoBehaviour
{
    [SerializeField] private List<StringSoundElement> soundElements;
    
    public static DialogueSoundSupplier Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
    
    public EventReference GetEventReference(string name)
    {
        return soundElements.Find(x => x.name == name).eventReference;
    }
}
