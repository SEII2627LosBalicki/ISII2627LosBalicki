using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_AddRefereeGroup
{
    public class DetailRefereeGroup_PO : PageObject
    {
        // Where each element of the page is
        private By _groupName = By.Id("RefereeGroupName");
        private By _groupDescription = By.Id("RefereeGroupDescription");
        private By _groupRules = By.Id("RefereeGroupRules");
        private By _gameName = By.Id("RefereeGroupGameName");
        private By _gameDate = By.Id("RefereeGroupDate");
        private By _gamePlace = By.Id("RefereeGroupPlace");
        private By _sport = By.Id("RefereeGroupSport");
        private By _assignedReferees = By.Id("AssignedReferees");
        private By _error = By.Id("error");

        public DetailRefereeGroup_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        private string GetText(By element)
        {
            WaitForBeingVisible(element);
            return _driver.FindElement(element).Text;
        }

        public string GetGroupName()
        {
            return GetText(_groupName);
        }

        public string GetGroupDescription()
        {
            return GetText(_groupDescription);
        }

        public string GetGroupRules()
        {
            return GetText(_groupRules);
        }

        public string GetGameName()
        {
            return GetText(_gameName);
        }

        public string GetGameDate()
        {      
            return GetText(_gameDate);
        }

        public string GetGamePlace()
        {           
            return GetText(_gamePlace);
        }

        public string GetSport()
        {            
            return GetText(_sport);
        }

        public bool CheckAssignedReferees(List<string[]> expected)
        {
            return CheckBodyTable(expected, _assignedReferees);
        }

        public string GetErrorMessage()
        {
            return GetText(_error);
        }
    }
}