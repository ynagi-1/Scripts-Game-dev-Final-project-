using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerFlashlight : MonoBehaviour
{
    [Header("Flashlight")]
    public Light2D flashlight;              // Drag the Spot Light 2D here
    public KeyCode toggleKey = KeyCode.F;
    public bool startOn = true;

    [Header("Cone Orientation")]
    [Tooltip("Rotation offset if cone doesn't face the right way. Try 0, -90, 90, or 180.")]
    public float angleOffset = 90f;

    private SpriteRenderer playerSprite;
    private Vector2 lastDir = Vector2.down;

    void Start()
    {
        playerSprite = GetComponent<SpriteRenderer>();
        if (flashlight != null) flashlight.enabled = startOn;
    }

    void Update()
    {
        // Toggle on/off
        if (Input.GetKeyDown(toggleKey) && flashlight != null)
            flashlight.enabled = !flashlight.enabled;

        // Read movement to update facing direction
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        if (Mathf.Abs(x) > 0.1f || Mathf.Abs(y) > 0.1f)
        {
            if (Mathf.Abs(x) > Mathf.Abs(y))
            {
                bool facingRight = playerSprite != null ? playerSprite.flipX : x > 0;
                lastDir = facingRight ? Vector2.right : Vector2.left;
            }
            else
            {
                lastDir = y > 0 ? Vector2.up : Vector2.down;
            }
        }

        // Rotate the spot light to point in lastDir
        if (flashlight != null)
        {
            float angle = Mathf.Atan2(lastDir.y, lastDir.x) * Mathf.Rad2Deg + angleOffset;
            flashlight.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
