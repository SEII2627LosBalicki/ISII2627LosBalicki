using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateTeam
{
    public class DetailTeam_PO : PageObject
    {
        public DetailTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // STEP 7: check the details of the team created
        public bool CheckTeamDetail(string name, string sport, string captain, string ages, string totalPlayers)
        {
            // TotalPlayers only exists in the Detail page
            WaitForBeingVisible(By.Id("TotalPlayers"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("TeamName")).Text.Contains(name);
            result = result && _driver.FindElement(By.Id("TeamSport")).Text.Contains(sport);
            result = result && _driver.FindElement(By.Id("TeamCaptain")).Text.Contains(captain);
            result = result && _driver.FindElement(By.Id("TeamAges")).Text.Contains(ages);
            result = result && _driver.FindElement(By.Id("TotalPlayers")).Text.Contains(totalPlayers);
            return result;
        }

        // STEP 7: check the details of one invited player
        public bool CheckInvitedPlayer(string name, string message)
        {
            WaitForBeingVisible(By.Id("InvitedPlayers"));
            var invitedPlayers = _driver.FindElement(By.Id("InvitedPlayers")).Text;
            return invitedPlayers.Contains(name) && invitedPlayers.Contains(message);
        }
    }
}