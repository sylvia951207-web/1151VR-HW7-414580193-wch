using UnityEngine;

namespace HW7
{
    public sealed class CoinFactory : MonoBehaviour
    {
        public GameDirector director;
        public FallingCoin gold;
        public FallingCoin silver;
        public FallingCoin bronze;

        [Min(0.05f)] public float interval = 0.7f;
        [Min(0.1f)] public float speed = 5;
        [Min(0)] public float horizontalRange = 6.6f;
        [Min(0)] public float goldRate = 15;
        [Min(0)] public float silverRate = 30;
        [Min(0)] public float bronzeRate = 55;

        private float elapsed;

        private void Update()
        {
            if (!director.IsPlaying)
                return;

            elapsed += Time.deltaTime;
            if (elapsed < interval)
                return;

            elapsed = 0;
            float total = goldRate + silverRate + bronzeRate;
            if (total <= 0)
                return;

            float choice = Random.value * total;
            FallingCoin prefab = bronze;
            if (goldRate > 0 && choice < goldRate)
                prefab = gold;
            else if (silverRate > 0 && (choice < goldRate + silverRate || bronzeRate <= 0))
                prefab = silver;
            else if (bronzeRate <= 0)
                prefab = gold;

            Camera camera = director.gameCamera;
            float spawnY = camera.transform.position.y + camera.orthographicSize + 0.6f;
            Vector3 position = new Vector3(Random.Range(-horizontalRange, horizontalRange), spawnY, 0);
            Instantiate(prefab, position, Quaternion.identity, transform).Initialize(director, speed);
        }
    }
}
