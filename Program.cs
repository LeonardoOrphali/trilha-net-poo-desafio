using DesafioPOO.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone
Smartphone sm1 = new Nokia("11 930058-2492", "Nokia-A1", "993", 4);

Smartphone sm2 = new Iphone("13 940383-4444", "Iphone 12", "922", 6);


sm1.Ligar();
sm1.ReceberLigacao();
sm1.InstalarAplicativo("Ifood");

sm2.Ligar();
sm2.ReceberLigacao();
sm2.InstalarAplicativo("Nubank");
