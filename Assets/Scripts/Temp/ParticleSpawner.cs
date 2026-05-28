using System;
using ECARules4All_DLL.Taxonomies.Objects.Props.Subcategories.LiquidDispenser.Subcategories;
using UnityEngine;

public class ParticleSpawner : MonoBehaviour
{
    public GameObject particlePrefab;

    private void OnGUI()
    {
        /*if (GUI.Button(new Rect(10, 300, 150, 30), "Spawn Particle"))
        {
            var go = Instantiate(particlePrefab, transform.position, Quaternion.identity);
            // add script ECABottle
            var script = go.AddComponent<ECABottle>();
        }*/
    }
}
