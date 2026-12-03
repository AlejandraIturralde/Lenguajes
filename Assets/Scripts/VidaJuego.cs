using UnityEngine;
using System.Collections.Generic;
public class VidaJuego : MonoBehaviour
{
    [Min(1)] public int vidaMaxima = 5;
    [Min(0)] public int vidaActual = 3;
    public GameObject corazonPrefab;
    public Transform contenedorVidas;

    private readonly List<GameObject> corazones = new List<GameObject>();
    [Tooltip("Segundos entre golpes, compartidos por todos los peligros.")]
    [Min(0.02f)] public float intervaloDano = 0.5f;
    private float siguienteDano;

    void Start()
    {
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);
        MostrarVida();
    }

    public bool CambiarVida(int cantidad)
    {
        if (cantidad < 0 && Time.time < siguienteDano) return false;
        int nuevaVida = Mathf.Clamp(vidaActual + cantidad, 0, vidaMaxima);
        if (nuevaVida == vidaActual) return false;

        vidaActual = nuevaVida;
        if (cantidad < 0) siguienteDano = Time.time + intervaloDano;
        MostrarVida();
        if (vidaActual == 0)
        {
            Debug.Log("El jugador se ha quedado sin vida.", this);
            if (GameManager.Instance != null) GameManager.Instance.GameOver();
        }
        return true;
    }

    void MostrarVida()
    {
        Debug.Log($"Vida: {vidaActual}/{vidaMaxima}", this);
        ActualizarCorazones();
    }

    void ActualizarCorazones()
    {
        if (corazonPrefab == null || contenedorVidas == null) return;

        while (corazones.Count < vidaActual)
        {
            GameObject corazon = Instantiate(corazonPrefab, contenedorVidas);
            corazones.Add(corazon);
        }

        while (corazones.Count > vidaActual)
        {
            int ultimo = corazones.Count - 1;
            Destroy(corazones[ultimo]);
            corazones.RemoveAt(ultimo);
        }
    }
}
