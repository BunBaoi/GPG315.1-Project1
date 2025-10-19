using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Unity.VisualScripting;

public class WindowTool : EditorWindow
{

    [MenuItem("Window/Window Tool")]
    public static void ShowWindow()
    {
        GetWindow<WindowTool>("Window Tool");
    }
    public GameObject inputGameObject;
    private List<GameObject> spawnedObjects = new List<GameObject>(); //List of stuff spawn
    public int activeSpawn;
    public int buttonCounter = 0;
    //VFX
    public GameObject vfxParticalSystem;
    private bool vfxToggle = false;

    void OnGUI()
    {
        GUILayout.Label("Window Prefab Spawner", EditorStyles.boldLabel);

        if(GUILayout.Button("Close Window"))
        {
            this.Close();
        }
        
        //CLEAR ALL PREFAB OBJECT
        if (GUILayout.Button("Reset Object"))
        {
            Debug.Log("Reset Obejct");
            buttonCounter = 0;
            DestroyAllSpawned();

        }
        void DestroyAllSpawned() //Reset the Prefabs Spawn and Delete everything from List
        {
            foreach (GameObject obj in spawnedObjects)
            {
                if (obj != null)
                {
                    Undo.DestroyObjectImmediate(obj);
                }
            }
            spawnedObjects.Clear();
        }

        // GENERATE OBJECT
        if (GUILayout.Button("Generate Object")) // Main Button
        {
            Debug.Log("Object Spawn");
            PlayVFX();
            SpawnPrefab();
            
        }
        void SpawnPrefab()
        {
            if (buttonCounter != activeSpawn)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(inputGameObject);
                Selection.activeGameObject = instance;
                spawnedObjects.Add(instance);
                buttonCounter++; // Counter to the button
            }
            else
            {
                Debug.LogWarning("No prefab assigned.");
            }
        }
        // Spawn Variable
        GUILayout.Label("Game Objects", EditorStyles.boldLabel);
        inputGameObject = (GameObject)EditorGUILayout.ObjectField("Game Object/ Prefab", inputGameObject, typeof(GameObject), true);
        activeSpawn = EditorGUILayout.IntField("Max Spawn", activeSpawn);

        // VFX SPAWN
        GUILayout.Label("VFX Addon", EditorStyles.boldLabel);
        vfxToggle = EditorGUILayout.Toggle("Enable VFX", vfxToggle);
        vfxParticalSystem = (GameObject)EditorGUILayout.ObjectField("Particle Prefab", vfxParticalSystem, typeof(GameObject), false);


        void PlayVFX()
        {
            if (vfxToggle == true && buttonCounter != activeSpawn)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(vfxParticalSystem);
                spawnedObjects.Add(instance); // Add to List
                
                ParticleSystem ps = instance.GetComponent<ParticleSystem>();

                if (ps != null)
                {
                    ps.Play();
                }
                Undo.RegisterCreatedObjectUndo(instance, "Spawned Particle");
                Selection.activeGameObject = instance;
                
            }
        }
    }
}
