using UnityEngine;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    public string Path;
    private Encoding _encoding = Encoding.UTF8;

    void Awake()
    {
        Instance = this;
        SetPath();
    }

    public void Save(Data data)
    {
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(Path, json, _encoding);
    }

    public Data Load()
    {
        if (File.Exists(Path))
        {
            string json = File.ReadAllText(Path, _encoding);
            return JsonConvert.DeserializeObject<Data>(json);
        }

        return null;
    }

    void SetPath()
    {
        Path = System.IO.Path.Combine(Application.persistentDataPath, "Data.json");
    }
}