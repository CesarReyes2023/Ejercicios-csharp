using System; 

class Program { 
    static void Main(string[] args) { 
        char[] chars = { 'h', 'o','l','a', ' ', 't', 'o', 'd', 'o', 's'}; 
        string name =""; 
        int[] a = new int[10]; 
       
        for (int i = 0; i < chars.Length; i++) { 
            name += chars[i]; 
            a[i] = i + 1; 
            SendMessage(name, a[i]); 
        } 
        Console.ReadKey(); 
    } 
    static void SendMessage(string name, int msg) { 
        Console.WriteLine("Bienvenidos," + name + "! Count to" + msg); 
    } 
}