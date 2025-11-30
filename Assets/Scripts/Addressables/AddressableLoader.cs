using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Threading.Tasks;
using Unity.VisualScripting;
public class AddressableLoader : MonoBehaviour
{
    public static AddressableLoader Instance;
    public Logger logger;
   [SerializeField] private AssetReference playerPrefabAddress;
   [SerializeField] private AssetReferenceGameObject environmentPrefab;

    private AsyncOperationHandle<GameObject> environmentHandle;
   private GameObject instanceRef;

    void Awake()
    {
        if(Instance == null)
        {
             Instance = this;
            DontDestroyOnLoad(this);
        }
           
        else
            Destroy(this);

        if(logger == null)
        {
            logger = new Logger();
        }
    }
    public async Task<GameObject> LoadPlayer()
    {
        try
        {
            logger.Log("Loading Player from Addressables");

            AsyncOperationHandle<GameObject> handle = playerPrefabAddress.LoadAssetAsync<GameObject>();

            await handle.Task;

            if(handle.Status == AsyncOperationStatus.Succeeded)
            {
                logger.Log("Loaded Player Successfully");
                return handle.Result;
            }
            else
            {
                logger.LogError($"Failed to load player from Addressables {handle.Status}");
                // TODO: show Error 
                return null;
            }
        }

        catch (System.Exception e)
        {
            logger.LogError($"Addressables Error {e.Message}");
            // TODO: show Error 
            return null;
        }
    }

    public async Task<GameObject> LoadAsyncEnvironment()
    {
        try
        {
            LoadingScreenManager.Instance.ShowLoadingScreen("Loading Environment");

            // if (environmentHandle.IsValid())
            // {
            //     Addressables.Release(environmentHandle);
            // }

            environmentHandle = environmentPrefab.LoadAssetAsync<GameObject>();

            while (!environmentHandle.IsDone)
            {
                float progress = environmentHandle.PercentComplete;
                LoadingScreenManager.Instance.UpdateProgress(progress);
                await Task.Yield();
            }

            if (environmentHandle.Status == AsyncOperationStatus.Succeeded)
            {
                LoadingScreenManager.Instance.UpdateProgress(1f);

                instanceRef = Instantiate(environmentHandle.Result, Vector3.zero, Quaternion.identity);

                return instanceRef;
            }
            else
            {
                logger.LogError($"Failed to load environment from Addressables {environmentHandle.Status}");
                return null;
            }
        }
        catch (System.Exception e)
        {
            logger.LogError($"Addressables Error {e.Message}");
            return null;
        }

    }

    // public void InstantiateEnviroment()
    // {
    //     if(envi != null)
    //     {
            
    //     }
            
    // }

    

    private void Oestroy()
    {
        
        if(environmentHandle.IsValid())
        {
            Addressables.Release(environmentHandle);
        } 
    }

}
