using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateGame
{
    public class UC_CreateGame_UIT : UC_UIT
    {
        private SelectTeamsForGame_PO selectTeamsPO;
        private DetailGame_PO detailGamePO;
        private CreateGame_PO createGamePO;

        public UC_CreateGame_UIT(ITestOutputHelper output) : base(output)
        {
            selectTeamsPO = new SelectTeamsForGame_PO(_driver, _output);
            detailGamePO = new DetailGame_PO(_driver, _output);
            createGamePO = new CreateGame_PO(_driver, _output);
        }

        // Precondition: the user is logged in and opens the Select Teams page
        private void InitialStepsForSelectTeams(string email = "tucalvitofavorito@gmail.com")
        {
            Perform_login(email, "Password1234%");
            // wait until the login has finished
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                .Until(d => !d.Url.Contains("Account/Login"));
            _driver.Navigate().GoToUrl(_URI + "games/listteamsforgame");
        }

        // Precondition: the user is logged in and opens the Detail page of a game
        private void InitialStepsForDetailGame(int gameId)
        {
            Perform_login("tucalvitofavorito@gmail.com", "Password1234%");
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                .Until(d => !d.Url.Contains("Account/Login"));
            _driver.Navigate().GoToUrl(_URI + "games/detailgame?GameID=" + gameId);
            // Wait until Blazor has activated the page
            Thread.Sleep(1000);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC1_BasicFlow_NoFilters()
        {
            // Arrange
            var expectedTeams = new List<string[]> {
                new string[] { "ColoColo", "Carlos Kirk", "Football", "1", "18 - 50" },
                new string[] { "SanMarino", "Isi Palazón", "Padel", "0", "16 - 85" },
                new string[] { "T121143", "Troy Bolton", "Padel", "0", "18 - 40" },
                new string[] { "T124427", "Troy Bolton", "Padel", "0", "18 - 40" },
                new string[] { "T124707", "Troy Bolton", "Padel", "0", "18 - 40" },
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
                new string[] { "T121143", "Troy Bolton", "Padel", "0", "18 - 40" },
                new string[] { "T124427", "Troy Bolton", "Padel", "0", "18 - 40" },
                new string[] { "T124707", "Troy Bolton", "Padel", "0", "18 - 40" },
            };

            // Act
            InitialStepsForSelectTeams();
            selectTeamsPO.FilterTeams("", "Padel");

            // Assert
            Assert.True(selectTeamsPO.CheckListOfTeams(expectedTeams));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC4_AF1_NoTeamsFound()
        {
            // Arrange
            var expectedMessage = "No teams found matching your search criteria.";

            // Act
            InitialStepsForSelectTeams();
            selectTeamsPO.FilterTeams("Homer", "All Sports");

            // Assert
            Assert.Equal(expectedMessage, selectTeamsPO.GetNoTeamsMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC5_LessThanTwoTeams()
        {
            // Arrange
            var expectedWarning = "You must invite at least 2 teams to create a game.";

            // Act
            InitialStepsForSelectTeams();
            selectTeamsPO.FilterTeams("", "All Sports");
            selectTeamsPO.InviteTeam("ColoColo");

            // Assert
            Assert.False(selectTeamsPO.IsCreateGameEnabled());
            Assert.Equal(expectedWarning, selectTeamsPO.GetMinTeamsWarning());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC6_BasicFlow_InviteTwoTeams()
        {
            // Act
            InitialStepsForSelectTeams();
            selectTeamsPO.FilterTeams("", "All Sports");
            selectTeamsPO.InviteTeam("ColoColo");
            selectTeamsPO.InviteTeam("Wildcats");

            // Assert
            Assert.Equal(2, selectTeamsPO.GetNumberOfInvitedTeams());
            Assert.True(selectTeamsPO.IsCreateGameEnabled());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC7_Detail_BasicFlow()
        {
            // Arrange
            var expectedTeams = new List<string[]> {
                new string[] { "ColoColo", "Carlos Kirk", "Football" },
            };

            // Act
            InitialStepsForDetailGame(1);

            // Assert
            Assert.Equal("Soccer Match 1", detailGamePO.GetGameName());
            Assert.Equal("Football", detailGamePO.GetGameSport());
            Assert.Equal("Estadio Vallecas", detailGamePO.GetGamePlace());
            Assert.Equal("Partido amistoso inicial", detailGamePO.GetGameDescription());
            Assert.Equal("1", detailGamePO.GetTotalTeams());
            Assert.True(detailGamePO.CheckInvitedTeams(expectedTeams));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC8_Detail_GameDoesNotExist()
        {
            // Arrange
            var expectedError = "Error! There is not a game with ID=999.";

            // Act
            InitialStepsForDetailGame(999);

            // Assert
            Assert.Equal(expectedError, detailGamePO.GetErrorMessage());
        }

        // Steps shared by TC9 and TC10: invite 2 teams, go to the Create page and fill in the form
        private void InitialStepsForCreateGame(string gameName, string email = "troybolton@gmail.com")
        {
            InitialStepsForSelectTeams(email);
            selectTeamsPO.FilterTeams("", "All Sports");
            selectTeamsPO.InviteTeam("ColoColo");
            selectTeamsPO.InviteTeam("Wildcats");
            selectTeamsPO.PressCreateGame();

            createGamePO.FillInGameData(gameName, "Estadio Central", "Friendly game");
            createGamePO.FillInMessage("ColoColo", "Welcome to our friendly game");
            createGamePO.FillInMessage("Wildcats", "Welcome to our friendly game");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC9_Create_BasicFlow()
        {
            // Arrange: a new name each time, because the name of a game must be unique
            var gameName = "Game" + DateTime.Now.ToString("HHmmss");

            // Act
            InitialStepsForCreateGame(gameName);
            createGamePO.ConfirmCreateGame();

            // Assert: we are in the Detail page of the new game
            Assert.Equal(gameName, detailGamePO.GetGameName());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC10_Create_NameAlreadyExists()
        {
            // Arrange
            var expectedError = "Error! Game with this name already exists.";

            // Act
            InitialStepsForCreateGame("Soccer Match 1");
            createGamePO.ConfirmCreateGame();

            // Assert
            Assert.Equal(expectedError, createGamePO.GetErrorMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC11_Create_UserIsNotCaptain()
        {
            // Arrange
            var gameName = "Game" + DateTime.Now.ToString("HHmmss");
            var expectedError = "Error! User is not the captain of any invited team.";

            // Act: Isi Palazón is not the captain of ColoColo nor Wildcats
            InitialStepsForCreateGame(gameName, "tucalvitofavorito@gmail.com");
            createGamePO.ConfirmCreateGame();

            // Assert
            Assert.Equal(expectedError, createGamePO.GetErrorMessage());
        }

        // EXAM

        private void InitialStepsForCreateGame_EXAM(string gameName, string email = "tucalvitofavorito@gmail.com")
        {
            InitialStepsForSelectTeams(email);
            selectTeamsPO.FilterTeams("Troy", "All Sports");            
            selectTeamsPO.InviteTeam("Wildcats");
            selectTeamsPO.FilterTeams("Carlos", "All Sports");
            selectTeamsPO.InviteTeam("ColoColo");
            selectTeamsPO.PressCreateGame();

            createGamePO.FillInGameData(gameName, "Estadio Central", "Friendly game");
            createGamePO.FillInMessage("ColoColo", "Welcome to our friendly game");
            createGamePO.FillInMessage("Wildcats", "Welcome to our friendly game");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateGame_TC_EXAM_UserIsNotCaptain()
        {
            // Arrange
            var gameName = "Game" + DateTime.Now.ToString("HHmmss");
            var expectedError = "Error! User is not the captain of any invited team.";

            // Act 
            InitialStepsForCreateGame_EXAM(gameName);
            createGamePO.ConfirmCreateGame();

            // Assert
            Assert.Equal(expectedError, createGamePO.GetErrorMessage());
        }

        
    }
}