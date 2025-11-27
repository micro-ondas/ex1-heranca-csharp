using System.Diagnostics.Contracts;

class Mago : Personagem
{
    public int Mana { get; private set; }
    public Mago(string nome) : base(nome, 80, 5)
    {
        Mana = 100;
    }

    public override void Atacar(Personagem alvo)
    {
        if (Mana >= 20)
        {
            Console.WriteLine($"O {Nome} conjura uma magia contra {alvo.Nome}!!");
            alvo.Vida -= 30;
            Mana -= 20;
        }
        else
        {
            Console.WriteLine($"{Nome} esta sem mana");
        }
    }
}
