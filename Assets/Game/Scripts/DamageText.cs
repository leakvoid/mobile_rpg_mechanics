using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamageText : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float lifetime = 1f;
    [SerializeField] TextMeshProUGUI textComponent;
    private float timer = 0f;

    public void ShowDamage(float damage)
    {
        textComponent.text = damage.ToString();
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Float upward
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;
        
        // Fade out over time
        timer += Time.deltaTime;
        textComponent.color = new Color(
            textComponent.color.r,
            textComponent.color.g,
            textComponent.color.b,
            1 - (timer / lifetime)
        );
    }
}
