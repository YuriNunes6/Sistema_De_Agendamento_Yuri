﻿using System;

namespace SistemaAgendamentoYuri
{
	class Sistema_De_Agendamento
	{
		//MAIN DO PROGRAMA:

		public static void Main(string[] args)
		{
			//A PRIMEIRA MENSAGEM MOSTRADA AO USUÁRIO É O CADASTRO, NELE DEVE SER INFORMADO SEU NOME E UMA DETERMINADA SENHA:
			
			int escolha;
			
			Console.WriteLine("Olá! Seja bem vindo(a) ao site da empresa SAÚDE E BEM ESTAR.");
			Console.WriteLine("Para dar início ao programa, favor inserir com a tecla ENTER abaixo:");
			Console.ReadKey();
			Console.Clear();
			Console.WriteLine("Cadastro:");
			Console.WriteLine("Por favor, insira um nome de usuário abaixo:");
			string nome = Console.ReadLine();
			Console.WriteLine("Por favor, crie uma senha abaixo:");
			string senha = Console.ReadLine();
			Console.Clear();
			
			do //CRIEI UM LOOP CONDICIONAL PARA IMPOR UM LIMITE MÍNIMO DE CARACTERES NA SENHA DO USUÁRIO
			{
				Console.WriteLine("A senha informada deve ter no mínimo 8 caracteres.");
				Console.WriteLine("Por favor, informe uma senha abaixo:");
				senha = Console.ReadLine();
			}
			while (senha.Length < 8);
			Console.Clear();
			
			if (senha.Length >= 8) //APÓS A VALIDAÇÃO DA SENHA, O ACESSO AO MENU É LIBERADO
			{
				Console.WriteLine("Muito bem! Seu cadastro foi registrado com sucesso.");
				
				do //LOOP DO MENU PRINCIPAL:
				{
					Console.WriteLine("Menu Principal:");
					Console.WriteLine("1. Orçamento");
					Console.WriteLine("2. Fale Conosco");
					Console.WriteLine("3. Dúvidas Frequentes");
					Console.WriteLine("4. Sobre Nós");
					Console.WriteLine("5. Agendar uma consulta");
					Console.WriteLine("6. Sair");
					escolha = int.Parse(Console.ReadLine());
					Console.Clear();
					
					switch (escolha)
					{
						case 1:
							string o = Orcamento(escolha);
							Console.WriteLine("");
							break;
							
						case 2:
							string t = Contatos(escolha);
							Console.WriteLine("");
							break;
							
							
						case 3:
							string d = Duvidas(escolha);
							Console.WriteLine("");
							break;
							
						case 4:
							string s = Sobre(escolha);
							Console.WriteLine("");
							break;
							
						case 5:
							string l = Login(nome, senha, escolha);
							Console.WriteLine("");
							break;
							
						case 6:
							break;
					}
					
					
				}
				
				while(escolha != 6);
				Console.Clear();
				
				Console.ReadKey(true);
			}
		}
		
		//FUNÇÃO ABAIXO CRIADA PARA APRESENTAR AO USUÁRIO TODOS OS SERVIÇOS EXISTENTES DA CLÍNICA:
		
