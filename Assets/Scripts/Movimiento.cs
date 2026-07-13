using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movimiento : MonoBehaviour
{
    // DIRECCION
    private int movimientoHorizontal = 0;
    private int movimientoVertical = 0;
    private Vector2 mov = new Vector2(0, 0);

    // VELOCIDAD
    [SerializeField] private float speed = 10;

    // COMPONENTES
    private Rigidbody2D rb;
    private Animator animator; // NUEVO: Variable para controlar el cerebro de las animaciones

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Asigno el Rigidbody de mi objeto a la variable
        animator = GetComponent<Animator>(); // NUEVO: Asigno el componente Animator de mi objeto

        rb.freezeRotation = true; // Que no gire al chocar con un objeto
    }

    // Update is called once per frame
    void Update()
    {
        // MOVIMIENTO VERTICAL
        if (Input.GetKey(KeyCode.W))
        { movimientoVertical = 1; }
        else if (Input.GetKey(KeyCode.S))
        { movimientoVertical = (-1); }
        else
        { movimientoVertical = 0; }

        // MOVIMIENTO HORIZONTAL
        if (Input.GetKey(KeyCode.D))
        { movimientoHorizontal = 1; }
        else if (Input.GetKey(KeyCode.A))
        { movimientoHorizontal = -1; }
        else { movimientoHorizontal = 0; }

        // ==========================================
        // NUEVO: SECCIÓN DE ANIMACIÓN Y VOLTEO (FLIP)
        // ==========================================

        // 1. Enviamos la velocidad al parámetro "Speed" del Animator.
        // Usamos la magnitud matemática para saber si hay movimiento (ya sea diagonal, recta, o negativa)
        float velocidadActual = new Vector2(movimientoHorizontal, movimientoVertical).magnitude;
        animator.SetFloat("xVelocity", velocidadActual);

        // 2. Volteamos el personaje hacia la derecha o izquierda según la tecla
        // Cambiamos el signo de la escala en X (mantenemos el 2, que es el tamaño que configuraste en tu inspector)
        if (movimientoHorizontal > 0)
        {
            // Mirar a la Derecha (Escala normal positiva)
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (movimientoHorizontal < 0)
        {
            // Mirar a la Izquierda (Espejamos la X pasándola a negativo)
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    void FixedUpdate()
    {
        // Asignamos la variable que determina la direccion
        mov = new Vector2(movimientoHorizontal, movimientoVertical);

        // Normalizamos el vector, hace que el movimiento sea igual en todas las direcciones, sin importar si es diagonal o recta
        if (mov.magnitude > 0)
        {
            mov = mov.normalized;
        }

        // Le aplicamos la velocidad de forma directa
        rb.velocity = mov * speed;
    }
}