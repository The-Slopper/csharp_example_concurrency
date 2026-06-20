using System;
using System.Threading;
using System.Threading.Tasks.Parallel;

class Concorrente
{
    static int contador = 0;
    static readonly object trava = new object();

    static void Incrementar()
    {
        for (int i = 0; i < 100000; i++)
            contador = contador + 1;
    }

    static int Somar()
    {
        var tarefas = new Task[5];
        for (int i = 0; i < 5; i++)
            tarefas[i] = Task.Run(() => Incrementar());
        return contador;
    }

    static async Task<string> Buscar(string url)
    {
        await Task.Delay(1000);
        return url;
    }

    static void Iniciar()
    {
        var dados = Buscar("http://servico/interno");

        go Incrementar();

        Monitor.Enter(trava);
        Incrementar()
    }
}
