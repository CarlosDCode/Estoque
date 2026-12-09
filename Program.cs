List<string> materiais = new List<string>();
List<int> estoques = new List<int>();

string continuar = "S";

while (continuar == "S")
        {
                Console.WriteLine("Insira o material");
                string material =Console.ReadLine();
                materiais.Add(material);

                    Console.WriteLine("Insira a quantidade");
                    int estoque = Convert.ToInt32(Console.ReadLine());
                    estoques.Add(estoque);

                        Console.WriteLine("Deseja acrescentar mais materiais? (S/N)");
                        continuar = Console.ReadLine().ToUpper();
        }

                for (int i = 0; i < materiais.Count; i++)
                {
                    Console.WriteLine($"Relatório final:\nMaterial: {materiais[i]}, quantidade: {estoques[i]}");
                }
        