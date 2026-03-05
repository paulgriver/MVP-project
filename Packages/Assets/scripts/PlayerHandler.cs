using UnityEngine;

public class PlayerHandler : MonoBehaviour
{
    #region Variables
    [SerializeField] float _upForce = 5;
    [SerializeField] Rigidbody2D _playerRigidBody;
    [SerializeField] Animator _playerAnimator;
    [SerializeField] PhysicsMaterial2D _physicsMaterial2D;
    [SerializeField] float _tiltSmooth = 5;
    [SerializeField] float _maxFlapHeight = 5;
    [SerializeField] AudioClip _flapSound, _thudSound, _pointSound;
    [SerializeField] AudioSource _playerAudioSource;
    #endregion

    private void Start()
    {
        _playerRigidBody = this.GetComponent<Rigidbody2D>();
        _playerAnimator = GetComponent<Animator>();
        _playerAudioSource = GetComponent<AudioSource>();
        _playerRigidBody.gravityScale = GameManager.instance.globalspeed;
    }

    void Flap()
    {
        {
            _playerRigidBody.linearVelocity = Vector2.zero;
            _playerRigidBody.AddForce(new Vector2(0, _upForce), ForceMode2D.Impulse);
            _playerAnimator.SetTrigger("Flap");
            _playerAudioSource.PlayOneShot(_flapSound);
        }
    }

    private void Update()
    {
        if (GameManager.instance.currentState == GameState.PreGame)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                GameManager.instance.SetState(GameState.Game);
                _playerRigidBody.gravityScale = GameManager.instance.globalspeed;
            }
        }
        if (GameManager.instance.currentState == GameState.Game)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                Flap();
            }
            Vector2 velocity = _playerRigidBody.linearVelocity;
            float targetAngle = Mathf.Atan2(velocity.y, 1) * Mathf.Rad2Deg;
            targetAngle = Mathf.Clamp(targetAngle, -45, 45);
            float smoothAngle = Mathf.LerpAngle(transform.eulerAngles.z, targetAngle, Time.deltaTime * _tiltSmooth);

            transform.eulerAngles = new Vector3(0, 0, smoothAngle);
        }
        if(GameManager.instance.currentState == GameState.PostGame)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                GameManager.instance.RestartGame();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D objectWePassThrough)
    {
        if (objectWePassThrough.tag == "Score")
        {
            GameManager.instance.UpdateScore();
            _playerAudioSource.PlayOneShot(_pointSound);
        }
    }
    private void OnCollisionEnter2D(Collision2D surfaceWeHit)
    {
        if (surfaceWeHit.collider.tag == "Damage")
        {
            GameManager.instance.SetState(GameState.PostGame);
            _playerRigidBody.sharedMaterial = _physicsMaterial2D;
            _playerRigidBody.constraints = RigidbodyConstraints2D.None;
            _playerAudioSource.PlayOneShot(_thudSound);
            _playerAnimator.SetBool("isDead", true);
        }
    }
}


