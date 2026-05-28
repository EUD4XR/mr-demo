using Serilog;
using UnityEngine;

namespace MRTaxonomyExtraScripts
{
    public class CleanDustChair: MonoBehaviour
    {
        public Texture newTexture;
        
        public void SetCleanTexture()
        {
            Log.Information("[CleanDustChair] Start SetCleanTexture");
            Renderer rend = GetComponentInChildren<Renderer>();
            Material mat = rend.material;
            mat.mainTexture = newTexture;
            Log.Information("[CleanDustChair] End SetCleanTexture");
        }
    }
}