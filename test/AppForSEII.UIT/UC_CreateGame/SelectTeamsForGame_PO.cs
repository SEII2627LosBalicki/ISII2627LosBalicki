using AppForSEII.UIT.Shared;
namespace AppForSEII.UIT.UC_CreateGame
{
    public class SelectTeamsForGame_PO : PageObject
    {
        // Where each element of the page is
        private By _inputCaptain = By.Id("inputCaptain");
        private By _selectSport = By.Id("selectSport");
        private By _buttonSearch = By.Id("buttonSearch");
        private By _tableOfTeams = By.Id("TableOfTeams");
        private By _noTeamsMessage = By.Id("noTeamsMessage");
        private By _invitedTeamsList = By.Id("InvitedTeamsList");
        private By _buttonCreateGame = By.Id("buttonCreateGame");
        private By _minTeamsWarning = By.Id("minTeamsWarning");

        public SelectTeamsForGame_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void FilterTeams(string captain, string sport)
        {
            
            // Wait until Blazor has activated the page (otherwise the click is lost)
            Thread.Sleep(1000);
            WaitForBeingVisible(_inputCaptain);

            _driver.FindElement(_inputCaptain).Clear();
            _driver.FindElement(_inputCaptain).SendKeys(captain);

            // Choose the sport in the drop-down list
            var selectSport = new SelectElement(_driver.FindElement(_selectSport));
            selectSport.SelectByText(sport);

            // Press Search
            _driver.FindElement(_buttonSearch).Click();
        }

        // TC1-TC3: check the rows of the table of teams
        public bool CheckListOfTeams(List<string[]> expectedTeams)
        {
            // Wait until the table has been updated with the expected number of rows
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
                wait.Until(d =>
                    d.FindElement(_tableOfTeams).FindElement(By.TagName("tbody"))
                    .FindElements(By.TagName("tr")).Count == expectedTeams.Count);
            }
            catch (WebDriverTimeoutException)
            {
                // If it never matches, CheckBodyTable will report the difference
            }
            return CheckBodyTable(expectedTeams, _tableOfTeams);
        }

        // TC4: read the "no teams" message
        public string GetNoTeamsMessage()
        {
            WaitForBeingVisible(_noTeamsMessage);
            return _driver.FindElement(_noTeamsMessage).Text;
        }

        // TC5, TC6: press the Invite button of a team
        public void InviteTeam(string teamName)
        {
            By buttonInvite = By.Id("teamToInvite_" + teamName);
            WaitForBeingClickable(buttonInvite);
            _driver.FindElement(buttonInvite).Click();
        }

        // TC6: how many teams are in the Invited Teams list
        public int GetNumberOfInvitedTeams()
        {
            WaitForBeingVisible(_invitedTeamsList);
            return _driver.FindElement(_invitedTeamsList).FindElements(By.TagName("li")).Count;
        }

        // TC5: is the Create Game button enabled?
        public bool IsCreateGameEnabled()
        {
            return _driver.FindElement(_buttonCreateGame).Enabled;
        }

        // TC5: read the "at least 2 teams" warning
        public string GetMinTeamsWarning()
        {
            WaitForBeingVisible(_minTeamsWarning);
            return _driver.FindElement(_minTeamsWarning).Text;
        }

        // TC6: press Create Game
        public void PressCreateGame()
        {
            WaitForBeingClickable(_buttonCreateGame);
            _driver.FindElement(_buttonCreateGame).Click();
        }
    }
}