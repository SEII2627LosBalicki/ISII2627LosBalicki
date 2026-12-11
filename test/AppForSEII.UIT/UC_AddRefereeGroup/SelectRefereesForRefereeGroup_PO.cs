using AppForSEII.UIT.Shared;
namespace AppForSEII.UIT.UC_AddRefereeGroup
{
    public class SelectRefereesForRefereeGroup_PO : PageObject
    {
        // Where each element of the page is
        private By _inputYears = By.Id("inputYears");
        private By _selectSport = By.Id("selectSport");
        private By _buttonSearch = By.Id("buttonSearch");
        private By _tableOfReferees = By.Id("TableOfReferees");
        private By _noRefereesMessage = By.Id("noRefereesMessage");
        private By _selectedRefereesList = By.Id("SelectedRefereesList");
        private By _selectRefereesMessage = By.Id("selectRefereesMessage");
        private By _buttonNext = By.Id("buttonNext");

        public SelectRefereesForRefereeGroup_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {}

        public void FilterReferees(string sport, string years)
        {
            Thread.Sleep(1000);
            WaitForBeingVisible(_inputYears);

            _driver.FindElement(_inputYears).Clear();
            _driver.FindElement(_inputYears).SendKeys(years);

            var selectSport = new SelectElement(_driver.FindElement(_selectSport));
            selectSport.SelectByText(sport);

            _driver.FindElement(_buttonSearch).Click();
        }

        public bool CheckListOfReferees(List<string[]> expectedReferees)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));

                wait.Until(d => 
                d.FindElement(_tableOfReferees).FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr")).Count == expectedReferees.Count);

            } catch (WebDriverTimeoutException) {}
            return CheckBodyTable(expectedReferees, _tableOfReferees);
        }

        public string GetNoRefereesMessage()
        {
            WaitForBeingVisible(_noRefereesMessage);
            return _driver.FindElement(_noRefereesMessage).Text;
        }
        
        public void AddReferee(string refereeId)
        {
            By buttonAdd = By.Id("addReferee_" + refereeId);
            Thread.Sleep(1000);
            WaitForBeingClickable(buttonAdd);
            _driver.FindElement(buttonAdd).Click();
        }

        public int GetNumberOfSelectedReferees()
        {
            Thread.Sleep(1000);
            return _driver.FindElements(By.CssSelector("#SelectedRefereesList li")).Count;
        }

        public bool IsNextEnabled()
        {
            return _driver.FindElement(_buttonNext).Enabled;
        }

        public void PressNext()
        {
            WaitForBeingClickable(_buttonNext);
            _driver.FindElement(_buttonNext).Click();
        }

        public void RemoveReferee(string refereeId)
        {
            By buttonRemove = By.Id("removeReferee_" + refereeId);
            WaitForBeingClickable(buttonRemove);
            _driver.FindElement(buttonRemove).Click();
        }

        public List<string> GetSelectedReferees()
        {
            return _driver.FindElement(_selectedRefereesList)
                .FindElements(By.TagName("li"))
                .Select(e => e.Text)
                .ToList();
        }

    }

}