		public static string Orcamento(int escolhaOrcamento)
		{
			string a = "";
			
			Console.WriteLine("Serviços:");
			Console.WriteLine("Internação (Diária) - R$ 367,00");
			Console.WriteLine("Consulta Médica - R$ 150,00");
			Console.WriteLine("Assistência a gestantes - R$ 1125,00");
			Console.WriteLine("Nutricionista - R$ 300,00");
			Console.WriteLine("Consulta ao Psicólogo - R$ 295,00");
			Console.WriteLine("Mamografia - R$ 350,00");
			Console.WriteLine("Pediatria - R$ 235,00");
			Console.WriteLine("Raio X - R$ 135,00");
			Console.WriteLine("Endoscopia - R$ 625,00");
			Console.WriteLine("");
			Console.WriteLine("Digite ENTER para ter acesso ao nosso submenu (Pacotes de Check-up).");
			string submenu = Console.ReadLine();
			Console.Clear();
			
			
			//ACESSO AO SUBMENU DA CLÍNICA:
			
			switch (submenu)
			{
				case "":
					Console.WriteLine("Pacote de Check-up - R$1247,00");
					Console.WriteLine("Incluso:");
					Console.WriteLine("1. Hemograma Completo");
					Console.WriteLine("2. Glicose - R$ 99,00");
					Console.WriteLine("3. Colesterol Completo (total, HDL, LDL, triglicerídeos)");
					Console.WriteLine("4. Uréia");
					Console.WriteLine("5. TGO");
					Console.WriteLine("4. TGP Completo");
					Console.WriteLine("5. Creatinina Sérica");
					Console.WriteLine("6. Creatinina Urinária");
					Console.WriteLine("7. Sumário de urina completo");
					Console.WriteLine("");
					Console.WriteLine("Pacote de Check-up 2");
					Console.WriteLine("Incluso:");
					Console.WriteLine("Hemograma Completo");
					Console.WriteLine("Hemoglobina Glicada");
					Console.WriteLine("Colesterol Completo (total, HDL, LDL, triglicerídeos)");
					Console.WriteLine("Uréia");
					Console.WriteLine("TSH");
					Console.WriteLine("Exame de fezes");
					Console.WriteLine("Glicemia Completo");
					break;
			}
			
			return a;
		}
		
		//FUNÇÃO ABAIXO CRIADA PARA APRESENTAR AO USUÁRIO TODOS OS MEIOS DE COMUNICAÇÃO DISPONÍVEIS DA CLÍNICA:
		
		public static string Contatos(int escolhaContato)
		{
			
			string a = "";
			
			Console.WriteLine("Contato: (31)9330-3629");
			Console.WriteLine("E-mail: SaudeBemEstar@gmail.com");
			Console.WriteLine("Instagram: instituicaosaudebemestar");
			Console.WriteLine("Facebook: saudebemestarbh");
			return a;
		}
		
		//FUNÇÃO ABAIXO CRIADA PARA APRESENTAR AO USUÁRIO PERGUNTAS MAIS FREQUENTES FEITAS POR NOVOS PACIENTES SOBRE A INSTITUIÇÃO:
		
		public static string Duvidas(int escolhaDuvidas)
		{
			string a = "";
			
			Console.WriteLine("Quanto tempo demora até ser atendido?");
			Console.WriteLine("");
			Console.WriteLine("R: O prazo de atendimento varia de acordo com a consulta que está sendo realizada no momento,");
			Console.WriteLine("porém, a conduta dos nossos profissionais é de liberar o paciente da forma mais rápida e eficiente possível.");
			Console.WriteLine("");
			Console.WriteLine("Como funciona o sistema de agendamento?");
			Console.WriteLine("");
			Console.WriteLine("R: É possível acessar o nosso sistema de agendamento através do menu principal, após entrar");
			Console.WriteLine("nele selecione um dos serviços existentes com os nossos profissionais e aguarde a aprovação.");
			Console.WriteLine("");
			Console.WriteLine("Quando e como receberei o resultado dos meus exames?");
			Console.WriteLine("");
			Console.WriteLine("R: Assim como o exame, os resultados são entregues no mesmo dia da consulta, o paciente terá");
			Console.WriteLine("a opção de receber o diagnóstico por e-mail ou impresso na hora.");
			Console.WriteLine("");
			Console.WriteLine("Como obter informações sobre o estado de saúde de um paciente internado específico?");
			Console.WriteLine("");
			Console.WriteLine("R: Caso seja algum parente, leve a documentação a nossa clínica mais próxima.");
			Console.WriteLine("Quando as informaçôes forem validadas será registrado no nosso sistema e você poderá visitar o paciente.");
			Console.WriteLine("");
			Console.WriteLine("Posso solicitar uma segunda opiniâo?");
			Console.WriteLine("");
			Console.WriteLine("R: O paciente tem total liberdade de solicitar uma segunda opinião médica, porém o mesmo será cobrado");
			Console.WriteLine("pelo serviço normalmente.");
			
			return a;
		}
		
