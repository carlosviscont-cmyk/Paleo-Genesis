using UnityEngine;

public abstract class SerVivo : MonoBehaviour
{
    public int saludMaxima;
    public int saludActual;

    public virtual void RecibirDano(int cantidad)
    {
        saludActual -= cantidad;
        if (saludActual <= 0)
        {
            Morir();
        }
    }

    protected abstract void Morir();
}