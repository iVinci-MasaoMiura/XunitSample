public class CreateUserTests
{
    [Fact(DisplayName = "ユーザー情報全入力")]
    public void CreateUser_Success()
    {
        #region Arrange
        var userController = new UserController();
        var userInput = new UserInput()
        {
            Name = "テスト太郎",
            DateOfBirth = "2000-01-01",
        };
        var expectedBirthday = DateOnly.Parse(userInput.DateOfBirth);
        #endregion

        #region Act
        var result = userController.CreateUser(userInput);
        #endregion

        #region Assert
        Assert.IsType<User>(result);
        Assert.NotEmpty(result.Id);
        Assert.Equal(userInput.Name, result.Name);
        Assert.Equivalent(expectedBirthday, result.DateOfBirth);
        #endregion
    }

    [Theory(DisplayName = "ユーザー名長境界値")]
    [MemberData(nameof(CreateUserCases.NameLengthValidCases), MemberType = typeof(CreateUserCases))]
    public void CreateUser_NameLengthValid(CreateUserCases.TestData testData)
    {
        #region Arrange
        var userController = new UserController();
        var expectedBirthday = DateOnly.Parse(testData.UserInput.DateOfBirth!);
        #endregion

        #region Act
        var result = userController.CreateUser(testData.UserInput);
        #endregion

        #region Assert
        Assert.IsType<User>(result);
        Assert.NotEmpty(result.Id);
        Assert.Equal(testData.UserInput.Name, result.Name);
        Assert.Equivalent(expectedBirthday, result.DateOfBirth);
        #endregion
    }

    [Theory(DisplayName = "ユーザー名長不正")]
    [MemberData(nameof(CreateUserCases.NameLengthInvalidCases), MemberType = typeof(CreateUserCases))]
    public void CreateUser_NameLengthInvalid(CreateUserCases.TestData testData)
    {
        #region Arrange
        var userController = new UserController();
        #endregion

        #region Act
        var exception = Assert.Throws<Exception>(() => userController.CreateUser(testData.UserInput));
        #endregion

        #region Assert
        Assert.Equal("Invalid Name", exception.Message);
        #endregion
    }

    [Fact(DisplayName = "誕生日がnull")]
    public void CreateUser_BirthdayNull()
    {
        #region Arrange
        var userController = new UserController();
        var userInput = new UserInput()
        {
            Name = "テスト太郎",
            DateOfBirth = null,
        };
        #endregion

        #region Act
        var result = userController.CreateUser(userInput);
        #endregion

        #region Assert
        Assert.IsType<User>(result);
        Assert.NotEmpty(result.Id);
        Assert.Equal(userInput.Name, result.Name);
        Assert.Null(result.DateOfBirth);
        #endregion
    }

    [Fact(DisplayName = "誕生日が空文字")]
    public void CreateUser_BirthdayEmpty()
    {
        #region Arrange
        var userController = new UserController();
        var userInput = new UserInput()
        {
            Name = "テスト太郎",
            DateOfBirth = string.Empty,
        };
        #endregion

        #region Act
        var result = userController.CreateUser(userInput);
        #endregion

        #region Assert
        Assert.IsType<User>(result);
        Assert.NotEmpty(result.Id);
        Assert.Equal(userInput.Name, result.Name);
        Assert.Null(result.DateOfBirth);
        #endregion
    }

    [Theory(DisplayName = "誕生日不正")]
    [MemberData(nameof(CreateUserCases.BirthdayInvalidCases), MemberType = typeof(CreateUserCases))]
    public void CreateUser_BirthdayInvalid(CreateUserCases.TestData testData)
    {
        #region Arrange
        var userController = new UserController();
        #endregion

        #region Act
        var exception = Assert.Throws<FormatException>(() => userController.CreateUser(testData.UserInput));
        #endregion

        #region Assert
        Assert.Equal(
          $"String '{testData.UserInput.DateOfBirth}' was not recognized as a valid DateOnly.",
          exception.Message
        );
        #endregion
    }
}
