using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class InGameStructs
{
    //플레이어 관련
    public struct MoveInputEvent : IEvent
    {
        public float horizontal;

        public MoveInputEvent(float horizontal)
        {
            this.horizontal = horizontal;
        }
    }

    public struct JumpInputEvent : IEvent{ }

    public struct AttackInputEvent : IEvent{ }

    public struct PlayerHitEvent : IEvent
    {
        public Vector2 hitDirection;
        public PlayerHitEvent (Vector2 hitDirection)
        {
            this.hitDirection = hitDirection;
        }
    }

    public struct PlayerGotDamageEvent : IEvent
    {
        public float damage;
        
        public PlayerGotDamageEvent (float damage)
        {
            this.damage = damage;
        }
    }

    public struct PlayerDiedEvent : IEvent { }

    public struct PlayerLandedEvent : IEvent { }

    public struct PlayerHitEnemyEvent : IEvent
    {
        public float damage;
        public GameObject target;
        public int attackId;

        public PlayerHitEnemyEvent (float damage, GameObject target, int attackId)
        {
            this.damage = damage;
            this.target = target;
            this.attackId = attackId;

        }
    }
    
    public struct PlayerLevelUpEvent : IEvent { }
    //적 관련

    public struct EnemyGotDamageEvent : IEvent
    {
        public Enemy enemy;

        public EnemyGotDamageEvent (Enemy enemy)
        {
            this.enemy = enemy;
        }
    }
    
    public struct ExpUpEvent : IEvent
    {
        public float experiencePoint;

        public ExpUpEvent (float experiencePoint)
        {
            this.experiencePoint = experiencePoint;
        }
    }

    public struct EnemyHitPlayerEvent : IEvent
    {
        public float damage;

        public EnemyHitPlayerEvent (float damage)
        {
            this.damage = damage;
        }
    }
    public struct EnemyCanHitEvent : IEvent
    {
        public bool canHit;

        public EnemyCanHitEvent (bool canHit)
        {
            this.canHit = canHit;
        }
    }

    public struct EnemyDiedCallEvent : IEvent
    {
        public int enemyCount;

        public EnemyDiedCallEvent(int enemyCount)
        {
            this.enemyCount = enemyCount;
        }
    }

    //보스 관련
    public struct BossSpawnEvent : IEvent { }
    public struct BossGotHitEvent : IEvent { }
    public struct BossDiedEvent : IEvent { }

    //스테이지 관련
    
    public struct StageClearEvent : IEvent { }

    //UI관련

    public struct UpdateGaugeEvent : IEvent { }
    public struct ESCPushedEvent : IEvent { }
    public struct UpdateBossHealthEvent : IEvent
    {
        public float currentHp;
        public float maxHp;
        
        public UpdateBossHealthEvent (float currentHp, float maxHp)
        {
            this.currentHp = currentHp;
            this.maxHp = maxHp;
        }
    }
    public struct PlayerInfoUpdateEvent : IEvent { }
    public struct GoToTitleEvent : IEvent { }

    //메뉴화면 관련
    public struct CheckSkillPointEvent : IEvent { }



    public struct GameSaveEvent : IEvent
    {
        public int saveSlot;

        public GameSaveEvent (int saveSlot)
        {
            this.saveSlot = saveSlot;
        }
    }

    public struct BossHpRemoveEvent : IEvent { }

    public struct StageTextUpdateEvent : IEvent
    {
        public int currentStage;

        public StageTextUpdateEvent(int currentStage)
        {
            this.currentStage = currentStage;
        }
    }

    public struct PlayerDiedPanelEvent : IEvent { }

    public struct FinishGameEvent : IEvent { }

    public struct SaveTextUpdateEvent : IEvent{ }


}


