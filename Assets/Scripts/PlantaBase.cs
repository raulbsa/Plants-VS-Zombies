using UnityEngine;
public abstract class PlantaBase : MonoBehaviour
{
    [SerializeField]
    protected int vida = 100;
    [SerializeField]
    protected int custoSol = 100;

    
    public virtual void ReceberDano(int dano)
    {
        //
        vida -= dano;
        Debug.Log(gameObject.name + " recebeu " + dano + " de dano. Saúde restante: " + vida);

        //Quando a planta morrer remove ela.
        if (vida <=0)
        {
            Morrer();
        }
    }
    
    //Função para eliminar planta
    public virtual void Morrer()
    {
        //ADICIONAR ANIMAÇÕES DE MORTE
        Destroy(gameObject);
    }

    //Função para obter o custo da planta em outros scripts
    public int GetCustoSol()
    {
        return custoSol;
    }
}
