using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float offsetY = 2f;

    private float targetY;

    private PlayerController playerController;
    private PlayerOrbit playerOrbit;

    private void Awake()
    {
        targetY = transform.position.y;

        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();
            playerOrbit = player.GetComponent<PlayerOrbit>();
        }
    }

    private void LateUpdate()
    {
        if (playerController == null || playerOrbit == null) return;

        // O destino depende só do último pouso, nunca do voo.
        // Assim a subida termina mesmo que o player já tenha sido lançado.
        Planet planeta = playerController.UltimoPlaneta;

        if (planeta != null)
        {
            float topoDaOrbita = planeta.transform.position.y + planeta.RaioReal + playerOrbit.FolgaOrbita;
            targetY = Mathf.Max(targetY, topoDaOrbita + offsetY);
        }

        Vector3 novaPosicao = new Vector3(
            transform.position.x,
            Mathf.Lerp(transform.position.y, targetY, smoothSpeed * Time.deltaTime),
            transform.position.z
        );

        transform.position = novaPosicao;
    }
}