string data = "JMENO=Karel;VEK=45;MESTO=Praha";

string[] casti = data.Split(';');


string jmeno = casti[0].Split('=')[1];
string vek = casti[1].Split('=')[1];
string mesto = casti[2].Split('=')[1];

Console.WriteLine(jmeno + " " + vek + " " + mesto);