public class CreateUserTests
{
  [Fact(DisplayName = "ユーザー作成成功")]
  public void CreateUser_Success()
  {
    #region Arrange
    var userController = new UserController();
    var userInput = new UserInput()
    {
      Name = "テスト太郎",
      Age = 18,
    };
    #endregion

    #region Act
    var user = userController.CreateUser(userInput);
    #endregion

    #region Assert
    Assert.NotEmpty(user.Id);
    Assert.Equal(userInput.Name, user.Name);
    Assert.Equal(userInput.Age, user.Age);
    #endregion
  }

  [Fact(DisplayName = "名前長エラー")]
  public void CreateUser_Error_Name()
  {
    #region Arrange
    var userController = new UserController();
    var userInput = new UserInput()
    {
      Name = "あいうえおかきくけこさ",
      Age = 18,
    };
    #endregion

    #region Act
    var exception = Assert.Throws<Exception>(() => userController.CreateUser(userInput));
    #endregion

    #region Assert
    Assert.Equal("Invalid Name", exception.Message);
    #endregion
  }

  [Theory(DisplayName = "年齢境界値テスト")]
  [MemberData(nameof(CreateUserCases.CreateUserAgeValidCases), MemberType = typeof(CreateUserCases))]
  public void CreateUser_CreateUserAgeValidCases(CreateUserCases.TestData testData)
  {
    #region Arrange
    var userController = new UserController();
    #endregion

    #region Act
    var user = userController.CreateUser(testData.UserInput);
    #endregion

    #region Assert
    Assert.NotEmpty(user.Id);
    Assert.Equal(testData.UserInput.Name, user.Name);
    Assert.Equal(testData.UserInput.Age, user.Age);
    #endregion
  }

  [Theory(DisplayName = "年齢境界値エラーテスト")]
  [MemberData(nameof(CreateUserCases.CreateUserAgeInvalidCases), MemberType = typeof(CreateUserCases))]
  public void CreateUser_CreateUserAgeInalidCases(CreateUserCases.TestData testData)
  {
    #region Arrange
    var userController = new UserController();
    #endregion

    #region Act
    var exception = Assert.Throws<Exception>(() => userController.CreateUser(testData.UserInput));
    #endregion

    #region Assert
    Assert.Equal("Invalid Age", exception.Message);
    #endregion
  }
}