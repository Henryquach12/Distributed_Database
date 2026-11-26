using System;
using System.Collections.Generic;
namespace DDBS.Storage;

public class StorageEngine
{
    private readonly Dictionary<string, string> storage = new Dictionary<string, string>();

    public string Set(string key, string value)
    {
        storage[key] = value;
        return "OK";
    }
    
    public string? Get(string key)
    {
        if (storage.ContainsKey(key))
        {
            return storage[key];
        }
        return null;
    }
    public int Delete(string key)
    {
        if (storage.ContainsKey(key))
        {
            storage.Remove(key);
            return 1;
        }
        return 0;
    }

    public int Exist(string key)
    {
        if (storage.ContainsKey(key))
        {
            return 1;
        }
        return 0;
    }

    public List<string> Key()
    {
        List<string> keys = new List<string>();

        foreach (string key in storage.Keys)
        {
            keys.Add(key);
        }
        return keys;
    }

    public int Count()
    {
        return storage.Count;
    }

    public string Clear()
    {
        storage.Clear();
        return "Ok";
    }

    public string Exit()
    {
        return "GoodBye!";
    }
}