using UnityEngine;

public class MapViewController : MonoBehaviour
{
    [Header("Cameras")]
    public Camera mainCamera;
    public Camera mapCamera;

    [Header("Input")]
    public KeyCode toggleKey = KeyCode.M;

    [Header("Map Camera Settings")]
    public Transform target;
    public float mapZoom = 25f;
    public bool followTargetInMapView = true;

    [Header("Optional UI")]
    public GameObject mapHintText;

    private bool mapActive = false;

    void Start()
    {
        if (target == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }

        if (mainCamera == null) mainCamera = Camera.main;

        if (mapCamera != null)
        {
            mapCamera.gameObject.SetActive(true);   // GameObject 保持激活
            mapCamera.orthographic = true;
            mapCamera.orthographicSize = mapZoom;
            mapCamera.enabled = false;              // 只禁用 Camera 组件
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey)) Toggle();
    }

    void LateUpdate()
    {
        if (mapActive && followTargetInMapView && mapCamera != null && target != null)
        {
            Vector3 pos = target.position;
            pos.z = mapCamera.transform.position.z;
            mapCamera.transform.position = pos;
        }
    }

    public void Toggle()
    {
        mapActive = !mapActive;

        if (mainCamera != null) mainCamera.enabled = !mapActive;
        if (mapCamera != null)  mapCamera.enabled = mapActive;

        if (mapHintText != null) mapHintText.SetActive(!mapActive);
    }
}