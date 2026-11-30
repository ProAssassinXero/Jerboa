using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Security.Cryptography;
using System.Text;

[System.Serializable]
public class ScenePB
{
    public string sceneName;
    public float PB;
}

[System.Serializable]
public class SavedData
{
    public List<ScenePB> scenePBs = new List<ScenePB>();
}

public class Save_Script
{
    private static SavedData saveData = new SavedData();

    // Keep this key the same between saves.
    // IMPORTANT: Don't change it after players have existing save files.
    private static readonly byte[] Key = Encoding.UTF8.GetBytes(
        "MySuperSecretKey1234567890123456"
    );

    private static readonly byte[] IV = Encoding.UTF8.GetBytes(
        "MyInitVector1234"
    );

    private static string SaveFileName()
    {
        return Path.Combine(
            Application.persistentDataPath,
            "save.dat"
        );
    }

    public static void Save()
    {
        string json = JsonUtility.ToJson(saveData, true);

        string encryptedData = Encrypt(json);

        File.WriteAllText(
            SaveFileName(),
            encryptedData
        );

        Debug.Log("Game Saved!");
    }

    public static void Load()
    {
        if (!File.Exists(SaveFileName()))
        {
            saveData = new SavedData();

            Debug.Log("No save file found.");
            return;
        }

        try
        {
            string encryptedData = File.ReadAllText(
                SaveFileName()
            );

            string json = Decrypt(encryptedData);

            saveData = JsonUtility.FromJson<SavedData>(
                json
            );

            Debug.Log("Game Loaded!");
        }
        catch
        {
            Debug.LogError("Save file is corrupted or invalid.");

            saveData = new SavedData();
        }
    }

    public static void SavePB(float time)
    {
        string sceneName = SceneManager.GetActiveScene().name;

        foreach (ScenePB scenePB in saveData.scenePBs)
        {
            if (scenePB.sceneName == sceneName)
            {
                if (time < scenePB.PB)
                {
                    scenePB.PB = time;

                    Debug.Log(
                        "NEW PB: " + time.ToString("F2")
                    );

                    Save();
                }

                return;
            }
        }

        ScenePB newPB = new ScenePB();

        newPB.sceneName = sceneName;
        newPB.PB = time;

        saveData.scenePBs.Add(newPB);

        Debug.Log(
            "FIRST PB: " + time.ToString("F2")
        );

        Save();
    }

    public static float GetPB()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        foreach (ScenePB scenePB in saveData.scenePBs)
        {
            if (scenePB.sceneName == sceneName)
            {
                return scenePB.PB;
            }
        }

        return -1f;
    }

    private static string Encrypt(string plainText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;

            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (CryptoStream cryptoStream = new CryptoStream(
                    memoryStream,
                    aes.CreateEncryptor(),
                    CryptoStreamMode.Write))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(
                        plainText
                    );

                    cryptoStream.Write(
                        bytes,
                        0,
                        bytes.Length
                    );

                    cryptoStream.FlushFinalBlock();
                }

                return System.Convert.ToBase64String(
                    memoryStream.ToArray()
                );
            }
        }
    }

    private static string Decrypt(string encryptedText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;

            byte[] encryptedBytes =
                System.Convert.FromBase64String(
                    encryptedText
                );

            using (MemoryStream memoryStream =
                new MemoryStream(encryptedBytes))
            {
                using (CryptoStream cryptoStream =
                    new CryptoStream(
                        memoryStream,
                        aes.CreateDecryptor(),
                        CryptoStreamMode.Read))
                {
                    using (StreamReader reader =
                        new StreamReader(cryptoStream))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
        }
    }
}
