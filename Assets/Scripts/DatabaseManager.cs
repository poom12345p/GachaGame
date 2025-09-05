using Sigleton;
using UnityEngine;

public class DatabaseManager : PersistentMonoSingleton<DatabaseManager>
{
    private const string databasePath = "ItemData/ItemDatabase";
    
    public ItemDatabase ItemDatabase => database;
    private ItemDatabase database;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        database = Resources.Load<ItemDatabase>(databasePath);
    }
}
