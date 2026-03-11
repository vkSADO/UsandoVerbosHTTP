using UsandoVerbosHTTP.Model;

namespace UsandoVerbosHTTP.Services.Impl
{
    public class PersonServicesImpl : IPersonSevices
    {
        public Person Create(Person person)
        {
            person.id =  new Random().Next(1,1000);
            return person;
        }

        public void Delete(long id)
        {
            // Logica de deleção no banco!
        }

        public List<Person> FindAll()
        {
             return MockData(10); // simura um retorno o banco com 10 pessoas
 
        }

        public Person FindById(long id) 
        {
            var person = MockPerson();
            person.id = id;
            return person;
        }

        public Person Update(Person person)
        {
           
            return person;
        }


        //Mok Person - criar pessoas!
        public Person MockPerson()
        {
            return new Person
            {
                id = new Random().Next(1, 1000),
                firstName = "Theofilopedes",
                lastName = "Mamaquias",
                address = "Casa do caralho, 157",
                gender = "Female"

            };
        }

        //Mok que simula pessoa cadastradas em um banco!
        public List<Person> MockData(int quat)
        {
            List<Person> people = new List<Person>();
            for(int i = 0; i < quat; i++)
            {
                people.Add(MockPerson());
            }
            return people;
        }
    }
}
