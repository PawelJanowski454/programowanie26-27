
using Tasksecond;

Lampa lampa = new Lampa(false);
Wentylator wentylator = new Wentylator(false);

Pilot pilot = new Pilot(lampa);

pilot.Wlacz();
pilot.Zwieksz();

Console.WriteLine("Test 1");
Console.WriteLine("Jasnosc lampy: " + lampa.Brightness + "%");

pilot.Wylacz();
pilot.Zwieksz();
pilot.Wlacz();

Console.WriteLine("Test 2");
Console.WriteLine("Jasnosc lampy: " + lampa.Brightness + "%");

pilot.WybierzUrzadzenie(wentylator);
pilot.Wlacz();
pilot.Zwieksz();
pilot.Zwieksz();
pilot.Zwieksz();

Console.WriteLine("Test 3");
Console.WriteLine("Bieg wentylatora: " + wentylator.Level);

pilot.WybierzUrzadzenie(lampa);
pilot.Zwieksz();

Console.WriteLine("Test 4");
Console.WriteLine("Jasnosc lampy: " + lampa.Brightness + "%");
