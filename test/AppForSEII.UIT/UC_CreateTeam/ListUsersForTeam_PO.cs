using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateTeam
{
    public class ListUsersForTeam_PO : PageObject
    {
        // Where each element of the page is (ids of ListUsersForTeam.razor)
        private By _selectSportBy = By.Id("selectSport");
        private By _minAgeBy = By.Id("minAge");
        private By _maxAgeBy = By.Id("maxAge");
        private By _searchUsersBy = By.Id("SearchUsers");
        private By _confirmTeammatesBy = By.Id("ConfirmTeammates");

        public ListUsersForTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Alternative Flow 2: filter the users by sport and age range (an empty age means "no filter")
        public void FilterUsers(string sportSelected, string minAge, string maxAge)
        {
            // Wait until Blazor has activated the page, because we open it with its URL (otherwise the changes are lost)
            System.Threading.Thread.Sleep(1000);
            WaitForBeingVisible(_selectSportBy);

            //create select element object
            SelectElement selectElement = new SelectElement(_driver.FindElement(_selectSportBy));
            selectElement.SelectByText(sportSelected);

            if (minAge != "") _driver.FindElement(_minAgeBy).SendKeys(minAge);
            if (maxAge != "") _driver.FindElement(_maxAgeBy).SendKeys(maxAge);

            WaitForBeingClickable(_searchUsersBy);
            _driver.FindElement(_searchUsersBy).Click();
            // we wait for 2 seconds till the table is reloaded as we have to wait for the API service to be called
            System.Threading.Thread.Sleep(2000);
        }

        // Step 3: press Add in the row of the user with that name
        public void AddUser(string name)
        {
            WaitForBeingClickable(By.Id($"userToAdd_{name}"));
            _driver.FindElement(By.Id($"userToAdd_{name}")).Click();
        }

        public void PressConfirm()
        {
            WaitForBeingClickable(_confirmTeammatesBy);
            _driver.FindElement(_confirmTeammatesBy).Click();
        }

        // True if the table of users shows the user with that name
        public bool CheckUserIsShown(string name)
        {
            return _driver.FindElements(By.Id($"userToAdd_{name}")).Count > 0;
        }

        // The alerts of this page have no id, so we look for the text in the page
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
    }
}