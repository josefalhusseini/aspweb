using aspweb.Data.Entities;

namespace aspweb.Data.Repos
{
    public class PersonRepo
    {

        public Person GetPerson(int id)
        {
            //här går man i vanliga fall mot en databas men vi hårdkodar lite ddata


            var list = new List<Person>()
            {

                new Person(1, "Lisa", "lisa@gmail.com"),
                new Person(2, "Olle", "olle@gmail.com"),
                new Person(3, "Kalle", "kalle@gmail.com")


            };

            return list.SingleOrDefault(p => p.PersonID == id);
        }

        public void AddPerson(Person person)
        {
            //kod för att lägga till en person i databasen


        }
    }
}
