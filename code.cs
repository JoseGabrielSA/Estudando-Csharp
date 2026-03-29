using System; 
// A diretiva 'using' é usada para incluir namespaces, que são coleções de classes e outros tipos. 
// 'System' é um namespace que contém classes fundamentais para o desenvolvimento em C#.

class Program  
// A classe 'Program' é a classe principal do programa. 
// Em C#, o código deve estar dentro de uma classe. 
// O nome 'Program' é uma convenção comum para a classe principal, mas pode ser qualquer nome válido.
{
    static void Main(string[] args)
    {
        // Este é o ponto de entrada do programa. O método 'Main' é onde a execução começa.
        // Console é uma classe que fornece métodos para entrada e saída de dados. 
        // 'WriteLine' é um método que escreve uma linha de texto no console.
        Console.WriteLine("hello world");

        // 'Write' é semelhante a 'WriteLine', mas não adiciona uma nova linha após a mensagem.
        Console.Write("Parabéns, você conseguiu rodar seu primeiro programa em C#!"); 

        PrintMessage(args); //--> Chamando o método 'PrintMessage' para exibir a mensagem personalizada
    }
    static void PrintMessage(string[] args)
    {
        // Criando uma variável 'message' do tipo string para armazenar a mensagem personalizada
        string message = "Olá, seja bem-vindo ao curso de C#!"; 
        Console.WriteLine(message);
        Console.WriteLine("This is the first line.\nThis is the second line.");
    }
}