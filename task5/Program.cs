// Creating my date of birth
DateTime dob = new DateTime(2006,04,19,23,05,02);
 
 //Creating the current Date time
 
 DateTimeOffset Current =  DateTimeOffset.Now;

 
 TimeSpan ageSpan = Current -dob;
double ageInYear = ageSpan.TotalDays/365.24219;
int age = Convert.ToInt32(ageInYear);


Console.WriteLine($"Date of Birth:{dob}");
Console.WriteLine($"Current date and time:{Current}");
Console.WriteLine($"Current age:{age}");



DateTime addeddays = dob.AddDays(10);
Console.WriteLine($"Added days in birth date:{addeddays}");
