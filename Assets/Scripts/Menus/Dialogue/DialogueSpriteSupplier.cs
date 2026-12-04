using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StringSpriteElement
{
    public string name;
    public Sprite sprite;
}

public class DialogueSpriteSupplier: MonoBehaviour
{
    [SerializeField] private List<StringSpriteElement> spriteElements;
    
    public static DialogueSpriteSupplier Instance;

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

    public Sprite GetSprite(string name)
    {
        return spriteElements.Find(x => x.name == name).sprite;
    }
}
