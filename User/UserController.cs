public class UserController
{
  public User CreateUser(UserInput input)
  {
    if (input.Name == string.Empty || input.Name.Length > 10)
    {
      throw new Exception("Invalid Name");
    }

    if (input.Age < 0 || input.Age > 100)
    {
      throw new Exception("Invalid Age");
    }

    return new User
    {
      Id = Guid.NewGuid().ToString(),
      Name = input.Name,
      Age = (int)input.Age,
    };
  }

  public User? GetUser(string id, List<User> users)
  {
    return users.FirstOrDefault(user => user.Id == id);
  }
}