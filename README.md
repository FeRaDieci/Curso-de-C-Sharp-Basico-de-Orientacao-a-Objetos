<h1 align="center" style="font-weight: bold;">Curso de C#: Básico de Orientação a Objetos 🧱</h1>

<p align="center">
 <a href="#technologies">Tecnologias</a> • 
 <a href="#started">Como utilizar</a> • 
  <a href="#routes">Entradas e saídas</a> •
 <a href="#colab">Collaborators</a> •
 <a href="#contribute">Contribute</a>
</p>

<p align="center">
    <b>Esse repositório se trada do capítulo de básico de orientação a objetos com C# do curso que estou fazendo, com diferentes projetos pequenos executáveis. Os projetos e classes estão em inglês para eu treinar meu inglês</b>
</p>

<h2 id="technologies">💻 Tecnologias</h2>

- Linguagem C#
- .NET SDK 11
- Microsoft Visual Studio 18

<h2 id="started">🚀 Como utilizar</h2>

<h3>Pré requisitos</h3>

- Baixar o [.NET SDK 11](https://dotnet.microsoft.com/en-us/download)
- Baixar e descompactar o arquivo ZIP do repositório no botão verde Code na página do repositório
- Salve a pasta do projeto em um local de preferência que saiba onde encontrar outra hora

<h3>Execução</h3>

Para encontrar o caminho do projeto sem o próprio arquivo (o exemplo usa especificamente o caminho dos exercícios de fixação, repita o mesmo para os outros projetos):
<img width="1794" height="992" alt="image" src="https://github.com/user-attachments/assets/d7ce1802-a37d-478c-9630-2fc38649c19b" />


Para executar os exercícios de fixação (Reinforcement Exercises):
```cmd
cd /d "Caminho da pasta do projeto\ReinforcementExercises"
dotnet run --project ReinforcementExercises.csproj
```
Para executar o exemplo do triângulo (Triangle Exemple):
```cmd
cd /d "Caminho da pasta do projeto\ExemploEmAula"
dotnet run --project TriangleExemple.csproj
```
Para executar os primeiros exercícios (First Exercises):
```cmd
cd /d "Caminho da pasta do projeto\PrimeirosExercicios"
dotnet run --project FirstExercises.csproj
```
Para executar o exemplo da esfera (Sphere Exemple):
```cmd
cd /d "Caminho da pasta do projeto\SphereExemple"
dotnet run --project SphereExemple.csproj
```
Para executar o exemplo do produto (Product Exemple):
```cmd
cd /d "Caminho da pasta do projeto\ProductExemple"
dotnet run --project ProductExemple.csproj
```
<h2 id="routes">⌨ Entradas, saídas e funcionamentos</h2>

- Quase todos os valores com casas decimais (double e decimal) devem ter sua entrada com ponto no lugar da vírgula (10.50 ao invés de 10,50)
- Se uma entrada de string? ficar vazia, ela será ""
- Se uma entrada de algum valor numérico estiver vazia, ela será 0 e será verificado caso o programa aceite 0 em alguma condicional
- Quase toda saída de número com casas decimais será exibida com ponto no lugar de vírgula
- As especificações de ponto no lugar da vírgula NÃO se aplicam aos exercícios de "FirstExercises"

### Execução do "FirstExercises":
- O programa pergunta qual exercício executar
- PESSOAS: Pede o nome e idade de duas pessoas fictícias e verifica qual é a mais velha: a pessoa 1, a 2 ou ambas têm a mesma idade
```
Dados da primeira pessoa:
Nome: Ana
Idade: 30
Dados da segunda pessoa:
Nome: Bruno
Idade: 45
Pessoa mais velha: Bruno
```
- FUNCIONÁRIOS: Pede o nome e o salário de dois funcionários fictícios e calcula a média dos salários dos dois funcionários

### Execução do "ProductExemple":
- O programa pede para cadastrar o nome, o preço unitário e a quantidade de um produto
- depois, pede uma quantidade que será adicionada ao estoque
- por fim, pede uma quantidade para remover,
- Todas as etapas mostram o preço total, dado pelo preço multiplicado pela quantidade

<h2 id="colab">🤝 Collaborators</h2>

Special thank you for all people that contributed for this project.

<table>
  <tr>
    <td align="center">
      <a href="#">
        <img src="https://avatars.githubusercontent.com/u/61896274?v=4" width="100px;" alt="Fernanda Kipper Profile Picture"/><br>
        <sub>
          <b>Fernanda Kipper</b>
        </sub>
      </a>
    </td>
    <td align="center">
      <a href="#">
        <img src="https://t.ctcdn.com.br/n7eZ74KAcU3iYwnQ89-ul9txVxc=/400x400/smart/filters:format(webp)/i490769.jpeg" width="100px;" alt="Elon Musk Picture"/><br>
        <sub>
          <b>Elon Musk</b>
        </sub>
      </a>
    </td>
    <td align="center">
      <a href="#">
        <img src="https://miro.medium.com/max/360/0*1SkS3mSorArvY9kS.jpg" width="100px;" alt="Foto do Steve Jobs"/><br>
        <sub>
          <b>Steve Jobs</b>
        </sub>
      </a>
    </td>
  </tr>
</table>

<h2 id="contribute">📫 Contribute</h2>

Here you will explain how other developers can contribute to your project. For example, explaining how can create their branches, which patterns to follow and how to open an pull request

1. `git clone https://github.com/Fernanda-Kipper/text-editor.git`
2. `git checkout -b feature/NAME`
3. Follow commit patterns
4. Open a Pull Request explaining the problem solved or feature made, if exists, append screenshot of visual modifications and wait for the review!

<h3>Documentations that might help</h3>

[📝 How to create a Pull Request](https://www.atlassian.com/br/git/tutorials/making-a-pull-request)

[💾 Commit pattern](https://gist.github.com/joshbuchea/6f47e86d2510bce28f8e7f42ae84c716)
