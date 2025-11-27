class Personagem
{
    public string Nome { get; }
    public int Vida { get; set; }
    public int Defesa { get; protected set; }

    public Personagem(string nome, int vida, int defesa)
    {
        Nome = nome;
        Vida = vida;
        Defesa = defesa;
    }

    virtual public void Atacar(Personagem alvo)
    {
        Console.WriteLine($"O {Nome} atacou {alvo}!!");
    }

}