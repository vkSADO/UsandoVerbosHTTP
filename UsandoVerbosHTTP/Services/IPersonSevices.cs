using UsandoVerbosHTTP.Model;

namespace UsandoVerbosHTTP.Services
{
    public interface IPersonSevices
    {
        Person Create(Person person); 
        Person FindById(long id);
        List<Person> FindAll();
        Person Update(Person person);
        void Delete(long id);

    }
}
