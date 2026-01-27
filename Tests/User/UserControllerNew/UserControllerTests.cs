public class UserControllerTests
{
    public class CreateUserTests
    {
        UserController userController = new();
        UserInput userInput = new()
        {
            Name = "テスト太郎",
            DateOfBirth = "2000-01-01",
        };

        [Fact(DisplayName = "ユーザー情報全入力")]
        public void Success()
        {
            var result = userController.CreateUser(userInput);

            #region Assert
            Assert.IsType<User>(result);
            Assert.NotEmpty(result.Id);
            Assert.Equal(userInput.Name, result.Name);
            Assert.Equivalent(DateOnly.Parse(userInput.DateOfBirth!), result.DateOfBirth);
            #endregion
        }

        [Theory(DisplayName = "ユーザー名長境界値")]
        [InlineData("あ")]
        [InlineData("あいうえおかきくけこ")]
        public void NameLengthValid(string name)
        {
            userInput.Name = name;

            var result = userController.CreateUser(userInput);

            Assert.IsType<User>(result);
            Assert.NotEmpty(result.Id);
            Assert.Equal(userInput.Name, result.Name);
            Assert.Equivalent(DateOnly.Parse(userInput.DateOfBirth!), result.DateOfBirth);
        }

        [Theory(DisplayName = "ユーザー名長不正")]
        [InlineData("")]
        [InlineData("あいうえおかきくけこさ")]
        public void NameLengthInvalid(string name)
        {
            userInput.Name = name;

            var exception = Assert.Throws<Exception>(() => userController.CreateUser(userInput));

            Assert.Equal("Invalid Name", exception.Message);
        }

        [Theory(DisplayName = "誕生日未入力")]
        [InlineData(null)]
        [InlineData("")]
        public void DateObBrithEmpty(string? dateOfBirth)
        {
            userInput.DateOfBirth = dateOfBirth;

            var result = userController.CreateUser(userInput);

            Assert.IsType<User>(result);
            Assert.NotEmpty(result.Id);
            Assert.Equal(userInput.Name, result.Name);
            Assert.Null(result.DateOfBirth);
        }

        [Theory(DisplayName = "誕生日不正")]
        [InlineData("2020-13-01")]
        [InlineData("2020-01-32")]
        public void DateObBrithInvalid(string dateOfBirth)
        {
            userInput.DateOfBirth = dateOfBirth;

            var exception = Assert.Throws<FormatException>(() => userController.CreateUser(userInput));

            Assert.Equal(
             $"String '{userInput.DateOfBirth}' was not recognized as a valid DateOnly.",
             exception.Message
           );
        }
    }

    public class GetUserTests
    {
        UserController userController = new();
        List<User> users = new()
        {
            new() { Id = "1", Name = "テスト太郎1" },
            new() { Id = "2", Name = "テスト太郎2" },
        };

        [Fact(DisplayName = "ユーザー取得あり")]
        public void GetExistUser()
        {
            var id = "1";

            var result = userController.GetUser(id, users);

            Assert.Equivalent(users[0], result);
        }

        [Fact(DisplayName = "ユーザー取得なし")]
        public void GetNull()
        {
            var id = "9999";

            var result = userController.GetUser(id, users);

            Assert.Null(result);
        }
    }
}
