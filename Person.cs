namespace Ado.Net_SQLite_Example
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }


        public Person(string name, int age)
        {
          //  Id = id;
            Name = name;
            Age = age;
        }

        public Person() { }

       
    }
}