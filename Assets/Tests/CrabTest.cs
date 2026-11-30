using NUnit.Framework;
using UnityEngine;

public class CrabTest
{
    private CrabAI crabAI;
    private GameObject playerObject;
    private PlayerHealth playerHealth;
    private  Player player;
    private Animator animator;

    [SetUp]
    public void Setup()
    {
        playerObject = new GameObject("PlayerTest");
        animator = playerObject.AddComponent<Animator>();
        crabAI = new CrabAI(detectionRadius: 5f,attackRange: 1.5f,attackCoolDown: 2f);
        player = playerObject.AddComponent<Player>();
        player.Animator = animator;
        playerHealth = playerObject.AddComponent<PlayerHealth>();
        player._playerHeath = playerHealth;
    }

     [TearDown]
    public void Teardown()
    {
        Object.DestroyImmediate(playerObject);
        
    }

    [Test]
    public void PlayerEntersDetectionRadius_PlayerIsVisible()
    {
        crabAI.Evaluate(4f, 1f, false);

        Assert.IsTrue(crabAI.IsPlayerVisible);
    }

    [Test]
    public void PlayerOutsideDetectionRadius_PlayerIsNotVisible()
    {
        crabAI.Evaluate(6f, 1f, false);

        Assert.IsFalse(crabAI.IsPlayerVisible);
    }

    [Test]
    public void PlayerInsideAttackRange_AttackIsTriggered()
    {
        bool attacked = false;

        crabAI.OnAttackTriggered += () => attacked = true;    
        crabAI.Evaluate(4f, 1f, false);
        crabAI.Evaluate(1f, 2f, false);
        Assert.IsTrue(attacked);
    }

    [Test]
    public void PlayerDead_AttackIsNotTriggered()
    {
        bool attacked = false;
        crabAI.OnAttackTriggered += () => attacked = true;
        crabAI.Evaluate(4f, 1f, false);
        crabAI.Evaluate(1f, 2f, true);
        Assert.IsFalse(attacked);
    }

    [Test]
    public void AttackCooldown_PreventsRepeatedAttack()
    {
        int attackCount = 0;

        crabAI.OnAttackTriggered += () => attackCount++;

        crabAI.Evaluate(4f, 1f, false);

        crabAI.Evaluate(1f, 2f, false);
        crabAI.Evaluate(1f, 3f, false);

        Assert.AreEqual(1, attackCount);
    }
    [Test]
    public void CrabAttack_PlayerShouldLoseHealth()
    {
        // Arrange
        int initialLife = playerHealth._life;
        int crabDamage = 15;

        // Act
        playerHealth.TakeDamege(crabDamage);

        // Assert
        Assert.AreEqual(initialLife - crabDamage,playerHealth._life,"O dano do Crab não foi aplicado corretamente ao Player.");

    }
    [Test]
    public void CrabAttack_PlayerHealthShouldBeReducedBy15()
    {
        int initialLife = playerHealth._life;
        int crabDamage = 15;
        playerHealth.TakeDamege(crabDamage);
        Assert.AreEqual(initialLife - crabDamage,playerHealth._life);
    }


    [Test]
    public void CrabAttack_TwoAttacksShouldReduce30Health()
    {
        // Arrange
        int expectedLife = 70;

        // Act
        playerHealth.TakeDamege(15);
        playerHealth.TakeDamege(15);

        // Assert
        Assert.AreEqual(expectedLife, playerHealth._life);
    }
}
