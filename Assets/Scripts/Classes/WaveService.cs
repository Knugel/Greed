using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Thor.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Mod_90081064e44148eb97599dd0fa01bd85
{
    public class WaveService : MonoBehaviour
    {
        public static WaveService Instance { get; private set; }
        
        public int CurrentWave => mCurrentWave;

        public bool IsWaveActive => mIsWaveActive;
        
        [SerializeField]
        [RequireInterface(typeof (ISpawnable))]
        private List<AssetReference<DataObject>> m_spawnTables = new();
        
        [SerializeField]
        [RequireInterface(typeof (ISpawnable))]
        private GameObject m_timer;

        [SerializeField]
        private int m_waveAmount = 4;

        [SerializeField]
        private float m_waveTime = 6f;

        [SerializeField]
        private int m_waveReward = 250;
        
        [SerializeField]
        private List<AssetReference<ItemData>> m_goldChunks = new();
        
        private int mCurrentWave = 0;

        private int mWaveLastHit = 0;

        private int mWavesRewarded = 0;

        private bool mIsSpawningWave = false;

        private bool mIsWaveActive = false;

        private void Awake()
        {
            Instance = this;
            Services.Events.RegisterEvent(Services.Players.PrimaryPlayer.SimEntity, EntityEventType.ResourceChange, OnPlayerResourceChange);
        }

        private void OnDestroy()
        {
            Services.Events.UnregisterEvent(Services.Players.PrimaryPlayer.SimEntity, EntityEventType.ResourceChange, OnPlayerResourceChange);
        }

        public void StartWave()
        {
            mIsWaveActive = true;
            StartCoroutine(StartWaveAsync());
        }
        
        public void StopWave()
        {
            mIsWaveActive = false;
            AlertWaveStop();
            ExtinguishTimer();
            StartCoroutine(SpawnRewardsAsync());
        }
        
        private IEnumerator StartWaveAsync()
        {
            Debug.Log($"Starting waves, Spawning: {mIsSpawningWave}, Active: {mIsWaveActive}");
            if (mIsSpawningWave || !mIsWaveActive || mCurrentWave >= m_waveAmount)
                yield break;
            
            while (mIsWaveActive && mCurrentWave < m_waveAmount)
            {
                mCurrentWave++;
                AlertWaveStart();
                
                var timerAmount = (int)Math.Ceiling(m_waveTime) - 1;
                LightTimer(timerAmount);
                
                mIsSpawningWave = true;
                yield return SpawnEnemiesAsync();
                mIsSpawningWave = false;
                
                Debug.Log($"Waiting for {m_waveTime} seconds before starting next wave");
                for (var i = timerAmount; i > 0; i--)
                {
                    if (GetEnemyCount() == 0)
                        break;
                    
                    ExtinguishTimer(i);
                    yield return new WaitForSecondsRealtime(1f);
                }
            }

            if (mCurrentWave >= m_waveAmount)
            {
                StopWave();
                AlertWaveFinished();
            }
        }
        
        private IEnumerator SpawnEnemiesAsync()
        {
            var wave = (ISpawnable) m_spawnTables[mCurrentWave - 1].Asset;
            var spawnables = new List<ISpawnable.SpawnableData>();
            wave.GetSpawnables(null, spawnables);

            var room = GetComponentInParent<Room>(true);
            for (var index = 0; index < spawnables.Count; index++)
            {
                var entry = spawnables[index];
                if (!room.GetSpawnPosition(entry.entityData, out var position))
                {
                    Debug.Log($"No spawn position for {entry.entityData.name}");
                    continue;
                }

                var spawnParams = entry.GetSpawnParams();
                spawnParams.position = position;
                spawnParams.rotation = Quaternion.identity;
                spawnParams.scale = Vector3.one;
                Debug.Log($"Spawning {entry.entityData.name}");
                
                yield return new WaitForSecondsRealtime(.1f);
                Services.Entities.Spawn(spawnParams, out var entity);
                Services.FX.Poof(entity);
            }
        }

        private IEnumerator SpawnRewardsAsync()
        {
            var chunkSizes = new[] { 5, 10, 25, 50, 100, 500 };
            var weights = new List<int> { 4, 6, 5, 10, 8, 1 };
            var amount = (mCurrentWave - mWavesRewarded) * m_waveReward;
            amount += m_waveReward * (int) MathF.Floor((mCurrentWave - mWaveLastHit) / 3.0f);
            
            mWavesRewarded = mCurrentWave;
            mWaveLastHit = mCurrentWave;
            
            var chunks = ChunkSplitter.DivideIntoWeightedChunks(amount, chunkSizes, weights);
            var spawnables = new List<ISpawnable.SpawnableData>();   
            
            Debug.Log($"Total Reward: {chunks.Sum()}");
            
            foreach(var chunk in chunks)
            {
                var index = Array.IndexOf(chunkSizes, chunk);
                
                var data = m_goldChunks[index];
                spawnables.Clear();
                data.Asset.GetSpawnables(null, spawnables);
                
                var chosen = Random.Range(0, spawnables.Count);
                var entry = spawnables[chosen];
                
                var position = Random.insideUnitCircle * 8f;
                
                var spawnParams = entry.GetSpawnParams();
                spawnParams.position = new Vector3(position.x, 15f, position.y);
                spawnParams.scale = new Vector3(1, 1, 1);
                spawnParams.rotation = Quaternion.identity;
                
                yield return new WaitForSecondsRealtime(.1f);
                Services.Entities.Spawn(spawnParams, out _);
            }
        }

        private void ExtinguishTimer(int index)
        {
            var entities = m_timer.GetComponentsInChildren<Entity>();
            var entity = entities.FirstOrDefault(entity => entity.transform.parent.gameObject.name.EndsWith($"{index}"));
            if (entity == null)
                return;
            
            if (entity.SimEntity.ToggleState)
                entity.SimEntity.Toggle(entity.SimEntity);
        }
        
        private void ExtinguishTimer()
        {
            var entities = m_timer.GetComponentsInChildren<Entity>();
            foreach (var entity in entities)
            {
                if (entity.SimEntity.ToggleState)
                    entity.SimEntity.Toggle(entity.SimEntity);
            }
        }

        private void LightTimer(int amount)
        {
            var entities = m_timer.GetComponentsInChildren<Entity>();
            for (var i = 0; i < amount; i++)
            {
                var entity = entities.FirstOrDefault(entity => entity.transform.parent.gameObject.name.EndsWith($"{i}"));
                if (entity == null)
                    continue;
                
                if (!entity.SimEntity.ToggleState)
                    entity.SimEntity.Toggle(entity.SimEntity);
            }
        }

        private void AlertWaveStart()
        {
            Services.Events.FireEvent(Services.Players.PrimaryPlayer.SimEntity, new EntityEvent(EntityEventType.Custom, Services.Players.PrimaryPlayer.SimEntity)
            {
                StringValue = "wave_start"
            });
        }

        private void AlertWaveStop()
        {
            Services.Events.FireEvent(Services.Players.PrimaryPlayer.SimEntity, new EntityEvent(EntityEventType.Custom, Services.Players.PrimaryPlayer.SimEntity)
            {
                StringValue = "wave_stop"
            });
        }
        
        private void AlertWaveFinished()
        {
            Services.Events.FireEvent(Services.Players.PrimaryPlayer.SimEntity, new EntityEvent(EntityEventType.Custom, Services.Players.PrimaryPlayer.SimEntity)
            {
                StringValue = "wave_finished"
            });
        }
        
        private void OnPlayerResourceChange(SimEntity player, EntityEvent @event)
        {
            if (@event.Data == Services.Resource.HPResourceData)
            {
                Debug.Log("Lost HP, resetting bonus");
                mWaveLastHit = mCurrentWave;
            }
        }
        
        private int GetEnemyCount()
        {
            var entities = new List<SimEntity>();
            Services.Entities.GetActiveSimEntities(entities);

            var count = 0;
            foreach (var entity in entities)
            {
                if (entity.HasTag(Services.Tag.EnemyTagData))
                    count++;
            }
            return count;
        }
    }
}