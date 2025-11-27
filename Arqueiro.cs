using System.Diagnostics.Contracts;

class Arqueiro : Personagem
{
    public int Flechas { get; private set; }
    public Arqueiro(string nome) : base(nome, 90, 7)
    {
        Flechas = 7;
    }

    public override void Atacar(Personagem alvo)
    {
        if (Flechas > 0)
        {
            Console.WriteLine($"O {Nome} atira no {alvo.Nome} com seu arco");
            Flechas -= 1;
            alvo.Vida -= 20;
        }
        else
        {
            Console.WriteLine($"{Nome} esta sem flechas");
        }
    }
}