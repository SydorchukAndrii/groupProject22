
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ApplicationModel : MonoBehaviour
{
    static public string playerDeckPath;
    static public string playerImagePath;

    private void Start()
    {
        CheckDirectories();
        GetDeckPref();
        //ClearKey("playerDeckPath");
        Debug.Log("Starting, selected deck: " + playerDeckPath);
    }

    // Check deck directories and create if missing
    public void CheckDirectories()
    {
        string deckDir = Path.Combine(Application.persistentDataPath, "Decks");
        Debug.Log("Decks directory is: " + deckDir);

        string HUDecks = Path.Combine(deckDir, "HU");
        string NFDecks = Path.Combine(deckDir, "NF");
        string ELDecks = Path.Combine(deckDir, "EL");
        string UNDecks = Path.Combine(deckDir, "UN");

        // Create directories if !exist
        if (!Directory.Exists(deckDir))
            Directory.CreateDirectory(deckDir);
        if (!Directory.Exists(HUDecks))
            Directory.CreateDirectory(HUDecks);
        if (!Directory.Exists(NFDecks))
            Directory.CreateDirectory(NFDecks);
        if (!Directory.Exists(ELDecks))
            Directory.CreateDirectory(ELDecks);
        if (!Directory.Exists(UNDecks))
            Directory.CreateDirectory(UNDecks);
    }

    // Gets the last selected player deck
    public void GetDeckPref()
    {
        playerDeckPath = null;
        if (PlayerPrefs.HasKey("playerDeckPath"))
        {
            if (PlayerPrefs.GetString("playerDeckPath").EndsWith(".json") && File.Exists(PlayerPrefs.GetString("playerDeckPath")))
                playerDeckPath = PlayerPrefs.GetString("playerDeckPath");
        }
    }


    // DEV ONLY
    public void ClearKey(string name)
    {
        PlayerPrefs.DeleteKey(name);
    }
}
