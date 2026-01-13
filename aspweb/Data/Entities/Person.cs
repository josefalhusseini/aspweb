namespace aspweb.Data.Entities
{
    public class Person
    {
        public int PersonID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        //snippet för konstruktor med inparametrar är ctrl + . då
        public Person(int personID, string name, string email)
        {
            PersonID = personID;
            Name = name;
            Email = email;
        }
    }
}
