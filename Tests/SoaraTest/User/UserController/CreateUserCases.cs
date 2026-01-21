public static class CreateUserCases
{
  public sealed record TestData
  {
    public string Title;

    public required UserInput UserInput;
  }

  public static TheoryData<TestData> CreateUserAgeValidCases = new()
  {
    new TestData() {
      Title = "年齢が0歳",
      UserInput = new () {
        Name = "テスト太郎",
        Age = 0,
      }
    },
    new TestData() {
      Title = "年齢が100歳",
      UserInput = new () {
        Name = "テスト太郎",
        Age = 100,
      }
    }
};

  public static TheoryData<TestData> CreateUserAgeInvalidCases = new()
  {
    new TestData()
    {
      Title = "年齢が-1歳",
      UserInput = new () {
        Name = "テスト太郎",
        Age = -1,
      }
    },
    new TestData()
    {
      Title = "年齢が101歳",
      UserInput = new () {
        Name = "テスト太郎",
        Age = -101,
      }
    }
  };
}