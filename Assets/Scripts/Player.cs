using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    // Variables Movimiento
    private CharacterController characterController;
    public float walkSpeed;
    public float runSpeed;
    public float jumpHeight;
    public float gravity;
    private Vector3 velocity;
    private bool isGrounded;
    public Transform cameraTransform;


    // Sonidos
    public AudioSource audioSource;
    public AudioClip pasos;
    public AudioClip jumpSound;
    public float jumpVolume = 1.0f;
            
    [Header("Modelo y Skins")]
    [Tooltip("Los 2 modelos de personaje, como hijos de este GameObject. Deben tener el mismo orden que 'characters' en el CharacterSkinDatabase")]
    public GameObject[] characterModels;
    public CharacterSkinDatabase skinDatabase;

    [Header("Animacion")]
    private Animator animator;
    // Deben coincidir con los valores que le pusiste al parametro "Estados" en el Animator
    private const int ESTADO_IDLE = 0;
    private const int ESTADO_WALK = 1;
    private const int ESTADO_RUN = 2;
    private const int ESTADO_JUMP = 3;
    private const int ESTADO_FALL_IDLE = 4;
    private const int ESTADO_FALL_TO_LAND = 5;

    [Header("Deteccion de suelo cercano (para Fall Idle vs Fall To Land)")]
    [Tooltip("Distancia hacia abajo desde la que se considera 'cerca del suelo' para reproducir Fall To Land")]
    public float nearGroundDistance = 1.5f;
    [Tooltip("Que capas cuentan como 'suelo' para el Raycast. Si lo dejas en Everything funciona, pero es mejor asignar solo tu capa de suelo")]
    public LayerMask groundLayerMask = ~0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Inicializar CharacterController
        characterController = GetComponent<CharacterController>();
        // Valores por defecto
        walkSpeed = 5f;
        runSpeed = 8f;
        jumpHeight = 2f;
        gravity = -9.81f;

        ApplySelectedCharacterAndSkin();

        // Solo el jugador real (el que tiene camara asignada) necesita ubicarse en el checkpoint.
        // Las instancias de preview en la tienda de skins no tienen camara asignada, asi que se saltan esto.
        if (cameraTransform != null)
        {
            PlaceAtCheckpoint();
        }

        // El Animator vive dentro del modelo activo (uno de los characterModels), no en este mismo GameObject
        animator = GetComponentInChildren<Animator>();
    }

    // Activa el modelo elegido en la tienda y le aplica el material/skin elegido
    private void ApplySelectedCharacterAndSkin()
    {
        if (GameManager.Instance == null || characterModels == null || characterModels.Length == 0)
            return;

        int charIndex = Mathf.Clamp(
            GameManager.Instance.currentSave.selectedCharacterIndex,
            0,
            characterModels.Length - 1
        );

        // Activa solo el modelo del personaje elegido, apaga el otro
        for (int i = 0; i < characterModels.Length; i++)
        {
            if (characterModels[i] != null)
                characterModels[i].SetActive(i == charIndex);
        }

        if (skinDatabase == null || charIndex >= skinDatabase.characters.Count)
            return;

        var charSet = skinDatabase.characters[charIndex];
        int skinIndex = 0;
        if (charIndex < GameManager.Instance.currentSave.selectedSkinIndexPerCharacter.Count)
            skinIndex = GameManager.Instance.currentSave.selectedSkinIndexPerCharacter[charIndex];

        if (skinIndex < 0 || skinIndex >= charSet.skins.Count) skinIndex = 0;
        if (charSet.skins.Count == 0) return;

        Material[] selectedMaterials = charSet.skins[skinIndex].materials;

        // Aplica un material distinto a cada Renderer marcado en SkinnableCharacter,
        // en el mismo orden (Element 0 -> renderersToRecolor[0], etc).
        SkinnableCharacter skinnable = characterModels[charIndex].GetComponentInChildren<SkinnableCharacter>();
        if (skinnable != null && skinnable.renderersToRecolor != null && selectedMaterials != null)
        {
            for (int i = 0; i < skinnable.renderersToRecolor.Length; i++)
            {
                if (skinnable.renderersToRecolor[i] == null) continue;
                if (i < selectedMaterials.Length && selectedMaterials[i] != null)
                {
                    skinnable.renderersToRecolor[i].material = selectedMaterials[i];
                }
            }
        }
    }

    // Ubica al jugador en el ultimo checkpoint guardado (si viene de "Continuar"),
    // o en el punto de spawn inicial del mapa si es una partida nueva sin checkpoint aun.
    // Importante: hay que desactivar el CharacterController antes de mover el transform,
    // si no, el CharacterController "pelea" con el cambio de posicion.
    private void PlaceAtCheckpoint()
    {
        if (GameManager.Instance == null) return;

        Vector3 targetPos;
        Quaternion targetRot;

        if (GameManager.Instance.currentSave.checkpointSet)
        {
            // Ya paso por algun checkpoint antes (zona 2, 3, 4, o el Amuleto)
            targetPos = GameManager.Instance.GetCheckpointPosition();
            targetRot = GameManager.Instance.GetCheckpointRotation();
        }
        else
        {
            // Partida nueva: buscar el punto de spawn inicial del mapa (Zona 1)
            GameObject spawnPoint = GameObject.FindGameObjectWithTag("InitialSpawnPoint");
            if (spawnPoint != null)
            {
                targetPos = spawnPoint.transform.position;
                targetRot = spawnPoint.transform.rotation;
            }
            else
            {
                Debug.LogWarning("No se encontro un objeto con tag 'InitialSpawnPoint' en el mapa. Se usara la posicion actual del Player en la escena.");
                return;
            }
        }

        TeleportTo(targetPos, targetRot);
    }

    // Metodo publico generico para reubicar al jugador instantaneamente (checkpoints,
    // reintentos de preguntas, reinicio de zona, etc). Maneja el CharacterController
    // correctamente (hay que desactivarlo antes de mover el transform).
    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        velocity = Vector3.zero; // evita que arrastre velocidad de caida/salto anterior al teletransportarse
        characterController.enabled = false;
        transform.position = position;
        transform.rotation = rotation;
        characterController.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        // Si no hay camara asignada (ej. este Player es solo un preview en la tienda,
        // no el jugador real controlable), no ejecutamos logica de movimiento.
        if (cameraTransform == null) return;

        if (Input.GetKey(KeyCode.W))
        {
            // Debug.Log("W");
        }
        // Comprobar si está tocando el suelo
        isGrounded = characterController.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        // Movimiento WASD
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();
        Vector3 move = forward * moveZ + right * moveX;
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }
        // Correr con Shift
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        // Salto con Espacio
if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
{
    velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

    if (jumpSound != null)
    {
        AudioSource audio = gameObject.AddComponent<AudioSource>();
        audio.clip = jumpSound;
        audio.volume = jumpVolume;
        audio.Play();

        Destroy(audio, jumpSound.length);
    }
}

        // Aplicar gravedad
        velocity.y += gravity * Time.deltaTime;
        // Movimiento final
        Vector3 finalMove = move * speed;
        finalMove.y = velocity.y;
        characterController.Move(finalMove * Time.deltaTime);

        ActualizarAnimator(move, speed, isGrounded);
    }

    private void ActualizarAnimator(Vector3 move, float speed, bool grounded)
    {
        if (animator == null) return;

        int estado;

        if (!grounded)
        {
            if (velocity.y > 0f)
            {
                // Subiendo
                estado = ESTADO_JUMP;
            }
            else
            {
                // Cayendo: decide entre FallIdle (todavia lejos del suelo) y FallToLand (ya cerca)
                estado = EstaCercaDelSuelo() ? ESTADO_FALL_TO_LAND : ESTADO_FALL_IDLE;
            }
        }
        else if (move == Vector3.zero)
{
    estado = ESTADO_IDLE;
}
else
{
    estado = speed >= runSpeed ? ESTADO_RUN : ESTADO_WALK;
}

if (estado == ESTADO_WALK || estado == ESTADO_RUN)
{
    audioSource.pitch = estado == ESTADO_RUN ? 1.1f : 0.9f;

    if (!audioSource.isPlaying)
    {
        audioSource.clip = pasos;
        audioSource.Play();
    }
}
else
{
    audioSource.Stop();
}

animator.SetInteger("Estados", estado);
}
// Lanza un Raycast hacia abajo desde la base del personaje para saber
// que tan lejos esta del suelo mientras esta cayendo.
private bool EstaCercaDelSuelo()
{
    Vector3 origin = transform.position + characterController.center
                     + Vector3.up * (0.05f - characterController.height * 0.5f);

    return Physics.Raycast(origin, Vector3.down, nearGroundDistance, groundLayerMask);
}
}