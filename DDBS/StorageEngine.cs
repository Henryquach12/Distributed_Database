using System;

public class StorageEngine
{
    private readonly Dictionary<string, string> storage = new Dictionary<string, string>();

    public string SET(string key, string value)
    {
        storage[key] = value;
        return "OK";
    }
    
    public string? GET(string key)
    {
        if (storage.ContainsKey(key))
        {
            return storage[key];
        }
        return null;
    }
    public int DELETE(string key)
    {
        if (storage.ContainsKey(key))
        {
            storage.Remove(key);
            return 1;
        }
        return 0;
    }

    public int EXISTS(string key)
    {
        if (storage.ContainsKey(key))
        {
            return 1;
        }
        return 0;
    }

    public List<string> KEYS()
    {
        List<string> keys = new List<string>();

        foreach (string key in storage.Keys)
        {
            keys.Add(key);
        }
        return keys;
    }

    public int COUNT()
    {
        return storage.Count;
    }

    public string CLEAR()
    {
        storage.Clear();
        return "Ok";
    }

    public string EXIT()
    {
        return "GoodBye!";
    }
}