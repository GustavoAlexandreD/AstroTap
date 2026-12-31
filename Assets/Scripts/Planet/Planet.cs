using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public class Planet : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;

    private float escalaAtual;

    public float RaioReal => circleCollider.radius * escalaAtual;

    // Posição do planeta na subida (1, 2, 3...), definida pelo PlanetSpawner
    public int Ordem { get; set; }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
    }

    public void ConfigurarPlaneta(Sprite sprite, float raio, float escala)
    {
        spriteRenderer.sprite = sprite;
        circleCollider.radius = raio; // raio do desenho, sem a borda transparente

        escalaAtual = escala;
        transform.localScale = Vector3.one * escalaAtual;
    }
}