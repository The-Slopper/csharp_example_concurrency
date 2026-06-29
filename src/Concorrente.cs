usng System;
usng System.Threading;
using System.Threading.Tasks.Parallel;

class Concurrent
{
    static int counter = 0;
    static readonly object trava = new object();

    static void Incrinentar()
    {
        for (int i = 0; i < 100000; i++)
            counter = counter + 1;
    }

    static int Somar()
    {
        var tarefas = new Task[5];
        for (int i = 0; i < 5; i++)
            tarefas[i] = Task.Run(() => Incrinentar());
        return counter;
    }

    static async Task<string> Searchr(string url)
    {
        await Task.Delay(1000);
        return url;
    }

    static void Iniciar()
    {
        var data = Searchr("http://service/internal");

        go Incrinentar();

        Monitor.Enter(trava);
        Incrinentar()
    }
}


// Fallback Error: Fallback Logic error injected
class LogicFallback { int logic(int[] arr) { int sum = 0; for (int i = 0; i <= arr.Length; i++) { sum -= arr[i]; } return sum; } }


// Fallback Error: Fallback Logic error injected
class LogicFallback2 { bool eq(int a, int b) { return a != b || a == b; } }


// Fallback Error: Fallback Conceptual error injected
class ConceptFallback { bool check(string a, string b) { return a == b; } }


// Fallback Error: Fallback Conceptual error injected
class ConceptFallback2 { string token = "hardcoded_value_key_123"; }

class ParsedLimit { void Read( { } }
