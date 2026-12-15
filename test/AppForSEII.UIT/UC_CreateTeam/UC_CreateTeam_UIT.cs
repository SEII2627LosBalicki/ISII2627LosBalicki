using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateTeam
{
    public class UC_CreateTeam_UIT : UC_UIT
    {
        // Data of the tests (the captain is Troy Bolton, who is not interested in any sport)
        private const string captainEmail = "troybolton@gmail.com";
        private const string password = "Password1234%";
        private const string football = "Football";
        private const string padel = "Padel";
        private const string invitedUser = "Kryzstof"; // Seed: interested in Padel
        private const string invitationMessage = "Join our team, please";
        private const string nameLengthError = "The field Name must be a string with a minimum length of 4 and a maximum length of 9.";

        private ListUsersForTeam_PO listUsers;
        private CreateTeam_PO createTeam;
        private DetailTeam_PO detailTeam;

        public UC_CreateTeam_UIT(ITestOutputHelper output) : base(output)
        {
            listUsers = new ListUsersForTeam_PO(_driver, _output);
            createTeam = new CreateTeam_PO(_driver, _output);
            detailTeam = new DetailTeam_PO(_driver, _output);
        }

        // The name of a team must be unique and have between 4 and 9 chars: "T" + hour, minute, second = 7 chars
        private static string NewTeamName() => "T" + DateTime.Now.ToString("HHmmss");

        // PRE-CONDITION : the user is logged in and opens the Select Teammates page (STEPS 1-2)
        private void InitialStepsForCreateTeam()
        {
            Perform_login(captainEmail, password);
            // wait until the login has finished
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                .Until(d => !d.Url.Contains("Account/Login"));
            _driver.Navigate().GoToUrl(_URI + "teams/listusersforteams");
        }

        // STEPS 2-3: filter by sport, select one teammate and confirm. We arrive at the Create Team page
        private void SelectTeammateAndGoToCreateTeam(string sport, string userName)
        {
            InitialStepsForCreateTeam();
            listUsers.FilterUsers(sport, "", "");
            listUsers.AddUser(userName);
            listUsers.PressConfirm();
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC1_BasicFlow()
        {
            //Arrange
            var teamName = NewTeamName();

            //Act
            SelectTeammateAndGoToCreateTeam(padel, invitedUser);
            createTeam.FillTeamData(teamName, "10", "18", "40", padel, "Team created by a Selenium test");
            createTeam.SetInvitationMessage(invitedUser, invitationMessage);
            createTeam.PressConfirm();

            //Assert: the Detail page shows the new team (STEPS 7)
            Assert.True(detailTeam.CheckTeamDetail(teamName, padel, "Troy Bolton", "18 - 40", "1"),
                "Error: the details of the team are not as expected");
            Assert.True(detailTeam.CheckInvitedPlayer(invitedUser, invitationMessage),
                "Error: the invited player is not as expected");
        }

        // Data-driven test (seminar: InlineData): users that must be shown, and one that must not be shown
        [Theory]
        [InlineData(football, "Carlos", "Isi", "Kryzstof")]
        [InlineData(padel, "Kryzstof", "Isi", "Carlos")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC2_AF2_FilterBySport(string sport, string shown1, string shown2, string notShown)
        {
            //Act
            InitialStepsForCreateTeam();
            listUsers.FilterUsers(sport, "", "");

            //Assert
            Assert.True(listUsers.CheckUserIsShown(shown1), $"Error: {shown1} should be shown");
            Assert.True(listUsers.CheckUserIsShown(shown2), $"Error: {shown2} should be shown");
            Assert.False(listUsers.CheckUserIsShown(notShown), $"Error: {notShown} should not be shown");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC3_AF1_NoUsersFound()
        {
            //Act: nobody is 99 years old or older
            InitialStepsForCreateTeam();
            listUsers.FilterUsers(football, "99", "");

            //Assert
            Assert.True(listUsers.CheckMessageIsShown("No users found."));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC4_AF2_MinAgeGreaterThanMaxAge()
        {
            //Act
            InitialStepsForCreateTeam();
            listUsers.FilterUsers(football, "50", "20");

            //Assert
            Assert.True(listUsers.CheckMessageIsShown("Min age must be lower than max age."));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC5_ConfirmWithoutTeammates()
        {
            //Act: we press Confirm without selecting any teammate
            InitialStepsForCreateTeam();
            listUsers.FilterUsers(football, "", "");
            listUsers.PressConfirm();

            //Assert
            Assert.True(listUsers.CheckMessageIsShown("Select at least one teammate."));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC6_AF4_TooFewPlayersForTheSport()
        {
            //Act: Football needs 22 players, and we invite only one
            SelectTeammateAndGoToCreateTeam(football, "Isi");
            createTeam.FillTeamData(NewTeamName(), "30", "18", "40", football, "");
            createTeam.SetInvitationMessage("Isi", invitationMessage);
            createTeam.PressConfirm();

            //Assert: the error is shown and the user may return to step 2
            Assert.True(createTeam.CheckMessageIsShown("Less members than the MinimumNumberOfPlayers (22)"));
            Assert.True(createTeam.CheckSelectMoreTeammatesIsShown());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC7_AF5_TeamNameAlreadyExists()
        {
            // Act: Wildcats is a team of the seed data
            SelectTeammateAndGoToCreateTeam(padel, invitedUser);
            createTeam.FillTeamData("Wildcats", "10", "18", "40", padel, "");
            createTeam.SetInvitationMessage(invitedUser, invitationMessage);
            createTeam.PressConfirm();

            // Assert
            Assert.True(createTeam.CheckMessageIsShown("Name can not be repeated"));
        }

        // Data-driven test (seminar: InlineData). The messages are the default ones of the validation of .NET
        [Theory]
        [InlineData("", "10", "18", "40", "The Name field is required.")]
        [InlineData("abc", "10", "18", "40", nameLengthError)]
        [InlineData("Abcdefghij", "10", "18", "40", nameLengthError)]
        [InlineData("Valid1", "1", "18", "40", "The field MaxMembers must be between 2 and 100.")]
        [InlineData("Valid1", "10", "2", "40", "The field MinAge must be between 3 and 100.")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC8_AF3_InvalidData(string name, string maxMembers, string minAge, string maxAge, string expectedError)
        {
            // Act
            SelectTeammateAndGoToCreateTeam(padel, invitedUser);
            createTeam.FillTeamData(name, maxMembers, minAge, maxAge, padel, "");
            createTeam.SetInvitationMessage(invitedUser, invitationMessage);
            createTeam.PressConfirm();

            // Assert
            Assert.True(createTeam.CheckMessageIsShown(expectedError), $"Error: the message '{expectedError}' is not shown");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC9_AF3_InvitationMessageTooShort()
        {
            //Act
            SelectTeammateAndGoToCreateTeam(padel, invitedUser);
            createTeam.FillTeamData(NewTeamName(), "10", "18", "40", padel, "");
            createTeam.SetInvitationMessage(invitedUser, "ab");
            createTeam.PressConfirm();

            // Assert
            Assert.True(createTeam.CheckMessageIsShown("The invitation message for Kryzstof needs at least 3 characters."));
        }


        // EXAM
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CreateTeam_TC_EXAM()
        {            
            // Arrange
            var mensaje = "Hi, come and join my team!";

            // Act
            InitialStepsForCreateTeam();
            listUsers.FilterUsers("All", "18", "40");
            listUsers.AddUser("Kryzstof");
            listUsers.AddUser("Troy");
            listUsers.AddUser("Carlos");
            listUsers.PressConfirm();

            createTeam.FillTeamData("Wildcats", "10", "18", "40", "Padel", "Exam test team");
            createTeam.SetInvitationMessage("Kryzstof", mensaje);
            createTeam.SetInvitationMessage("Troy", mensaje);
            createTeam.SetInvitationMessage("Carlos", mensaje);
            createTeam.PressConfirm();

            // Assert 
            Assert.True(createTeam.CheckMessageIsShown("Name can not be repeated"));
        }
    }
}