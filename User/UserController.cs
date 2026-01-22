public class UserController
{
    public User CreateUser(UserInput input)
    {
        if (input.Name == string.Empty || input.Name.Length > 10)
        {
            throw new Exception("Invalid Name");
        }

        DateOnly? birthday = null;
        if (!string.IsNullOrEmpty(input.DateOfBirth))
        {
            birthday = DateOnly.Parse(input.DateOfBirth);
        }

        return new User()
        {
            Id = Guid.NewGuid().ToString(),
            Name = input.Name,
            DateOfBirth = birthday,
        };
    }

    public User? GetUser(string id, List<User> users)
    {
        return users.FirstOrDefault(user => user.Id == id);
    }
}
