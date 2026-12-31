<h1 align="center" style="font-weight: bold;">Curso de C#: Básico de Orientação a Objetos 🧱</h1>

<p align="center">
 <a href="#technologies">Tecnologias</a> • 
 <a href="#started">Como utilizar</a> • 
  <a href="#routes">Entradas e saídas</a> •
</p>

<p align="center">
    <b>Esse repositório se trata do capítulo de básico de orientação a objetos com C# do curso que estou fazendo, com diferentes projetos pequenos executáveis. Os projetos e classes estão em inglês para eu treinar meu inglês</b>
</p>

<h2 id="technologies">💻 Tecnologias</h2>

- Linguagem C#
- .NET SDK 10 (Suporte a longo prazo)
- Microsoft Visual Studio 18

<h2 id="started">🚀 Como utilizar</h2>

<h3>Pré requisitos</h3>

- Baixar o [.NET SDK 10](https://dotnet.microsoft.com/en-us/download)
- Baixar e descompactar o arquivo ZIP do repositório no botão verde Code na página do repositório
- Salve a pasta do projeto em um local de preferência que saiba onde encontrar outra hora

<h3>Execução</h3>

Para encontrar o caminho do projeto sem o próprio arquivo (o exemplo usa especificamente o caminho dos exercícios de fixação, repita o mesmo para os outros projetos):
<img width="1794" height="992" alt="image" src="https://github.com/user-attachments/assets/d7ce1802-a37d-478c-9630-2fc38649c19b" />

- Substitua "Caminho da pasta do projeto\PastaProjeto" pelo caminho copiado no Explorador de Arquivos (as aspas só são necessárias caso alguma parte do caminho contenha espaços)
- Abra o seu Prompt de Comando (CMD) e digite os caminhos corretos, parecido com os abaixo:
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
- Toda saída de número com casas decimais será exibida com ponto no lugar de vírgula
- As especificações de ponto no lugar da vírgula para ENTRADA NÃO se aplicam aos exercícios de "FirstExercises"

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
```
Dados da primeira pessoa:
Nome: Carlos
Idade: 35
Dados da segunda pessoa:
Nome: Davi
Idade: 35
Ambas as pessoas têm a mesma idade
```
- FUNCIONÁRIOS: Pede o nome e o salário de dois funcionários fictícios e calcula a média dos salários dos dois funcionários
```
Dados do primeiro funcionário:
Nome: Caio
Salário: 5000
Dados do segundo funcionário:
Nome: David
Salário: 6500,80
Salário médio: 5750.40
```

### Execução do "ProductExemple":
- O programa pede para cadastrar o nome, o preço unitário e a quantidade de um produto
- depois, pede uma quantidade que será adicionada ao estoque
- por fim, pede uma quantidade para remover,
- Todas as etapas mostram o preço total, dado pelo preço multiplicado pela quantidade
```
Entre com os dados do produto:
Nome: TV
Preço: 900
Quantidade no estoque: 10

Dados do Produto: TV, $ 900.00, 10 unidade(s), Total: $ 9000.00

Digite o número de produtos a ser adicionado ao estoque: 5

Dados atualizados: TV, $ 900.00, 15 unidade(s), Total: $ 13500.00

Digite o número de produtos a ser removida ao estoque: 3

Dados atualizados: TV, $ 900.00, 12 unidade(s), Total: $ 10800.00
```

### Execução do "SphereExemple":
- (Nesse exemplo eu aprendi sobre classe e membros estáticos)
- O programa pede o raio de uma esfera fictícia
- com o raio, calcula e exibe a circunferência e o volume
- Também exibe o valor de PI, usado nos calculos
- (A circunferência está ligeiramente errada por um valor menor que 0)
```
Entre com valor do raio da esfera: 3
Circunferência: 18.84
Volume: 113.04
Valor de PI: 3.14
```

### Execução do "TriangleExemple":
- Pede as medidas dos lados de dois triângulos fictícios
- exibe a área de cada um e mostra qual é o maior
- (Caso os dois triângulos tenham áreas idênticas, o programa diz que o triângulo Y tem a maior área)
```
Entre com as medidas do triângulo X:
3
5
7
Entre com as medidas do triângulo Y:
4.50
2.70
5.30
Área de X = 6.4952
Área de Y = 6.0734
Maior área: X
``` 

### Execução dos "ReinforcementExercises":
Pergunta qual dos 4 exercícios a seguir deve executar:

#### Medidas de um retângulo - calculo da área, perímetro e diagonal
- Pede a largura e a altura de um retângulo fictício
- com isso, calcula e exibe a área, o perímetro e a diagonal desse retângulo
```
Entre com a largura e a altura do retângulo
Largura: 5
Altura: 8
ÁREA: 40.00
PERÍMETRO: 26.00
DIAGONAL: 9.43
```

#### Funcionário - nome, salário bruto, salário liquido e aumento salarial
- Pede o nome, o salário bruto e o imposto aplicado sobre o salário bruto de um funcionário fictício
- pede um percentual para aumentar o salário do funcionário, que atua sobre o salário bruto
- Todas as etapas exibem o nome e o salário líquido do funcionário
```
Nome do funcionário: Eduardo
Salario bruto do funcionário: 5000
Imposto sobre o salário do funcionário: 1000

Funcionário: Eduardo, Salário liquido: $ 4000.00

Digite o percentual de aumento do salário do funcionário: 5

Dados atualizados:
Funcionário: Eduardo, Salário liquido: $ 5000.00
```

#### Notas de um aluno nos 3 trimestres - aprovado ou reprovado com pontuação faltante
- Pede o nome de um aluno fictício e as notas finais desse aluno nos três trimestres de um ano
- se alguma nota estiver inválida (vazia, notas abaixo de 0, nota 1 acima de 30 ou notas 2 e 3 acima de 35) o programa identifica que alguma das notas foi inválida e pede de novo todas
- no fim exibe se ele foi aprovado (nota total acima de 60) ou reprovado, se for reprovado, exibe também quanto faltou pra ser aprovado
```
Nome do aluno: Fernando
Digite a nota do aluno no primeiro trimestre (0-30): 26
Digite a nota do aluno no segundo trimestre (0-35): 19
Digite a nota do aluno no terceiro trimestre (0-35): 30
NOTA FINAL: 75.00
APROVADO
```
```
Nome do aluno: Gustavo
Digite a nota do aluno no primeiro trimestre (0-30):
Digite a nota do aluno no segundo trimestre (0-35):
Digite a nota do aluno no terceiro trimestre (0-35):

Alguma das notas está com valor inválido. Tente novamente

Digite novamente a nota do aluno no primeiro trimestre (0-30): 8
Digite novamente a nota do aluno no segundo trimestre (0-35): 0
Digite novamente a nota do aluno no terceiro trimestre (0-35): 15
NOTA FINAL: 23.00
REPROVADO
FALTOU / FALTARAM 37.00 PONTOS
```

#### Cotação do dólar e conversão de reais para dólares
- Pede a cotação do dólar e quantos dólares vai comprar de câmbio
- Calcula e exibe o valor que será pago em reais. O valor também possui uma taxa de cobrança IOF de 6% que atua sobre os dólares comprados
```
Qual é a cotação do dólar? 5.65
Quantos dólares você vai comprar? 200
Valor a ser pago em reais: R$ 1197.80
```
