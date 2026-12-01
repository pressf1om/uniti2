using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace CollectGame.Course
{
    public sealed class VrRange : MonoBehaviour
    {
        [SerializeField] VrBall ballPrefab;
        [SerializeField] Transform spawnPoint;
        [SerializeField] TextMesh scoreboard;

        VrBall currentBall;
        int score;

        void Start()
        {
            UpdateScoreboard();
            SpawnBall();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                ReturnToMenu();
        }

        public void SpawnBall()
        {
            if (currentBall != null)
            {
                currentBall.gameObject.SetActive(false);
                Destroy(currentBall.gameObject);
            }

            currentBall = Instantiate(ballPrefab, spawnPoint.position, spawnPoint.rotation);
        }

        public void SpawnBallFromXr(SelectEnterEventArgs args)
        {
            SpawnBall();
        }

        public void ScoreHit(VrBall ball)
        {
            if (ball != currentBall || !ball.TryRegisterHit())
                return;

            score++;
            UpdateScoreboard();
        }

        public void ReturnToMenu()
        {
            SceneManager.LoadScene("Menu");
        }

        void UpdateScoreboard()
        {
            scoreboard.text = $"Score: {score}";
        }
    }
}
