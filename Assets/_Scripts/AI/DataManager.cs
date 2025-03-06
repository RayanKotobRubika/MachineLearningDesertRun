using UnityEngine;
using System.Xml.Serialization;
using System.IO;
using System.Text;

[XmlRoot("Data")]
public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    public string Path;

    private XmlSerializer _serializer = new(typeof(Data));
    private Encoding _encoding = Encoding.UTF8;

    void Awake()
    {
        Instance = this;
        SetPath();
    }

    public void Save(Data data)
    {
        StreamWriter streamWriter = new(Path, false, _encoding);
        _serializer.Serialize(streamWriter, data);
        streamWriter.Close();
    }

    public Data Load()
    {
        if (File.Exists(Path))
        {
            FileStream fileStream = new(Path, FileMode.Open);

            Data data = _serializer.Deserialize(fileStream) as Data;
            fileStream.Close();

            return data;
        }

        return null;
    }

    void SetPath()
    {
        Path = System.IO.Path.Combine(Application.persistentDataPath, "Data.xml");
    }
}