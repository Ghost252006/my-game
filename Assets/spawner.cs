using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject prefab;
    public float spawnRate = 1f;
    public float minHeight = -1f;
    public float maxHeight = 1f;

    private void OnEnable()
    {
        // يبدأ التوليد فور تفعيل السكريبت
        InvokeRepeating(nameof(spawn), spawnRate, spawnRate);
    }

    private void OnDisable()
    {
        // إلغاء الاستدعاءات السابقة تماماً عند تعطيل السكريبت لحمايته من التعليق
        CancelInvoke(nameof(spawn));
    }

    private void spawn()
    {
        // التأكد من أن الوقت ليس متوقفاً قبل التوليد
        if (Time.timeScale == 0f) return;

        GameObject pipes = Instantiate(prefab, transform.position, Quaternion.identity);
        pipes.transform.position += Vector3.down * Random.Range(minHeight, maxHeight);
    }
}