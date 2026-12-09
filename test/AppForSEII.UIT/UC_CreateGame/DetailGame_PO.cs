using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateGame
{
    public class DetailGame_PO : PageObject
    {
        // Where each element of the page is
        private By _gameName = By.Id("GameName");
        private By _gameSport = By.Id("GameSport");
        private By _gamePlace = By.Id("GamePlace");
        private By _gameDescription = By.Id("GameDescription");
        private By _invitedTeams = By.Id("InvitedTeams");
        private By _totalTeams = By.Id("TotalTeams");
        private By _error = By.Id("error");

        public DetailGame_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // TC7: read the data of the game
        public string GetGameName()
        {
            WaitForBeingVisible(_gameName);
            return _driver.FindElement(_gameName).Text;
        }

        public string GetGameSport() => _driver.FindElement(_gameSport).Text;
        public string GetGamePlace() => _driver.FindElement(_gamePlace).Text;
        public string GetGameDescription() => _driver.FindElement(_gameDescription).Text;
        public string GetTotalTeams() => _driver.FindElement(_totalTeams).Text;

        // TC7: check the rows of the table of invited teams
        public bool CheckInvitedTeams(List<string[]> expectedTeams)
        {
            return CheckBodyTable(expectedTeams, _invitedTeams);
        }

        // TC8: read the error message
        public string GetErrorMessage()
        {
            WaitForBeingVisible(_error);
            return _driver.FindElement(_error).Text;
        }
    }
}