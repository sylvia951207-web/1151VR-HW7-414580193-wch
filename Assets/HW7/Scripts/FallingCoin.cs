using UnityEngine;

namespace HW7
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class FallingCoin : MonoBehaviour
    {
        [Min(0)] public int value;
        public Transform visual;

        private Rigidbody body;
        private GameDirector director;
        private float speed;
        private bool collected;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Initialize(GameDirector gameDirector, float fallSpeed)
        {
            director = gameDirector;
            speed = fallSpeed;
        }

        private void FixedUpdate()
        {
            if (collected || !director.IsPlaying)
                return;

            Vector3 position = body.position + Vector3.down * (speed * Time.fixedDeltaTime);
            if (director.gameCamera.WorldToViewportPoint(position).y < -0.10f)
            {
                Destroy(gameObject);
                return;
            }

            body.MovePosition(position);
        }

        private void Update()
        {
            if (!collected && director.IsPlaying)
                visual.Rotate(Vector3.up, 145f * Time.deltaTime, Space.Self);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!collected && other.TryGetComponent(out PlayerCatcher player) && player.TryCatch(value))
            {
                collected = true;
                Destroy(gameObject);
            }
        }
    }
}
