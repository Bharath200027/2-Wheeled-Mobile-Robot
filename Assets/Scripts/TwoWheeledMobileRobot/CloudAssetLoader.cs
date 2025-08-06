using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations; 

public class CloudAssetLoader : MonoBehaviour
{
    // The addressable address of the asset
    public string assetURL;

    [SerializeField] string assetName = "Bundles";  

    public string mode;
    public GameObject[] prefab;

    public Vector3 position;
    public Quaternion rotation;
    public static bool isAssetLoaded = false;

    string assetBundlePath; 

    private void Start()
    {
        StartCoroutine(DownloadAssetBundle()); 
    }

    IEnumerator DownloadAssetBundle()
    {
        if (!CheckIfDownloaded())
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get(assetURL))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    byte[] assetBundleBytes = webRequest.downloadHandler.data;

                    string assetBundleDirectory = Path.Combine(Application.persistentDataPath, "AssetBundles");
                    Directory.CreateDirectory(assetBundleDirectory);
                    assetBundlePath = Path.Combine(assetBundleDirectory, assetName);

                    File.WriteAllBytes(assetBundlePath, assetBundleBytes);
                    Debug.Log("Asset bundle saved locally at: " + assetBundlePath);

                    StartCoroutine(LoadPrefab()); 
                }
                else
                {
                    Debug.LogError("Downloading failed " + webRequest.error);
                }
            }
        }
        

    }
    public bool CheckIfDownloaded()
    {
        string directoryPath = Path.Combine(Application.persistentDataPath, "AssetBundles");
        string filePath = Path.Combine(directoryPath, assetName); 
        Debug.Log(filePath); 
        if(File.Exists(filePath))
        {
            Debug.Log("Already Exists"); 
            assetBundlePath = filePath; 
            StartCoroutine(LoadPrefab()); 
            return true;
        }
        else
        {
            Debug.Log("Should be downloaded");
            return false; 
        }
    }

    IEnumerator LoadPrefab()
    {
        AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
        if (assetBundle == null)
        {
            Debug.Log("Couldn't load the asset bundle");
            yield break;
        }
        prefab = assetBundle.LoadAllAssets<GameObject>();
        foreach (GameObject gameObject in prefab)
        {
            if (gameObject.transform.name == mode)
            {   
                AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(gameObject.name);
                yield return handle;
                if (handle.Result != null)
                {
                    Instantiate(handle.Result, position, rotation);
                    isAssetLoaded = true;
                }
            }
        }
    }
}