		//FUNÇÃO ABAIXO CRIADA PARA APRESENTAR AO USUÁRIO UMA BREVE BIBLIOGRAFIA DA CLÍNICA SAÚDE E BEM ESTAR:
		
		public static string Sobre(int escolhaSobre)
		{
			string a = "";
			
			Console.WriteLine("A instituição SAÚDE E BEM ESTAR fundada originalmente em 1987, carrega consigo a missão de ajudar");
			Console.WriteLine("todos que optarem em escolher os nossos serviços, sendo assim, contribuir o máximo possível com o");
			Console.WriteLine("bem-estar social de forma profissional e competente.");
			Console.WriteLine("Estando a mais de 30 anos no mercado, experiência é o que não falta aos nossos profissionais formados");
			Console.WriteLine("e conscientes que carregam a responsabilidade de ajudar todos os pacientes da forma mais eficiente e");
			Console.WriteLine("acolhedora possível. Com mais de 1 milhão de pacientes satisfeitos na nossa instituição, afirmamos com");
			Console.WriteLine("grande entusiasmo e confiância que estamos ansiosos para recebê-lo(a) em nossas instalações para ajudá-lo(a) com o que precisar!");
			return a;
		}
		
		//FUNÇÃO ABAIXO CRIADA PARA APRESENTAR AO USUÁRIO A PÁGINA DE LOGIN, QUE SÓ É MOSTRADA QUANDO O MESMO DESEJAR EFETUAR UM AGENDAMENTO:
		
