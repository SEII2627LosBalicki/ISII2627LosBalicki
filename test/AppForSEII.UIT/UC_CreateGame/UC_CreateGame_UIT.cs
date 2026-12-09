using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateGame
{
    public class UC_CreateGame_UIT : UC_UIT
    {
        private SelectTeamsForGame_PO selectTeamsPO;

        public UC_CreateGame_UIT(ITestOutputHelper output) : base(output)
        {
            selectTeamsPO = new SelectTeamsForGame_PO(_driver, _output);
        }

        // Precondition: the user is logged in and opens the Select Teams page
        private void InitialStepsForSelectTeams()
        {
            Perform_login("tucalvitofavorito@gmail.com", "Password1234%");
            // wait until the login has finished
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                .Until(d => !d.Url.Contains("Account/Login"));
            _driver.Navigate().GoToUrl(_URI + "games/listteamsforgame");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC1_BasicFlow_NoFilters()
        {
            // Arrange
            var expectedTeams = new List<string[]> {
                new string[] { "ColoColo", "Carlos Kirk", "Football", "1", "18 - 50" },
                new string[] { "SanMarino", "Isi Palazón", "Padel", "0", "16 - 85" },
                new string[] { "Wildcats", "Troy Bolton", "Football", "0", "18 - 40" },
            };

            // Act
            InitialStepsForSelectTeams();

            // Assert
            Assert.True(selectTeamsPO.CheckListOfTeams(expectedTeams));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC2_AF2_FilterByCaptain()
        {
            // Arrange
            var expectedTeams = new List<string[]> {
                new string[] { "ColoColo", "Carlos Kirk", "Football", "1", "18 - 50" },
            };

            // Act
            InitialStepsForSelectTeams();
            selectTeamsPO.FilterTeams("Carlos", "All Sports");

            // Assert
            Assert.True(selectTeamsPO.CheckListOfTeams(expectedTeams));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC3_AF2_FilterBySport()
        {
            // Arrange
            var expectedTeams = new List<string[]> {
                new string[] { "SanMarino", "Isi Palazón", "Padel", "0", "16 - 85" },
            };

            // Act
            InitialStepsForSelectTeams();
            selectTeamsPO.FilterTeams("", "Padel");

            // Assert
            Assert.True(selectTeamsPO.CheckListOfTeams(expectedTeams));
        }
    }
}