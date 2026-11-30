using UnityEngine;
using System.Collections;
using System.Collections.Generic; // Cần thư viện này để dùng List
using NQTrung;

public class EnemyDeployer : BaseEnemy
{
    [Header("Deployer Settings")]
    [SerializeField] private float _visualSpinSpeed = 50f; // Xoay chậm (Visual)
    [SerializeField] private float _orbitSpeed = 1.5f;     // Bay chậm
    [SerializeField] private bool _clockwise = true;       // Chiều bay
    [SerializeField] private float _damagePerSecond = 20f;

    [Header("Spawner Config")]
    [SerializeField] private GameObject _minionPrefab;   // Kéo Prefab Alien1 vào đây
    [SerializeField] private Transform _spawnPoint;      // Vị trí đẻ quân
    [SerializeField] private float _spawnInterval = 3f;  // Thời gian giữa 2 lần đẻ
    [SerializeField] private int _maxMinions = 5;        // Giới hạn số lượng

    // List quản lý đệ tử để biết khi nào được đẻ tiếp
    private List<GameObject> _activeMinions = new List<GameObject>();

    protected override void InitializeEnemy()
    {
        base.InitializeEnemy();

        // Tầm hoạt động xa (để đứng sau đẻ lính)
        if (_attackRange <= 0) _attackRange = 9f;
        if (_spawnPoint == null) _spawnPoint = transform;
        _character.currentHp = _character.maxHp;
        _clockwise = Random.value > 0.5f;
    }

    protected override IEnumerator BehaviorAttacking()
    {
        
        float spawnTimer = _spawnInterval; 

        
        while (_player)
        {
           

            // Visual: Tự xoay tại chỗ (Kiểu Radar)
            transform.Rotate(Vector3.forward * _visualSpinSpeed * Time.deltaTime);

            Vector2 toPlayer = _player.tf.position - _character.tf.position;
            float distance = toPlayer.magnitude;
            Vector2 dirToPlayer = toPlayer.normalized;

            // Logic Orbit (Tiếp tuyến)
            Vector2 tangent = _clockwise
                ? new Vector2(-dirToPlayer.y, dirToPlayer.x)
                : new Vector2(dirToPlayer.y, -dirToPlayer.x);

            Vector2 targetVelocity = tangent * _orbitSpeed;

            // Logic Kiting (Giữ khoảng cách)
            if (distance < _attackRange - 1f)
            {
                targetVelocity -= dirToPlayer * 1.5f; // Lùi lại
            }
            else if (distance > _attackRange + 1f)
            {
                targetVelocity += dirToPlayer * 1.5f; // Tiến lại
            }

            // Dùng Lerp để tàu di chuyển đầm hơn (Heavy weight feel)
            _character.velocity = Vector2.Lerp(_character.velocity, ApplySeparation(targetVelocity), Time.deltaTime * 3f);


        
            spawnTimer += Time.deltaTime;

            // Mỗi nhịp 3s kiểm tra một lần
            if (spawnTimer >= _spawnInterval)
            {
                // Dọn dẹp List (Xóa những con minion đã chết/null)
                CleanUpMinionList();

                // Chỉ đẻ nếu chưa full slot
                if (_activeMinions.Count < _maxMinions)
                {
                    SpawnMinion();
                }

                spawnTimer = 0f; // Reset đồng hồ
            }

            yield return null;
        }
    }

    // --- HÀM HỖ TRỢ SPAWN ---

    private void SpawnMinion()
    {
        if (_minionPrefab == null) return;

        // Tạo Alien1 tại vị trí spawnPoint (đang xoay theo tàu mẹ)
        GameObject minion = Instantiate(_minionPrefab, _spawnPoint.position, _spawnPoint.rotation);

        // Thêm vào danh sách quản lý
        if (minion != null)
        {
            _activeMinions.Add(minion);
        }
    }

    private void CleanUpMinionList()
    {
        // Duyệt ngược từ cuối lên đầu để xóa phần tử an toàn
        for (int i = _activeMinions.Count - 1; i >= 0; i--)
        {
            // Nếu object đã bị Destroy hoặc không còn active -> Xóa khỏi list
            if (_activeMinions[i] == null || !_activeMinions[i].activeSelf)
            {
                _activeMinions.RemoveAt(i);
            }
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Tags.Player))
        {
            var target = collision.gameObject.GetComponent<Character>();
            if (target && !target.isDead)
            {
                target.TakeDamage(_damagePerSecond * Time.deltaTime);
                _character.TakeDamage(1000);
            }
        }
    }
}