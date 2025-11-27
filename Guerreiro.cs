using System.Diagnostics.Contracts;

class Guerreiro : Personagem
{
    public Guerreiro(string nome) : base(nome, 120, 10)
    { }

    public override void Atacar(Personagem alvo)
    {
        Console.WriteLine($"O {Nome} ataca {alvo.Nome} com a espada");
        alvo.Vida -= 15;
    }
}