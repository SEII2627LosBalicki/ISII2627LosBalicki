using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateTeam
{
    public class CreateTeam_PO : PageObject
    {
        // Where each element of the page is (ids of CreateTeam.razor)
        private By _teamNameBy = By.Id("TeamName");
        private By _maxMembersBy = By.Id("MaxMembers");
        private By _minAgeBy = By.Id("MinAge");
        private By _maxAgeBy = By.Id("MaxAge");
        private By _sportBy = By.Id("SelectSport");
        private By _descriptionBy = By.Id("Description");
        private By _confirmTeamBy = By.Id("ConfirmTeam");
        private By _selectMoreTeammatesBy = By.Id("SelectMoreTeammates");

        public CreateTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // STEP 5: fill in the data of the team
        public void FillTeamData(string name, string maxMembers, string minAge, string maxAge, string sport, string description)
        {
            WaitForBeingVisible(_teamNameBy);
            _driver.FindElement(_teamNameBy).SendKeys(name);
            TypeInNumber(_maxMembersBy, maxMembers);
            TypeInNumber(_minAgeBy, minAge);
            TypeInNumber(_maxAgeBy, maxAge);

            //create select element object
            SelectElement selectElement = new SelectElement(_driver.FindElement(_sportBy));
            selectElement.SelectByText(sport);

            _driver.FindElement(_descriptionBy).SendKeys(description);
        }

        // The numeric fields start with a value, so we delete it before writing
        private void TypeInNumber(By locator, string value)
        {
            _driver.FindElement(locator).Clear();
            _driver.FindElement(locator).SendKeys(value);
        }

        // STEP 5: set the invitation message of one invited player
        public void SetInvitationMessage(string playerName, string message)
        {
            _driver.FindElement(By.Id("Message_" + playerName)).SendKeys(message);
        }

        // STEP 6: press Confirm option
        public void PressConfirm()
        {
            WaitForBeingClickable(_confirmTeamBy);
            _driver.FindElement(_confirmTeamBy).Click();
        }

        // The errors of this page (validation, AF4, AF5...) are in the page, so we look for the text
        public bool CheckMessageIsShown(string expectedMessage)
        {
            try
            {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                    .Until(d => d.PageSource.Contains(expectedMessage));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // ALTERNATIVE FLOW 4: the link to return to step 2 is offered
        public bool CheckSelectMoreTeammatesIsShown()
        {
            return _driver.FindElements(_selectMoreTeammatesBy).Count > 0;
        }
    }
}