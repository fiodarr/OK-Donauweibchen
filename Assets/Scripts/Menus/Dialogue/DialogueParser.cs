using UnityEngine;
using System;
using System.Text.RegularExpressions;
using FMODUnity;

[Serializable]
public class DialogueLine
{
    public string name;
    public string line;
    public EventReference sound;
    public Sprite firstSprite;
}

public class DialogueParser
{
    public static DialogueLine[] GetDialogueLines(TextAsset textAsset)
    {
        string[] entries = textAsset.text.Split(
            ';',
            StringSplitOptions.RemoveEmptyEntries
        );

        DialogueLine[] result = new DialogueLine[entries.Length];

        foreach (string entry in entries)
        {
            // Separate metadata from dialogue text
            int separator = entry.IndexOf(':');

            if (separator < 0)
            {
                Debug.LogWarning($"Invalid dialogue entry: {entry}");
                continue;
            }

            string metadata = entry.Substring(0, separator).Trim();
            string line = entry.Substring(separator + 1).Trim();

            // Extract character name
            Match nameMatch = Regex.Match(metadata, @"^[^\[\{]+");

            string characterName = nameMatch.Success
                ? nameMatch.Value.Trim()
                : null;

            // Extract sprite references
            string firstSpriteName = null;
            string secondSpriteName = null;

            MatchCollection spriteMatches = Regex.Matches(
                metadata,
                @"\[s([12])\|([^\]]*)\]"
            );

            foreach (Match match in spriteMatches)
            {
                string spriteName = match.Groups[2].Value.Trim();

                if (string.IsNullOrEmpty(spriteName))
                    continue;

                if (match.Groups[1].Value == "1")
                {
                    firstSpriteName = spriteName;
                    Debug.Log($"Parsed sprite: {firstSpriteName}");
                }
               
                else if (match.Groups[1].Value == "2")
                    secondSpriteName = spriteName;
            }

            // Extract sound reference
            Match soundMatch = Regex.Match(metadata, @"\{([^}]*)\}");

            string soundName = soundMatch.Success
                ? soundMatch.Groups[1].Value.Trim()
                : null;

            result[Array.IndexOf(entries, entry)] = new DialogueLine
            {
                name = characterName,
                line = line,

                firstSprite = string.IsNullOrEmpty(firstSpriteName)
                    ? null
                    : DialogueSpriteSupplier.Instance.GetSprite(firstSpriteName),


                sound = string.IsNullOrEmpty(soundName)
                    ? default
                    : DialogueSoundSupplier.Instance.GetEventReference(soundName)
            };
        }

        return result;
    }
}