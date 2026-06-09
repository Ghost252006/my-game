using UnityEngine;

public class parallax : MonoBehaviour
{

    private MeshRenderer meshRenderer;
    public float animatoinspeed = 1f;
    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }
    private void Update()
    {
        meshRenderer.material.mainTextureOffset += new Vector2(animatoinspeed * Time.deltaTime, 0f);
    }
}
