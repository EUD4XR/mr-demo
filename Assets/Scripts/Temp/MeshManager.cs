using UnityEngine;
public static class MeshManager 
{
    public static void FitInside(Transform small, Renderer large)
    {
        // Get world-space bounds of small and large
        Bounds smallBounds = GetBoundsRecursive(small);
        Bounds largeBounds = large.bounds;

        // Compute scale ratios on X and Z
        float scaleX = largeBounds.size.x / smallBounds.size.x;
        float scaleZ = largeBounds.size.z / smallBounds.size.z;

        // Use the smaller of the two to ensure it fits inside
        float scaleFactor = Mathf.Min(scaleX, scaleZ);

        // Apply uniform scale
        small.localScale *= scaleFactor;

        // Optionally reposition the small object to center it on the floor
        small.position = new Vector3(
            largeBounds.center.x,
            largeBounds.min.y + (smallBounds.extents.y * scaleFactor), // keep it on top of the floor
            largeBounds.center.z
        );
    }

    /// <summary>
    /// Recursively calculates world-space bounds of an object including children.
    /// </summary>
    private static Bounds GetBoundsRecursive(Transform obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return new Bounds(obj.position, Vector3.zero);

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }
        return bounds;
    }

    // private void ResizeObject()
    // {
    //     // Ottieni il bounding box della mesh
    //     Debug.Log("Resize object");
    //     var scaleFactor = normalizedBounds.size.magnitude / (bounds.size.magnitude);
    //     transform.localScale = Vector3.one * scaleFactor;
    //     // normalizedScale = transform.localScale;
    // }


    //TODO Interesting for the future, but not used right now
    // private void rotateObject()
    // {
    //     var camera = Camera.main;
    //     var direction = camera.transform.position - transform.position;
    //
    //     // Elimina la componente y della direzione per evitare la rotazione lungo gli altri assi
    //     direction.y = 0;
    //
    //     // Se la direzione è zero, mantieni la rotazione attuale
    //     if (direction != Vector3.zero)
    //     {
    //         var rotation = Quaternion.LookRotation(direction);
    //         transform.rotation = rotation;
    //     }
    //
    //     // Mantieni l'oggetto rivolto verso l'alto
    //     transform.up = Vector3.up;
    // }
    //
    // private void CenterMesh()
    // {
    //     MeshFilter meshFilter = GetComponent<MeshFilter>();
    //     if (meshFilter == null || meshFilter.mesh == null)
    //     {
    //         Debug.LogWarning("No mesh found on the MeshFilter.");
    //         return;
    //     }
    //
    //     // Calcola il centro del bounding box della mesh
    //     Bounds bounds = meshFilter.mesh.bounds;
    //     Vector3 center = bounds.center;
    //
    //     // Sposta i vertici della mesh
    //     Vector3[] vertices = meshFilter.mesh.vertices;
    //     for (int i = 0; i < vertices.Length; i++)
    //     {
    //         vertices[i] -= center;
    //     }
    //
    //     meshFilter.mesh.vertices = vertices;
    //     meshFilter.mesh.RecalculateBounds();
    // }
    //
    // public void ResetObject()
    // {
    //     rotateObject();
    //     transform.position = startPosition;
    //     transform.localScale = normalizedScale;
    // }
    //
    // private bool IsVisibleFromCamera(Camera camera, Renderer renderer)
    // {
    //     if (camera == null)
    //         return false;
    //
    //     // Verifica se il renderer è valido e attivo
    //     if (renderer != null && renderer.isVisible)
    //     {
    //         // Ottieni i piani di frustum della telecamera
    //         Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
    //
    //         // Ottieni il bounding box dell'oggetto
    //         Bounds bounds = renderer.bounds;
    //
    //         // Verifica se il bounding box interseca i piani di frustum della telecamera
    //         if (GeometryUtility.TestPlanesAABB(planes, bounds))
    //         {
    //             return true; // L'oggetto è visibile nella telecamera
    //         }
    //     }
    //
    //     return false; // L'oggetto non è visibile nella telecamera o non è valido
    // }
}