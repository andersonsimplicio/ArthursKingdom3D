using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
   [SerializeField] int life = 100;
   [SerializeField] Player player;
   [SerializeField] bool isDead;
   [SerializeField] GameObject gameOverPanel;
   [SerializeField] GameObject playerHitFx;

   public int _life
    {
        get{return life;}
    } 
   public bool IsDead
   {
        get{ return isDead;}
        set{ isDead = value;}
   }

   private int attackHit = Animator.StringToHash("Hit");
   private int dieHash = Animator.StringToHash("Die");

    private void Awake()
    {
        player = GetComponent<Player>();
    }


    public void TakeDamege(int damage){ 
        life-=damage;
        Player.Instance.ShakeCamera();
        GameObject hitEffect = Instantiate(playerHitFx,transform.position + new Vector3(0,1f,0) ,transform.rotation);
        Destroy(hitEffect,1f);         

        if(life <= 0){
            Death();
        }
        else{
            //Toma Hit
            player.Animator.SetTrigger(attackHit);
            StartCoroutine(DelayHit());
        }

   }
   public void RestartGame(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);        
   } 
   void Death(){
         player.Animator.SetTrigger(dieHash);
         player.isPause = true;
         player._playerHeath.isDead = true;
         StartCoroutine(DelayeGameOver());
    }

    IEnumerator DelayHit()
    {
        player.isPause = true;
        yield return new WaitForSeconds(0.5f);
        player.isPause = false;
    }

    IEnumerator DelayeGameOver()
    {
        yield return new WaitForSeconds(1.0f);
        gameOverPanel.SetActive(true);
    }
}
