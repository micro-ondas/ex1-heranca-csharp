
class Program
{
    private static void Main(string[] args)
    {
        var m = new Mago("Noah");
        var a = new Arqueiro("Jack");
        var g = new Guerreiro("Babuino");

        m.Atacar(a);
        a.Atacar(m);
        a.Atacar(g);
        g.Atacar(g); //kkkkk
        for (int i = 0; i < 6; i++)
            a.Atacar(m);
    }
}