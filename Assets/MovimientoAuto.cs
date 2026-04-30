using UnityEngine;

// 🚗 ESTE ES EL SCRIPT DEL AUTO - ES COMO EL CEREBRO DEL CARRO 🚗
// Este script hace que el auto se mueva cuando presionas las flechitas del teclado
// Es como cuando juegas con un carrito de juguete y lo empujas para que vaya adelante o atrás
public class BasicKartMovement : MonoBehaviour
{
    // 🏃 moveSpeed = qué tan rápido va el auto (como si fuera un carro de carreras súper rápido!)
    public float moveSpeed = 15f;
    
    // 🔄 turnSpeed = qué tan rápido gira el auto cuando presionas izquierda o derecha
    public float turnSpeed = 80f;
    
    // ⬇️ gravity = la fuerza que hace que el auto caiga cuando está en el aire (como cuando saltas y caes)
    public float gravity = 9.8f;
    
    // 🌊 rotationSmoothing = qué tan suave gira el auto (como si fuera una curva suave en vez de un giro brusco)
    public float rotationSmoothing = 5f;
    
    // 🎢 tiltAmount = qué tanto se inclina el auto cuando gira (como cuando haces una curva en una montaña rusa)
    public float tiltAmount = 15f;
    
    // ✅ enableTilt = si está en true, el auto se inclina cuando gira (como un barco en el mar)
    public bool enableTilt = true;

    // Estas son cosas que el script necesita para funcionar, pero no las puedes cambiar desde Unity
    private CharacterController characterController; // Es como el "cuerpo" del auto que detecta el suelo
    private Vector3 velocity; // Es como la "fuerza" que tiene el auto moviéndose
    private float currentTurnInput; // Es para saber hacia dónde quiere girar el auto

    // 🎬 Start() = esto pasa UNA VEZ cuando el juego empieza (como cuando enciendes el auto)
    void Start()
    {
        // Busca el "CharacterController" que es como el cuerpo del auto
        characterController = GetComponent<CharacterController>();
        
        // Si no tiene cuerpo, le damos uno (como si le pusiéramos ruedas a un carro sin ruedas)
        if (characterController == null)
        {
            characterController = gameObject.AddComponent<CharacterController>();
            characterController.height = 0.5f; // Qué tan alto es el auto
            characterController.radius = 0.5f; // Qué tan ancho es el auto
            characterController.center = new Vector3(0, 0.25f, 0); // Dónde está el centro del auto
        }
    }

    // 🔄 Update() = esto pasa TODOS LOS FRAMES (muchas veces por segundo, como cuando respiras)
    void Update()
    {
        // 📥 moveInput = lee si presionaste arriba o abajo (adelante o atrás)
        float moveInput = Input.GetAxis("Vertical");
        
        // 📥 turnInput = lee si presionaste izquierda o derecha
        float turnInput = Input.GetAxis("Horizontal");

        // Hace que el giro sea más suave (como cuando giras el volante poco a poco)
        currentTurnInput = Mathf.Lerp(currentTurnInput, turnInput, rotationSmoothing * Time.deltaTime);

        // 🎯 moveDirection = calcula hacia dónde debe ir el auto (adelante o atrás)
        Vector3 moveDirection = transform.forward * moveInput * moveSpeed;

        // ⬇️ Si el auto NO está tocando el suelo (está volando)
        if (!characterController.isGrounded)
        {
            // Hace que caiga más rápido (como cuando saltas y la gravedad te jala hacia abajo)
            velocity.y -= gravity * Time.deltaTime;
        }
        else // Si SÍ está tocando el suelo
        {
            // Lo mantiene pegado al suelo (como si tuviera imanes en las ruedas)
            velocity.y = -0.5f;
        }

        // 🚀 finalMovement = calcula el movimiento final combinando todo (adelante + caída)
        Vector3 finalMovement = moveDirection * Time.deltaTime + velocity * Time.deltaTime;
        
        // ✨ AQUÍ ES DONDE REALMENTE SE MUEVE EL AUTO (como cuando empujas un carrito)
        characterController.Move(finalMovement);

        // 🔄 Hace que el auto gire
        ApplyRotation(moveInput, turnInput);
    }

    // 🔄 ApplyRotation = hace que el auto gire cuando presionas izquierda o derecha
    void ApplyRotation(float moveInput, float turnInput)
    {
        // Gira el auto (como cuando giras el volante de un carro)
        transform.Rotate(0, turnInput * turnSpeed * Time.deltaTime, 0);

        // Si el auto puede inclinarse Y está moviéndose
        if (enableTilt && moveInput != 0)
        {
            // Lo inclina (como cuando haces una curva y te inclinas)
            ApplyTilt(moveInput, turnInput);
        }
        else // Si no se está moviendo
        {
            // Lo pone derecho otra vez (como cuando paras en un semáforo)
            ResetTilt();
        }
    }

    // 🎢 ApplyTilt = inclina el auto cuando gira (como cuando haces una curva en una montaña rusa)
    void ApplyTilt(float moveInput, float turnInput)
    {
        // Calcula qué tanto debe inclinarse a los lados
        float targetTiltZ = -turnInput * tiltAmount * Mathf.Abs(moveInput);
        // Calcula qué tanto debe inclinarse adelante o atrás
        float targetTiltX = moveInput * tiltAmount * 0.5f;

        // Crea la rotación objetivo (como decir "quiero estar inclinado así")
        Quaternion targetRotation = Quaternion.Euler(
            targetTiltX,
            transform.eulerAngles.y,
            targetTiltZ
        );

        // Inclina el auto suavemente (como cuando te inclinas poco a poco)
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothing * Time.deltaTime);
    }

    // 📐 ResetTilt = pone el auto derecho otra vez (como cuando paras y te sientas derecho)
    void ResetTilt()
    {
        // Crea una rotación sin inclinación (todo derecho)
        Quaternion targetRotation = Quaternion.Euler(
            0,
            transform.eulerAngles.y,
            0
        );

        // Pone el auto derecho suavemente (como cuando te enderezas poco a poco)
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothing * Time.deltaTime);
    }

    // 📊 CurrentSpeed = le dice a otros scripts qué tan rápido va el auto
    // Es como un velocímetro que otros scripts pueden leer
    public float CurrentSpeed
    {
        get
        {
            // Mide qué tan rápido se está moviendo el auto (como un velocímetro de carro)
            return characterController.velocity.magnitude;
        }
    }
}