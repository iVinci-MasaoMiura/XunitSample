public class GetUserTests
{
    [Fact(DisplayName = "ユーザー取得あり")]
    public void GetUserTest_ExistUser()
    {
        #region Arrange
        var userController = new UserController();
        var users = new List<User>()
        {
            new() { Id = "1", Name = "テスト太郎1" },
            new() { Id = "2", Name = "テスト太郎2" },
        };
        #endregion

        #region Act
        var result = userController.GetUser("1", users);
        #endregion

        #region Assert
        Assert.Equivalent(users[0], result);
        #endregion
    }

    [Fact(DisplayName = "ユーザー取得なし")]
    public void GetUserTest_NotExistUser()
    {
        #region Arrange
        var userController = new UserController();
        var id = "9999";
        var users = new List<User>()
        {
            new() { Id = "1", Name = "テスト太郎1" },
            new() { Id = "2", Name = "テスト太郎2" }
        };
        #endregion

        #region Act
        var result = userController.GetUser(id, users);
        #endregion

        #region Assert
        Assert.Null(result);
        #endregion
    }
}
