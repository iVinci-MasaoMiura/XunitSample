public static class CreateUserCases
{
    public sealed record TestData
    {
        public string Title;

        public required UserInput UserInput;
    }

    public static TheoryData<TestData> NameLengthValidCases = new()
    {
        new TestData() {
            Title = "名前が1文字",
            UserInput = new () {
                Name = "あ",
                DateOfBirth = "2000-01-01",
            }
        },
        new TestData() {
            Title = "名前が10文字",
            UserInput = new () {
                Name = "あいうえおかきくけこ",
                DateOfBirth = "2000-01-01",
            }
        }
    };

    public static TheoryData<TestData> NameLengthInvalidCases = new()
    {
        new TestData() {
            Title = "名前が0文字",
            UserInput = new () {
                Name = string.Empty,
                DateOfBirth = "2000-01-01",
        }
        },
        new TestData() {
            Title = "名前が11文字",
            UserInput = new () {
                Name = "あいうえおかきくけこさ",
                DateOfBirth = "2000-01-01",
            }
        }
    };

    public static TheoryData<TestData> BirthdayInvalidCases = new()
    {
        new TestData() {
            Title = "誕生日の月が不正",
            UserInput = new () {
                Name = "テスト太郎",
                DateOfBirth = "2020-13-01",
            }
        },
        new TestData() {
            Title = "誕生日の日が不正",
            UserInput = new () {
                Name = "テスト太郎",
                DateOfBirth = "2020-01-32",
            }
        }
    };
}