		public static string Login(string nomeLogin, string senhaLogin, int escolhaLogin)
		{
			string a = "";
			
			Console.WriteLine("Para realizar uma consulta é necessário fazer login com o cadastro que você realizou anteriormente.");
			Console.WriteLine("Insira seu nome abaixo:");
			string nomeVerificacao = Console.ReadLine();
			Console.WriteLine("Insira a sua senha abaixo:");
			string senhaVerificacao = Console.ReadLine();
			Console.Clear();
			
			//APÓS O ÊXITO NO LOGIN, O USUÁRIO TEM ACESSO À TODOS OS SERVIÇOS EXISTENTES ABAIXO:
			
			if (nomeLogin == nomeVerificacao && senhaLogin == senhaVerificacao)
			{
				Console.WriteLine("Login Aprovado!");
				Console.WriteLine("Escolha um dos serviços abaixo com nossos profissionais para realizar o agendamento:");
				Console.WriteLine("");
				Console.WriteLine("1. [Internação]");
				Console.WriteLine("2. [Consulta Médica]");
				Console.WriteLine("3. [Assistência a gestantes]");
				Console.WriteLine("4. [Nutricionista]");
				Console.WriteLine("5. [Consulta ao Psicólogo]");
				Console.WriteLine("6. [Mamografia]");
				Console.WriteLine("7. [Pediatria]");
				Console.WriteLine("8. [Raio X]");
				Console.WriteLine("9. [Endoscopia]");
				Console.WriteLine("10.[Pacote de Check-up]");
				Console.WriteLine("11.[Pacote de Check-up 2]");
				
				int escolhaLogin2 = int.Parse(Console.ReadLine());
				
				Console.Clear();
				
				//SWITCH CASE PARA FILTRAR A ESCOLHA DE AGENDAMENTO DO USUÁRIO/FUTURO PACIENTE:
				
				switch (escolhaLogin2)
				{
						//CASO O PACIENTE ESCOLHA A INTERNAÇÃO:
						
					case 1:
						Console.WriteLine("Você selecionou a Internação:");
						Console.WriteLine("");
						Console.WriteLine("Quantos dias o paciente pretende ficar nas nossas instalações?");
						int pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						string dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						string P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA A CONSULTA MÉDICA:
						
					case 2:
						Console.WriteLine("Você selecionou a Consulta Médica:");
						Console.WriteLine("");
						Console.WriteLine("Quantas pessoas serão atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA A ASSISTÊNCIA A GESTANTES:
						
					case 3:
						Console.WriteLine("Você selecionou a Assistência a Gestantes:");
						Console.WriteLine("");
						Console.WriteLine("Quantas pessoas serão atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA A NUTRICIONISTA:
						
					case 4:
						Console.WriteLine("Você selecionou a Consulta com Nutricionista:");
						Console.WriteLine("");
						Console.WriteLine("Quantas pessoas serão atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA A CONSULTA COM PSICÓLOGO:
						
					case 5:
						Console.WriteLine("Você selecionou a Consulta com Psicólogo:");
						Console.WriteLine("");
						Console.WriteLine("Quantas pessoas serão atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA A MAMOGRAFIA:
						
					case 6:
						Console.WriteLine("Você selecionou a Mamografia:");
						Console.WriteLine("");
						Console.WriteLine("Quantas pessoas serão atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA A PEDIATRIA:
						
					case 7:
						Console.WriteLine("Você selecionou a Pediatria:");
						Console.WriteLine("");
						Console.WriteLine("Quantos crianças/adolescentes vão ser atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA O RAIO X:
						
					case 8:
						Console.WriteLine("Você selecionou o Raio X:");
						Console.WriteLine("");
						Console.WriteLine("Quantas pessoas serão atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA A ENDOSCOPIA:
						
					case 9:
						Console.WriteLine("Você selecionou a Endoscopia:");
						Console.WriteLine("");
						Console.WriteLine("Quantas pessoas serão atendidas?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA O PRIMEIRO PACOTE DE CHECK-UP:
						
					case 10:
						Console.WriteLine("Você selecionou o Pacote de Check-up:");
						Console.WriteLine("");
						Console.WriteLine("Quantos pacotes de Check-up deseja assinar?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
						//CASO O PACIENTE ESCOLHA O SEGUNDO PACOTE DE CHECK-UP:
						
					case 11:
						Console.WriteLine("Você selecionou o Pacote de Check-up 2:");
						Console.WriteLine("");
						Console.WriteLine("Quantos pacotes de Check-up deseja assinar?");
						pacientes = int.Parse(Console.ReadLine());
						Console.WriteLine("Informe a data que deseja ser atendido em nossa clíncia:");
						dataConsulta = Console.ReadLine();
						Console.Clear();
						Console.WriteLine("Valor a ser pago: R$ {0},00", pacientes * 367);
						P = Pagamento(dataConsulta, nomeLogin);
						Console.WriteLine(P);
						break;
						
				}
				
			}
			
			//CASO O LOGIN RESULTE EM FALHA, UMA MENSAGEM É MOSTRADA SINALIZANDO O ERRO.
			//O MENU PRINCIPAL É MOSTRADO LOGO EM BAIXO DA MENSAGEM DANDO AO USUÁRIO A CHANCE DE TENTAR NOVAMENTE.
			
			else
			{
				Console.WriteLine("Desculpe! O login informado está incorreto ou não existe.");
				Console.WriteLine("Você pode tentar novamente entrando na página de agendamento abaixo:");
			}
			
			
			return a;
		}
		
		//FUNÇÃO ABAIXO CRIADA PARA FILTRAR O PAGAMENTO/ PEDIR INFORMAÇÕES DO USUÁRIO DE ACORDO COM A SUA ESCOLHA:
		
		public static string Pagamento(string dataPagamento, string nomePagamento)
		{
			string a = "";
			
			Console.WriteLine("Escolha o método de pagamento abaixo:");
			Console.WriteLine("");
			Console.WriteLine("1.[Cartão de Crédito/Débito]");
			Console.WriteLine("2.[Boleto Bancário]");
			Console.WriteLine("3.[Plano de Saúde]");
			Console.WriteLine("4.[Pix]");
			int pagamentoMenu = int.Parse(Console.ReadLine());
			Console.Clear();
			
			//SWITCH CASE CRIADO PARA ARMAZENAR A ESCOLHA DE PAGAMENTO DO USUÁRIO:
			
			switch (pagamentoMenu)
			{
					
					//CASO O USUÁRIO ESCOLHA PAGAR COM CARTÃO:
					
				case 1:
					Console.WriteLine("Nome Completo do Titular:");
					string nomeDados = (Console.ReadLine());
					Console.WriteLine("");
					Console.WriteLine("Número do Cartão:");
					float cartaoDados = float.Parse(Console.ReadLine());
					Console.WriteLine("");
					Console.WriteLine("CPF do Titular:");
					float cpfDados = float.Parse(Console.ReadLine());
					Console.WriteLine("");
					Console.WriteLine("Data de Expiração:");
					Console.WriteLine("");
					Console.Write("Mês: ");
					int dataDados = int.Parse(Console.ReadLine());
					Console.WriteLine("");
					Console.Write("Ano: ");
					dataDados = int.Parse(Console.ReadLine());
					Console.WriteLine("");
					Console.WriteLine("Código de Segurança:");
					dataDados = int.Parse(Console.ReadLine());
					Console.Clear();
					Console.Write("Tudo certo {0}! Sua consulta foi agendada para o dia {1}.", nomePagamento, dataPagamento);
					break;
					
					//CASO O USUÁRIO ESCOLHA PAGAR COM O BOLETO BANCÁRIO:
					
				case 2:
					Console.Write("O boleto tem prazo de compensação de 1-2 dias úteis, o agendamento será feito quando o pagamento for aprovado!");
					break;
					
					//CASO O USUÁRIO ESCOLHA UTILIZAR SEU PLANO DE SAÚDE:
					
				case 3:
					Console.WriteLine("Selecione o seu plano abaixo:");
					Console.WriteLine("1.[Amil]");
					Console.WriteLine("2.[Bradesco Saúde]");
					Console.WriteLine("3.[Unimed]");
					Console.WriteLine("4.[Sul-América Saúde]");
					Console.WriteLine("5.[Porto Seguro Saúde]");
					Console.WriteLine("6.[Hapvida]");
					int PlanodeSaude = int.Parse(Console.ReadLine());
					
					switch (PlanodeSaude)
					{
						case 1:
							Console.WriteLine("Por favor, informe seu CPF abaixo:");
							cpfDados = float.Parse(Console.ReadLine());
							Console.Clear();
							Console.Write("Tudo certo {0}! Sua consulta foi agendada para o dia {1}.", nomePagamento, dataPagamento);
							break;
						case 2:
							Console.WriteLine("Por favor, informe seu CPF abaixo:");
							cpfDados = float.Parse(Console.ReadLine());
							Console.Clear();
							Console.Write("Tudo certo {0}! Sua consulta foi agendada para o dia {1}.", nomePagamento, dataPagamento);
							break;
						case 3:
							Console.WriteLine("Por favor, informe seu CPF abaixo:");
							cpfDados = float.Parse(Console.ReadLine());
							Console.Clear();
							Console.Write("Tudo certo {0}! Sua consulta foi agendada para o dia {1}.", nomePagamento, dataPagamento);
							break;
							
						case 4:
							Console.WriteLine("Por favor, informe seu CPF abaixo:");
							cpfDados = float.Parse(Console.ReadLine());
							Console.Clear();
							Console.Write("Tudo certo {0}! Sua consulta foi agendada para o dia {1}.", nomePagamento, dataPagamento);
							break;
							
						case 5:
							Console.WriteLine("Por favor, informe seu CPF abaixo:");
							cpfDados = float.Parse(Console.ReadLine());
							Console.Clear();
							Console.Write("Tudo certo {0}! Sua consulta foi agendada para o dia {1}.", nomePagamento, dataPagamento);
							break;
							
						case 6:
							Console.WriteLine("Por favor, informe seu CPF abaixo:");
							cpfDados = float.Parse(Console.ReadLine());
							Console.Clear();
							Console.Write("Tudo certo {0}! Sua consulta foi agendada para o dia {1}.", nomePagamento, dataPagamento);
							break;
					}
					
					break;
					
				case 4:
					Console.WriteLine("Chave PIX:");
					Console.WriteLine("SaudeBemEstar@gmail.com");
					Console.WriteLine("");
					Console.Write("O agendamento será feito quando o pagamento for aprovado!");
					break;
			}
			
			return a;
			
		}
		
		
	}
}