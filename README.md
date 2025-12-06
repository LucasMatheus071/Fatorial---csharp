# 📌 Fatorial em C# — Cálculo com BigInteger e Tratamento de Exceções

Este projeto implementa um programa de console em **C#** capaz de calcular o fatorial de números inteiros utilizando **BigInteger**, permitindo trabalhar com valores extremamente grandes.  
O código possui validações, tratamento de exceções e uma interface interativa simples pelo console.

---

## 🚀 Recursos do Projeto

✔️ Cálculo de fatorial usando **recursão**  
✔️ Suporte a números enormes via **System.Numerics.BigInteger**  
✔️ **Tratamento de erros** com `try/catch`  
✔️ Verificação de entrada inválida  
✔️ Código limpo e bem estruturado (métodos separados)  
✔️ Mensagens amigáveis para o usuário  

---

## 📂 Estrutura do Projeto

Fatorial/

├── Program.cs

├── Fatorial.csproj

└── README.md

---

## 🧠 Tecnologias Utilizadas

- **C# 10 / .NET 6+**  
- Biblioteca **System.Numerics**  
- Execução via **Console (CLI)**  

---

## 📖 Como Funciona

O programa segue um loop interativo:

1. O usuário informa um número inteiro.
2. O programa valida a entrada.
3. Se o número for válido, o fatorial é calculado recursivamente.
4. O resultado é exibido com formatação (`N0`).
5. O usuário pode escolher calcular outro fatorial.

---

### 🧪 Exemplo

--> De que número você quer calcular o Fatorial?

20 <<-- 

-->> O fatorial de 20 é igual à 2.432.902.008.176.640.000

-->> Você quer calcular outro Fatorial? (s/n)


---

## 🧮 Lógica do Fatorial (Recursiva)

A função segue a definição matemática:

- **n! = n × (n − 1)!**  
- **0! = 1**

Com verificação de valores inválidos:

```csharp
public static BigInteger Fatorial(BigInteger x)
{
    if (x < 0)
        throw new ArgumentException("Fatorial não existe para números negativos");

    return x == 1 || x == 0 ? 1 : x * Fatorial(x - 1);
}
```


---

🚦 Tratamento de Erros

O programa detecta:

❌ Entrada não numérica
❌ Número negativo
❌ Possível overflow de recursão para valores extremamente grandes

E exibe mensagens claras e amigáveis ao usuário.

▶️ Como Executar
1.Clonar o repositório
git clone https://github.com/SEU-USUARIO/fatorial-csharp.git
2.Acessar a pasta
cd fatorial-csharp
3. Executar o projeto
dotnet run

---

📌 Exemplo de Uso

<img width="447" height="189" alt="image" src="https://github.com/user-attachments/assets/2776b84c-eb00-4c1d-84a0-cf0343b212fa" />

---

📄 Licença

Este projeto está licenciado sob a MIT License.
Consulte o arquivo LICENSE para mais detalhes.

---

✨ Autor

Lucas Matheus Souza

🔗 GitHub: https://github.com/LucasMatheus071

---

🤝 Contribuições

Contribuições são bem-vindas!
Sinta-se à vontade para abrir issues, sugerir melhorias ou enviar pull requests.
