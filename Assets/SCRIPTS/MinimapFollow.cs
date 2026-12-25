using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform player;
    public float height = 150f;

    void LateUpdate()
    {
        transform.position = player.position + Vector3.up * height;
        transform.rotation = Quaternion.Euler(90f, player.eulerAngles.y, 0f);
    }
}